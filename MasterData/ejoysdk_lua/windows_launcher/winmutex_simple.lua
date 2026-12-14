local winmutex_c = _ejoysdk_winmutex
local M = {
  _VERSION = "1.0.0",
  _DESCRIPTION = "Thin wrapper for Windows Mutex API",
  _LICENSE = "MIT"
}

function M.is_support()
  return nil ~= winmutex_c
end

function M.create(name, initial_owner)
  return winmutex_c.create(name, initial_owner)
end

function M.lock(handle, timeout)
  if -1 == timeout then
    timeout = winmutex_c.INFINITE
  end
  return handle:lock(timeout)
end

function M.unlock(handle)
  return handle:unlock()
end

function M.get_handle(handle)
  return handle:getHandle()
end

return M
