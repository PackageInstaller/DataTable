local TextAlignmentOptions = CS.TMPro.TextAlignmentOptions
local CompWorldStageBigRelicItem, Super = NewViewComponent("CompWorldStageBigRelicItem")

function CompWorldStageBigRelicItem:ctor(uiNode, view, data, callback, isOnlyShow)
  Super.ctor(self, uiNode, view)
  self.ui = UI_Dbgcopy_Item_Select_Creation_QuoteResource(uiNode)
  self.callback = callback
  self.data = data
  local tid = data.tid
  self.cfg = DT.RelicConfig[tid]
  if not self.cfg then
    Logger.Warn("CompWorldStageBigRelicItem cfg没找到 tid=%s", tostring(tid))
    return
  end
  self.uid = data.uid
  self.schoolCfg = DT.SchoolConfig[self.cfg.SchoolID]
  self.isOnlyShow = isOnlyShow
  self.isBanBtnClick = false
  self:InitData()
end

function CompWorldStageBigRelicItem:OnEnterComponent()
  local relicTypeMap = CommonDefine.GetRelicTypeNameMap()
  self:SetText(self.ui.Text_Creation_Name, self.textName)
  self:SetDesc(self.textDesc)
  self:SetText(self.ui.Text_Creation_Creation, relicTypeMap[self.cfg.Quality])
  self:SetImage(self.ui.Image_Icon, self.imageIcon)
  self:SetImage(self.ui.Image_D_Quality, DT.ItemQuality[self.cfg.Quality].BigRelicFrame)
  self.ui.Btn_Selected:SetActive(self.isShowSelect)
end

function CompWorldStageBigRelicItem:RegisterEvents()
  self:AddButtonClickListener(self.ui.Btn_Click, System.fn(self, self.OnBtnClick))
end

function CompWorldStageBigRelicItem:InitData()
  self.textName = self.cfg.Name or ""
  self.textDesc = RelicDataUtils.GetRelicDesc(self.cfg.ID)
  self.imageIcon = self.cfg.SmallIcon or ""
  self.isShowSelect = false
  self:RefreshData()
end

function CompWorldStageBigRelicItem:SetDesc(desc)
  if not self.ui or IsNil(self.ui.Text_Creation_Desc) then
    return
  end
  desc = LT.EnsureDescEndsWithPeriod(desc)
  desc = LT.ReplaceSpecialChineseChar(desc)
  local setOk, setErr = pcall(function()
    self:SetText(self.ui.Text_Creation_Desc, desc, false, nil, {banKeywordBtn = true})
  end)
  if not setOk then
    Logger.Warn("CompWorldStageBigRelicItem.SetDesc SetText failed tid=%s err=%s", tostring(self.cfg and self.cfg.ID), tostring(setErr))
    self.binder:SetRawText(self.ui.Text_Creation_Desc, desc or "")
  end
  self:_RemoveUnderline(self.ui.Text_Creation_Desc)
  if self.ui.Text_Creation_Desc then
    local comp = AutoAdaptionText.StartAutoAdaptionText(self.ui.Text_Creation_Desc, 0, 0, 40, nil, true)
    if comp and self.ui.Btn_Click then
      comp:SetBtn(self.ui.Btn_Click)
    end
    if comp then
      local cfg_init = {
        fontSize = 34,
        autoSizeCN = true,
        autoSizeOther = true,
        alignmentCN = TextAlignmentOptions.Top,
        alignmentOther = TextAlignmentOptions.Top,
        widthCN = 280,
        widthOther = 280,
        height = 268,
        x = 0,
        y = 0,
        pivotX = 0.5,
        pivotY = 1,
        anchorX = 0.5,
        anchorY = 1
      }
      if self.OnDrag and self.OnBeginDrag then
        comp:SetDragDelegate(self)
      end
      comp:ForceUpdate({
        limitPercent = 0.8,
        lineLimit = 4,
        miniFontSize = 22,
        maxFontSize = 28,
        initCfg = cfg_init
      })
    end
  end
end

function CompWorldStageBigRelicItem:RefreshData()
end

function CompWorldStageBigRelicItem:OnBtnClick()
  Logger.Info("BtnClick>>>>>", self.isBanBtnClick, self.isOnlyShow)
  if StrUtils.CheckDescContainKeywords(LT.Text(self.textDesc)) then
    UIManager.Instance:Reopen(Urls.CommonCardKeyWorldDescPanel, {
      LT.Text(self.textDesc)
    }, self.ui.uiNode)
  end
  if self.isBanBtnClick == true or self.isOnlyShow then
    return
  end
  if self.callback then
    self.callback(self, self.data)
  end
end

function CompWorldStageBigRelicItem:EnableSelectShow(enable)
  self.isShowSelect = enable
  if self.ui and not IsNil(self.ui.Btn_Selected) then
    self.ui.Btn_Selected:SetActive(self.isShowSelect)
  end
end

function CompWorldStageBigRelicItem:GetIsShow()
  return self.isShowSelect
end

function CompWorldStageBigRelicItem:EnableBtnClick(enable)
  self.isBanBtnClick = enable
end

function CompWorldStageBigRelicItem:_RemoveUnderline(owner)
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

function CompWorldStageBigRelicItem:SetKeyWordVisible(visible)
end

return CompWorldStageBigRelicItem
