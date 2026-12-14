local Vector2 = CS.UnityEngine.Vector2
local Vector3 = CS.UnityEngine.Vector3
local GameObject = CS.UnityEngine.GameObject
local WorldStageRelicListComp, Super = NewViewComponent("WorldStageRelicListComp")

function WorldStageRelicListComp:ctor(uiNode, view)
  Super.ctor(self, uiNode, view)
  self.ui = UIBaseResource(uiNode)
  self.relicItemList = {}
  self._emptyItemList = {}
  self.visible = true
  self._cellSpacing = -16
  self._gridColomn = CommonDefine.StageRelicGrid
  self._cellSize = 100
  self._relicDataList = nil
  self._lastIsExtended = nil
  self._lastMaxRelicNum = nil
  self._fallbackUidSeq = 0
end

function WorldStageRelicListComp:OnEnterComponent()
  self:SetActive(self.ui.Item_Battle_Dbg_Relic, false)
  self:BindRelicEvents()
  self:ApplyGridConfig()
  self:RefreshRelicList()
end

function WorldStageRelicListComp:OnExitComponent()
  self:ClearAllRelicItems()
  Super.OnExitComponent(self)
end

function WorldStageRelicListComp:RegisterNotifications()
  self:RegisterLocalNotify(NotifyId.OnWorldStageMainRelicSlotLimitChanged, System.fn(self, self.OnRelicSlotLimitChanged))
end

function WorldStageRelicListComp:BindRelicEvents()
  self:BindEvent(EventMgr.Instance.OnRelicDataChange, System.fn(self, self.OnRelicDataChange))
  self:BindEvent(EventMgr.Instance.OnExtendedRelicNum, System.fn(self, self.OnExtendedRelicNum))
end

function WorldStageRelicListComp:OnRelicDataChange(_)
  self:RefreshRelicList()
end

function WorldStageRelicListComp:OnRelicSlotLimitChanged()
  local maxRelicNum = self:GetMaxRelicNum()
  local isExtended = self:IsExtendedRelicNum()
  if self._lastMaxRelicNum == maxRelicNum and self._lastIsExtended == isExtended then
    return
  end
  self:RefreshRelicList()
end

function WorldStageRelicListComp:OnExtendedRelicNum(isExtended)
  if self._lastIsExtended == isExtended then
    return
  end
  self._lastIsExtended = isExtended
  self:ApplyGridConfig(isExtended)
  self:RefreshRelicList()
end

function WorldStageRelicListComp:ApplyGridConfig(isExtended)
  if nil == isExtended then
    isExtended = self:IsExtendedRelicNum()
  end
  if isExtended then
    self._gridColomn = CommonDefine.StageRelicGridMax
    self._cellSize = 67
  else
    self._gridColomn = CommonDefine.StageRelicGrid
    self._cellSize = 100
  end
end

function WorldStageRelicListComp:GetMaxRelicNum()
  if bg.battleRender then
    local playerData = bg.battleDataCenter:GetPlayerRoleDataModel()
    if playerData then
      return playerData:GetProperty("relic_num_limit")
    end
  end
  return CopyAwakerDataUtils.GetAwakerAttrs(0, "relic_num_limit")
end

function WorldStageRelicListComp:IsExtendedRelicNum()
  local propertyValue = 0
  if bg.battleRender then
    local playerData = bg.battleDataCenter:GetPlayerRoleDataModel()
    if playerData then
      propertyValue = playerData:GetProperty("ExtendedCreationLimit")
    end
  else
    propertyValue = CopyAwakerDataUtils.GetAwakerAttrs(0, "ExtendedCreationLimit")
  end
  return propertyValue and propertyValue >= 1
end

function WorldStageRelicListComp:InitRelicList()
  local relicList
  if bg.battleRender then
    relicList = self:GetBattleRelicList()
  else
    relicList = self:GetStageRelicList()
  end
  self._relicDataList = self:NormalizeRelicListForDisplay(relicList)
end

function WorldStageRelicListComp:GetBattleRelicList()
  local relicDatas = bg.battleRender.relicMgr:GetAllRelicDatas()
  local relicKeyId = DT.GetConstant("RelicKey")
  local relicList = {}
  for _, v in ipairs(relicDatas) do
    if v.tid ~= relicKeyId then
      table.insert(relicList, v)
    end
  end
  return relicList
end

function WorldStageRelicListComp:GetStageRelicList()
  return RelicDataUtils.SortRelics(RelicDataUtils.GetAllRelicDatas())
end

function WorldStageRelicListComp:NormalizeRelicListForDisplay(relicList)
  local result = {}
  local seenUid = {}
  for _, relicData in ipairs(relicList or {}) do
    if relicData then
      local uid = relicData.uid
      if not uid or seenUid[uid] then
        if bg.battleRender and bg.battleRender.relicMgr then
          bg.battleRender.relicMgr:NormalizeRelicData(relicData)
          uid = relicData.uid
        end
        if not uid or seenUid[uid] then
          uid = self:GenFallbackRelicUid(seenUid)
          relicData.uid = uid
        end
      end
      seenUid[uid] = true
      table.insert(result, relicData)
    end
  end
  return result
end

function WorldStageRelicListComp:GenFallbackRelicUid(seenUid)
  self._fallbackUidSeq = (self._fallbackUidSeq or 0) + 1
  local uid = os.time() * 1000 + self._fallbackUidSeq
  while seenUid and seenUid[uid] do
    self._fallbackUidSeq = self._fallbackUidSeq + 1
    uid = os.time() * 1000 + self._fallbackUidSeq
  end
  return uid
end

function WorldStageRelicListComp:IsCanGetMaxRelicNum()
  return self:GetMaxRelicNum() >= CommonDefine.RelicNumMax
end

function WorldStageRelicListComp:RefreshRelicList()
  local isExtended = self:IsExtendedRelicNum()
  local maxRelicNum = self:GetMaxRelicNum()
  self:ApplyGridConfig(isExtended)
  if self._lastIsExtended ~= isExtended then
    self._lastIsExtended = isExtended
    EventMgr.Instance.OnExtendedRelicNum:Dispatch(isExtended)
  end
  self._lastMaxRelicNum = maxRelicNum
  self:InitRelicList()
  local relicList = self._relicDataList or {}
  local filledCount = #relicList
  if 0 == filledCount then
    self:ClearAllRelicItems()
    self:SetActive(self.ui.uiNode, false)
    return
  end
  self:SetActive(self.ui.uiNode, true)
  maxRelicNum = maxRelicNum or filledCount
  local displayCount = math.min(filledCount, maxRelicNum)
  local scale = isExtended and 0.67 or 1
  local aliveUids = {}
  for index = 1, displayCount do
    local relicData = relicList[index]
    local uid = relicData and relicData.uid
    if uid then
      aliveUids[uid] = true
      local itemComp = self.relicItemList[uid]
      if not itemComp then
        itemComp = self:CreateRelicItem(relicData, index)
        self.relicItemList[uid] = itemComp
      else
        self:ApplyRelicItemData(itemComp, relicData, index)
      end
      local itemGo = self:GetRelicItemGo(itemComp)
      self:LayoutRelicItem(itemGo, index, scale)
      self:SetActive(itemGo, true)
    end
  end
  for uid, itemComp in pairs(self.relicItemList) do
    if not aliveUids[uid] then
      self:DestroyRelicItem(itemComp)
      self.relicItemList[uid] = nil
    end
  end
  self:RefreshEmptySlots(maxRelicNum, displayCount, scale)
  self:UpdateContentSize(maxRelicNum)
end

function WorldStageRelicListComp:GetRelicItemGo(itemComp)
  if not itemComp then
    return nil
  end
  if itemComp.ui and itemComp.ui.uiNode then
    return itemComp.ui.uiNode
  end
  return nil
end

function WorldStageRelicListComp:CreateRelicItem(relicData, index)
  local go = self:Instantiate(self.ui.Item_Battle_Dbg_Relic, self.ui.Content.transform)
  go.name = string.format("Item_Battle_Dbg_Relic_%s", tostring(relicData and relicData.uid or "empty_" .. index))
  local itemComp = self:AddViewComponentOnce(go, CompRelicBattleSceneItemComponent, relicData, self.ui.Relic_Tip_Pos, index)
  return itemComp
end

function WorldStageRelicListComp:ApplyRelicItemData(itemComp, relicData, index)
  itemComp.index = index
  local oldTid = not itemComp.relic or itemComp.relic.tid or itemComp.relic.relicTid
  itemComp.relic = relicData
  if relicData then
    itemComp.relic.tid = relicData.tid or relicData.relicTid
    itemComp.relic.relicTid = itemComp.relic.tid
    itemComp.relicConfig = DT.RelicConfig[itemComp.relic.tid]
    if oldTid ~= itemComp.relic.tid and itemComp._RefreshAll then
      itemComp:_RefreshAll()
    end
  end
end

function WorldStageRelicListComp:GetGridStep()
  return (self._cellSize or 100) + (self._cellSpacing or -16)
end

function WorldStageRelicListComp:LayoutRelicItem(go, index, scale)
  if IsNil(go) then
    return
  end
  local cols = self._gridColomn or CommonDefine.StageRelicGrid
  local step = self:GetGridStep()
  local idx = index - 1
  local col = idx % cols
  local row = math.floor(idx / cols)
  local rt = go.transform
  rt.localScale = Vector3(scale, scale, 1)
  rt.localPosition = Vector3(col * step, -row * step, 0)
end

function WorldStageRelicListComp:UpdateContentSize(maxRelicNum)
  local content = self.ui.Content
  if IsNil(content) then
    return
  end
  local cols = self._gridColomn or CommonDefine.StageRelicGrid
  local size = self._cellSize or 100
  local step = self:GetGridStep()
  local rows = math.max(1, math.ceil(maxRelicNum / cols))
  local width = (cols - 1) * step + size
  local height = (rows - 1) * step + size
  content.transform.sizeDelta = Vector2(width, height)
end

function WorldStageRelicListComp:RefreshEmptySlots(maxRelicNum, filledCount, scale)
  for index = 1, maxRelicNum do
    if index <= filledCount then
      local emptyComp = self._emptyItemList[index]
      local emptyGo = self:GetRelicItemGo(emptyComp)
      if emptyComp and not IsNil(emptyGo) then
        self:SetActive(emptyGo, false)
      end
    else
      local emptyComp = self._emptyItemList[index]
      if not emptyComp then
        emptyComp = self:CreateRelicItem(nil, index)
        self._emptyItemList[index] = emptyComp
      end
      local emptyGo = self:GetRelicItemGo(emptyComp)
      self:LayoutRelicItem(emptyGo, index, scale)
      self:SetActive(emptyGo, true)
    end
  end
  for index, emptyComp in pairs(self._emptyItemList) do
    local emptyGo = self:GetRelicItemGo(emptyComp)
    if maxRelicNum < index and not IsNil(emptyGo) then
      self:SetActive(emptyGo, false)
    end
  end
end

function WorldStageRelicListComp:DestroyRelicItem(itemComp)
  if not itemComp then
    return
  end
  local go = self:GetRelicItemGo(itemComp)
  if go then
    self:RemoveViewComponentOnce(go, CompRelicBattleSceneItemComponent)
  end
  if not IsNil(go) then
    GameObject.Destroy(go)
  end
end

function WorldStageRelicListComp:ClearAllRelicItems()
  for uid, itemComp in pairs(self.relicItemList) do
    self:DestroyRelicItem(itemComp)
    self.relicItemList[uid] = nil
  end
  for index, emptyComp in pairs(self._emptyItemList) do
    self:DestroyRelicItem(emptyComp)
    self._emptyItemList[index] = nil
  end
end

return WorldStageRelicListComp
