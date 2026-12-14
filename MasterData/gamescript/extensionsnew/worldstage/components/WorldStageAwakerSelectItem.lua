local WorldStageAwakerSelectItem, Super = NewViewComponent("WorldStageAwakerSelectItem")

function WorldStageAwakerSelectItem:ctor(uiNode, view, awakerData, index, callFunc)
  Super.ctor(self, uiNode, view)
  self.ui = UI_Dbgcopy_Item_Select_WakeResource(uiNode)
  self.userData = awakerData
  self.callback = callFunc
  self.index = index
  self.isSelect = false
end

function WorldStageAwakerSelectItem:OnEnterComponent()
  local awaker = self.userData
  if not awaker then
    return
  end
  local awakerCfg = DT.AwakerConfig[awaker.tid]
  if not awakerCfg then
    Logger.Warn("WorldStageAwakerSelectItem cfg没找到 tid=%s", tostring(awaker.tid))
    return
  end
  local curSkin = awaker.curSkin
  local paintingPath = awakerCfg.AwakeList
  local skinResNum = AwakerSkinUtils.GetSkinResNum(curSkin)
  self:SetImage(self.ui.Image_Awaker, AwakerDataUtils.ReplaceSkinRes(paintingPath, awaker.tid, skinResNum))
  self.ui.Btn_Selected:SetActive(self.isSelect)
end

function WorldStageAwakerSelectItem:RegisterEvents()
  self:AddButtonClickListener(self.ui.Btn_Click, System.fn(self, self._OnBtnClick))
end

function WorldStageAwakerSelectItem:_OnBtnClick()
  if self.callback then
    self.callback(self.userData.uid, self.index)
  end
end

function WorldStageAwakerSelectItem:SetSelectedCancelable(cancelable)
  if self.ui.Btn_Selected then
    local compImage = self.ui.Btn_Selected:GetComponent(typeof(CS.UnityEngine.UI.Image))
    if not IsNil(compImage) then
      compImage.raycastTarget = not cancelable
    end
  end
end

function WorldStageAwakerSelectItem:SetSelected(state)
  self.isSelect = state
  if self.ui and not IsNil(self.ui.Btn_Selected) then
    self.ui.Btn_Selected:SetActive(state)
  end
end

return WorldStageAwakerSelectItem
