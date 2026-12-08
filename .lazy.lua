local function project_file()
  local buffer = vim.api.nvim_buf_get_name(0)
  local found = vim.fs.find(function(name)
    return name:match("%.csproj$") ~= nil
  end, { path = vim.fs.dirname(buffer), upward = true, type = "file", limit = 1 })
  if found[1] == nil then
    error("No .csproj file contains " .. buffer)
  end
  return found[1]
end

local function build_target_path()
  local result = vim.system({ "dotnet", "build", project_file(), "-getProperty:TargetPath" }, { text = true }):wait()
  if result.code ~= 0 then
    error(result.stdout .. result.stderr)
  end
  return vim.trim(result.stdout)
end

return {
  {
    "stevearc/conform.nvim",
    optional = true,
    opts = function(_, opts)
      opts.formatters_by_ft = opts.formatters_by_ft or {}
      opts.formatters_by_ft.cs = {}
    end,
  },
  {
    "mfussenegger/nvim-dap",
    optional = true,
    opts = function()
      local dap = require("dap")
      if not dap.adapters.netcoredbg then
        dap.adapters.netcoredbg = {
          type = "executable",
          command = vim.fn.exepath("netcoredbg"),
          args = { "--interpreter=vscode" },
        }
      end
      dap.configurations.cs = dap.configurations.cs or {}
      table.insert(dap.configurations.cs, 1, {
        type = "netcoredbg",
        name = "Build and launch the project of this file",
        request = "launch",
        program = build_target_path,
        cwd = function()
          return vim.fs.dirname(project_file())
        end,
      })
    end,
  },
}
