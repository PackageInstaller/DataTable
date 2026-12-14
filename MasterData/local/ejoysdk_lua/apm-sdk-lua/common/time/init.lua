local Time = require("ejoysdk_lua.apm-sdk-lua.common.time.time")
local E = require("ejoysdk_lua.ejoysdk")
local get_now = os.time

function Time.now()
  return get_now()
end

function Time.now_utc()
  local utc_ms = E.system_ms()
  if utc_ms and utc_ms > 0 then
    return math.floor(utc_ms / 1000)
  end
  return get_now()
end

function Time.now_ms()
  return E.system_ms() or os.time() * 1000
end

function Time.system_clock()
  return E.system_clock()
end

return Time
