local GuideNoteAwakerStrengthView, Super = NewClass("GuideNoteAwakerStrengthView", BaseView)
GuideNoteAwakerStrengthView.uiResCls = "UI/UI_GuideNote/UI_GuideNote_Prefab/UI_GuideNote_Panel_AwakerStrength.prefab"
local cd = CommonDefine
local COLOR_WHITE = "FFFFFF"
local COLOR_CYAN = "74F0FF"
local AwakerStrengthTab = GuideNoteDefine.AwakerStrengthTab
local EXCLUDE_TALENT_SAVE_KEY = "GuideNote_AwakerStrength_ExcludeTalent"
local TOP_CURRENCY_LIST = {
  CommonDefine.CurrencyType.Energy
}
local BAG_REFRESH_DEBOUNCE_SEC = 0.15
local CELL_TAG = {
  MATERIAL = 1,
  TRINKET = 2,
  WEAPON = 3,
  REC_ATTR = 4
}

function GuideNoteAwakerStrengthView:ctor()
  Super.ctor(self)
  self._excludeTalent = nil
  self.selectedAwakerTid = GuideNoteModel.Instance:GetAwakerStrengthSelectedAwakerTid()
  self.awakerPortraitComp = nil
  self._recWeaponIconComps = {}
  self._trinketLightComps = {}
  self._acquireGroups = {}
  self._bagRefreshDebounceTimerId = nil
  self._lastMaterialAwakerTid = nil
  self._curSubTab = AwakerStrengthTab.Rec
  self._forceResetScroll = false
end

function GuideNoteAwakerStrengthView:OnBuildView()
  self:SetActive(self.ui.Group_MaterialInfo, true)
  self:AddViewComponentOnce(self.ui.UI_Common_Item_Coin_Group, UICompCommonCurrencyGroupItem, TOP_CURRENCY_LIST)
  self._materialTableview = self:CreateTableview(self.ui.MaterialView, function()
    return #self._acquireGroups
  end, function(view, index)
    return self:_MaterialCellAtIndex(view, index)
  end, function(view, index)
    return self:_MaterialCellSizeForIndex(view, index)
  end)
  self:_InitSubTabToggleState()
  self:_BuildTrinketLightComps()
end

function GuideNoteAwakerStrengthView:_BuildTrinketLightComps()
  for i = 1, CommonDefine.MaxEquipTrinketsNum do
    local imageObj = self.ui["Image_Trinket_" .. i]
    if imageObj then
      self._trinketLightComps[i] = UICompTrinketIconMat(imageObj, {
        binder = self.binder
      })
    end
  end
end

function GuideNoteAwakerStrengthView:OnExitView()
  for _, lightComp in ipairs(self._trinketLightComps or {}) do
    lightComp:OnExitComponent()
  end
  self._trinketLightComps = {}
  Super.OnExitView(self)
end

function GuideNoteAwakerStrengthView:_InitSubTabToggleState()
  self._curSubTab = AwakerStrengthTab.Rec
  self:SetZ1Toggle(self.ui.Toggle_Rec, true, true)
end

function GuideNoteAwakerStrengthView:_MaterialCellSizeForIndex(view, index)
  local group = self._acquireGroups and self._acquireGroups[index] or nil
  local baseGo = group and group.baseGameObj or self.ui.UI_GuideNote_Item_Material
  local size = baseGo.transform.sizeDelta
  return size.x, size.y
end

function GuideNoteAwakerStrengthView:_MaterialCellAtIndex(view, index)
  local group = self._acquireGroups[index]
  if not group then
    return nil
  end
  local baseGo = group.baseGameObj or self.ui.UI_GuideNote_Item_Material
  local cell = self:DequeueCellByTag(view, group.tag, baseGo)
  if cell then
    if group.tag == CELL_TAG.REC_ATTR then
      self:AddViewComponentOnce(cell.gameObject, CompGuideNoteAwakerStrengthRecAttr, group)
    elseif group.tag == CELL_TAG.TRINKET then
      self:AddViewComponentOnce(cell.gameObject, CompGuideNoteAwakerStrengthTrinket, group)
    elseif group.tag == CELL_TAG.WEAPON then
      self:AddViewComponentOnce(cell.gameObject, CompGuideNoteAwakerStrengthWeapon, group)
    else
      self:AddViewComponentOnce(cell.gameObject, CompGuideNoteAwakerStrengthMaterial, group)
    end
  end
  return cell
end

function GuideNoteAwakerStrengthView:RegisterEvents()
  self:AddButtonClickListener(self.ui.Btn_Add, System.fn(self, self._OnClickAdd))
  self:AddButtonClickListener(self.ui.Btn_Change, System.fn(self, self._OnClickChange))
  self:AddButtonClickListener(self.ui.Btn_Detail, System.fn(self, self._OnClickDetail))
  self:AddButtonClickListener(self.ui.Btn_More, System.fn(self, self._OnClickMore))
  self:AddZ1ToggleValueChangedListener(self.ui.Toggle_Talent, System.fn(self, self._OnToggleTalentChanged))
  self:_RegisterSubTabToggles()
  self:_RegisterRecPageEvents()
  if EventMgr and EventMgr.Instance and EventMgr.Instance.OnSyncWeekBossData then
    self:BindEvent(EventMgr.Instance.OnSyncWeekBossData, System.fn(self, self._OnStageDataChanged))
  end
end

function GuideNoteAwakerStrengthView:_RegisterSubTabToggles()
  local toggleCfgs = {
    {
      node = self.ui.Toggle_Rec,
      tab = AwakerStrengthTab.Rec
    },
    {
      node = self.ui.Toggle_Material,
      tab = AwakerStrengthTab.Material
    },
    {
      node = self.ui.Toggle_Weapon,
      tab = AwakerStrengthTab.Weapon
    },
    {
      node = self.ui.Toggle_Trinket,
      tab = AwakerStrengthTab.Trinket
    }
  }
  for _, cfg in ipairs(toggleCfgs) do
    local tab = cfg.tab
    self:AddZ1ToggleValueChangedListener(cfg.node, function(isOn)
      if true == isOn then
        self:_SwitchSubTab(tab)
      end
    end)
  end
end

function GuideNoteAwakerStrengthView:_RegisterRecPageEvents()
  self:AddButtonClickListener(self.ui.Btn_TrinketRec, System.fn(self, self._OnClickTrinketRec))
  self:AddButtonClickListener(self.ui.Btn_TrinketBind, System.fn(self, self._OnClickTrinketBind))
  self:AddButtonClickListener(self.ui.Btn_Weapon_1, System.fn(self, self._OnClickWeaponRec))
  self:AddButtonClickListener(self.ui.Btn_Weapon_2, System.fn(self, self._OnClickWeaponRec))
end

function GuideNoteAwakerStrengthView:RegisterNotifications()
  self:RegisterNotify(NotifyId.OnBagItemDataChanged, self._OnBagItemDataChanged, self)
  self:RegisterNotify(NotifyId.OnStageDataChanged, self._OnStageDataChanged, self)
  self:RegisterNotify(NotifyId.OnTrinketBoundDataChanged, self._OnTrinketBoundDataChanged, self)
end

function GuideNoteAwakerStrengthView:OnEnterView()
  Super.OnEnterView(self)
  self:_Refresh()
end

function GuideNoteAwakerStrengthView:RefreshOnRendered()
  self:_Refresh()
end

function GuideNoteAwakerStrengthView:_OnBagItemDataChanged()
  self:_ScheduleDebouncedRefresh()
end

function GuideNoteAwakerStrengthView:_OnStageDataChanged()
  self:_ScheduleDebouncedRefresh()
end

function GuideNoteAwakerStrengthView:_OnTrinketBoundDataChanged()
  self:_ScheduleDebouncedRefresh()
end

function GuideNoteAwakerStrengthView:_ScheduleDebouncedRefresh()
  if self._bagRefreshDebounceTimerId then
    self:StopTimer(self._bagRefreshDebounceTimerId)
    self._bagRefreshDebounceTimerId = nil
  end
  self._bagRefreshDebounceTimerId = self:BindTimer(BAG_REFRESH_DEBOUNCE_SEC, 0, nil, System.fn(self, self._DoDebouncedBagRefresh))
end

function GuideNoteAwakerStrengthView:_DoDebouncedBagRefresh()
  self._bagRefreshDebounceTimerId = nil
  self:_Refresh()
end

function GuideNoteAwakerStrengthView:_OnClickAdd()
  local initData = {
    singleChoose = true,
    allowEmpty = true,
    includeNotOwnedOpened = true,
    sameChosenAsEmpty = true,
    sameChosenConfirmText = LT.Text("Formation_SelectRole_Sure_Btn1"),
    chosenAwakers = 0 ~= self.selectedAwakerTid and {
      self.selectedAwakerTid
    } or {},
    confirmCb = System.fn(self, self._OnChooseAwakerConfirm)
  }
  UIManager.Instance:Reopen(Urls.SocialPlayerChooseAwakerPanel, initData)
end

function GuideNoteAwakerStrengthView:_OnClickChange()
  self:_OnClickAdd()
end

function GuideNoteAwakerStrengthView:_OnClickDetail()
  local awakerTid = self:_GetSelectedAwakerTid()
  if 0 ~= awakerTid then
    FuncJumpManager.Instance:JumpToAwakerLevel(awakerTid)
  end
end

function GuideNoteAwakerStrengthView:_GetAwakerBreakthroughNextRequireTaskList(awakerTid)
  if not awakerTid or 0 == awakerTid then
    return {}
  end
  local awaker = AwakerDataUtils.GetAwakerData(awakerTid)
  if awaker and awaker.nextRequireTaskComplete and #awaker.nextRequireTaskComplete > 0 then
    return awaker.nextRequireTaskComplete
  end
  local cfg = DT.AwakerBreakThrough and DT.AwakerBreakThrough[awakerTid]
  if not cfg or not cfg.data_list then
    return {}
  end
  local star = 0
  if awaker and awaker.currBreakthroughStar then
    star = awaker.currBreakthroughStar
  end
  local row = cfg.data_list[star + 1]
  if row and row.RequireTaskComplete then
    return row.RequireTaskComplete
  end
  return {}
end

function GuideNoteAwakerStrengthView:_AppendFormattedBullet(parts, seen, lineText)
  if not lineText or "" == lineText or seen[lineText] then
    return
  end
  seen[lineText] = true
  parts[#parts + 1] = LT.Textf("GuideNote_Format", lineText)
end

function GuideNoteAwakerStrengthView:_BuildBreakthroughMoreImprovementPart(awakerTid)
  local awaker = AwakerDataUtils.GetAwakerData(awakerTid)
  local cfg = DT.AwakerBreakThrough and DT.AwakerBreakThrough[awakerTid]
  local curStar = awaker and awaker.currBreakthroughStar or 0
  local targetTaskList = self:_FindFirstUnmetBreakthroughTaskList(awakerTid, cfg, curStar) or {}
  local parts = {}
  local seen = {}
  for gi = 1, #targetTaskList do
    local tasks = targetTaskList[gi]
    if type(tasks) == "table" and #tasks > 0 then
      local groupDone = TaskDataUtils and TaskDataUtils.CheckTaskListIsAllDone and TaskDataUtils.CheckTaskListIsAllDone(tasks) == true
      if true ~= groupDone then
        for _, taskId in ipairs(tasks) do
          local tid = tonumber(taskId)
          if tid and 0 ~= tid and true ~= self:_IsTaskDone(tid) and TaskDataUtils and TaskDataUtils.GetTaskDesc then
            self:_AppendFormattedBullet(parts, seen, TaskDataUtils.GetTaskDesc(tid))
          end
        end
      end
    end
  end
  return table.concat(parts, "")
end

function GuideNoteAwakerStrengthView:_FindFirstUnmetBreakthroughTaskList(awakerTid, cfg, curStar)
  if not cfg or not cfg.data_list then
    return nil
  end
  local maxIdx = #cfg.data_list
  local firstList = self:_GetAwakerBreakthroughNextRequireTaskList(awakerTid)
  local startIdx = curStar + 1
  for idx = startIdx, maxIdx do
    local taskList = idx == startIdx and firstList or nil
    if not taskList or type(taskList) ~= "table" or #taskList <= 0 then
      local row = cfg.data_list[idx]
      taskList = row and row.RequireTaskComplete
    end
    if type(taskList) == "table" and #taskList > 0 and not GuideNoteAwakerStrengthCompareModel._IsBreakthroughTaskMet(taskList) then
      return taskList
    end
  end
  return nil
end

function GuideNoteAwakerStrengthView:_BuildSkillMoreImprovementPart()
  local parts = {}
  local seen = {}
  local maxLv = AwakerDataUtils.GetMaxSkillLv() or 6
  local awakerTid = self:_GetSelectedAwakerTid()
  local awaker = AwakerDataUtils.GetAwakerData(awakerTid)
  local curBreakLv = awaker and (awaker.currBreakthroughStar or 0) or 0
  for k = 2, maxLv do
    local _, unlocked = PlayerDataUtils.IsFeatureUnlock(cd.FeatureId.AwakerSkillLevel, k, true)
    if true ~= unlocked then
      local tip = PlayerDataUtils.GetFeatureLogicUnlockTips(cd.FeatureId.AwakerSkillLevel, k)
      self:_AppendFormattedBullet(parts, seen, tip)
      return table.concat(parts, "")
    end
    local needStar = AwakerDataUtils.GetSkillLevelUpBreakthroughNeed(k - 1)
    if needStar and curBreakLv < needStar then
      self:_AppendFormattedBullet(parts, seen, LT.Textf("AwakerSkillUpgradeTips", needStar))
      return table.concat(parts, "")
    end
  end
  return table.concat(parts, "")
end

function GuideNoteAwakerStrengthView:_IsTaskDone(taskTid)
  if not taskTid or 0 == taskTid then
    return true
  end
  if TaskDataUtils and TaskDataUtils.IsTaskDoneByTaskId then
    return TaskDataUtils.IsTaskDoneByTaskId(taskTid) == true
  end
  return false
end

function GuideNoteAwakerStrengthView:_IsCrazyOmenConditionMet(awakerTid)
  local taskList = self:_GetCrazyOmenTaskConditions(awakerTid)
  if type(taskList) ~= "table" or #taskList <= 0 then
    return true
  end
  for _, taskTid in ipairs(taskList) do
    local tid = tonumber(taskTid) or 0
    if 0 ~= tid and self:_IsTaskDone(tid) ~= true then
      return false
    end
  end
  return true
end

function GuideNoteAwakerStrengthView:_IsBreakthroughAnyConditionMet(awakerTid)
  local list = self:_GetAwakerBreakthroughNextRequireTaskList(awakerTid)
  if type(list) ~= "table" or #list <= 0 then
    return true
  end
  for _, tasks in ipairs(list) do
    if type(tasks) == "table" and #tasks > 0 and TaskDataUtils and TaskDataUtils.CheckTaskListIsAllDone and TaskDataUtils.CheckTaskListIsAllDone(tasks) == true then
      return true
    end
  end
  return false
end

function GuideNoteAwakerStrengthView:_CollectBreakthroughSkillUnlockStars(awakerTid)
  local starMap = {}
  local cfg = DT.AwakerBreakThrough and DT.AwakerBreakThrough[awakerTid]
  if cfg and cfg.data_list then
    for _, row in ipairs(cfg.data_list) do
      if row and row.PotencyName and row.Level then
        starMap[row.Level] = true
      end
    end
  end
  local stars = {}
  for lv, _ in pairs(starMap) do
    stars[#stars + 1] = lv
  end
  table.sort(stars)
  return stars
end

function GuideNoteAwakerStrengthView:_FindFirstUnmetCrazyOmenTaskList(awakerTid)
  local talentCfg = GuideNoteAwakerStrengthCompareModel._GetTalentCfgByType(awakerTid, cd.AwakerTalentType.CrazyOmen)
  if not talentCfg or not talentCfg.data_list then
    return {}
  end
  local awaker = AwakerDataUtils.GetAwakerData(awakerTid)
  local talentTid = talentCfg.ID
  local curLevel = 1
  if awaker and awaker.talents and awaker.talents[talentTid] and awaker.talents[talentTid].lv then
    curLevel = awaker.talents[talentTid].lv
  end
  for lv = (curLevel or 1) + 1, #talentCfg.data_list do
    local lvCfg = talentCfg.data_list[lv]
    if lvCfg and lvCfg.TaskCondition and type(lvCfg.TaskCondition) == "table" and #lvCfg.TaskCondition > 0 then
      local allDone = TaskDataUtils and TaskDataUtils.CheckTaskListIsAllDone and TaskDataUtils.CheckTaskListIsAllDone(lvCfg.TaskCondition) == true
      if true ~= allDone then
        return lvCfg.TaskCondition
      end
    end
  end
  return {}
end

function GuideNoteAwakerStrengthView:_BuildCrazyOmenMoreImprovementPart(awakerTid)
  local parts = {}
  local seen = {}
  local taskList = self:_FindFirstUnmetCrazyOmenTaskList(awakerTid)
  if taskList and #taskList > 0 then
    for _, taskTid in ipairs(taskList) do
      local tid = tonumber(taskTid)
      if tid and 0 ~= tid and self:_IsTaskDone(tid) ~= true then
        local desc
        if TaskDataUtils and TaskDataUtils.GetTaskDesc then
          desc = TaskDataUtils.GetTaskDesc(tid)
        end
        if (nil == desc or "" == desc) and DT.Task and DT.Task[tid] and DT.Task[tid].Desc then
          desc = LT.Text(DT.Task[tid].Desc)
        end
        self:_AppendFormattedBullet(parts, seen, desc)
      end
    end
  else
    for _, lv in ipairs(self:_CollectBreakthroughSkillUnlockStars(awakerTid)) do
      self:_AppendFormattedBullet(parts, seen, LT.Textf("AwakerSkillUpgradeTips", lv))
    end
  end
  return table.concat(parts, "")
end

function GuideNoteAwakerStrengthView:_RichSectionBlock(index, headerLangKey, bodyRich)
  if nil == bodyRich or "" == bodyRich then
    return nil
  end
  local headerText = LT.Text(headerLangKey)
  if nil == headerText or "" == headerText then
    headerText = ""
  end
  local head = string.format("%d.%s", index, headerText)
  return head .. bodyRich
end

function GuideNoteAwakerStrengthView:_BuildMoreImprovementDescRich(awakerTid)
  if not awakerTid or 0 == awakerTid then
    return ""
  end
  local blocks = {}
  local sectionIndex = 1
  local breakthroughPart = self:_BuildBreakthroughMoreImprovementPart(awakerTid)
  local block1 = self:_RichSectionBlock(sectionIndex, "GuideNote_Breakthrough", breakthroughPart)
  if block1 and "" ~= block1 then
    blocks[#blocks + 1] = block1
    sectionIndex = sectionIndex + 1
  end
  local skillPart = self:_BuildSkillMoreImprovementPart()
  local block2 = self:_RichSectionBlock(sectionIndex, "GuideNote_SkillImprovement", skillPart)
  if block2 and "" ~= block2 then
    blocks[#blocks + 1] = block2
    sectionIndex = sectionIndex + 1
  end
  local crazyOmenPart = self:_BuildCrazyOmenMoreImprovementPart(awakerTid)
  local block3 = self:_RichSectionBlock(sectionIndex, "GuideNote_CrazyOmen", crazyOmenPart)
  if block3 and "" ~= block3 then
    blocks[#blocks + 1] = block3
  end
  return table.concat(blocks, [[


]])
end

function GuideNoteAwakerStrengthView:_OnClickMore()
  local awakerTid = self:_GetSelectedAwakerTid()
  local title = LT.Text("GuideNote_MoreImprovement")
  local desc = self:_BuildMoreImprovementDescRich(awakerTid)
  if nil == desc or "" == desc then
    return
  end
  UIManager.Instance:Reopen(Urls.AlertToolTipsPanel, {
    title = title or "",
    desc = desc or ""
  }, self.ui.Btn_More)
end

function GuideNoteAwakerStrengthView:_OnToggleTalentChanged(isOn)
  self._excludeTalent = true ~= isOn
  if MobileFileDataManager and MobileFileDataManager.Instance then
    MobileFileDataManager.Instance:SetPlayerFileValue(EXCLUDE_TALENT_SAVE_KEY, self._excludeTalent, true)
  end
  self:_Refresh()
end

function GuideNoteAwakerStrengthView:_OnChooseAwakerConfirm(chosenAwakers)
  if type(chosenAwakers) ~= "table" then
    return
  end
  local awakerTid = tonumber(chosenAwakers[1]) or 0
  self.selectedAwakerTid = awakerTid
  if GuideNoteModel and GuideNoteModel.Instance and GuideNoteModel.Instance.SetAwakerStrengthSelectedAwakerTid then
    GuideNoteModel.Instance:SetAwakerStrengthSelectedAwakerTid(awakerTid)
  end
  self:_Refresh()
end

function GuideNoteAwakerStrengthView:_SwitchSubTab(tab)
  if self._curSubTab == tab then
    return
  end
  self._curSubTab = tab
  self._forceResetScroll = true
  self:_Refresh()
end

function GuideNoteAwakerStrengthView:_Refresh()
  self:_EnsureExcludeTalentPersist()
  self:_RenderTalentToggle()
  local awakerTid = self:_GetSelectedAwakerTid()
  self:SetActive(self.ui.Group_AwakerNone, not AwakerDataUtils.HasOwnedAwaker(awakerTid))
  local needResetScroll = self._lastMaterialAwakerTid ~= nil and self._lastMaterialAwakerTid ~= awakerTid or self._forceResetScroll == true
  self._forceResetScroll = false
  self._lastMaterialAwakerTid = awakerTid
  if 0 == awakerTid then
    self:_RenderNoAwakerState()
    self:_RefreshSubTabContainers(false)
    table.clear(self._acquireGroups)
    self:_ReloadMaterialTableview(needResetScroll)
    return
  end
  local compareData = GuideNoteAwakerStrengthCompareModel.BuildCompareData(awakerTid)
  if true == self._excludeTalent then
    compareData.targetTalentText = compareData.curTalentText
  end
  self:_RenderAwakerCompare(awakerTid, compareData)
  local moreDesc = self:_BuildMoreImprovementDescRich(awakerTid)
  self:SetActive(self.ui.Btn_More, nil ~= moreDesc and "" ~= moreDesc)
  self:_RefreshSubTabContainers(true)
  self:_RefreshCurrentSubTab(awakerTid, compareData, needResetScroll)
end

function GuideNoteAwakerStrengthView:_RefreshSubTabContainers(hasAwaker)
  local isRec = self._curSubTab == AwakerStrengthTab.Rec
  self:SetActive(self.ui.Group_RecInfo, true == hasAwaker and isRec)
  self:SetActive(self.ui.Group_MaterialInfo, true == hasAwaker and not isRec)
end

function GuideNoteAwakerStrengthView:_RefreshCurrentSubTab(awakerTid, compareData, needResetScroll)
  local tab = self._curSubTab
  self:SetActive(self.ui.Group_Full, false)
  if tab == AwakerStrengthTab.Rec then
    self:_RefreshRecPage(awakerTid)
    return
  end
  table.clear(self._acquireGroups)
  if tab == AwakerStrengthTab.Material then
    self:_BuildMaterialGroups(awakerTid, compareData)
  elseif tab == AwakerStrengthTab.Weapon then
    self:_BuildWeaponGroups(awakerTid)
  elseif tab == AwakerStrengthTab.Trinket then
    self:_BuildTrinketGroups(awakerTid)
  end
  self:_PrefetchAcquireStageData()
  self:_ReloadMaterialTableview(needResetScroll)
end

function GuideNoteAwakerStrengthView:_BuildMaterialGroups(awakerTid, compareData)
  local includeLimitIncreaseNeed = self:_IsBreakthroughAnyConditionMet(awakerTid)
  local needList = CompGuideNoteAwakerStrengthMaterial.BuildNeedList(awakerTid, compareData, self._excludeTalent == true, includeLimitIncreaseNeed)
  local materialGroups = CompGuideNoteAwakerStrengthMaterial.BuildTypeGroups(needList)
  self:SetActive(self.ui.Group_Full, #(materialGroups or {}) <= 0)
  for _, group in ipairs(materialGroups or {}) do
    group.tag = CELL_TAG.MATERIAL
    group.baseGameObj = self.ui.UI_GuideNote_Item_Material
    table.insert(self._acquireGroups, group)
  end
end

function GuideNoteAwakerStrengthView:_BuildTrinketGroups(awakerTid)
  if #AwakerTrinketDataUtils.GetRecommendAttrTidList(awakerTid) > 0 then
    table.insert(self._acquireGroups, {
      tag = CELL_TAG.REC_ATTR,
      baseGameObj = self.ui.UI_GuideNote_Item_RecAttr,
      awakerTid = awakerTid
    })
  end
  local trinketRecommendGroups = CompGuideNoteAwakerStrengthMaterial.BuildRecommendTrinketAcquireGroups(awakerTid)
  for _, group in ipairs(trinketRecommendGroups or {}) do
    group.tag = CELL_TAG.TRINKET
    group.baseGameObj = self.ui.UI_GuideNote_Item_Trinket
    table.insert(self._acquireGroups, group)
  end
end

function GuideNoteAwakerStrengthView:_BuildWeaponGroups(awakerTid)
  local weaponGroups = {}
  if CompGuideNoteAwakerStrengthWeapon and CompGuideNoteAwakerStrengthWeapon.BuildRecommendWeaponGroups then
    weaponGroups = CompGuideNoteAwakerStrengthWeapon.BuildRecommendWeaponGroups(awakerTid) or {}
  end
  if #weaponGroups <= 0 then
    weaponGroups = {
      {
        itemList = {},
        isPlaceholder = true
      }
    }
  end
  for _, group in ipairs(weaponGroups) do
    group.tag = CELL_TAG.WEAPON
    group.baseGameObj = self.ui.UI_GuideNote_Item_Weapon
    table.insert(self._acquireGroups, group)
  end
end

function GuideNoteAwakerStrengthView:_RefreshRecPage(awakerTid)
  self:_RefreshRecTrinketSuits(awakerTid)
  self:_RefreshRecWeapons(awakerTid)
  self:_RefreshRecTeam(awakerTid)
  self:_RefreshTrinketBind(awakerTid)
end

function GuideNoteAwakerStrengthView:_RefreshRecTrinketSuits(awakerTid)
  local suitIcons = self:_CollectRecommendSuitIcons(awakerTid)
  local suitNodes = {
    self.ui.Image_TrinketSuit_1,
    self.ui.Image_TrinketSuit_2
  }
  for i, node in ipairs(suitNodes) do
    local icon = suitIcons[i]
    if node then
      self:SetActive(node, nil ~= icon and "" ~= icon)
      if icon and "" ~= icon then
        self:SetImage(node, icon)
      end
    end
  end
end

function GuideNoteAwakerStrengthView:_CollectRecommendSuitIcons(awakerTid)
  local icons = {}
  local awakerCfg = DT.AwakerConfig and DT.AwakerConfig[awakerTid] or nil
  local suitTids = awakerCfg and awakerCfg.RecommendTrinket or nil
  if type(suitTids) ~= "table" then
    return icons
  end
  for _, suitTid in ipairs(suitTids) do
    local suitCfg = DT.TrinketSuitEffect and DT.TrinketSuitEffect[suitTid] or nil
    local icon = suitCfg and suitCfg.Icon or nil
    if icon and "" ~= icon then
      icons[#icons + 1] = icon
    end
  end
  return icons
end

function GuideNoteAwakerStrengthView:_RefreshRecWeapons(awakerTid)
  local displayItems = CompGuideNoteAwakerStrengthWeapon.BuildHomeRecWeaponItems(awakerTid)
  local slots = {
    {
      image = self.ui.Image_Weapon_1,
      btn = self.ui.Btn_Weapon_1
    },
    {
      image = self.ui.Image_Weapon_2,
      btn = self.ui.Btn_Weapon_2
    }
  }
  for i, slot in ipairs(slots) do
    local item = displayItems[i]
    local hasItem = item and item.tid and 0 ~= item.tid
    slot.image:SetActive(true == hasItem)
    slot.btn:SetActive(true == hasItem)
    if hasItem then
      self:SetImage(slot.image, ItemDataUtils.GetSpIcon(item.tid))
      self:SetImageColorRGBA(slot.image, 1, 1, 1, 1)
    end
  end
end

function GuideNoteAwakerStrengthView:_RefreshRecTeam(awakerTid)
  local awakerCfg = DT.AwakerConfig and DT.AwakerConfig[awakerTid] or nil
  local formation = awakerCfg and awakerCfg.RecommendFormation or nil
  local cellList = {}
  if type(formation) == "table" and #formation > 0 then
    cellList[#cellList + 1] = {formation = formation}
  end
  local hasTeam = #cellList > 0
  self:SetActive(self.ui.Group_RecTeam_Null, true ~= hasTeam)
  self:SetActive(self.ui.UI_GuideNote_Item_RecTeam, true == hasTeam)
  if not hasTeam then
    local template = self.ui.UI_GuideNote_Item_RecTeam
    local parentTransform = template.transform.parent
    for i = 1, parentTransform.childCount do
      local itemGo = parentTransform:GetChild(i - 1).gameObject
      self:RemoveViewComponentOnce(itemGo, CompGuideNoteAwakerStrengthRecTeam)
      itemGo:SetActive(false)
    end
    return
  end
  local template = self.ui.UI_GuideNote_Item_RecTeam
  local parentTransform = template.transform.parent
  local cnt = parentTransform.childCount
  while cnt < #cellList do
    CS.UnityEngine.GameObject.Instantiate(template, parentTransform)
    cnt = cnt + 1
  end
  for i = 1, cnt do
    local itemGo = parentTransform:GetChild(i - 1).gameObject
    local hasCell = i <= #cellList
    itemGo:SetActive(hasCell)
    if hasCell then
      self:AddViewComponentOnce(itemGo, CompGuideNoteAwakerStrengthRecTeam, cellList[i])
    else
      self:RemoveViewComponentOnce(itemGo, CompGuideNoteAwakerStrengthRecTeam)
    end
  end
  CS.Framework.UIUtilTool.RefreshLayout(parentTransform.gameObject)
end

function GuideNoteAwakerStrengthView:_RefreshTrinketBind(awakerTid)
  local boundTrinkets = AwakerDataUtils.GetBoundTrinketsFormAware(awakerTid)
  local iconNodes = {
    self.ui.Image_Trinket_1,
    self.ui.Image_Trinket_2,
    self.ui.Image_Trinket_3,
    self.ui.Image_Trinket_4,
    self.ui.Image_Trinket_5,
    self.ui.Image_Trinket_6
  }
  for pos, node in ipairs(iconNodes) do
    local boundUid = boundTrinkets[pos] or 0
    local trinket = 0 ~= boundUid and ItemDataUtils.GetItemByUid(boundUid) or nil
    self:SetActive(node, nil ~= trinket)
    if trinket then
      self:SetImage(node, ItemDataUtils.GetItemIcon(trinket.tid))
    end
    local lightComp = self._trinketLightComps[pos]
    if lightComp then
      lightComp:EnableLight(nil ~= trinket, pos)
    end
  end
  local isGatherAll = TrinketModel.Instance:IsSuitGatherAll(boundTrinkets)
  self:SetActive(self.ui.Image_Trinket_Finish, true == isGatherAll)
  if true == isGatherAll then
    local firstTrinket = ItemDataUtils.GetItemByUid(boundTrinkets[1])
    self:SetImage(self.ui.Image_Trinket_Finish, AwakerTrinketDataUtils.GetSuitIcon(firstTrinket.suitId))
  end
end

function GuideNoteAwakerStrengthView:_OnClickTrinketRec()
  self:SetZ1Toggle(self.ui.Toggle_Trinket, true, true)
  self:_SwitchSubTab(AwakerStrengthTab.Trinket)
end

function GuideNoteAwakerStrengthView:_OnClickWeaponRec()
  self:SetZ1Toggle(self.ui.Toggle_Weapon, true, true)
  self:_SwitchSubTab(AwakerStrengthTab.Weapon)
end

function GuideNoteAwakerStrengthView:_OnClickTrinketBind()
  local _, unlocked = PlayerDataUtils.IsFeatureUnlock(cd.FeatureId.TrinketBind, 0)
  if true ~= unlocked then
    Alert.ShowStr(PlayerDataUtils.GetFeatureLogicUnlockTips(cd.FeatureId.TrinketBind, 0))
    return
  end
  local awakerTid = self:_GetSelectedAwakerTid()
  local awakerData = AwakerDataUtils.GetAwakerData(awakerTid)
  if not awakerData then
    return
  end
  UIManager.Instance:Reopen(Urls.AwakerBasePanel, {
    jumpPage = cd.AwakerPage.TrinketBind,
    selectAwakerId = awakerTid
  })
end

function GuideNoteAwakerStrengthView:_PrefetchAcquireStageData()
  local stageGroupIds = CompGuideNoteAwakerStrengthMaterial.CollectPrefetchStageGroupIds(self._acquireGroups)
  GuideNoteController.Instance:ReqOnPrepareAwakerStrengthStageData(stageGroupIds)
end

function GuideNoteAwakerStrengthView:_ReloadMaterialTableview(needResetMaterialScroll)
  if self._materialTableview then
    if true == needResetMaterialScroll then
      self:_ResetMaterialTableviewToTop()
    end
    self._materialTableview:ReloadData()
  end
end

function GuideNoteAwakerStrengthView:_ResetMaterialTableviewToTop()
  if not self._materialTableview then
    return
  end
  self._materialTableview:SetOffset(0, false)
end

function GuideNoteAwakerStrengthView:_EnsureExcludeTalentPersist()
  if self._excludeTalent ~= nil then
    return
  end
  local stored
  if MobileFileDataManager and MobileFileDataManager.Instance then
    stored = MobileFileDataManager.Instance:GetPlayerFileValue(EXCLUDE_TALENT_SAVE_KEY, nil)
  end
  if nil == stored then
    self._excludeTalent = true
    if MobileFileDataManager and MobileFileDataManager.Instance then
      MobileFileDataManager.Instance:SetPlayerFileValue(EXCLUDE_TALENT_SAVE_KEY, self._excludeTalent, true)
    end
  else
    self._excludeTalent = stored == cd.NumberTrue or 1 == stored or true == stored
  end
end

function GuideNoteAwakerStrengthView:_GetSelectedAwakerTid()
  return self.selectedAwakerTid or 0
end

function GuideNoteAwakerStrengthView:_RenderTalentToggle()
  self:SetZ1Toggle(self.ui.Toggle_Talent, self._excludeTalent == false, true)
end

function GuideNoteAwakerStrengthView:_RenderNoAwakerState()
  self:_SetAwakerSelectedState(false)
  self:_RefreshAwakerPortrait(0)
  self:_RefreshAwakerCareerIcon(0)
  if self.ui.Text_Awaker_Name then
    local tipsCfg = DT.TipsType and DT.TipsType[20012]
    local awakerEmptyText = tipsCfg and tipsCfg.Desc and LT.Text(tipsCfg.Desc) or LT.Text("MainShopSingleBuyConfirmPanel_Lock")
    self:SetText(self.ui.Text_Awaker_Name, awakerEmptyText)
  end
  self:_RenderComparePair(self.ui.Text_Level_Cur, self.ui.Text_Level_Previeww, "-", "-")
  self:_RenderComparePair(self.ui.Text_Skill_Cur, self.ui.Text_Skill_Previeww, "-", "-")
  self:_RenderComparePair(self.ui.Text_Talent_Cur, self.ui.Text_Talent_Previeww, "-", "-")
end

function GuideNoteAwakerStrengthView:_RenderAwakerCompare(awakerTid, compareData)
  self:_SetAwakerSelectedState(true)
  self:_RefreshAwakerPortrait(awakerTid)
  self:_RefreshAwakerCareerIcon(awakerTid)
  if self.ui.Text_Awaker_Name then
    self:SetText(self.ui.Text_Awaker_Name, compareData.name)
  end
  self:_RenderComparePair(self.ui.Text_Level_Cur, self.ui.Text_Level_Previeww, compareData.curLevelText or compareData.curLevel, compareData.targetLevelText or compareData.targetLevel)
  self:_RenderSlashSegmentComparePair(self.ui.Text_Skill_Cur, self.ui.Text_Skill_Previeww, compareData.curSkillText or compareData.curSkill, compareData.targetSkillText or compareData.targetSkill)
  self:_RenderSlashSegmentComparePair(self.ui.Text_Talent_Cur, self.ui.Text_Talent_Previeww, compareData.curTalentText or compareData.curTalent, compareData.targetTalentText or compareData.targetTalent)
end

function GuideNoteAwakerStrengthView:_RefreshAwakerCareerIcon(awakerTid)
  local hasAwaker = awakerTid and 0 ~= awakerTid
  self:SetActive(self.ui.Image_Career, true == hasAwaker)
  if true == hasAwaker then
    self:SetImage(self.ui.Image_Career, AwakerDataUtils.GetAwakerSchoolIcon(awakerTid))
  end
end

function GuideNoteAwakerStrengthView:_SetAwakerSelectedState(hasAwaker)
  self:SetActive(self.ui.Group_Null, true ~= hasAwaker)
  self:SetActive(self.ui.Group_StrengthInfo, true == hasAwaker)
  self:SetActive(self.ui.Btn_Add, true ~= hasAwaker)
  self:SetActive(self.ui.Btn_Change, true == hasAwaker)
  self:SetActive(self.ui.Btn_Detail, true == hasAwaker)
  self:SetActive(self.ui.Btn_More, true == hasAwaker)
end

function GuideNoteAwakerStrengthView:_RefreshAwakerPortrait(awakerTid)
  if self.awakerPortraitComp and self.awakerPortraitComp.binder then
    self.awakerPortraitComp.binder:teardown()
    self.awakerPortraitComp = nil
  end
  local hasAwaker = awakerTid and 0 ~= awakerTid
  self:SetActive(self.ui.Group_Awaker_Portrait, true == hasAwaker)
  if true == hasAwaker then
    local dressedSkinTid = AwakerSkinUtils.GetAwakerDressedSkin(awakerTid)
    local skinResNum
    if dressedSkinTid and dressedSkinTid ~= cd.DefaultSkinTid then
      skinResNum = AwakerSkinUtils.GetSkinResNum(dressedSkinTid)
    end
    self.awakerPortraitComp = self.binder:BindComponent(AwakerPortraitComp(self.ui.Group_Awaker_Portrait, awakerTid, skinResNum, nil, cd.PortraitAlign.Center))
  end
end

function GuideNoteAwakerStrengthView:_RenderComparePair(curNode, previewNode, curValue, previewValue)
  local isChanged = tostring(previewValue or 0) ~= tostring(curValue or 0)
  if curNode then
    self:SetText(curNode, self:_WrapColorText(curValue, false))
  end
  if previewNode then
    self:SetText(previewNode, self:_WrapColorText(previewValue, isChanged))
  end
  self:_SetCompareArrowVisible(previewNode, isChanged)
end

function GuideNoteAwakerStrengthView:_SplitCompareSlashSegments(text)
  if nil == text then
    return {}
  end
  local s = tostring(text)
  if "" == s then
    return {}
  end
  local parts = {}
  for piece in string.gmatch(s, "[^/]+") do
    parts[#parts + 1] = piece
  end
  return parts
end

function GuideNoteAwakerStrengthView:_SlashSegmentsAnyChanged(curText, previewText)
  local curParts = self:_SplitCompareSlashSegments(curText)
  local previewParts = self:_SplitCompareSlashSegments(previewText)
  local n = math.max(#curParts, #previewParts)
  for i = 1, n do
    if tostring(curParts[i] or "") ~= tostring(previewParts[i] or "") then
      return true
    end
  end
  return false
end

function GuideNoteAwakerStrengthView:_BuildSlashSegmentColoredPreview(curText, previewText)
  local curParts = self:_SplitCompareSlashSegments(curText)
  local previewParts = self:_SplitCompareSlashSegments(previewText)
  local n = math.max(#curParts, #previewParts)
  if n <= 0 then
    return self:_WrapColorText(previewText, false)
  end
  local chunks = {}
  for i = 1, n do
    local curVal = curParts[i]
    local prevVal = previewParts[i]
    if nil == prevVal then
      prevVal = ""
    end
    local segChanged = tostring(curVal or "") ~= tostring(prevVal or "")
    chunks[#chunks + 1] = self:_WrapColorText(prevVal, segChanged)
  end
  return table.concat(chunks, "/")
end

function GuideNoteAwakerStrengthView:_RenderSlashSegmentComparePair(curNode, previewNode, curValue, previewValue)
  local anyChanged = self:_SlashSegmentsAnyChanged(curValue, previewValue)
  if curNode then
    self:SetText(curNode, self:_WrapColorText(curValue, false))
  end
  if previewNode then
    self:SetText(previewNode, self:_BuildSlashSegmentColoredPreview(curValue, previewValue))
  end
  self:_SetCompareArrowVisible(previewNode, anyChanged)
end

function GuideNoteAwakerStrengthView:_WrapColorText(v, isChanged)
  local c = isChanged and COLOR_CYAN or COLOR_WHITE
  return string.format("<color=#%s>%s</color>", c, tostring(v or 0))
end

function GuideNoteAwakerStrengthView:_SetCompareArrowVisible(previewNode, isVisible)
  if not previewNode or not previewNode.transform then
    return
  end
  local parentTf = previewNode.transform.parent
  if not parentTf then
    return
  end
  local upTf = parentTf:Find("Image_Up")
  if upTf and upTf.gameObject then
    self:SetActive(upTf.gameObject, true == isVisible)
  end
end

return GuideNoteAwakerStrengthView
