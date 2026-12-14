local SummonUiUtils = {}

function SummonUiUtils.RefreshWeaponJumpButtonInfo(view, uiNode, hideDetailBtn, itemTid)
  local ui = UI_Summon_Btn_JumpResource(uiNode)
  view:SetActive(ui.Image_Icon, not hideDetailBtn)
  local itemCfg = DT.Item[itemTid]
  view:SetActive(ui.Text_Name, true)
  view.binder:SetText(ui.Text_Name, itemCfg.Name)
  view:SetActive(ui.Image_Positioning, true)
  view:SetImage(ui.Image_Positioning, CommonDefine.ItemCommonIcon.Weapon)
  local qualityIcon = CommonDefine.AwakerQualityIcon[itemCfg.Quality]
  if qualityIcon then
    ui.Image_SSR:SetActive(true)
  else
    ui.Image_SSR:SetActive(false)
  end
  view:SetActive(ui.Image_Up, false)
  view:SetActive(ui.Image_Bg, true)
  view:AddButtonClickListener(ui.uiNode, function()
    if not hideDetailBtn then
      ItemDataUtils.ShowItemDetailTips(view.binder, ui.uiNode, nil, itemTid)
    end
  end)
end

function SummonUiUtils.RefreshAwakerJumpButtonInfo(view, uiNode, hideDetailBtn, awakerTid)
  local ui = UI_Summon_Btn_JumpResource(uiNode)
  view:SetActive(ui.Image_Icon, not hideDetailBtn)
  view:SetActive(ui.Image_Bg, true)
  local awakerCfg = DT.AwakerConfig[awakerTid]
  view:SetActive(ui.Text_Name, true)
  view:SetText(ui.Text_Name, awakerCfg.Name)
  local schoolCfg = DT.SchoolConfig[awakerCfg.School]
  view:SetActive(ui.Image_Positioning, true)
  view:SetImage(ui.Image_Positioning, schoolCfg.Icon)
  local qualityIcon = CommonDefine.AwakerQualityIcon[awakerCfg.Quality]
  if qualityIcon then
    ui.Image_SSR:SetActive(true)
  else
    ui.Image_SSR:SetActive(false)
  end
  ui.Image_Up:SetActive(false)
  view:AddButtonClickListener(ui.uiNode, function()
    if not hideDetailBtn then
      local function panelOpenFunc()
        local awakerBasePanelData = {}
        
        awakerBasePanelData.jumpPage = CommonDefine.AwakerPage.Detail
        awakerBasePanelData.specialAwakerList = {
          AwakerDataUtils.GetAwakerData(awakerTid)
        }
        UIManager.Instance:Reopen(Urls.AwakerBasePanel, awakerBasePanelData)
      end
      
      FuncJumpManager.JumpToFuncPanel(nil, panelOpenFunc)
    end
  end)
end

function SummonUiUtils.ShowAwakerDetail(awakerTid)
  local function panelOpenFunc()
    local awakerBasePanelData = {}
    
    awakerBasePanelData.jumpPage = CommonDefine.AwakerPage.Detail
    awakerBasePanelData.specialAwakerList = {
      AwakerDataUtils.GetAwakerData(awakerTid)
    }
    UIManager.Instance:Reopen(Urls.AwakerBasePanel, awakerBasePanelData)
  end
  
  FuncJumpManager.JumpToFuncPanel(nil, panelOpenFunc)
end

function SummonUiUtils.RefreshAdditionalReward(view, textComp, imageComp, tid, num)
  view:SetText(textComp, LT.Text(num))
  view:SetImage(imageComp, ItemDataUtils.GetItemIcon(tid))
end

function SummonUiUtils.ShowAwakerDetailByItemTid(itemTid)
  local awakerTid = ItemDataUtils.GetAwakerTidByItemTid(itemTid)
  if not awakerTid then
    return
  end
  SummonUiUtils.ShowAwakerDetail(awakerTid)
end

local School2WordEffect = {
  [CommonDefine.AwakerSchool.Aequor] = "SummonOrange",
  [CommonDefine.AwakerSchool.Caro] = "SummonRed",
  [CommonDefine.AwakerSchool.Dimension] = "SummonPurple",
  [CommonDefine.AwakerSchool.NewAequor] = "SummonBlue"
}

function SummonUiUtils.GetSummonColorBySchool(school)
  return School2WordEffect[school] or "SummonOrange"
end

SummonUiUtils.isQuickSummon = false

function SummonUiUtils.IsShowQuickSummonItem(itemData)
  if not itemData or not itemData.tid then
    return false
  end
  return DT.Item[itemData.tid].Quality == CommonDefine.CommonQuality.Orange
end

return SummonUiUtils
