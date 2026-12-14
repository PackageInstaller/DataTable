local XLuaProfiler = {}
local os_clock = os.clock
local collectgarbage = _ENV.collectgarbage
local string_format = string.format
local table_insert = table.insert
local nativeProfilerLoaded, nativeProfiler = pcall(require, "profiler.c")
local isRunning = false
local funcRecords = {}
local profileStartTime = 0
local profileElapsed = 0
local memorySnapshots = {}
local maxSnapshots = 600

function XLuaProfiler.StartCPUProfile()
  if isRunning then
    return false
  end
  if not nativeProfilerLoaded then
    error("profiler.c 加载失败: " .. tostring(nativeProfiler))
  end
  funcRecords = {}
  profileElapsed = 0
  profileStartTime = os_clock()
  local ok, err = pcall(nativeProfiler.start)
  if not ok then
    error("profiler.c 启动失败: " .. tostring(err))
  end
  isRunning = true
  return true
end

function XLuaProfiler.StopCPUProfile()
  if not isRunning then
    return false
  end
  local ok, records = pcall(nativeProfiler.stop)
  isRunning = false
  profileElapsed = os_clock() - profileStartTime
  if not ok then
    error("profiler.c 停止失败: " .. tostring(records))
  end
  funcRecords = records or {}
  return true
end

function XLuaProfiler.IsRunning()
  return isRunning
end

function XLuaProfiler.GetCPUProfileResults(topN)
  local results = {}
  local count = #funcRecords
  if topN and topN > 0 then
    count = math.min(count, topN)
  end
  for i = 1, count do
    local record = funcRecords[i]
    results[i] = {
      name = record.name or "(anonymous)",
      source = record.source or "?",
      lineDefined = record.line or 0,
      selfTime = record.all_cost or 0,
      selfPercentage = (record.percent or 0) * 100,
      callCount = record.count or 0,
      averageTime = record.ave_cost or 0,
      functionType = record.flag or "L"
    }
  end
  return results
end

function XLuaProfiler.ClearCPUProfile()
  funcRecords = {}
  profileElapsed = 0
end

function XLuaProfiler.TakeMemorySnapshot()
  local memKB = collectgarbage("count")
  local snapshot = {
    time = os_clock(),
    memoryKB = memKB
  }
  table_insert(memorySnapshots, snapshot)
  if #memorySnapshots > maxSnapshots then
    local overflow = #memorySnapshots - maxSnapshots
    local newSnapshots = {}
    for i = overflow + 1, #memorySnapshots do
      newSnapshots[#newSnapshots + 1] = memorySnapshots[i]
    end
    memorySnapshots = newSnapshots
  end
  return memKB
end

function XLuaProfiler.GetCurrentMemoryKB()
  return collectgarbage("count")
end

function XLuaProfiler.GetMemorySnapshots()
  return memorySnapshots
end

function XLuaProfiler.ClearMemorySnapshots()
  memorySnapshots = {}
end

function XLuaProfiler.ForceGC()
  collectgarbage("collect")
  collectgarbage("collect")
  return collectgarbage("count")
end

local function EscapeProfilerField(value)
  value = tostring(value or "")
  value = string.gsub(value, "([^%w%-_%.!~%*'%(%)])", function(ch)
    return string_format("%%%02X", string.byte(ch))
  end)
  return value
end

function XLuaProfiler.GetCPUProfileResultsAsString(topN)
  local results = XLuaProfiler.GetCPUProfileResults(topN)
  local lines = {}
  for i, record in ipairs(results) do
    local functionId = string_format("%s:%d", record.source or "?", record.lineDefined or 0)
    lines[i] = string_format("%s|%s|%d|%.9f|%.4f|%d|%.9f|%s|%s|%s|%s", EscapeProfilerField(record.name), EscapeProfilerField(record.source), record.lineDefined, record.selfTime, record.selfPercentage, record.callCount, record.averageTime, record.functionType or "L", functionId, "definition", "")
  end
  return table.concat(lines, "\n")
end

function XLuaProfiler.GetSampleStatsAsString()
  local totalCallCount = 0
  for _, record in ipairs(funcRecords) do
    totalCallCount = totalCallCount + (record.count or 0)
  end
  local elapsed = isRunning and os_clock() - profileStartTime or profileElapsed
  return string_format("%d|%d|%.3f", #funcRecords, totalCallCount, elapsed)
end

function XLuaProfiler.GetVueReactivityStats()
  local stats = {
    reactiveObjectCount = 0,
    effectIdMax = 0,
    memoryKB = collectgarbage("count")
  }
  local ok, reactiveUtils = pcall(require, "Vue.reactivity.reactiveUtils")
  if ok and reactiveUtils then
    local idBefore = reactiveUtils.genId()
    stats.effectIdMax = idBefore
  end
  return string_format("%d|%d|%.2f", stats.reactiveObjectCount, stats.effectIdMax, stats.memoryKB)
end

function XLuaProfiler.DiagnoseMemory()
  local beforeGC = collectgarbage("count")
  collectgarbage("collect")
  collectgarbage("collect")
  local afterGC = collectgarbage("count")
  local freed = beforeGC - afterGC
  local retainedRatio = afterGC / beforeGC * 100
  return string_format("%.2f|%.2f|%.2f|%.1f", beforeGC, afterGC, freed, retainedRatio)
end

return XLuaProfiler
