local CompPublicRelicTips, Super = NewViewComponent("CompPublicRelicTips")
local TYPEOF_RectTransform = typeof(CS.UnityEngine.RectTransform)
local MAXHEIGHT = 720
local MINHEIGHT = 90

function CompPublicRelicTips:ctor(uiNode, view, maskNode, data)
  Super.ctor(self, uiNode, view)
  self.ui = UI_Common_Popup_Tips_6Resource(uiNode)
  self.maskNode = maskNode
  self.relicTid = data.relicTid
  self.stageId = data.stageId
  self.isGrey = data.isGrey
  self.isBanKeywordMask = data.isBanKeywordMask
end

function CompPublicRelicTips:OnEnterComponent()
  self:_RefreshView()
  self:_RefreshLayout()
end

function CompPublicRelicTips:RegisterEvents()
end

function CompPublicRelicTips:_RefreshView()
  local relicTypeMap = CommonDefine.GetRelicTypeNameMap()
  local relicConfig = DT.RelicConfig[self.relicTid]
  local stageChapterIcon = CopyDataUtils.GetStageChapterIconByName(relicConfig.StageChapter)
  if stageChapterIcon then
    self:SetActive(self.ui.Icon_StageChapter, true)
    self:SetImage(self.ui.Icon_StageChapter, stageChapterIcon)
  else
    self:SetActive(self.ui.Icon_StageChapter, false)
  end
  if relicConfig then
    self:SetText(self.ui.Text_Title, LT.Text(relicConfig.Name))
    self:SetText(self.ui.Text_Count, relicTypeMap[relicConfig.Quality])
    local desc = RelicDataUtils.GetRelicDesc(self.relicTid, nil, self.stageId)
    self:SetText(self.ui.Text_Desc_1, desc)
    self:SetText(self.ui.Text_Desc, desc)
    self:SetImage(self.ui.Icon_Article, relicConfig.Icon)
    self:SetText(self.ui.Text_Level, "")
    self:SetText(self.ui.Text_Desc_2, "", nil, function(linkWord)
      print("---------------linkWord", linkWord)
    end)
  end
  self:HideMask()
  local customInput = CS.UICustomInput.Get(self.ui.Group_Tip)
  if customInput then
    function customInput.onAction(hover)
      if GuidePanelUtils.IsViewAtTop(Urls.CommonCardKeyWorldDescPanel) then
        return
      end
      if not hover then
        self:OnMaskClicked()
      end
    end
  end
end

function CompPublicRelicTips:_RefreshLayout()
  CS.Framework.UIUtilTool.RefreshLayoutImmediate(self.ui.uiNode)
  self:_RefreshLayoutContent()
  self:BindTimer(0.02, 0, nil, function()
    self:_RefreshLayoutContent()
  end)
end

function CompPublicRelicTips:_RefreshLayoutContent()
  local height = StrUtils.SetPreferredHeight(self.ui.Text_Desc_1, 30)
  StrUtils.SetPreferredHeight(self.ui.Text_Desc, 30)
  local overflow = height > MAXHEIGHT
  local contentHeight = overflow and MAXHEIGHT + MINHEIGHT or height + MINHEIGHT
  local descviewHeight = overflow and MAXHEIGHT or height
  local scrollRect = self.ui.DescView.gameObject:GetComponent(typeof(CS.UnityEngine.UI.ScrollRect))
  scrollRect.enabled = overflow
  local descSizeDelta = self.ui.DescView.transform.sizeDelta
  local contentSizeDelta = self.ui.Group_Tip.transform.sizeDelta
  local descviewV2 = CS.UnityEngine.Vector2(0, 0)
  local contentV2 = CS.UnityEngine.Vector2(0, 0)
  descviewV2.x, contentV2.x = descSizeDelta.x, contentSizeDelta.x
  descviewV2.y, contentV2.y = descviewHeight, contentHeight
  self.ui.Group_Tip.transform.sizeDelta = contentV2
  self.ui.DescView.transform.sizeDelta = descviewV2
end

function CompPublicRelicTips:HideMask()
  self.ui.Btn_Mask:SetActive(false)
end

function CompPublicRelicTips:SetItemPosition(pos)
  pos.x = pos.x + self.ui.uiNode.transform.sizeDelta.x / 2 - 107.8
  pos.y = pos.y
  self.ui.uiNode.transform.anchoredPosition = pos
  self:OpenKeyWordTips()
end

function CompPublicRelicTips:SetItemPos2(pos)
  local itemRect = self.ui.uiNode:GetComponent(TYPEOF_RectTransform).rect
  local halfWidth, halfHeight = itemRect.width * 0.5, itemRect.height * 0.5
  local uiTransform = self.ui.uiNode.transform.parent
  local uiPos = uiTransform:InverseTransformPoint(pos)
  local tipsX = uiPos.x + halfWidth - 105
  local tipsY = uiPos.y - halfHeight
  local bgHeight = UIRootMgr.GetBGImageHeight()
  local groupTipRT = self.ui.Group_Tip:GetComponent(TYPEOF_RectTransform)
  local oriHeight = groupTipRT.sizeDelta.y
  if tipsY - oriHeight < -(bgHeight / 2) then
    tipsY = tipsY + oriHeight + itemRect.height
  end
  local bgWidth = UIRootMgr.GetBGImageWidth()
  local UISize = CS.UnityEngine.GameObject.Find("SafeArea"):GetComponent(TYPEOF_RectTransform).rect
  local UIwidth = bgWidth < UISize.width and bgWidth or UISize.width
  if tipsY > bgHeight / 2 or tipsY < bgHeight / 2 * -1 then
    tipsY = oriHeight / 2
  end
  tipsX = math.min(tipsX, UIwidth / 2 - halfWidth)
  local itemPos = CS.UnityEngine.Vector3(tipsX, tipsY, 0)
  self.ui.uiNode.transform.localPosition = itemPos
  self:OpenKeyWordTips()
end

function CompPublicRelicTips:SetItemPos3(pos)
  local relicTipPosRect = pos:GetComponent(TYPEOF_RectTransform)
  local tipPos = relicTipPosRect.anchoredPosition
  local desc = RelicDataUtils.GetRelicDesc(self.relicTid, nil, self.stageId)
  local strList = {
    LT.Text(desc)
  }
  if self:IsHasKeyWordCfg(strList) then
    tipPos.x = tipPos.x - 106
  end
  self.ui.uiNode.transform.anchoredPosition = tipPos
  if self:IsHasKeyWordCfg(strList) then
    UIManager.Instance:Reopen(Urls.CommonCardKeyWorldDescPanel, strList, self.ui.uiNode, {
      isBanMask = self.isBanKeywordMask,
      margin = -30,
      closeCallback = System.fn(self, self.OnMaskClicked)
    })
  end
end

function CompPublicRelicTips:OpenKeyWordTips()
  local desc = RelicDataUtils.GetRelicDesc(self.relicTid, nil, self.stageId)
  local parseStr = StrUtils.SetWordEffectStr(desc)
  if StrUtils.CheckContainsEffectLink(parseStr) then
    UIManager.Instance:Reopen(Urls.CommonCardKeyWorldDescPanel, {
      LT.Text(desc)
    }, self.ui.uiNode, {
      isBanMask = self.isBanKeywordMask,
      margin = -30,
      closeCallback = System.fn(self, self.OnMaskClicked)
    })
  end
end

function CompPublicRelicTips:IsHasKeyWordCfg(strList)
  local pattern = "<([%w_]+):"
  local isShowKeyWord = false
  for _, str in ipairs(strList) do
    for richKey in string.gmatch(str, pattern) do
      local richConfig = DT.WordsEffectConfig[richKey] or {}
      if richConfig.StateLink then
        local stateCfg = DT.State[richConfig.StateLink]
        if stateCfg and stateCfg.Name then
          return true
        end
      end
      if richConfig.SkillLink then
        local skillCfg = DT.Skill[richConfig.SkillLink]
        if skillCfg and skillCfg.Name then
          return true
        end
      end
    end
  end
  return isShowKeyWord
end

function CompPublicRelicTips:OnMaskClicked()
  if self.view then
    self.view:RemoveViewComponentOnce(self.ui.uiNode, CompPublicRelicTips)
  end
end

function CompPublicRelicTips:OnExitComponent()
  if not IsNil(self.ui.Group_Tip) then
    local customInput = CS.UICustomInput.Get(self.ui.Group_Tip)
    if customInput then
      customInput.onAction = nil
    end
  end
  if self.view and self.view._relicTipsUiRes then
    PoolManager.Instance:FreeItemUI(self.view._relicTipsUiRes)
    self.view._relicTipsUiRes = nil
  elseif self._relicTipsUiRes then
    PoolManager.Instance:FreeItemUI(self._relicTipsUiRes)
    self._relicTipsUiRes = nil
  end
  Super.OnExitComponent(self)
end

return CompPublicRelicTips
