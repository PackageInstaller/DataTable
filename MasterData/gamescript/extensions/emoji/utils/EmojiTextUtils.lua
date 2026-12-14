local ItemType = CommonDefine.ItemType
local ItemSubType = CommonDefine.ItemSubType
local EMOJI_MARK_PATTERN = "<emoji:(%d+)>"
local ANY_MARK_START_PATTERN = "<emoji:[^<>]*>?"
local FALLBACK_EMOJI_CHAR_LEN = 1
local FALLBACK_ARCHIVE_SLOT_MAX = 4
local charLenWarned = false
local EmojiTextUtils = {}

function EmojiTextUtils.IsEnabled()
  local v = DT.GetConstant("EmojiRichTextEnable")
  return true == v or 1 == v
end

function EmojiTextUtils.GetEmojiCharLen()
  local v = DT.GetConstant("EmojiCharLen")
  if type(v) ~= "number" or v <= 0 then
    if not charLenWarned then
      charLenWarned = true
      Logger.Warn("[EmojiTextUtils] EmojiCharLen 常量未配置，兜底按 1 字符计")
    end
    return FALLBACK_EMOJI_CHAR_LEN
  end
  return v
end

function EmojiTextUtils.GetArchiveSlotMax()
  local v = DT.GetConstant("ArchiveEmojiSlotMax")
  if type(v) ~= "number" or v <= 0 then
    return FALLBACK_ARCHIVE_SLOT_MAX
  end
  return v
end

function EmojiTextUtils.IsWellFormedEmoji(tid)
  if type(tid) ~= "number" then
    return false
  end
  local cfg = ItemDataUtils.GetItemConfig(tid)
  if not cfg then
    return false
  end
  return cfg.Type == ItemType.Special and cfg.SubType == ItemSubType.Emoji
end

function EmojiTextUtils.IsOwnEmoji(tid)
  if not EmojiTextUtils.IsWellFormedEmoji(tid) then
    return false
  end
  if not EmojiModel or not EmojiModel.Instance then
    return false
  end
  local ownList = EmojiModel.Instance:GetOwnEmojiList()
  for _, itemData in ipairs(ownList or {}) do
    if itemData.tid == tid then
      return true
    end
  end
  return false
end

function EmojiTextUtils.ParseSegments(content)
  local segments = {}
  if not content or "" == content then
    return segments
  end
  local searchPos = 1
  while searchPos <= #content do
    local s, e = string.find(content, ANY_MARK_START_PATTERN, searchPos)
    if not s then
      table.insert(segments, {
        type = "text",
        text = string.sub(content, searchPos)
      })
      break
    end
    if searchPos < s then
      table.insert(segments, {
        type = "text",
        text = string.sub(content, searchPos, s - 1)
      })
    end
    local mark = string.sub(content, s, e)
    local tidStr = string.match(mark, EMOJI_MARK_PATTERN)
    if tidStr then
      table.insert(segments, {
        type = "emoji",
        tid = tonumber(tidStr),
        valid = true
      })
    else
      table.insert(segments, {
        type = "emoji",
        tid = nil,
        valid = false,
        text = mark
      })
    end
    searchPos = e + 1
  end
  return segments
end

function EmojiTextUtils.EscapePlainText(text)
  if not text or "" == text then
    return ""
  end
  text = string.gsub(text, "\\", "\\\\")
  text = string.gsub(text, "<", "\\<")
  text = string.gsub(text, ">", "\\>")
  return text
end

function EmojiTextUtils.GetSpriteTag(tid)
  local cfg = ItemDataUtils.GetItemConfig(tid)
  if not cfg then
    return nil
  end
  if cfg.EmojiSprite then
    local index = cfg.EmojiSpriteIndex or 0
    return string.format("<sprite=\"%s\" index=%d>", cfg.EmojiSprite, index)
  end
  return string.format("<sprite=\"Number1\" index=%d>", tid % 10)
end

function EmojiTextUtils.ConvertToRichText(content)
  if not content or "" == content then
    return content or ""
  end
  if not EmojiTextUtils.IsEnabled() then
    return content
  end
  local result = {}
  for _, seg in ipairs(EmojiTextUtils.ParseSegments(content)) do
    if seg.type == "text" then
      table.insert(result, EmojiTextUtils.EscapePlainText(seg.text))
    elseif seg.valid and EmojiTextUtils.IsWellFormedEmoji(seg.tid) then
      local spriteTag = EmojiTextUtils.GetSpriteTag(seg.tid)
      table.insert(result, spriteTag or string.format("<emoji:%d>", seg.tid))
    end
  end
  return table.concat(result)
end

function EmojiTextUtils.GetContentCharLen(content)
  if not content or "" == content then
    return 0
  end
  if not EmojiTextUtils.IsEnabled() then
    return StrUtils.GetCharLen(content)
  end
  local emojiLen = EmojiTextUtils.GetEmojiCharLen()
  local total = 0
  for _, seg in ipairs(EmojiTextUtils.ParseSegments(content)) do
    if seg.type == "text" then
      total = total + StrUtils.GetCharLen(seg.text)
    elseif seg.valid then
      total = total + emojiLen
    else
      total = total + StrUtils.GetCharLen(seg.text or "")
    end
  end
  return total
end

function EmojiTextUtils.TruncateTextToLen(text, budget)
  if not text or "" == text or budget <= 0 then
    return ""
  end
  local lenInByte = #text
  local used = 0
  local i = 1
  while lenInByte >= i do
    local curByte = string.byte(text, i)
    local byteCount = StrUtils.Utf8ByteCount(curByte)
    local cost = 1 == byteCount and 1 or 2
    if budget < used + cost then
      break
    end
    used = used + cost
    i = i + byteCount
  end
  return string.sub(text, 1, i - 1)
end

function EmojiTextUtils.TruncateContent(content, maxLen)
  if not content or "" == content then
    return content or ""
  end
  if not maxLen or maxLen <= 0 then
    return ""
  end
  if not EmojiTextUtils.IsEnabled() then
    return StrUtils.TruncateChineseString(content, maxLen)
  end
  local emojiLen = EmojiTextUtils.GetEmojiCharLen()
  local result = {}
  local used = 0
  for _, seg in ipairs(EmojiTextUtils.ParseSegments(content)) do
    if seg.type == "text" then
      local remain = maxLen - used
      if remain <= 0 then
        break
      end
      local truncated = EmojiTextUtils.TruncateTextToLen(seg.text, remain)
      table.insert(result, truncated)
      used = used + StrUtils.GetCharLen(truncated)
      if truncated ~= seg.text then
        break
      end
    elseif seg.valid then
      if maxLen < used + emojiLen then
        break
      end
      used = used + emojiLen
      table.insert(result, string.format("<emoji:%d>", seg.tid))
    end
  end
  return table.concat(result)
end

function EmojiTextUtils.Sanitize(content)
  if not content or "" == content then
    return content or "", 0
  end
  local result = {}
  local strippedCount = 0
  for _, seg in ipairs(EmojiTextUtils.ParseSegments(content)) do
    if seg.type == "text" then
      table.insert(result, seg.text)
    elseif seg.valid and EmojiTextUtils.IsOwnEmoji(seg.tid) then
      table.insert(result, string.format("<emoji:%d>", seg.tid))
    else
      strippedCount = strippedCount + 1
    end
  end
  return table.concat(result), strippedCount
end

function EmojiTextUtils.MakeMark(tid)
  return string.format("<emoji:%d>", tid)
end

function EmojiTextUtils.IsEmojiValidateFailCode(code)
  local errCode = code and code.code
  if not errCode then
    return false
  end
  return false
end

function EmojiTextUtils.HandleEmojiValidateFail(code, tipsKey)
  if EmojiTextUtils.IsEmojiValidateFailCode(code) then
    Alert.ShowStr(LT.Text(tipsKey or "EmojiValidateFailTips"))
  else
    Alert.ShowStr(LT.Text("CommonSubmitFailTips"))
  end
end

return EmojiTextUtils
