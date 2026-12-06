FacilityBarrackGlobal = {}
FacilityBarrackGlobal.CharacterDetailPanel = nil

function FacilityBarrackGlobal:GetLockGunData(id)
  local gun = {}
  local gunData = NetCmdTeamData:GetLockGunData(id)
  gun.id = id
  gun.uuid = GFUtils.GetLongMaxValue()
  gun.level = 0
  gun.getTime = 0
  gun.rank = gunData.rank
  gun.fightingCapacity = gunData.fightingCapacity
  gun.duty = gunData.TabGunData.Duty
  return gun
end

function FacilityBarrackGlobal:GetPressParam()
  local data = string.split(TableData.GlobalConfigData.GunLevelUpItemAddSpeed, ":")
  return tonumber(data[1]), tonumber(data[2])
end

function FacilityBarrackGlobal:IsMainProp(str)
  for i = 0, CSFacilityBarrackGlobal.ShowAttribute.Count - 1 do
    local prop = CSFacilityBarrackGlobal.ShowAttribute[i]
    if prop == str then
      return true
    end
  end
  return false
end

function FacilityBarrackGlobal:GetSystemIsUnlock(data, index)
  if data then
    local pram = data & index
    return pram ~= 0
  end
end

function FacilityBarrackGlobal:SetSortType(sortType)
  if sortType then
    CSFacilityBarrackGlobal.SortType.sortType = sortType.sortType
    CSFacilityBarrackGlobal.SortType.isAscend = sortType.isAscend
  end
end

function FacilityBarrackGlobal:SaveSortType()
  local sortType = tostring(CSFacilityBarrackGlobal.SortType.sortType)
  local isAscend = tostring(CSFacilityBarrackGlobal.SortType.isAscend and 1 or 0)
  local str = sortType .. "," .. isAscend
  CS.GameSettingConfig.SetString(CSCSFacilityBarrackGlobal.SortTypeName, str)
end

function FacilityBarrackGlobal:ParseSortType()
  local str = CS.GameSettingConfig.GetString(CSCSFacilityBarrackGlobal.SortTypeName)
  if str ~= "" then
    local strArr = string.split(str, ",")
    CSFacilityBarrackGlobal.SortType.sortType = tonumber(strArr[1])
    CSFacilityBarrackGlobal.SortType.isAscend = tonumber(strArr[2]) == 1 and true or false
  end
end

function FacilityBarrackGlobal:GetSortFunc(startIndex, sortCfg, isAscend)
  isAscend = isAscend ~= false and true or false
  local tArrRefer = sortCfg
  local tLength = #tArrRefer
  if tLength == 0 or startIndex < 1 or startIndex > tLength then
    return nil
  end
  
  local function compareFunction(a1, a2, index)
    if index <= tLength then
      local attrName = tArrRefer[index]
      if index <= tLength then
        if a1[attrName] < a2[attrName] then
          return isAscend
        elseif a1[attrName] > a2[attrName] then
          return not isAscend
        else
          return compareFunction(a1, a2, index + 1)
        end
      else
        return false
      end
    end
    return false
  end
  
  return function(a1, a2)
    return compareFunction(a1, a2, startIndex)
  end
end

function FacilityBarrackGlobal:GetFirstDutyGunData(duty)
  local stcGunDataTable = {}
  for i = 0, TableData.listGunDatas.Count - 1 do
    local gunData = TableData.listGunDatas[i]
    if stcGunDataTable[gunData.duty] == nil then
      stcGunDataTable[gunData.duty] = {}
    end
    table.insert(stcGunDataTable[gunData.duty], gunData.id)
  end
  local tempGunList = {}
  for _, stcGunDataTableByDuty in pairs(stcGunDataTable) do
    if stcGunDataTableByDuty then
      for _, gunId in ipairs(stcGunDataTableByDuty) do
        local data = NetCmdTeamData:GetGunByID(gunId)
        if data == nil then
          data = FacilityBarrackGlobal:GetLockGunData(gunId)
        end
        table.insert(tempGunList, data)
      end
    end
  end
  local sortFunc = FacilityBarrackGlobal:GetSortFunc(1, CSFacilityBarrackGlobal.GunSortCfg[0], false)
  table.sort(tempGunList, sortFunc)
  for _, data in pairs(tempGunList) do
    if type(data) == "table" then
      if data.duty == duty then
        return gunCmdData.id
      end
    elseif data.TabGunData.Duty == duty then
      return data.TabGunData.Id
    end
  end
  NetCmdTeamData:GetGun(0)
end

function FacilityBarrackGlobal:SwitchCameraPos(barrackCameraStandType, needBlending)
  local cameraCtrl = UISystem.BarrackCharacterCameraCtrl
  if not cameraCtrl then
    gferror("\230\178\161\230\156\137\230\137\190\229\136\176cameraCtrl")
    return
  end
  if needBlending == nil then
    needBlending = true
  end
  if barrackCameraStandType == BarrackCameraStand.Base then
    cameraCtrl:ChangeCameraStand(BarrackCameraStand.Base, needBlending)
  elseif barrackCameraStandType == BarrackCameraStand.Shot then
    self:ChangeChrAnim(CSFacilityBarrackGlobal.ChrAnimTriggerType.BattleIdle)
    cameraCtrl:ChangeCameraStand(BarrackCameraStand.Shot, needBlending)
    local model = CS.UIBarrackModelManager.Instance.curModel
    if not model or CS.LuaUtils.IsNullOrDestroyed(model) or CS.LuaUtils.IsNullOrDestroyed(model.transform) then
      gferror("\229\189\147\229\137\141\230\168\161\229\158\139\228\184\186\231\169\186!")
      return
    end
    local target
    local modelBonesGroup = model.gameObject:GetComponent(typeof(CS.UI._3DModel.FacilityBarrack.ModelBonesGroup))
    if modelBonesGroup ~= nil then
      target = modelBonesGroup.Head
    end
    if target == nil then
      target = model.transform:Find("Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 Spine1/Bip001 Spine2/Bip001 Neck/Bip001 Head")
    end
    cameraCtrl:SetCurVcamFollow(target)
    cameraCtrl:SetCurVcamLookAt(target)
  elseif barrackCameraStandType == BarrackCameraStand.Weapon then
    cameraCtrl:ChangeCameraStand(BarrackCameraStand.Weapon, needBlending)
  elseif barrackCameraStandType == BarrackCameraStand.WeaponToucher then
    cameraCtrl:ChangeCameraStand(BarrackCameraStand.WeaponToucher, needBlending)
  elseif barrackCameraStandType == BarrackCameraStand.StageUp then
    cameraCtrl:ChangeCameraStand(BarrackCameraStand.StageUp, needBlending)
  elseif barrackCameraStandType == BarrackCameraStand.LookAt then
    cameraCtrl:ChangeCameraStand(BarrackCameraStand.LookAt, needBlending)
  end
end

function FacilityBarrackGlobal:GetVirtualCameraByCameraStand(barrackCameraStandType)
  local cameraCtrl = UISystem.BarrackCharacterCameraCtrl
  local virtualCamera = cameraCtrl:GetVirtualCameraByCameraStand(barrackCameraStandType)
  return virtualCamera
end

function FacilityBarrackGlobal:ChangeChrAnim(animName)
  CS.UIBarrackModelManager.Instance:ChangeChrAnim(animName)
end

function FacilityBarrackGlobal.GetCurCameraStand()
  local cameraCtrl = UISystem.BarrackCharacterCameraCtrl
  if not cameraCtrl then
    gferror("\230\178\161\230\156\137\230\137\190\229\136\176cameraCtrl")
    return
  end
  return cameraCtrl.CurCameraStand
end

function FacilityBarrackGlobal.SetNeedBarrackEntrance(enable)
  CS.UIBarrackModelManager.Instance.needBarrackEntrance = enable
end

function FacilityBarrackGlobal.GetNeedBarrackEntrance()
  return CS.UIBarrackModelManager.Instance.needBarrackEntrance
end

function FacilityBarrackGlobal.GetCharacterDetailPanel()
  return FacilityBarrackGlobal.CharacterDetailPanel
end

function FacilityBarrackGlobal.SetTargetContentType(contentType)
  if contentType == nil then
    contentType = CSFacilityBarrackGlobal.ContentType.None
  end
  CSFacilityBarrackGlobal.SetTargetContentType(contentType)
end

function FacilityBarrackGlobal.GetTargetContentType()
  return CSFacilityBarrackGlobal.GetTargetContentType()
end

function FacilityBarrackGlobal.IsFirstWatchingLevelUpTimeline(gunId)
  local uid = AccountNetCmdHandler.Uid
  local key = uid .. "WatchedLevelUpTimeline" .. gunId
  return PlayerPrefs.GetInt(key) ~= 1
end

function FacilityBarrackGlobal.WatchedLevelUpTimeline(gunId)
  local uid = AccountNetCmdHandler.Uid
  local key = uid .. "WatchedLevelUpTimeline" .. gunId
  PlayerPrefs.SetInt(key, 1)
  FacilityBarrackGlobal.TodayWatchedLevelUpTimeline(gunId)
end

function FacilityBarrackGlobal.IsFirstWatchingBreakTimeline(gunId)
  local uid = AccountNetCmdHandler.Uid
  local key = uid .. "WatchedBreakTimeline" .. gunId
  return PlayerPrefs.GetInt(key) ~= 1
end

function FacilityBarrackGlobal.WatchedBreakTimeline(gunId)
  local uid = AccountNetCmdHandler.Uid
  local key = uid .. "WatchedBreakTimeline" .. gunId
  PlayerPrefs.SetInt(key, 1)
  FacilityBarrackGlobal.TodayWatchedBreakTimeline(gunId)
end

function FacilityBarrackGlobal.IsTodayFirstWatchLevelUpTimeline(gunId)
  local uid = AccountNetCmdHandler.Uid
  local key = uid .. "TodayWatchedLevelUpTimeline" .. gunId .. CS.TimeUtils.GetTodayStr()
  return PlayerPrefs.GetInt(key) ~= 1
end

function FacilityBarrackGlobal.TodayWatchedLevelUpTimeline(gunId)
  local uid = AccountNetCmdHandler.Uid
  local key = uid .. "TodayWatchedLevelUpTimeline" .. gunId .. CS.TimeUtils.GetTodayStr()
  PlayerPrefs.SetInt(key, 1)
end

function FacilityBarrackGlobal.IsTodayFirstWatchBreakTimeline(gunId)
  local uid = AccountNetCmdHandler.Uid
  local key = uid .. "TodayWatchedBreakTimeline" .. gunId .. CS.TimeUtils.GetTodayStr()
  return PlayerPrefs.GetInt(key) ~= 1
end

function FacilityBarrackGlobal.TodayWatchedBreakTimeline(gunId)
  local uid = AccountNetCmdHandler.Uid
  local key = uid .. "TodayWatchedBreakTimeline" .. gunId .. CS.TimeUtils.GetTodayStr()
  PlayerPrefs.SetInt(key, 1)
end

function FacilityBarrackGlobal.GetBarrackModelCachePoolObj()
  return CS.UIBarrackModelManager.Instance.barrackModelCachePoolObj
end

FacilityBarrackGlobal.IsFirstLoadEffect = false

function FacilityBarrackGlobal.GetIsEffectNumObjLoad()
  return CS.UIBarrackModelManager.Instance.IsEffectNumObjLoad
end

function FacilityBarrackGlobal.SetIsEffectNumObjLoad(boolean)
  CS.UIBarrackModelManager.Instance.IsEffectNumObjLoad = boolean
end

function FacilityBarrackGlobal.HideEffectNum(boolean)
  local function hideEffectNum()
    if boolean == nil then
      boolean = false
    end
    if boolean and not CSFacilityBarrackGlobal.EffectNumObj.activeSelf then
      setactive(CSFacilityBarrackGlobal.EffectNumObj, true)
    end
    if boolean then
      CSFacilityBarrackGlobal.EffectNumAnimator:ResetTrigger("FadeOut")
      CSFacilityBarrackGlobal.EffectNumAnimator:SetTrigger("FadeIn")
    else
      CSFacilityBarrackGlobal.EffectNumAnimator:ResetTrigger("FadeIn")
      CSFacilityBarrackGlobal.EffectNumAnimator:SetTrigger("FadeOut")
    end
    CSFacilityBarrackGlobal.EffectNumCollider.enabled = boolean
    CSFacilityBarrackGlobal.EffectNumGFButton.interactable = boolean
    FacilityBarrackGlobal.SetEffectNumRedPoint()
  end
  
  if FacilityBarrackGlobal.IsEffectNumObjNull() then
    FacilityBarrackGlobal.InitEffectNum(function()
      hideEffectNum()
    end)
    return
  else
    hideEffectNum()
  end
end

function FacilityBarrackGlobal.ActiveEffectNum(boolean)
  if not FacilityBarrackGlobal.IsEffectNumObjNull() then
    setactive(CSFacilityBarrackGlobal.EffectNumObj, boolean)
  end
end

function FacilityBarrackGlobal.SetEffectNum(num)
  if FacilityBarrackGlobal.IsEffectNumObjNull() then
    FacilityBarrackGlobal.InitEffectNum()
  else
    FacilityBarrackGlobal.HideEffectNum(true)
  end
end

FacilityBarrackGlobal.IsCreatingObject = false
FacilityBarrackGlobal.InitFinishCallBacks = {}

function FacilityBarrackGlobal.InitEffectNum(func)
  if FacilityBarrackGlobal.GetIsEffectNumObjLoad() then
    if func then
      func()
    end
    return
  end
  local effectNumObjName = "ChrPowerUpPanelV3_Visual_Mesh"
  local barrackModelCachePoolObj = FacilityBarrackGlobal.GetBarrackModelCachePoolObj()
  if barrackModelCachePoolObj ~= nil then
    if func ~= nil then
      FacilityBarrackGlobal.InitFinishCallBacks[#FacilityBarrackGlobal.InitFinishCallBacks + 1] = func
    end
    if FacilityBarrackGlobal.IsCreatingObject then
      return
    end
    FacilityBarrackGlobal.IsCreatingObject = true
    ResSys:GetUICharacterAsyn(effectNumObjName, function(str, o, userData)
      CSFacilityBarrackGlobal.EffectNumObj = o
      FacilityBarrackGlobal.IsFirstLoadEffect = true
      CSFacilityBarrackGlobal.EffectNumObj.transform:SetParent(barrackModelCachePoolObj.transform)
      local tmpObj = CSFacilityBarrackGlobal.EffectNumObj.transform:Find("GrpEffectNum/Root").gameObject
      CSFacilityBarrackGlobal.EffectNumAnimator = tmpObj:GetComponent(typeof(CS.UnityEngine.Animator))
      CSFacilityBarrackGlobal.EffectNumCollider = tmpObj:GetComponent(typeof(CS.UnityEngine.Collider))
      CSFacilityBarrackGlobal.EffectNumGFButton = tmpObj:GetComponent(typeof(CS.UnityEngine.UI.GFButton))
      FacilityBarrackGlobal.EffectNumRedPoint = tmpObj.transform:Find("RedPoint").gameObject
      FacilityBarrackGlobal.ActiveEffectNum(false)
      FacilityBarrackGlobal.SetIsEffectNumObjLoad(true)
      FacilityBarrackGlobal.IsCreatingObject = false
      for k, v in ipairs(FacilityBarrackGlobal.InitFinishCallBacks) do
        v()
      end
      FacilityBarrackGlobal.InitFinishCallBacks = {}
    end)
  end
end

function FacilityBarrackGlobal.SetEffectNumPosition(offsetY)
  if FacilityBarrackGlobal.IsEffectNumObjNull() then
    FacilityBarrackGlobal.InitEffectNum()
  else
    local tmpPos = CSFacilityBarrackGlobal.EffectNumObj.transform.position
    tmpPos = Vector3(tmpPos.x, offsetY, tmpPos.z)
    CSFacilityBarrackGlobal.EffectNumObj.transform.position = tmpPos
  end
end

function FacilityBarrackGlobal.SetVisualOnClick(func)
  if FacilityBarrackGlobal.IsEffectNumObjNull() then
    FacilityBarrackGlobal.InitEffectNum(function()
      UIUtils.GetButtonListener(CSFacilityBarrackGlobal.EffectNumAnimator.gameObject).onClick = func
    end)
  else
    UIUtils.GetButtonListener(CSFacilityBarrackGlobal.EffectNumAnimator.gameObject).onClick = func
  end
end

function FacilityBarrackGlobal.IsEffectNumObjNull()
  local hasNotObj = CSFacilityBarrackGlobal.EffectNumObj == nil or CS.LuaUtils.IsNullOrDestroyed(CSFacilityBarrackGlobal.EffectNumObj)
  return hasNotObj
end

function FacilityBarrackGlobal.ReleaseEffectNumObj()
  ResourceManager:DestroyInstance(CSFacilityBarrackGlobal.EffectNumObj)
  FacilityBarrackGlobal.IsFirstLoadEffect = false
  FacilityBarrackGlobal.SetIsEffectNumObjLoad(false)
end

FacilityBarrackGlobal.EffectNumRedPoint = nil

function FacilityBarrackGlobal.SetEffectNumRedPoint()
  if FacilityBarrackGlobal.IsEffectNumObjNull() then
    return
  end
  if FacilityBarrackGlobal.EffectNumRedPoint == nil or CS.LuaUtils.IsNullOrDestroyed(FacilityBarrackGlobal.EffectNumRedPoint) then
    return
  end
  if FacilityBarrackGlobal.EffectNumRedPoint ~= nil then
    local showRedPoint = CS.NetCmdBarrackCameraData.Instance:CheckRedPoint()
    local topUI = UISystem:GetTopUI(UIGroupType.Default)
    local boolean1 = topUI ~= nil and topUI.UIDefine.UIType == UIDef.UIChrPowerUpPanel
    local boolean2 = CSFacilityBarrackGlobal.GetCurShowContentType() == CSFacilityBarrackGlobal.ShowContentType.UIChrOverview
    setactive(FacilityBarrackGlobal.EffectNumRedPoint, showRedPoint and boolean1 and boolean2)
  end
end

function FacilityBarrackGlobal.PercentValue(value, decimalNum)
  if decimalNum == nil then
    decimalNum = 1
  end
  return CS.LuaUIUtils.GetPercentValue(value, decimalNum)
end

FacilityBarrackGlobal.GunMaxGrade = 0

function FacilityBarrackGlobal.GetGunMaxGrade()
  if FacilityBarrackGlobal.GunMaxGrade == 0 then
    FacilityBarrackGlobal.GunMaxGrade = TableData.GlobalSystemData.GunMaxGrade
  end
  return FacilityBarrackGlobal.GunMaxGrade
end

FacilityBarrackGlobal.WeaponPartReplaceSlotIndex = 0

function FacilityBarrackGlobal.SetWeaponPartReplaceSlotIndex(value)
  FacilityBarrackGlobal.WeaponPartReplaceSlotIndex = value
end

function FacilityBarrackGlobal.GetWeaponPartReplaceSlotIndex()
  return FacilityBarrackGlobal.WeaponPartReplaceSlotIndex
end
