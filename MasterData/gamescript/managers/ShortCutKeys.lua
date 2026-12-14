local Input = CS.UnityEngine.Input
local KeyCode = CS.UnityEngine.KeyCode
local InputGetKey = Input.GetKey
local InputGetKeyDown = Input.GetKeyDown
local ShortCutKeys = {}
ShortCutKeys.CtrlKeys = {
  KeyCode.LeftControl,
  KeyCode.RightControl,
  KeyCode.LeftShift,
  KeyCode.RightShift,
  KeyCode.LeftAlt,
  KeyCode.RightAlt
}
local NormalKeys = {}
local KeyCodes = CS.System.Enum.GetValues(typeof(KeyCode))
for i = 0, KeyCodes.Length - 1 do
  local key = KeyCodes[i]
  if not table.contains(ShortCutKeys.CtrlKeys, key) then
    local keyStr = key:ToString()
    if keyStr and #keyStr > 0 then
      NormalKeys[key] = keyStr
    end
  end
end
ShortCutKeys.NormalKeys = NormalKeys
ShortCutKeys.SpecialKeys = {
  [KeyCode.Alpha0] = "0",
  [KeyCode.Alpha1] = "1",
  [KeyCode.Alpha2] = "2",
  [KeyCode.Alpha3] = "3",
  [KeyCode.Alpha4] = "4",
  [KeyCode.Alpha5] = "5",
  [KeyCode.Alpha6] = "6",
  [KeyCode.Alpha7] = "7",
  [KeyCode.Alpha8] = "8",
  [KeyCode.Alpha9] = "9",
  [KeyCode.Escape] = "ESC",
  [KeyCode.Space] = "Space",
  [KeyCode.Return] = "Enter",
  [KeyCode.KeypadEnter] = "Enter",
  [KeyCode.LeftControl] = "Control",
  [KeyCode.RightControl] = "Control",
  [KeyCode.LeftShift] = "Shift",
  [KeyCode.BackQuote] = "~",
  [KeyCode.RightShift] = "Shift",
  [KeyCode.LeftAlt] = "Alt",
  [KeyCode.RightAlt] = "Alt"
}
local CtrlKeySet = {}
for _, key in ipairs(ShortCutKeys.CtrlKeys) do
  CtrlKeySet[key] = true
end
local StringToKeyCodes = {}

local function AddStringKey(str, key)
  if not str or "" == str or not key then
    return
  end
  local upper = string.upper(str)
  local list = StringToKeyCodes[upper]
  if not list then
    list = {}
    StringToKeyCodes[upper] = list
  end
  for i = 1, #list do
    if list[i] == key then
      return
    end
  end
  list[#list + 1] = key
end

for key, str in pairs(NormalKeys) do
  AddStringKey(str, key)
end
for key, str in pairs(ShortCutKeys.SpecialKeys) do
  AddStringKey(str, key)
end
AddStringKey("CTRL", KeyCode.LeftControl)
AddStringKey("CTRL", KeyCode.RightControl)
AddStringKey("ESCAPE", KeyCode.Escape)
AddStringKey("RETURN", KeyCode.Return)

function ShortCutKeys.ProcessKeyInput()
end

function ShortCutKeys.Key2String(key)
  return ShortCutKeys.SpecialKeys[key] or NormalKeys[key]
end

local function SplitComboParts(shortcutStr)
  local parts = {}
  local start = 1
  local len = #shortcutStr
  for i = 1, len do
    local ch = shortcutStr:sub(i, i)
    if "+" == ch or "#" == ch then
      if i > start then
        local part = shortcutStr:sub(start, i - 1):match("^%s*(.-)%s*$")
        if "" ~= part then
          parts[#parts + 1] = part
        end
      end
      start = i + 1
    end
  end
  if len >= start then
    local part = shortcutStr:sub(start, len):match("^%s*(.-)%s*$")
    if "" ~= part then
      parts[#parts + 1] = part
    end
  end
  return parts
end

function ShortCutKeys.GetKeysFromShortcut(shortcutStr)
  local ctrlKeys = {}
  local normalKeys = {}
  if not shortcutStr or "" == shortcutStr then
    return ctrlKeys, normalKeys
  end
  local parts = SplitComboParts(shortcutStr)
  for i = 1, #parts do
    local keyCodes = StringToKeyCodes[string.upper(parts[i])]
    if keyCodes then
      for j = 1, #keyCodes do
        local key = keyCodes[j]
        if CtrlKeySet[key] then
          ctrlKeys[#ctrlKeys + 1] = key
        else
          normalKeys[#normalKeys + 1] = key
        end
      end
    end
  end
  return ctrlKeys, normalKeys
end

local ctrlKeyStrList = {}
local normalKeyStrList = {}

function ShortCutKeys.GetPressKeyCodeStrs(watchNormalKeys, watchCtrlKeys, scanAll)
  table.clear(ctrlKeyStrList)
  table.clear(normalKeyStrList)
  if not Input.anyKeyDown then
    return ctrlKeyStrList, normalKeyStrList
  end
  local ctrlList = scanAll and ShortCutKeys.CtrlKeys or watchCtrlKeys
  if ctrlList then
    for i = 1, #ctrlList do
      local key = ctrlList[i]
      if InputGetKey(key) then
        ctrlKeyStrList[#ctrlKeyStrList + 1] = ShortCutKeys.Key2String(key)
      end
    end
  end
  if scanAll then
    for key in pairs(NormalKeys) do
      if InputGetKeyDown(key) then
        normalKeyStrList[#normalKeyStrList + 1] = ShortCutKeys.Key2String(key)
      end
    end
  elseif watchNormalKeys then
    for i = 1, #watchNormalKeys do
      local key = watchNormalKeys[i]
      if InputGetKeyDown(key) then
        normalKeyStrList[#normalKeyStrList + 1] = ShortCutKeys.Key2String(key)
      end
    end
  end
  return ctrlKeyStrList, normalKeyStrList
end

function ShortCutKeys.IsLeftMouseDown()
  return InputGetKeyDown(KeyCode.Mouse0)
end

return ShortCutKeys
