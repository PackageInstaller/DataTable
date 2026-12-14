local WorldStageRelicThreeSelectView, Super = NewClass("WorldStageRelicThreeSelectView", BaseView)
WorldStageRelicThreeSelectView.uiResCls = UI_Dbgcopy_Panel_Select_CreationResource

function WorldStageRelicThreeSelectView:ctor(showData, callback)
  Super.ctor(self)
  self.showData = showData
  self.callback = callback
  self.selectObjs = {}
  self.selectOne = nil
  self.selectCount = 0
  self.relicComps = {}
end

function WorldStageRelicThreeSelectView:OnBuildView()
  self:_InitRelicItems()
end

function WorldStageRelicThreeSelectView:RegisterEvents()
  self:AddButtonClickListener(self.ui.UI_Common_Item_Btn_2, System.fn(self, self._OnConfirmClick))
  self:BindEvent(EventMgr.Instance.GmCommandPre, System.fn(self, self.OnGmCommandPre))
end

function WorldStageRelicThreeSelectView:OnEnterView()
  Super.OnEnterView(self)
  local curStageComp = WorldStageManager.Instance:GetCurStageComp()
  if not curStageComp then
    Logger.Error("[WorldStageRelicThreeSelectView] View opened outside stage context, closing. Stack: " .. debug.traceback())
    self:Close()
    return
  end
  local titleStr = self.showData.titleStr or ""
  self:SetText(self.ui.Text_Desc, titleStr)
  WorldStageUtils.BindCommonBtnVibesMVC(self, self.ui.UI_Common_Btn_Vibes)
  self:_RefreshConfirmButton()
end

function WorldStageRelicThreeSelectView:OnExitView()
  if self.callback then
    self.callback()
  end
  Super.OnExitView(self)
end

function WorldStageRelicThreeSelectView:_InitRelicItems()
  for i = 1, 3 do
    local node = self.ui["UI_Dbgcopy_Item_Select_Creation_Quote" .. i]
    local relicData = self.showData.relics[i]
    if relicData then
      self.relicComps[i] = self:AddViewComponent(node, CompWorldStageBigRelicItem, relicData, System.fn(self, self._OnRelicClick))
    else
      node:SetActive(false)
    end
  end
end

function WorldStageRelicThreeSelectView:_OnRelicClick(item)
  AudioManager.Instance:PostSoundEvent("EXPLORE_SELECTPROPS_POP")
  local maxCount = self.showData.maxCount
  if 1 == maxCount then
    if self.selectOne then
      self.selectOne:EnableSelectShow(false)
    end
    self.selectOne = item
    self.selectOne:EnableSelectShow(true)
    self.selectCount = 1
  elseif maxCount > 1 then
    local count = #self.selectObjs
    for i = count, 1, -1 do
      if self.selectObjs[i] == item then
        table.remove(self.selectObjs, i)
        item:EnableSelectShow(false)
        self.selectCount = self.selectCount - 1
        self:_RefreshConfirmButton()
        return
      end
    end
    if maxCount <= self.selectCount then
      Alert.ShowStr(LT.Textf("RelicSelectedEnoughHint"))
    else
      table.insert(self.selectObjs, item)
      self.selectCount = self.selectCount + 1
      item:EnableSelectShow(true)
    end
  end
  self:_RefreshConfirmButton()
end

function WorldStageRelicThreeSelectView:_RefreshConfirmButton()
  local maxCount = self.showData.maxCount
  local isClickable = true
  if maxCount > self.selectCount then
    isClickable = false
  end
  local btnType = isClickable and CommonDefine.BtnType.High or CommonDefine.BtnType.Unclickable
  self:SetButtonState(self.ui.UI_Common_Item_Btn_2, btnType)
  self:SetButtonText(self.ui.UI_Common_Item_Btn_2, LT.Text("UniversalConfirmButton"))
end

function WorldStageRelicThreeSelectView:_OnConfirmClick()
  local maxCount = self.showData.maxCount
  if 1 == maxCount then
    if self.selectOne then
      if self.showData.confirmCb then
        self.showData.confirmCb({
          self.selectOne.data.uid
        }, System.fn(self, self.Close))
      else
        local param = {
          [1] = {
            itemType = "relic",
            tid = self.selectOne.data.tid
          }
        }
        ProtoManager.Instance:ReqServer("WorldRequest", "OnGearGainBattlePrize", function(data)
          self:Close()
          Logger.Debug("WorldRequest OnGearGainBattlePrize successful", table.tostring(data))
        end, function()
          Logger.Warn("领奖失败，直接关闭界面，防止卡住")
          self:Close()
        end, param)
      end
    elseif self.showData.mustSelect then
      Alert.ShowStr(LT.Textf("RelicSelectedNotEnoughHint", maxCount))
    end
  elseif maxCount > 1 then
    if self.showData.mustSelect and maxCount ~= #self.selectObjs then
      Alert.ShowStr(LT.Textf("RelicSelectedNotEnoughHint", maxCount))
    else
      local uids = {}
      for _, v in ipairs(self.selectObjs) do
        table.insert(uids, v.data.uid)
      end
      if self.showData.confirmCb then
        self.showData.confirmCb(uids)
      end
      self:Close()
    end
  end
end

function WorldStageRelicThreeSelectView:OnGmCommandPre(gmEvt)
  local cmd = gmEvt and gmEvt.cmd
  if not cmd or not GmManager.JumpNodeGmCmds[cmd] then
    return
  end
  local firstComp
  for i = 1, 3 do
    if self.relicComps[i] then
      firstComp = self.relicComps[i]
      break
    end
  end
  if firstComp then
    self:_OnRelicClick(firstComp)
  end
  local uid = not (self.selectOne and self.selectOne.data) or self.selectOne.data.uid or self.selectOne.data.tid
  local tid = self.selectOne and self.selectOne.data and self.selectOne.data.tid
  local cmdUid = self.showData and self.showData.cmdUid
  if uid then
    if cmdUid then
      ProtoManager.Instance:ReqServer("WorldRequest", "OnCmdChooseTarget", nil, nil, cmdUid, {uid})
      local stageComp = WorldStageManager.Instance and WorldStageManager.Instance:GetCurStageComp()
      if stageComp and stageComp.cmdDataComp then
        stageComp.cmdDataComp:SetBusy(false)
      end
    elseif self.showData and self.showData.confirmCb then
      ProtoManager.Instance:ReqServer("WorldRequest", "SelectChaosRelic", nil, nil, uid)
    else
      ProtoManager.Instance:ReqServer("WorldRequest", "OnGearGainBattlePrize", nil, nil, {
        [1] = {itemType = "relic", tid = tid}
      })
    end
  end
  self.callback = nil
  if self.showData then
    self.showData.confirmCb = nil
  end
  self:Close()
end

return WorldStageRelicThreeSelectView
