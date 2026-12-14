local Vector3_Zero = CS.UnityEngine.Vector3.zero
local CopyChapterContainer, Super = NewViewComponent("CopyChapterContainer")

function CopyChapterContainer:ctor(uiNode, view, stageInfo)
  Super.ctor(self, uiNode, view)
  self.ui = UI_Chaper_Item_LevelResource(uiNode)
  self.stageInfo = stageInfo
end

function CopyChapterContainer:OnEnterComponent()
  if not self.stageInfo.stageData then
    self:SetActive(self.ui.uiNode, false)
    return
  end
  self:SetActive(self.ui.uiNode, true)
  local stageData = self.stageInfo.stageData
  local isBoss = CopyDataUtils.IsWorldBossStage(stageData.stageID)
  local prefab = self:LoadAsset(isBoss and CommonRes.ChapterBossPrefab or CommonRes.ChapterItemPrefab)
  local chapterItemGo = self:Instantiate(prefab, self.ui.uiNode.transform)
  self.binder:UpdateLocalizedTextAndResouce(chapterItemGo)
  local isUp = 0 == self.stageInfo.index % 2
  local chapterParent = isUp and self.ui.Content_Up or self.ui.Content_Down
  local chapterItemTf = chapterItemGo.transform
  chapterItemTf:SetParent(chapterParent.transform)
  chapterItemTf.localPosition = Vector3_Zero
  self:SetActive(self.ui.Image_Line0, isUp)
  self:SetActive(self.ui.Image_Line1, not isUp)
  self:AddViewComponentOnce(chapterItemGo, CopyChapterLevelItem, stageData)
  if 1 == self.stageInfo.index then
    NewbieGuideManager.Instance:RegisterNewbieGo("GuideGo_BtnStage1", chapterItemGo, Urls.CopyChapterView)
  end
end

function CopyChapterContainer:OnExitComponent()
  if 1 == self.stageInfo.index then
    NewbieGuideManager.Instance:UnregisterNewbieGo("GuideGo_BtnStage1")
  end
  Super.OnExitComponent(self)
end

return CopyChapterContainer
