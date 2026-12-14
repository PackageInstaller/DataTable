local function createDBGTeamCareerItemModel(schoolId, enable)
  local state = {}
  
  state.schoolId = schoolId
  state.enable = enable
  state.config = DT.SchoolConfig[state.schoolId]
  return state
end

local function createDBGTeamCareerItemModelViews(data)
  local views = {}
  
  function views:GetSchoolContentDetail(isPvp)
    local schoolCfg = DT.SchoolConfig[data.schoolId]
    if isPvp then
      local pvpTips = AwakerDataUtils.ResolveSchoolCondText(schoolCfg.PVPSchoolBattleTips)
      if pvpTips then
        return LT.Text(pvpTips)
      end
      return LT.Text(schoolCfg.PVPSchoolBattleTips)
    end
    local tips = AwakerDataUtils.GetSchoolTipsByField(data.schoolId, "Tips")
    if tips then
      return tips
    end
    return AwakerDataUtils.ParseSchoolDescByArgs(LT.Text(schoolCfg.Tips), schoolCfg.StatePara)
  end
  
  function views:GetSchoolContent()
    local schoolCfg = DT.SchoolConfig[data.schoolId]
    return LT.Text(schoolCfg.SchoolTips)
  end
  
  function views:GetSchoolTitle()
    return LT.Text(DT.SchoolConfig[data.schoolId].SchoolTipsName)
  end
  
  return views
end

local function createDBGTeamCareerItemModelActions(data)
  local actions = {}
  return actions
end

local function onSetup(binder, model)
end

local DBGTeamCareerItemModel = Vue.model("DBGTeamCareerItemModel", createDBGTeamCareerItemModel):views(createDBGTeamCareerItemModelViews):actions(createDBGTeamCareerItemModelActions):setup(onSetup)
return DBGTeamCareerItemModel
