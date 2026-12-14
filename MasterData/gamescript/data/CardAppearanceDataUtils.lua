local CardAppearanceDataUtils = {}
CardAppearanceDataUtils.Appearance = {Normal = 0, Premium = 1}
local DEFAULT_APPEARANCE = CardAppearanceDataUtils.Appearance.Premium

function CardAppearanceDataUtils.IsUnlocked(awakerTid)
  if not awakerTid then
    return false
  end
  local awaker = AwakerDataUtils.GetAwakerData(awakerTid)
  if not awaker then
    return false
  end
  local likeLevel = awaker.likeLevel or 0
  return likeLevel >= FavorabilityVisualUtils.ShowPremiumCardFaceLevel()
end

function CardAppearanceDataUtils.IsAppearanceUnlocked(awakerTid, appearanceId)
  if appearanceId == CardAppearanceDataUtils.Appearance.Normal then
    return true
  end
  return CardAppearanceDataUtils.IsUnlocked(awakerTid)
end

function CardAppearanceDataUtils.GetSelected(awakerTid)
  if not awakerTid then
    return CardAppearanceDataUtils.Appearance.Normal
  end
  local v = ClientDataUtils.GetData(CommonDefine.ClientDataMainKey.CardAppearance, awakerTid)
  if nil == v then
    return DEFAULT_APPEARANCE
  end
  return v
end

function CardAppearanceDataUtils.GetEffectiveAppearance(awakerTid)
  if CardAppearanceDataUtils.IsUnlocked(awakerTid) and CardAppearanceDataUtils.GetSelected(awakerTid) == CardAppearanceDataUtils.Appearance.Premium then
    return CardAppearanceDataUtils.Appearance.Premium
  end
  return CardAppearanceDataUtils.Appearance.Normal
end

function CardAppearanceDataUtils.IsOn(awakerTid)
  return CardAppearanceDataUtils.GetSelected(awakerTid) == CardAppearanceDataUtils.Appearance.Premium
end

function CardAppearanceDataUtils.GetAppearanceList(awakerTid)
  return {
    CardAppearanceDataUtils.Appearance.Normal,
    CardAppearanceDataUtils.Appearance.Premium
  }
end

function CardAppearanceDataUtils.SetSelected(awakerTid, appearanceId)
  if not awakerTid then
    return
  end
  ClientDataUtils.SetData(CommonDefine.ClientDataMainKey.CardAppearance, awakerTid, appearanceId, true)
  GlobalDispatcher:Dispatch(NotifyId.OnCardAppearanceChanged, awakerTid)
end

return CardAppearanceDataUtils
