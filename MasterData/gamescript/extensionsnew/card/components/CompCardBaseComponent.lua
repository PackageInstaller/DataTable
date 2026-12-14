local TextAlignmentOptions = CS.TMPro.TextAlignmentOptions
local TempVector2 = CS.UnityEngine.Vector2(0, 0)
local CompCardBaseComponent, Super = NewViewComponent("CompCardBaseComponent")
local textEmptyStr = ""
local CARD_DESC_VIEW_HEIGHT_NO_RUNE = 454
local CARD_DESC_VIEW_HEIGHT_WITH_RUNE = 366
local CARD_DESC_VIEW_HEIGHT_CN_NO_RUNE = 298

function CompCardBaseComponent:ctor(uiNode, view, uid, configId, selected, cost, battleDesc, offCostColor, showUpgradeTip, cardLv, extraParam)
  Super.ctor(self, uiNode, view)
  self.ui = Item_Card_BaseResource(uiNode)
  self.uid = uid
  self.configId = configId
  self.selected = selected or false
  self.battleDesc = battleDesc
  self.cost = cost
  self.useCfgDesc = false
  self.offCostColor = offCostColor
  self.showUpgradeTip = showUpgradeTip
  self.cardLv = cardLv
  if not self.cardLv or 0 == self.cardLv then
    self.cardLv = AwakerDataUtils.GetDBGCardLevel(configId)
  end
  self.runeList = {}
  if extraParam then
    self.awakerData = extraParam.awakerData
    self.runeList = {
      extraParam.runeTid
    }
    self.stateList = extraParam.stateList
    self.withoutForwardPanel = extraParam.withoutForwardPanel
    self.shortCutUName = extraParam.shortCutUName
    self.curSkin = extraParam.curSkin
    self.ignoreUnknowImage = extraParam.ignoreUnknowImage
    self.useBattleDesc = extraParam.useBattleDesc
    self.forcePremiumCardFace = extraParam.forcePremiumCardFace
  end
  self.autoAdaptionTextComp = nil
end

function CompCardBaseComponent:GetCardTypeCfg()
  local card = CardDataUtils.GetCardInfo(self.uid)
  if card then
    local cardTye = card.cardType
    local cardTypeCfg = DT.CardType
    for _, cfg in pairs(cardTypeCfg) do
      if cfg.CnID == cardTye then
        return cfg
      end
    end
  end
  return CardDataUtils.GetCardTypeCfg(self.configId)
end

function CompCardBaseComponent:RegisterEvents()
  self:SetLongPressButtonIntervalTime(self.ui.Btn_Mask, 0.2)
  self:AddLongPressButtonListener(self.ui.Btn_Mask, System.fn(self, self.onLongPressedCallback))
  self:AddShortPressButtonListener(self.ui.Btn_Mask, System.fn(self, self.OnCallBack))
end

function CompCardBaseComponent:OnEnterComponent()
  self:_OnBindShortCutComps()
  self.view.binder:UpdateLocalizedTextAndResouce(self.ui.uiNode)
  self:GetRuneList()
  self:SetActive(self.ui.Image_Select, false)
  self:RegisterNotify(NotifyId.OnCardAppearanceChanged, self._OnCardAppearanceChanged, self)
  self:_RefreshAll()
end

function CompCardBaseComponent:_OnCardAppearanceChanged(awakerTid)
  local cardCfg = CardDataUtils.GetCardConfig(self.configId)
  if not cardCfg or cardCfg.AwakerID ~= awakerTid then
    return
  end
  self:_RefreshCardIconBg()
  self:_RefreshCardFaceBorder()
end

function CompCardBaseComponent:_RefreshAll()
  self:_RefreshCardName()
  self:_RefreshPositioning()
  self:_RefreshCostColor()
  self:_RefreshCardDesc()
  self:_RefreshCardColors()
  self:_RefreshCostText()
  self:_RefreshCardIconBg()
  self:_RefreshCardIcon()
  self:_RefreshCardFaceBorder()
  self:_RefreshRuneList()
end

function CompCardBaseComponent:_RefreshCardName()
  local name = self:GetCardName()
  local card = CardDataUtils.GetCardInfo(self.uid)
  local isConfuse = card and card.IsConfuse and card:IsConfuse()
  if isConfuse then
    math.randomseed(#name)
    name = name:sub(1, math.random(2, 8))
  elseif DataCenter.gameData.CurrTextLanguage == cd.Lang.EN then
    name = StrUtils.CapitalizeFirstLetter(name)
  end
  self:SetText(self.ui.Text_Name, name, nil, nil, {OpenConfuseText = isConfuse})
  if self.ui.Text_Name then
    local comp = AutoAdaptionText.StartAutoAdaptionText(self.ui.Text_Name, 0, 0, 0, nil, true, true)
    if comp and self.ui.Btn_Mask then
      comp:SetBtn(self.ui.Btn_Mask)
    end
    if comp and self.OnDrag and self.OnBeginDrag then
      comp:SetDragDelegate(self)
    end
  end
end

function CompCardBaseComponent:_RefreshPositioning()
  if not self:CheckConfigValid() then
    self:SetText(self.ui.Text_Positioning, "")
    return
  end
  local typeCfg = self:GetCardTypeCfg()
  local positioning = typeCfg and typeCfg.TypeName or ""
  self:SetText(self.ui.Text_Positioning, positioning)
end

function CompCardBaseComponent:_RefreshCostColor()
  if not self:CheckConfigValid() then
    return
  end
  local typeCfg = self:GetCardTypeCfg()
  local htmlColor = (typeCfg and typeCfg.CostColorList or {})[1]
  if htmlColor then
    self:SetTextColorByHtml(self.ui.Text_Expenses, htmlColor)
  end
end

function CompCardBaseComponent:_RefreshCardDesc()
  local desc = self:GetCardDesc()
  if desc then
    local card = CardDataUtils.GetCardInfo(self.uid)
    local isConfuse = card and card.IsConfuse and card:IsConfuse()
    self:SetCardDesc(desc, isConfuse)
  end
end

function CompCardBaseComponent:_RefreshCardColors()
  if not self:CheckConfigValid() then
    return
  end
  local cardTypeCfg = self:GetCardTypeCfg()
  if cardTypeCfg then
    self:SetTextColorByHtml(self.ui.Text_Name, cardTypeCfg.CardNameColor)
    self:SetTextColorByHtml(self.ui.Text_Desc, cardTypeCfg.CardDescColor)
  end
end

function CompCardBaseComponent:_RefreshCostText()
  self:SetActive(self.ui.Text_Expenses, true)
  local cfg = CardDataUtils.GetCardConfig(self.configId)
  local awakerData = AwakerDataUtils.GetAwakerData(cfg.AwakerID)
  local _, potencyLevel = AwakerDataUtils.GetBreakAndPotencyLevel(awakerData)
  local breakSkillLevel = AwakerDataUtils.GetBreakSkillLevel(awakerData)
  local costCfg = BattleSkillUtils.GetSkillCost(cfg, breakSkillLevel, potencyLevel)
  if not cfg or nil == costCfg then
    self:SetActive(self.ui.Text_Expenses, false)
    return
  end
  if not self:CheckConfigValid() then
    return
  end
  if BattleSkillUtils.IsXCostText(costCfg) then
    self:SetText(self.ui.Text_Expenses, "X")
    return
  end
  if self.cost then
    local cost = self.cost
    if not cost then
      self:SetText(self.ui.Text_Expenses, textEmptyStr)
      return
    end
    if tonumber(cost) then
      self:SetText(self.ui.Text_Expenses, math.max(tonumber(cost), 0))
      return
    else
      self:SetText(self.ui.Text_Expenses, cost)
      return
    end
  end
  if self.uid then
    local cardInfo = CardDataUtils.GetCardInfo()
    if cardInfo and cardInfo.cost then
      self:SetText(self.ui.Text_Expenses, cardInfo.cost)
      return
    end
  end
  if nil == tonumber(costCfg) then
    local cardInfo = self.uid and CardDataUtils.GetCardInfo(self.uid)
    local awaker = CardDataUtils.GetCardAwakerData(self.uid, cfg)
    local parserEnv = {
      awaker = awaker,
      card = cardInfo,
      skillId = self.configId
    }
    local cmdParser = BattleCmdParserClient(parserEnv)
    self:SetText(self.ui.Text_Expenses, cmdParser:GetValueByCmd(costCfg))
    return
  end
  self:SetText(self.ui.Text_Expenses, CardDataUtils.GetCardCostWithState(tonumber(costCfg), self.uid))
end

function CompCardBaseComponent:_RefreshCardIconBg()
  if not self:CheckConfigValid() then
    self:SetImageSync(self.ui.Image_NameBg, "")
    return
  end
  local cardCfg = CardDataUtils.GetCardConfig(self.configId)
  local awakerTid = cardCfg and cardCfg.AwakerID
  local iconFrame = CardDataUtils.GetIconFrame(self.configId)
  if self:_IsShowPremiumCardFace(awakerTid) then
    local cardTypeCfg = CardDataUtils.GetCardTypeCfg(self.configId)
    local favorRes = FavorabilityVisualUtils.GetPremiumCardFaceRes(awakerTid, cardTypeCfg and cardTypeCfg.CnID)
    if favorRes then
      iconFrame = favorRes
    end
  end
  self:SetImageSync(self.ui.Image_NameBg, iconFrame)
end

function CompCardBaseComponent:_RefreshCardIcon()
  if not self:CheckConfigValid() then
    self:SetImageSync(self.ui.Image_Icon, "")
    return
  end
  local cardIcon = CardDataUtils.GetCardIcon(self.configId, self.cardLv, self.uid, self.curSkin)
  if bg.battleRender then
    local cardUid = self.uid
    local card = bg.battleRender.cardMgr:GetCardByUid(cardUid)
    if card then
      local ownerUid = card.ownerUid
      local owner = bg.battleDataCenter:GetAwakerDataModel(ownerUid)
      if owner.tid ~= card.configData.AwakerID then
        local awakerCfg = DT.AwakerConfig[owner.tid]
        if awakerCfg and awakerCfg.PVPCardIcon then
          cardIcon = bg.battleDataCenter:ReplaceSkinPath(awakerCfg.PVPCardIcon, owner.uid)
        end
      end
    end
  end
  local cardCfg = CardDataUtils.GetCardConfig(self.configId)
  local needShowUnknownIcon = not self.ignoreUnknowImage and table.contains(cardCfg.Type, "Card_KeeperSkill") and not ItemDataUtils.IsPlayerHasKeeperSkill(self.configId)
  if needShowUnknownIcon then
    cardIcon = cardCfg.UnknownIcon
  end
  self:SetImageSync(self.ui.Image_Icon, cardIcon)
end

function CompCardBaseComponent:_RefreshCardFaceBorder()
  if not self.ui.Image_CardFaceBorder then
    return
  end
  if not self:CheckConfigValid() then
    self:SetActive(self.ui.Image_CardFaceBorder, false)
    return
  end
  local cardCfg = CardDataUtils.GetCardConfig(self.configId)
  local awakerTid = cardCfg and cardCfg.AwakerID
  local isUnlocked = self:_IsShowPremiumCardFace(awakerTid)
  self:SetActive(self.ui.Image_CardFaceBorder, isUnlocked)
  if isUnlocked then
    local cardTypeCfg = CardDataUtils.GetCardTypeCfg(self.configId)
    local favorRes = FavorabilityVisualUtils.GetPremiumCardFaceRes(awakerTid, cardTypeCfg and cardTypeCfg.CnID)
    self:SetImageSync(self.ui.Image_CardFaceBorder, favorRes)
  end
end

function CompCardBaseComponent:_RefreshRuneList()
  local lastRuneId = self.runeList[#self.runeList]
  local sizeDelta = self.ui.DescView.gameObject.transform.sizeDelta
  TempVector2.x = sizeDelta.x
  local hNoRune = Utils.IsLangChinese() and CARD_DESC_VIEW_HEIGHT_CN_NO_RUNE or CARD_DESC_VIEW_HEIGHT_NO_RUNE
  local hWithRune = Utils.IsLangChinese() and CARD_DESC_VIEW_HEIGHT_CN_NO_RUNE or CARD_DESC_VIEW_HEIGHT_WITH_RUNE
  if lastRuneId then
    self:SetActive(self.ui.Item_Card_Rune, true)
    TempVector2.y = hWithRune
    self.binder:BindComponent(CardRuneTypeComponent(self.ui.Item_Card_Rune, lastRuneId, self.uid))
  else
    self:SetActive(self.ui.Item_Card_Rune, false)
    TempVector2.y = hNoRune
  end
  self.ui.DescView.gameObject.transform.sizeDelta = TempVector2
  if self.autoAdaptionTextComp then
    self.autoAdaptionTextComp:ForceMeshUpdate()
  end
end

function CompCardBaseComponent:_OnBindShortCutComps()
  if not self.shortCutUName then
    return
  end
  local extraParam = {
    withoutForwardPanel = self.withoutForwardPanel
  }
  self.binder:BindComponent(ShortCutComp(self.ui.Text_ShortCut, self.shortCutUName, System.fn(self, self.OnCallBack), extraParam))
end

function CompCardBaseComponent:GetCardName()
  if not self.configId or 0 == self.configId then
    return ""
  end
  local card = CardDataUtils.GetCardInfo(self.uid)
  if card then
    local cardCfg = card.configData or card.cardCfg
    if not cardCfg then
      local skillId = card.configId or self.configId
      cardCfg = DT.Skill[skillId]
    end
    if cardCfg then
      local skillId = cardCfg.ID
      local cardType = cardCfg.Type
      if table.contains(cardType, "Card_KeeperSkill") and not ItemDataUtils.IsPlayerHasKeeperSkill(skillId) then
        return LT.Text(cardCfg.UnknownName)
      end
      local awakerData = CardDataUtils.GetCardAwakerData(self.uid, cardCfg)
      local breakSkillLevel, potencyLevel = CardDataUtils.GetCardSkillBreakLevels(awakerData)
      return BattleSkillUtils.GetSkillName(cardCfg, breakSkillLevel, potencyLevel, {awaker = awakerData, card = card})
    end
  end
  local cardCfg = CardDataUtils.GetCardConfig(self.configId)
  if table.contains(cardCfg.Type, "Card_KeeperSkill") and not ItemDataUtils.IsPlayerHasKeeperSkill(self.configId) then
    return LT.Text(cardCfg.UnknownName)
  end
  return CardDataUtils.GetCardName(self.configId, self.uid)
end

function CompCardBaseComponent:GetCardDesc()
  if not self:CheckConfigValid() then
    return ""
  end
  if self.battleDesc then
    return self.battleDesc
  else
    local desc = CardDataUtils.GetCardDescription(self.configId, self.cardLv, self.uid, self.awakerData, self.stateList, nil, self.useBattleDesc)
    return desc
  end
end

function CompCardBaseComponent:SetClickCallback(callback)
  self.callback = callback
end

function CompCardBaseComponent:SetSkipAutoKeywordTips(skip)
  self.skipAutoKeywordTips = skip and true or false
end

function CompCardBaseComponent:OnCallBack()
  if self.callback then
    self.callback()
  end
  if self.skipAutoKeywordTips then
    return
  end
  local cardDesc = self:GetCardDesc()
  local card = self.uid and CardDataUtils.GetCardInfo(self.uid) or nil
  if StrUtils.CheckDescContainKeywords(cardDesc) then
    UIManager.Instance:Reopen(Urls.CommonCardKeyWorldDescPanel, {cardDesc}, self.ui.Text_Desc, {
      OpenConfuseText = self.isOpenConfuseText,
      awakerData = self.awakerData,
      skillTid = self.configId,
      skillLevel = self.cardLv,
      card = card
    })
  end
end

function CompCardBaseComponent:SetLongPressedCallback(callback)
  self.longPressedCallback = callback
end

function CompCardBaseComponent:onLongPressedCallback()
  if self.longPressedCallback then
    self.longPressedCallback()
  end
end

function CompCardBaseComponent:SetSelectShow(bool)
  self:SetActive(self.ui.Image_Select, bool)
  self.selected = bool
  if bool then
    AudioManager.Instance:PostSoundEvent("Audio_UI_Com_Selec_Card")
  end
end

function CompCardBaseComponent:SetSelectFunc()
  local function onClickSelect()
    if self.selected then
      EventMgr.Instance.SelectedCard:Dispatch(false, self.uid, self.configId)
    else
      EventMgr.Instance.SelectedCard:Dispatch(true, self.uid, self.configId)
    end
  end
  
  self:SetClickCallback(onClickSelect)
end

function CompCardBaseComponent:ResetCardId(configId)
  self.configId = configId
  self:UpdateCardLevel(AwakerDataUtils.GetDBGCardLevel(configId))
  self:_RefreshAll()
end

function CompCardBaseComponent:UpdateCardLevel(level)
  if not level then
    return
  end
  self.cardLv = level
  self:_RefreshCardIcon()
  self:_RefreshCardDesc()
end

function CompCardBaseComponent:SetCardDesc(desc, isOpenConfuseText)
  if not self.ui or IsNil(self.ui.Text_Desc) then
    return
  end
  if isOpenConfuseText then
    math.randomseed(#desc)
    desc = desc:sub(1, math.random(50, 70))
  end
  self.isOpenConfuseText = isOpenConfuseText
  desc = LT.ReplaceSpecialChineseChar(desc)
  if not isOpenConfuseText then
    desc = StrUtils.SafeSetWordEffectStr(desc)
    desc = LT.EnsureDescEndsWithPeriod(desc)
  end
  local isRebuildAutoAdaptionText = self:CheckNeedRebuildAutoAdaptionText(desc)
  local setOk, setErr = pcall(function()
    self:SetText(self.ui.Text_Desc, desc, false, nil, {OpenConfuseText = isOpenConfuseText, banKeywordBtn = true})
  end)
  if not setOk then
    Logger.Warn("CompCardBaseComponent.SetCardDesc SetText failed configId=%s err=%s", tostring(self.configId), tostring(setErr))
    self:SetRawText(self.ui.Text_Desc, desc or "")
  end
  self:_RemoveUnderline(self.ui.Text_Desc)
  if self.ui.Text_Desc and isRebuildAutoAdaptionText then
    self:RemoveDescAutoAdaption()
    self.autoAdaptionTextComp = AutoAdaptionText.StartAutoAdaptionText(self.ui.Text_Desc, 2, 0, 10, nil, nil, Utils.IsLangChinese())
    if self.autoAdaptionTextComp and self.ui.Btn_Mask then
      self.autoAdaptionTextComp:SetBtn(self.ui.Btn_Mask)
    end
    if self.autoAdaptionTextComp then
      local cfg_adaption = {
        fontSize = 32,
        autoSizeCN = true,
        autoSizeOther = false,
        alignmentCN = TextAlignmentOptions.Center,
        alignmentOther = TextAlignmentOptions.Center,
        widthCN = 338,
        widthOther = 338,
        height = 150,
        x = 0,
        y = -157,
        pivotX = 0.5,
        pivotY = 0.5,
        anchorX = 0.5,
        anchorY = 0.5,
        contentSize = 470
      }
      local cfg_init = {
        fontSize = 34,
        autoSizeCN = true,
        autoSizeOther = false,
        alignmentCN = TextAlignmentOptions.Bottom,
        alignmentOther = TextAlignmentOptions.Bottom,
        widthCN = 358,
        widthOther = 358,
        height = 298,
        x = 0,
        y = 0,
        pivotX = 0.5,
        pivotY = 0,
        anchorX = 0.5,
        anchorY = 0,
        endWaitTime = 2
      }
      if self.OnDrag and self.OnBeginDrag then
        self.autoAdaptionTextComp:SetDragDelegate(self)
      end
      self.autoAdaptionTextComp:ForceUpdate({
        limitPercent = 0.8,
        lineLimit = 4,
        miniFontSize = 30,
        maxFontSize = 34,
        initCfg = cfg_init,
        adaptionCfg = cfg_adaption
      })
    end
  end
end

function CompCardBaseComponent:CheckNeedRebuildAutoAdaptionText(desc)
  if not self.prevDesc then
    self.prevDesc = desc
    return true
  end
  if math.abs(self.prevDesc:len() - desc:len()) > 5 then
    self.prevDesc = desc
    return true
  end
  self.prevDesc = desc
  return false
end

function CompCardBaseComponent:CheckConfigValid()
  if not self.configId or 0 == self.configId then
    return false
  end
  return true
end

function CompCardBaseComponent:ShowCardLevel()
end

function CompCardBaseComponent:EnableRuneList(runeTid)
  self.runeList = {runeTid}
  self:_RefreshRuneList()
end

function CompCardBaseComponent:SetAblCardLock(isLocked)
end

function CompCardBaseComponent:SetCardLock(card)
  local isLock = card.lock
  local isCountZero = 0 == card.leftUseCount
  self:SetActive(self.ui.Group_Mask, isLock or isCountZero)
  if isLock then
    self:SetActive(self.ui.Text_Mask_Desc, true)
  end
  if isCountZero then
    self:SetActive(self.ui.Text_Mask_Desc, false)
  end
end

function CompCardBaseComponent:GetRuneList()
  if table.next(self.runeList) then
    return
  end
  if not self.uid or 0 == self.uid then
    self.runeList = {}
    return
  end
  local runes = {}
  if bg.battleRender then
    local card = bg.battleRender.cardMgr:GetCardByUid(self.uid)
    if card then
      runes = card.runes or runes
    end
  else
    local cardInfo = CardDataUtils.GetCardInfo(self.uid)
    runes = cardInfo and cardInfo.runes or runes
  end
  if runes and runes.value then
    runes = runes.value
  end
  self.runeList = runes or {}
end

function CompCardBaseComponent:GetTipsList(runeTid)
  local returnList = {}
  if not self.uid or 0 == self.uid then
    return {}
  end
  local enchantTypeMap = {
    Orange = LT.Text("OrangeEnchantConfigTypeName"),
    White = LT.Text("WhiteEnchantConfigTypeName"),
    Red = LT.Text("RedEnchantConfigTypeName")
  }
  local newRuneConfig = DT.EnchantConfig[runeTid]
  table.insert(returnList, {
    name = LT.Text(newRuneConfig.Name),
    desc = SkillUtils.GetEnchantDesc(runeTid),
    icon = newRuneConfig.Icon,
    label = enchantTypeMap[newRuneConfig.Quality]
  })
  local cardInfo = CardDataUtils.GetCardInfo(self.uid)
  for _, tid in pairs(cardInfo.runes) do
    local runeConfig = DT.EnchantConfig[tid]
    table.insert(returnList, {
      name = runeConfig.Name,
      desc = SkillUtils.GetEnchantDesc(runeTid),
      icon = runeConfig.SmallIcon,
      label = enchantTypeMap[runeConfig.Quality]
    })
  end
  local tipList = CardDataUtils.GetCardKeywordTips(self.configId, self.uid)
  for _, data in pairs(tipList) do
    table.insert(returnList, {
      name = data.name,
      desc = data.desc,
      icon = nil
    })
  end
  return returnList
end

function CompCardBaseComponent:SetDescByCfgValue(useConfig)
  self.useCfgDesc = useConfig
end

function CompCardBaseComponent:RemoveDescAutoAdaption()
  if self.ui and self.ui.Text_Desc then
    RemoveLuaComp(self.ui.Text_Desc, AutoAdaptionText)
  end
  self.autoAdaptionTextComp = nil
end

function CompCardBaseComponent:_RemoveUnderline(owner)
  local textComp = self:GetTextComp(owner)
  if not textComp then
    return
  end
  local text = textComp.text
  if string.find(text, "<u>", 1, true) then
    text = string.gsub(text, "<u>", "")
    text = string.gsub(text, "</u>", "")
    textComp.text = text
  end
end

function CompCardBaseComponent:_GetCardFaceAwakerData(awakerTid)
  if self.awakerData then
    return self.awakerData, FavorabilityVisualUtils.IsOtherPlayerAwakerData(self.awakerData)
  end
  local battleData = CopyAwakerDataUtils.GetBattleAwakerData(awakerTid)
  if battleData then
    return battleData, FavorabilityVisualUtils.IsOtherPlayerAwakerData(battleData)
  end
  return AwakerDataUtils.GetAwakerData(awakerTid), false
end

function CompCardBaseComponent:_IsShowPremiumCardFace(awakerTid)
  if self.forcePremiumCardFace ~= nil then
    return self.forcePremiumCardFace
  end
  local awakerData, isOtherPlayer = self:_GetCardFaceAwakerData(awakerTid)
  return FavorabilityVisualUtils.IsPremiumCardFaceUnlocked(awakerTid, awakerData, isOtherPlayer)
end

function CompCardBaseComponent:OnExitComponent()
  FrameWaiter.RemoveWaiter(self.frameTicker)
  self:RemoveDescAutoAdaption()
  Super.OnExitComponent(self)
end

return CompCardBaseComponent
