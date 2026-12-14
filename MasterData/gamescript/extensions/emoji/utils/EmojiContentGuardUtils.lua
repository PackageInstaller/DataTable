local EmojiContentGuardUtils = {}
local VOID_TAG_NAMES = {
  sprite = true,
  br = true,
  space = true,
  nop = true,
  page = true
}
local LT_BYTE = string.byte("<")

local function Utf16Units(str)
  local units = 0
  local i = 1
  local byteLen = #str
  while i <= byteLen do
    local byteCount = StrUtils.Utf8ByteCount(string.byte(str, i)) or 1
    units = units + (4 == byteCount and 2 or 1)
    i = i + byteCount
  end
  return units
end

local function StripBySpans(text, spans)
  local result = {}
  local i = 1
  local units = 0
  local byteLen = #text
  while i <= byteLen do
    local byteCount = StrUtils.Utf8ByteCount(string.byte(text, i)) or 1
    local inSpan = false
    for _, span in ipairs(spans) do
      if units >= span.s and units <= span.e then
        inSpan = true
        break
      end
    end
    if not inSpan then
      table.insert(result, string.sub(text, i, i + byteCount - 1))
    end
    units = units + (4 == byteCount and 2 or 1)
    i = i + byteCount
  end
  return table.concat(result)
end

function EmojiContentGuardUtils.FindIllegalTagSpans(text)
  local spans = {}
  if not text or "" == text then
    return spans
  end
  local openStack = {}
  
  local function AddVisible(n)
    for _, item in ipairs(openStack) do
      item.visibleChars = item.visibleChars + n
    end
  end
  
  local i = 1
  local units = 0
  local byteLen = #text
  while i <= byteLen do
    if string.byte(text, i) == LT_BYTE then
      local tokenStart, tokenEnd = EmojiTextUtils.FindNextCompleteSpriteTag(text, i)
      if tokenStart == i then
        units = units + Utf16Units(string.sub(text, tokenStart, tokenEnd))
        i = tokenEnd + 1
        AddVisible(1)
      else
        local gt = string.find(text, ">", i, true)
        local nextLt = string.find(text, "<", i + 1, true)
        if not gt or nextLt and gt > nextLt then
          i = i + 1
          units = units + 1
          AddVisible(1)
        else
          local inner = string.sub(text, i + 1, gt - 1)
          local closeName = string.match(inner, "^/%s*([%a]+)")
          if closeName then
            closeName = string.lower(closeName)
            local top = openStack[#openStack]
            if top and top.name == closeName then
              table.remove(openStack)
              table.insert(spans, {
                s = top.unitsStart,
                e = units + Utf16Units(string.sub(text, i, gt)) - 1,
                empty = 0 == top.visibleChars
              })
            end
          else
            local openName = string.match(inner, "^[%a]+")
            openName = openName and string.lower(openName)
            if "emoji" == openName and string.match(inner, "^emoji:%d+$") then
              AddVisible(1)
            elseif openName and not VOID_TAG_NAMES[openName] then
              table.insert(openStack, {
                name = openName,
                unitsStart = units,
                visibleChars = 0
              })
            end
          end
          units = units + Utf16Units(string.sub(text, i, gt))
          i = gt + 1
        end
      end
    else
      local byteCount = StrUtils.Utf8ByteCount(string.byte(text, i)) or 1
      units = units + (4 == byteCount and 2 or 1)
      i = i + byteCount
      AddVisible(1)
    end
  end
  return spans
end

function EmojiContentGuardUtils.HasIllegalRichTags(text)
  return #EmojiContentGuardUtils.FindIllegalTagSpans(text) > 0
end

function EmojiContentGuardUtils.StripEmptyRichTagPairs(text)
  local spans = EmojiContentGuardUtils.FindIllegalTagSpans(text)
  local emptySpans = {}
  for _, span in ipairs(spans) do
    if span.empty then
      table.insert(emptySpans, span)
    end
  end
  if 0 == #emptySpans then
    return text, 0, emptySpans
  end
  return StripBySpans(text, emptySpans), #emptySpans, emptySpans
end

return EmojiContentGuardUtils
