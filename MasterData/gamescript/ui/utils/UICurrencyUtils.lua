local UICurrencyUtils = {}
local Color_Yellow = "#fff4a7"
local Color_White = "#FFFFFF"
local DISPLAY_THRESHOLD = 100000
local CJK_YI_THRESHOLD = 100000000
local KMB_M_THRESHOLD = 1000000
local KMB_B_THRESHOLD = 1000000000
local CJK_LANG_MAP = {
  CN = true,
  TW = true,
  HK = true,
  JP = true,
  KR = true
}

function UICurrencyUtils.IsCJKLang()
  local lang = DataCenter.gameData.CurrTextLanguage
  return CJK_LANG_MAP[lang] and true or false
end

local function GetUnitText(key, fallback)
  if DT.LanguageConfig and DT.LanguageConfig[key] then
    return LT.Text(key)
  end
  return fallback
end

local function GetWanUnit()
  local lang = DataCenter.gameData.CurrTextLanguage
  if "KR" == lang then
    return GetUnitText("CurrencyUnitWan", "만")
  end
  return GetUnitText("CurrencyUnitWan", "万")
end

local function GetYiUnit()
  local lang = DataCenter.gameData.CurrTextLanguage
  if "JP" == lang then
    return GetUnitText("CurrencyUnitYi", "億")
  elseif "KR" == lang then
    return GetUnitText("CurrencyUnitYi", "억")
  end
  return GetUnitText("CurrencyUnitYi", "亿")
end

local function AppendFracDigit(intPart, fracDigit)
  if fracDigit <= 0 then
    return tostring(intPart)
  end
  return intPart .. "." .. fracDigit
end

function UICurrencyUtils.FormatDisplayNum(num)
  num = math.floor(tonumber(num) or 0)
  if num < DISPLAY_THRESHOLD then
    return tostring(num)
  end
  if UICurrencyUtils.IsCJKLang() then
    if num >= CJK_YI_THRESHOLD then
      local yi = math.floor(num / CJK_YI_THRESHOLD)
      local frac = math.floor(math.fmod(num, CJK_YI_THRESHOLD) / (CJK_YI_THRESHOLD / 10))
      return AppendFracDigit(yi, frac) .. GetYiUnit()
    end
    local wan = math.floor(num / 10000)
    local frac = math.floor(math.fmod(num, 10000) / 1000)
    return AppendFracDigit(wan, frac) .. GetWanUnit()
  end
  if num >= KMB_B_THRESHOLD then
    local b = math.floor(num / KMB_B_THRESHOLD)
    local frac = math.floor(math.fmod(num, KMB_B_THRESHOLD) / (KMB_B_THRESHOLD / 10))
    return AppendFracDigit(b, frac) .. GetUnitText("CurrencyUnitB", "B")
  elseif num >= KMB_M_THRESHOLD then
    local m = math.floor(num / KMB_M_THRESHOLD)
    local frac = math.floor(math.fmod(num, KMB_M_THRESHOLD) / (KMB_M_THRESHOLD / 10))
    return AppendFracDigit(m, frac) .. GetUnitText("CurrencyUnitM", "M")
  end
  local k = math.floor(num / 1000)
  local frac = math.floor(math.fmod(num, 1000) / 100)
  return AppendFracDigit(k, frac) .. GetUnitText("CurrencyUnitK", "K")
end

function UICurrencyUtils.FormatTradeNum(num)
  num = math.floor(tonumber(num) or 0)
  if num < DISPLAY_THRESHOLD then
    return tostring(num)
  end
  local str = tostring(num)
  local result = ""
  while #str > 3 do
    result = "," .. string.sub(str, -3) .. result
    str = string.sub(str, 1, -4)
  end
  return str .. result
end

function UICurrencyUtils.IsTopBarCurrency(tid)
  local itemCfg = tid and DT.Item[tid]
  return nil ~= itemCfg and itemCfg.SubType == CommonDefine.ItemSubType.TopBarItem
end

function UICurrencyUtils.FormatTopBarCurrencyNum(tid, num)
  if type(num) ~= "number" then
    return num
  end
  if UICurrencyUtils.IsTopBarCurrency(tid) then
    return UICurrencyUtils.FormatDisplayNum(num)
  end
  return num
end

function UICurrencyUtils.GetEnergyCurrencyShow(itemNum)
  local recoverLimit = PlayerDataUtils.GetEnergyNaturalRecoverLimit(DataCenter.playerData.DRole.level)
  if itemNum < recoverLimit then
    return string.format("<color=%s>%s/%s</color>", Color_White, itemNum, recoverLimit)
  end
  return string.format("<color=%s>%s/%s</color>", Color_Yellow, itemNum, recoverLimit)
end

function UICurrencyUtils.GetStageGroupUnlockItemCurrencyShow(itemNum)
  local cfgMaximumNumberOfKeysHeld = DT.GetOriginalConstant("MaximumNumberOfKeysHeld")
  local maxOwnNum = cfgMaximumNumberOfKeysHeld and cfgMaximumNumberOfKeysHeld[2]
  if itemNum < maxOwnNum then
    return string.format("<color=%s>%s/%s</color>", Color_White, itemNum, maxOwnNum)
  end
  return string.format("<color=%s>%s/%s</color>", Color_Yellow, itemNum, maxOwnNum)
end

return UICurrencyUtils
