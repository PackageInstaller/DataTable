local TYPEOF_RectTransform = typeof(CS.UnityEngine.RectTransform)
local WorldStageRelicSelectView, Super = NewClass("WorldStageRelicSelectView", BaseView)
WorldStageRelicSelectView.uiResCls = UI_Dbgcopy_Popup_RelicChangeResource

function WorldStageRelicSelectView:ctor(showData, callback)
  Super.ctor(self)
  self.showData = showData
  self.callback = callback
  self.selectObjs = {}
  self.selectOne = nil
  self.selectCount = 0
  self._relicComps = {}
  self._frameWaiter = nil
end

function WorldStageRelicSelectView:OnBuildView()
  self:_InitRelicListView()
end

function WorldStageRelicSelectView:RegisterEvents()
  self:AddButtonClickListener(self.ui.Btn_Comfirm, System.fn(self, self._OnConfirmClick))
  self:AddButtonClickListener(self.ui.Btn_Cancel, System.fn(self, self.Close))
  self:BindEvent(EventMgr.Instance.GmCommandPre, System.fn(self, self.OnGmCommandPre))
end

function WorldStageRelicSelectView:OnEnterView()
  Super.OnEnterView(self)
  local title = self.showData.titleStr
  self:SetText(self.ui.Text_Title, title)
  self:_RefreshCancelButton()
  self:_RefreshConfirmButton()
  if self._relicTableView then
    self._relicTableView:ReloadData()
  end
  self._frameWaiter = FrameWaiter.OnNextFrame(function()
    self.ui.ScrollView_Relic:SetActive(true)
  end)
end

function WorldStageRelicSelectView:OnExitView()
  if self._frameWaiter then
    FrameWaiter.RemoveWaiter(self._frameWaiter)
    self._frameWaiter = nil
  end
  if self.callback then
    self.callback()
  end
  Super.OnExitView(self)
end

function WorldStageRelicSelectView:_InitRelicListView()
  local cellRT = self.ui.UI_Dbgcopy_Item_Select_Creation_Quote:GetComponent(TYPEOF_RectTransform)
  local cellW = cellRT and cellRT.sizeDelta.x or 0
  local cellH = cellRT and cellRT.sizeDelta.y or 0
  self._relicComps = {}
  self._relicTableView = self:CreateTableview(self.ui.ScrollView_Relic, function()
    return #self.showData.relics
  end, function(view, index)
    local cell = self:DequeueCell(view, self.ui.UI_Dbgcopy_Item_Select_Creation_Quote)
    self:_BindRelicCell(cell.gameObject, index)
    return cell
  end, function()
    return cellW, cellH
  end)
end

function WorldStageRelicSelectView:_BindRelicCell(gameObject, index)
  local relicData = self.showData.relics[index]
  if not relicData then
    return
  end
  local comp = self:AddViewComponentOnce(gameObject, CompWorldStageBigRelicItem, relicData, System.fn(self, self._OnRelicClick))
  if comp then
    self._relicComps[index] = comp
    comp.selectIndex = index
    if self.selectOne == index then
      comp:EnableSelectShow(true)
    else
      comp:EnableSelectShow(false)
    end
    for _, selectedIndex in ipairs(self.selectObjs) do
      if selectedIndex == index then
        comp:EnableSelectShow(true)
        break
      end
    end
  end
end

function WorldStageRelicSelectView:_OnRelicClick(item)
  local maxCount = self.showData.maxCount
  if 1 == maxCount then
    if self.selectOne then
      local oldComp = self._relicComps[self.selectOne]
      if oldComp then
        oldComp:EnableSelectShow(false)
      end
    end
    self.selectOne = item.selectIndex
    item:EnableSelectShow(true)
    self.selectCount = 1
  elseif maxCount > 1 then
    local count = #self.selectObjs
    for i = count, 1, -1 do
      if self.selectObjs[i] == item.selectIndex then
        table.remove(self.selectObjs, i)
        item:EnableSelectShow(false)
        self.selectCount = self.selectCount - 1
        self:_RefreshConfirmButton()
        return
      end
    end
    if maxCount <= self.selectCount then
      Alert.ShowStr(LT.Text("RelicSelectedEnoughHint"))
    else
      table.insert(self.selectObjs, item.selectIndex)
      self.selectCount = self.selectCount + 1
      item:EnableSelectShow(true)
    end
  end
  self:_RefreshConfirmButton()
end

function WorldStageRelicSelectView:_RefreshConfirmButton()
  local maxCount = self.showData.maxCount
  local isClickable = true
  if self.showData.mustSelect and maxCount > self.selectCount then
    isClickable = false
  end
  local btnType = isClickable and CommonDefine.BtnType.High or CommonDefine.BtnType.Unclickable
  self:SetButtonState(self.ui.Btn_Comfirm, btnType)
  self:SetButtonText(self.ui.Btn_Comfirm, LT.Text("UniversalConfirmButton"))
end

function WorldStageRelicSelectView:_RefreshCancelButton()
  local cancelActive = self.showData.mustSelect == false
  self.ui.Btn_Cancel:SetActive(cancelActive)
  if cancelActive then
    self:SetButtonState(self.ui.Btn_Cancel, CommonDefine.BtnType.High)
    self:SetButtonText(self.ui.Btn_Cancel, LT.Text("UniversalCancelButton"))
  end
end

function WorldStageRelicSelectView:_OnConfirmClick()
  local maxCount = self.showData.maxCount
  if 1 == maxCount then
    if self.selectOne then
      if self.showData.confirmCb then
        local uid = self.showData.relics[self.selectOne].uid
        self.showData.confirmCb({uid}, System.fn(self, Super.Close))
      end
    elseif self.showData.mustSelect then
      Alert.ShowStr(LT.Textf("RelicSelectedNotEnoughHint", maxCount))
    end
  elseif maxCount > 1 then
    if self.showData.mustSelect and maxCount ~= #self.selectObjs then
      Alert.ShowStr(LT.Textf("RelicSelectedNotEnoughHint", maxCount))
    elseif self.showData.confirmCb then
      local uids = {}
      for _, v in ipairs(self.selectObjs) do
        local uid = self.showData.relics[v].uid
        table.insert(uids, uid)
      end
      self.showData.confirmCb(uids, System.fn(self, Super.Close))
    end
  end
end

function WorldStageRelicSelectView:Close()
  Super.Close(self)
  if self.showData.closeCb then
    self.showData.closeCb()
  end
end

function WorldStageRelicSelectView:OnGmCommandPre(gmEvt)
  local cmd = gmEvt and gmEvt.cmd
  if not cmd or not GmManager.JumpNodeGmCmds[cmd] then
    return
  end
  local relics = self.showData and self.showData.relics
  local firstRelic = relics and relics[1]
  if firstRelic then
    self.selectOne = 1
    self.selectCount = 1
    local firstComp = self._relicComps[1]
    if firstComp then
      self:_OnRelicClick(firstComp)
    end
    local uid = firstRelic.uid or firstRelic.tid
    local cmdUid = self.showData.cmdUid
    if cmdUid then
      ProtoManager.Instance:ReqServer("WorldRequest", "OnCmdChooseTarget", nil, nil, cmdUid, {uid})
      local stageComp = WorldStageManager.Instance and WorldStageManager.Instance:GetCurStageComp()
      if stageComp and stageComp.cmdDataComp then
        stageComp.cmdDataComp:SetBusy(false)
      end
    elseif self.showData.confirmCb then
      ProtoManager.Instance:ReqServer("WorldRequest", "SelectChaosRelic", nil, nil, uid)
    else
      ProtoManager.Instance:ReqServer("WorldRequest", "OnGearGainBattlePrize", nil, nil, {
        [1] = {
          itemType = "relic",
          tid = firstRelic.tid
        }
      })
    end
  end
  self.callback = nil
  if self.showData then
    self.showData.confirmCb = nil
    self.showData.closeCb = nil
  end
  self:Close()
end

return WorldStageRelicSelectView
