local FavorabilityVisualUtils = {}
local PremiumCardType = {
  [CommonDefine.SkillType.Card_Awake] = true,
  [CommonDefine.SkillType.Card_Strike] = true,
  [CommonDefine.SkillType.Card_Defend] = true,
  [CommonDefine.SkillType.Card_Skill] = true
}

function FavorabilityVisualUtils.GetPremiumCardFaceRes(awakerTid, cardType)
  if not cardType or not PremiumCardType[cardType] then
    return
  end
  local resPath = CommonRes.FullFavorCardFaceFrame
  if cardType == CommonDefine.SkillType.Card_Awake then
    resPath = CommonRes.FullFavorExclusiveCardFaceFrame
  end
  if not resPath then
    return nil
  end
  return resPath
end

function FavorabilityVisualUtils.ShowPremiumCardFaceLevel()
  if not FavorabilityVisualUtils.showPremiumLevel then
    FavorabilityVisualUtils.showPremiumLevel = DT.GetOriginalConstant("AwakerFavorFrameShowLevel")
  end
  return FavorabilityVisualUtils.showPremiumLevel or 0
end

function FavorabilityVisualUtils.IsOtherPlayerAwakerData(awakerData)
  if type(awakerData) ~= "table" then
    return false
  end
  local assistPlayerId = tonumber(awakerData.assistPlayerId)
  if assistPlayerId and 0 ~= assistPlayerId then
    return true
  end
  return awakerData.isAssist == true
end

function FavorabilityVisualUtils.IsPremiumCardFaceUnlocked(awakerTid, awakerData, isOtherPlayer)
  if not isOtherPlayer and awakerTid and not CardAppearanceDataUtils.IsOn(awakerTid) then
    return false
  end
  local awaker = awakerData
  awaker = awaker or AwakerDataUtils.GetAwakerData(awakerTid)
  if not awaker then
    return false
  end
  local likeLevel = awaker.likeLevel or 0
  local showLv = FavorabilityVisualUtils.ShowPremiumCardFaceLevel()
  return likeLevel >= showLv
end

return FavorabilityVisualUtils
