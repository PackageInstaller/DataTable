local L0_1, L1_1, L2_1, L3_1, L4_1, L5_1, L6_1, L7_1, L8_1, L9_1, L10_1
L0_1 = System
L0_1 = L0_1.NewClass
L1_1 = "TrinketFilterView"
L2_1 = BaseView
L0_1, L1_1 = L0_1(L1_1, L2_1)
L2_1 = _ENV
L3_1 = "UI_Alchemy_Popup_ResolveMaterials_Sift2_OptimizedResource"
L2_1 = L2_1[L3_1]
L0_1.uiResCls = L2_1
L2_1 = CommonDefine
L2_1 = L2_1.TrinketFilterState
L3_1 = 100
L4_1 = 101
L5_1 = 102
L6_1 = 103
L7_1 = {}
L7_1.SuitTitle = 1
L7_1.Suit = 2
L7_1.PartTitle = 3
L7_1.Part = 4
L7_1.MainAttrTitle = 5
L7_1.MainAttr = 6
L7_1.SubAttrTitle = 7
L7_1.SubAttr = 8
L8_1 = {}
L9_1 = L7_1.SuitTitle
L10_1 = {}
L10_1.tag = L4_1
L10_1.go = "Group_Sift_Title1"
L8_1[L9_1] = L10_1
L9_1 = L7_1.Suit
L10_1 = {}
L10_1.tag = L6_1
L10_1.go = "UI_Alchemy_Popup_ResolveMaterials_Iten1"
L8_1[L9_1] = L10_1
L9_1 = L7_1.PartTitle
L10_1 = {}
L10_1.tag = L4_1
L10_1.go = "Group_Sift_Title1"
L8_1[L9_1] = L10_1
L9_1 = L7_1.Part
L10_1 = {}
L10_1.tag = L5_1
L10_1.go = "Group_Btn"
L8_1[L9_1] = L10_1
L9_1 = L7_1.MainAttrTitle
L10_1 = {}
L10_1.tag = L4_1
L10_1.go = "Group_Sift_Title1"
L8_1[L9_1] = L10_1
L9_1 = L7_1.MainAttr
L10_1 = {}
L10_1.tag = L3_1
L10_1.go = "Group_Attrs"
L8_1[L9_1] = L10_1
L9_1 = L7_1.SubAttrTitle
L10_1 = {}
L10_1.tag = L4_1
L10_1.go = "Group_Sift_Title1"
L8_1[L9_1] = L10_1
L9_1 = L7_1.SubAttr
L10_1 = {}
L10_1.tag = L3_1
L10_1.go = "Group_Attrs"
L8_1[L9_1] = L10_1

function L9_1(A0_2, A1_2, A2_2, A3_2)
  local L4_2, L5_2
  L4_2 = Super.ctor
  L5_2 = A0_2
  L4_2(L5_2)
  A0_2.trinketFilterModel = A1_2
  L4_2 = A1_2.filterSuitsMap
  A0_2.filterSuitsMap = L4_2
  L4_2 = A1_2.filterParts
  A0_2.filterParts = L4_2
  L4_2 = A1_2.filterMainAttrs
  A0_2.filterMainAttrs = L4_2
  L4_2 = A1_2.filterSubAttrs
  A0_2.filterSubAttrs = L4_2
  A0_2.position = A2_2
  L4_2 = A1_2.lockTrinketPos
  A0_2.selectPos = L4_2
  A0_2.closeFunc = A3_2
  L4_2 = table
  L4_2 = L4_2.clone
  L5_2 = A0_2.filterSuitsMap
  L4_2 = L4_2(L5_2)
  A0_2.saveSuitsStatus = L4_2
  L4_2 = table
  L4_2 = L4_2.clone
  L5_2 = A0_2.filterParts
  L4_2 = L4_2(L5_2)
  A0_2.savePartsStatus = L4_2
  L4_2 = table
  L4_2 = L4_2.clone
  L5_2 = A0_2.filterMainAttrs
  L4_2 = L4_2(L5_2)
  A0_2.saveMainAttrsStatus = L4_2
  L4_2 = table
  L4_2 = L4_2.clone
  L5_2 = A0_2.filterSubAttrs
  L4_2 = L4_2(L5_2)
  A0_2.saveSubAttrsStatus = L4_2
end

L0_1.ctor = L9_1

function L9_1(A0_2)
  local L1_2
end

L0_1.RegisterNotifications = L9_1

function L9_1(A0_2)
  local L1_2, L2_2, L3_2, L4_2
  L2_2 = A0_2
  L1_2 = A0_2._RegisterBagTableviewEvents
  L1_2(L2_2)
  L2_2 = A0_2
  L1_2 = A0_2.AddButtonClickListener
  L3_2 = A0_2.ui
  L3_2 = L3_2.Btn_Reset
  
  function L4_2()
    local L0_3, L1_3
    L0_3 = self.trinketFilterModel
    L1_3 = L0_3
    L0_3 = L0_3.ResetFilters
    L0_3(L1_3)
    L0_3 = self
    L1_3 = L0_3
    L0_3 = L0_3.RefreshFiltersView
    L0_3(L1_3)
  end
  
  L1_2(L2_2, L3_2, L4_2)
  L2_2 = A0_2
  L1_2 = A0_2.AddButtonClickListener
  L3_2 = A0_2.ui
  L3_2 = L3_2.Btn_Confirm
  
  function L4_2()
    local L0_3, L1_3
    L0_3 = self
    L1_3 = L0_3
    L0_3 = L0_3.OnClickClose
    L0_3(L1_3)
  end
  
  L1_2(L2_2, L3_2, L4_2)
  L2_2 = A0_2
  L1_2 = A0_2.AddButtonClickListener
  L3_2 = A0_2.ui
  L3_2 = L3_2.ClickMask
  
  function L4_2()
    local L0_3, L1_3
    L0_3 = self
    L1_3 = L0_3
    L0_3 = L0_3.OnClickClose
    L0_3(L1_3)
  end
  
  L1_2(L2_2, L3_2, L4_2)
end

L0_1.RegisterEvents = L9_1

function L9_1(A0_2)
  local L1_2, L2_2, L3_2, L4_2, L5_2, L6_2
  L2_2 = A0_2
  L1_2 = A0_2.CreateTableview
  L3_2 = A0_2.ui
  L3_2 = L3_2.ScrollView_List
  
  function L4_2()
    local L0_3, L1_3
    L0_3 = self.filterViewsData
    L0_3 = #L0_3
    return L0_3
  end
  
  function L5_2(A0_3, A1_3)
    local L2_3, L3_3, L4_3, L5_3, L6_3, L7_3
    L2_3 = self.filterViewsData
    L2_3 = L2_3[A1_3]
    L3_3 = self
    L4_3 = L3_3
    L3_3 = L3_3._DequeCellByCellCfg
    L5_3 = A0_3
    L6_3 = L2_3
    L3_3 = L3_3(L4_3, L5_3, L6_3)
    L4_3 = L2_3.tableCellType
    L5_3 = TableCellType.SuitTitle
    if L4_3 == L5_3 then
      L4_3 = self
      L5_3 = L4_3
      L4_3 = L4_3._FillSuitTitleCell
      L6_3 = L3_3
      L7_3 = L2_3
      L4_3(L5_3, L6_3, L7_3)
    else
      L4_3 = L2_3.tableCellType
      L5_3 = TableCellType.Suit
      if L4_3 == L5_3 then
        L4_3 = self
        L5_3 = L4_3
        L4_3 = L4_3._FillSuitCell
        L6_3 = L3_3
        L7_3 = L2_3
        L4_3(L5_3, L6_3, L7_3)
      else
        L4_3 = L2_3.tableCellType
        L5_3 = TableCellType.PartTitle
        if L4_3 == L5_3 then
          L4_3 = self
          L5_3 = L4_3
          L4_3 = L4_3._FillPartTitleCell
          L6_3 = L3_3
          L7_3 = L2_3
          L4_3(L5_3, L6_3, L7_3)
        else
          L4_3 = L2_3.tableCellType
          L5_3 = TableCellType.Part
          if L4_3 == L5_3 then
            L4_3 = self
            L5_3 = L4_3
            L4_3 = L4_3._FillPartCell
            L6_3 = L3_3
            L7_3 = L2_3
            L4_3(L5_3, L6_3, L7_3)
          else
            L4_3 = L2_3.tableCellType
            L5_3 = TableCellType.MainAttrTitle
            if L4_3 == L5_3 then
              L4_3 = self
              L5_3 = L4_3
              L4_3 = L4_3._FillMainAttrTitleCell
              L6_3 = L3_3
              L7_3 = L2_3
              L4_3(L5_3, L6_3, L7_3)
            else
              L4_3 = L2_3.tableCellType
              L5_3 = TableCellType.MainAttr
              if L4_3 == L5_3 then
                L4_3 = self
                L5_3 = L4_3
                L4_3 = L4_3._FillMainAttrCell
                L6_3 = L3_3
                L7_3 = L2_3
                L4_3(L5_3, L6_3, L7_3)
              else
                L4_3 = L2_3.tableCellType
                L5_3 = TableCellType.SubAttrTitle
                if L4_3 == L5_3 then
                  L4_3 = self
                  L5_3 = L4_3
                  L4_3 = L4_3._FillSubAttrTitleCell
                  L6_3 = L3_3
                  L7_3 = L2_3
                  L4_3(L5_3, L6_3, L7_3)
                else
                  L4_3 = L2_3.tableCellType
                  L5_3 = TableCellType.SubAttr
                  if L4_3 == L5_3 then
                    L4_3 = self
                    L5_3 = L4_3
                    L4_3 = L4_3._FillSubAttrCell
                    L6_3 = L3_3
                    L7_3 = L2_3
                    L4_3(L5_3, L6_3, L7_3)
                  end
                end
              end
            end
          end
        end
      end
    end
    return L3_3
  end
  
  function L6_2()
    local L0_3, L1_3
    L0_3 = 810
    L1_3 = 62
    return L0_3, L1_3
  end
  
  L1_2 = L1_2(L2_2, L3_2, L4_2, L5_2, L6_2)
  A0_2.tableview = L1_2
end

L0_1._RegisterBagTableviewEvents = L9_1

function L9_1(A0_2)
  local L1_2, L2_2
  L1_2 = Super.OnEnterView
  L2_2 = A0_2
  L1_2(L2_2)
  L2_2 = A0_2
  L1_2 = A0_2.RefreshFiltersView
  L1_2(L2_2)
  L1_2 = A0_2.ui
  L1_2 = L1_2.uiNode
  L1_2 = L1_2.transform
  L2_2 = A0_2.position
  L1_2.position = L2_2
end

L0_1.OnEnterView = L9_1

function L9_1(A0_2)
  local L1_2, L2_2
  L1_2 = Super.OnExitView
  L2_2 = A0_2
  L1_2(L2_2)
end

L0_1.OnExitView = L9_1

function L9_1(A0_2)
  local L1_2, L2_2
  L1_2 = A0_2.ui
  if L1_2 then
    L1_2 = A0_2.ui
    L1_2 = L1_2.uiNode
    if L1_2 then
      L1_2 = A0_2.ui
      L1_2 = L1_2.uiNode
      L1_2 = L1_2.transform
      L2_2 = A0_2.position
      L1_2.position = L2_2
    end
  end
end

L0_1.AfterSetRenderTrue = L9_1

function L9_1(A0_2)
  local L1_2, L2_2, L3_2
  L1_2 = AwakerTrinketDataUtils
  L1_2 = L1_2.GetRecommendAttrTidMap
  L3_2 = A0_2
  L2_2 = A0_2._GetFilterAwakerTid
  L2_2, L3_2 = L2_2(L3_2)
  L1_2 = L1_2(L2_2, L3_2)
  A0_2._recAttrMap = L1_2
  L2_2 = A0_2
  L1_2 = A0_2._GenerateViewData
  L1_2(L2_2)
  L1_2 = A0_2.tableview
  L2_2 = L1_2
  L1_2 = L1_2.ReloadData
  L1_2(L2_2)
end

L0_1.RefreshFiltersView = L9_1

function L9_1(A0_2)
  local L1_2, L2_2, L3_2, L4_2, L5_2, L6_2, L7_2, L8_2, L9_2, L10_2, L11_2, L12_2, L13_2
  L1_2 = {}
  A0_2.filterViewsData = L1_2
  L2_2 = A0_2
  L1_2 = A0_2._KeysToArray
  L3_2 = A0_2.filterSuitsMap
  L1_2 = L1_2(L2_2, L3_2)
  L3_2 = A0_2
  L2_2 = A0_2._KeysToArray
  L4_2 = A0_2.filterMainAttrs
  L2_2 = L2_2(L3_2, L4_2)
  L4_2 = A0_2
  L3_2 = A0_2._SubAttrKeysToArray
  L5_2 = A0_2.filterSubAttrs
  L3_2 = L3_2(L4_2, L5_2)
  if not L1_2 then
    L4_2 = {}
    L1_2 = L4_2
  end
  L4_2 = table
  L4_2 = L4_2.insert
  L5_2 = A0_2.filterViewsData
  L6_2 = {}
  L7_2 = TableCellType.SuitTitle
  L6_2.tableCellType = L7_2
  L4_2(L5_2, L6_2)
  L4_2 = 1
  L5_2 = #L1_2
  L6_2 = 1
  for L7_2 = L4_2, L5_2, L6_2 do
    L8_2 = table
    L8_2 = L8_2.insert
    L9_2 = A0_2.filterViewsData
    L10_2 = {}
    L11_2 = TableCellType.Suit
    L10_2.tableCellType = L11_2
    L11_2 = L1_2[L7_2]
    L10_2.suitId = L11_2
    L8_2(L9_2, L10_2)
  end
  L4_2 = A0_2.selectPos
  if 0 == L4_2 then
    L4_2 = table
    L4_2 = L4_2.insert
    L5_2 = A0_2.filterViewsData
    L6_2 = {}
    L7_2 = TableCellType.PartTitle
    L6_2.tableCellType = L7_2
    L4_2(L5_2, L6_2)
    L4_2 = table
    L4_2 = L4_2.insert
    L5_2 = A0_2.filterViewsData
    L6_2 = {}
    L7_2 = TableCellType.Part
    L6_2.tableCellType = L7_2
    L7_2 = A0_2.filterParts
    L6_2.parts = L7_2
    L4_2(L5_2, L6_2)
  end
  L4_2 = table
  L4_2 = L4_2.insert
  L5_2 = A0_2.filterViewsData
  L6_2 = {}
  L7_2 = TableCellType.MainAttrTitle
  L6_2.tableCellType = L7_2
  L4_2(L5_2, L6_2)
  L4_2 = 1
  L5_2 = #L2_2
  L6_2 = 2
  for L7_2 = L4_2, L5_2, L6_2 do
    L8_2 = table
    L8_2 = L8_2.insert
    L9_2 = A0_2.filterViewsData
    L10_2 = {}
    L11_2 = TableCellType.MainAttr
    L10_2.tableCellType = L11_2
    L11_2 = {}
    L12_2 = L2_2[L7_2]
    L13_2 = L7_2 + 1
    L13_2 = L2_2[L13_2]
    L11_2[1] = L12_2
    L11_2[2] = L13_2
    L10_2.attrIds = L11_2
    L8_2(L9_2, L10_2)
  end
  L4_2 = table
  L4_2 = L4_2.insert
  L5_2 = A0_2.filterViewsData
  L6_2 = {}
  L7_2 = TableCellType.SubAttrTitle
  L6_2.tableCellType = L7_2
  L4_2(L5_2, L6_2)
  L4_2 = 1
  L5_2 = #L3_2
  L6_2 = 2
  for L7_2 = L4_2, L5_2, L6_2 do
    L8_2 = table
    L8_2 = L8_2.insert
    L9_2 = A0_2.filterViewsData
    L10_2 = {}
    L11_2 = TableCellType.SubAttr
    L10_2.tableCellType = L11_2
    L11_2 = {}
    L12_2 = L3_2[L7_2]
    L13_2 = L7_2 + 1
    L13_2 = L3_2[L13_2]
    L11_2[1] = L12_2
    L11_2[2] = L13_2
    L10_2.attrIds = L11_2
    L8_2(L9_2, L10_2)
  end
end

L0_1._GenerateViewData = L9_1

function L9_1(A0_2, A1_2, A2_2)
  local L3_2, L4_2, L5_2, L6_2, L7_2, L8_2
  L4_2 = A2_2.tableCellType
  L3_2 = CellsGameObject
  L3_2 = L3_2[L4_2]
  L5_2 = A1_2
  L4_2 = A1_2.DequeueCellByTag
  L6_2 = L3_2.tag
  L4_2 = L4_2(L5_2, L6_2)
  if not L4_2 then
    L6_2 = A1_2
    L5_2 = A1_2.AddChild
    L7_2 = A0_2.ui
    L8_2 = L3_2.go
    L7_2 = L7_2[L8_2]
    L5_2 = L5_2(L6_2, L7_2)
    L4_2 = L5_2
    L5_2 = L3_2.tag
    L4_2.tag = L5_2
  end
  return L4_2
end

L0_1._DequeCellByCellCfg = L9_1

function L9_1(A0_2, A1_2, A2_2)
  local L3_2, L4_2, L5_2, L6_2, L7_2, L8_2
  L3_2 = _ENV
  L4_2 = "UI_Alchemy_Popup_ResolveMaterials_SiftTitleResource"
  L3_2 = L3_2[L4_2]
  L4_2 = A1_2.gameObject
  L3_2 = L3_2(L4_2)
  L5_2 = A0_2
  L4_2 = A0_2.SetText
  L6_2 = L3_2.Text_SiftTitle
  L7_2 = LT
  L7_2 = L7_2.Text
  L8_2 = "TrinketFilterSuitTitle"
  L7_2, L8_2 = L7_2(L8_2)
  L4_2(L5_2, L6_2, L7_2, L8_2)
  L4_2 = L3_2.UI_Common_Btn_Type_1
  L5_2 = L4_2
  L4_2 = L4_2.SetActive
  L6_2 = true
  L4_2(L5_2, L6_2)
  L5_2 = A0_2
  L4_2 = A0_2.AddButtonClickListener
  L6_2 = L3_2.UI_Common_Btn_Type_1
  
  function L7_2()
    local L0_3, L1_3, L2_3, L3_3, L4_3, L5_3, L6_3, L7_3, L8_3
    L0_3 = UIManager
    L0_3 = L0_3.Instance
    L1_3 = L0_3
    L0_3 = L0_3.Reopen
    L2_3 = Urls
    L2_3 = L2_3.TrinketFilterSiutPanel
    L3_3 = self.trinketFilterModel
    L4_3 = L3_3
    L3_3 = L3_3.GetAllSuitIds
    L3_3 = L3_3(L4_3)
    L4_3 = self.filterSuitsMap
    
    function L5_3(A0_4)
      local L1_4, L2_4, L3_4
      L1_4 = self.trinketFilterModel
      L2_4 = L1_4
      L1_4 = L1_4.SetSuitsFilter
      L3_4 = A0_4
      L1_4(L2_4, L3_4)
      L1_4 = self
      L2_4 = L1_4
      L1_4 = L1_4.RefreshFiltersView
      L1_4(L2_4)
    end
    
    L6_3 = self.trinketFilterModel
    L7_3 = self
    L8_3 = L7_3
    L7_3 = L7_3._GetFilterAwakerTid
    L7_3, L8_3 = L7_3(L8_3)
    L0_3(L1_3, L2_3, L3_3, L4_3, L5_3, L6_3, L7_3, L8_3)
  end
  
  L4_2(L5_2, L6_2, L7_2)
end

L0_1._FillSuitTitleCell = L9_1

function L9_1(A0_2, A1_2, A2_2)
  local L3_2, L4_2, L5_2, L6_2, L7_2, L8_2, L9_2
  L3_2 = _ENV
  L4_2 = "UI_Alchemy_Popup_ResolveMaterials_Iten1Resource"
  L3_2 = L3_2[L4_2]
  L4_2 = A1_2.gameObject
  L3_2 = L3_2(L4_2)
  L4_2 = A0_2.binder
  L5_2 = L4_2
  L4_2 = L4_2.SetImage
  L6_2 = L3_2.Image_JewelryIcon
  L7_2 = AwakerTrinketDataUtils
  L7_2 = L7_2.GetSuitIcon
  L8_2 = A2_2.suitId
  L7_2, L8_2, L9_2 = L7_2(L8_2)
  L4_2(L5_2, L6_2, L7_2, L8_2, L9_2)
  L5_2 = A0_2
  L4_2 = A0_2.SetText
  L6_2 = L3_2.Text_JewelryName
  L7_2 = AwakerTrinketDataUtils
  L7_2 = L7_2.GetSuitName
  L8_2 = A2_2.suitId
  L7_2, L8_2, L9_2 = L7_2(L8_2)
  L4_2(L5_2, L6_2, L7_2, L8_2, L9_2)
  L5_2 = A0_2
  L4_2 = A0_2.SetText
  L6_2 = L3_2.Text_JewelryNum
  L7_2 = A0_2.trinketFilterModel
  L8_2 = L7_2
  L7_2 = L7_2.GetVisibleSuitItemNum
  L9_2 = A2_2.suitId
  L7_2, L8_2, L9_2 = L7_2(L8_2, L9_2)
  L4_2(L5_2, L6_2, L7_2, L8_2, L9_2)
  L5_2 = A0_2
  L4_2 = A0_2.AddButtonClickListener
  L6_2 = L3_2.Btn_Close
  
  function L7_2()
    local L0_3, L1_3, L2_3
    L0_3 = self.trinketFilterModel
    L1_3 = L0_3
    L0_3 = L0_3.CancelSuit
    L2_3 = cellCfg.suitId
    L0_3(L1_3, L2_3)
    L0_3 = self
    L1_3 = L0_3
    L0_3 = L0_3.RefreshFiltersView
    L0_3(L1_3)
  end
  
  L4_2(L5_2, L6_2, L7_2)
end

L0_1._FillSuitCell = L9_1

function L9_1(A0_2, A1_2, A2_2)
  local L3_2, L4_2, L5_2, L6_2, L7_2, L8_2
  L3_2 = _ENV
  L4_2 = "UI_Alchemy_Popup_ResolveMaterials_SiftTitleResource"
  L3_2 = L3_2[L4_2]
  L4_2 = A1_2.gameObject
  L3_2 = L3_2(L4_2)
  L5_2 = A0_2
  L4_2 = A0_2.SetText
  L6_2 = L3_2.Text_SiftTitle
  L7_2 = LT
  L7_2 = L7_2.Text
  L8_2 = "TrinketFilterPartTitle"
  L7_2, L8_2 = L7_2(L8_2)
  L4_2(L5_2, L6_2, L7_2, L8_2)
  L4_2 = L3_2.UI_Common_Btn_Type_1
  L5_2 = L4_2
  L4_2 = L4_2.SetActive
  L6_2 = false
  L4_2(L5_2, L6_2)
end

L0_1._FillPartTitleCell = L9_1

function L9_1(A0_2, A1_2, A2_2)
  local L3_2, L4_2, L5_2, L6_2, L7_2, L8_2, L9_2, L10_2, L11_2, L12_2, L13_2
  L3_2 = A1_2.transform
  L4_2 = L3_2
  L3_2 = L3_2.Find
  L5_2 = "Group_Btn"
  L3_2 = L3_2(L4_2, L5_2)
  L4_2 = 1
  L5_2 = CommonDefine
  L5_2 = L5_2.MaxEquipTrinketsNum
  L6_2 = 1
  for L7_2 = L4_2, L5_2, L6_2 do
    L9_2 = L3_2
    L8_2 = L3_2.Find
    L10_2 = "Btn_Type_"
    L11_2 = L7_2
    L10_2 = L10_2 .. L11_2
    L8_2 = L8_2(L9_2, L10_2)
    if not L8_2 then
      break
    end
    L10_2 = A0_2
    L9_2 = A0_2.AddButtonClickListener
    L11_2 = L8_2.gameObject
    
    function L12_2()
      local L0_3, L1_3, L2_3, L3_3
      L0_3 = cellCfg.parts
      L1_3 = i
      L0_3 = L0_3[L1_3]
      L1_3 = TrinketFilterState.FilterInclude
      if L0_3 ~= L1_3 then
        L0_3 = self.trinketFilterModel
        L1_3 = L0_3
        L0_3 = L0_3.SetPartFilter
        L2_3 = i
        L3_3 = TrinketFilterState.FilterInclude
        L0_3(L1_3, L2_3, L3_3)
      else
        L0_3 = self.trinketFilterModel
        L1_3 = L0_3
        L0_3 = L0_3.SetPartFilter
        L2_3 = i
        L3_3 = TrinketFilterState.FilterExclude
        L0_3(L1_3, L2_3, L3_3)
      end
      L0_3 = self.tableview
      L1_3 = L0_3
      L0_3 = L0_3.Refresh
      L0_3(L1_3)
    end
    
    L9_2(L10_2, L11_2, L12_2)
    L9_2 = CommonDefine
    L9_2 = L9_2.BtnType
    L9_2 = L9_2.Normal
    L10_2 = A2_2.parts
    L10_2 = L10_2[L7_2]
    L11_2 = TrinketFilterState.FilterInclude
    if L10_2 == L11_2 then
      L10_2 = CommonDefine
      L10_2 = L10_2.BtnType
      L9_2 = L10_2.High
    end
    L11_2 = A0_2
    L10_2 = A0_2.SetButtonState
    L12_2 = L8_2.gameObject
    L13_2 = L9_2
    L10_2(L11_2, L12_2, L13_2)
  end
end

L0_1._FillPartCell = L9_1

function L9_1(A0_2)
  local L1_2, L2_2
  L1_2 = A0_2.trinketFilterModel
  L1_2 = L1_2.GetCurAwakerTid
  if L1_2 then
    L1_2 = A0_2.trinketFilterModel
    L2_2 = L1_2
    L1_2 = L1_2.GetCurAwakerTid
    L1_2 = L1_2(L2_2)
    if not L1_2 then
      L1_2 = 0
    end
    return L1_2
  end
  L1_2 = 0
  return L1_2
end

L0_1._GetFilterAwakerTid = L9_1

function L9_1(A0_2, A1_2, A2_2)
  local L3_2, L4_2, L5_2, L6_2, L7_2, L8_2
  L3_2 = _ENV
  L4_2 = "UI_Alchemy_Popup_ResolveMaterials_SiftTitleResource"
  L3_2 = L3_2[L4_2]
  L4_2 = A1_2.gameObject
  L3_2 = L3_2(L4_2)
  L5_2 = A0_2
  L4_2 = A0_2.SetText
  L6_2 = L3_2.Text_SiftTitle
  L7_2 = LT
  L7_2 = L7_2.Text
  L8_2 = "TrinketFilterMainAttrTitle"
  L7_2, L8_2 = L7_2(L8_2)
  L4_2(L5_2, L6_2, L7_2, L8_2)
  L4_2 = L3_2.UI_Common_Btn_Type_1
  L5_2 = L4_2
  L4_2 = L4_2.SetActive
  L6_2 = true
  L4_2(L5_2, L6_2)
  L5_2 = A0_2
  L4_2 = A0_2.AddButtonClickListener
  L6_2 = L3_2.UI_Common_Btn_Type_1
  
  function L7_2()
    local L0_3, L1_3, L2_3, L3_3, L4_3, L5_3, L6_3
    L0_3 = UIManager
    L0_3 = L0_3.Instance
    L1_3 = L0_3
    L0_3 = L0_3.Reopen
    L2_3 = Urls
    L2_3 = L2_3.TrinketFilterMainAttrsPanel
    L3_3 = self.filterMainAttrs
    
    function L4_3(A0_4)
      local L1_4, L2_4, L3_4
      L1_4 = self.trinketFilterModel
      L2_4 = L1_4
      L1_4 = L1_4.SetMainAttrsFilter
      L3_4 = A0_4
      L1_4(L2_4, L3_4)
      L1_4 = self
      L2_4 = L1_4
      L1_4 = L1_4.RefreshFiltersView
      L1_4(L2_4)
    end
    
    L5_3 = self
    L6_3 = L5_3
    L5_3 = L5_3._GetFilterAwakerTid
    L5_3, L6_3 = L5_3(L6_3)
    L0_3(L1_3, L2_3, L3_3, L4_3, L5_3, L6_3)
  end
  
  L4_2(L5_2, L6_2, L7_2)
end

L0_1._FillMainAttrTitleCell = L9_1

function L9_1(A0_2, A1_2, A2_2)
  local L3_2, L4_2, L5_2, L6_2, L7_2, L8_2, L9_2, L10_2, L11_2, L12_2, L13_2, L14_2, L15_2
  L3_2 = A2_2.attrIds
  L4_2 = 1
  L5_2 = 2
  L6_2 = 1
  for L7_2 = L4_2, L5_2, L6_2 do
    L8_2 = A1_2.transform
    L9_2 = L8_2
    L8_2 = L8_2.GetChild
    L10_2 = L7_2 - 1
    L8_2 = L8_2(L9_2, L10_2)
    L8_2 = L8_2.gameObject
    L10_2 = L8_2
    L9_2 = L8_2.SetActive
    L11_2 = L3_2[L7_2]
    L11_2 = nil ~= L11_2
    L9_2(L10_2, L11_2)
    L9_2 = L3_2[L7_2]
    if L9_2 then
      L9_2 = _ENV
      L10_2 = "UI_Alchemy_Popup_ResolveMaterials_Iten2Resource"
      L9_2 = L9_2[L10_2]
      L10_2 = L8_2
      L9_2 = L9_2(L10_2)
      L11_2 = A0_2
      L10_2 = A0_2._FillAttrItem
      L12_2 = L9_2
      L13_2 = L8_2
      L14_2 = L3_2[L7_2]
      
      function L15_2()
        local L0_3, L1_3, L2_3, L3_3
        L0_3 = self.trinketFilterModel
        L1_3 = L0_3
        L0_3 = L0_3.CancelMainAttr
        L3_3 = i
        L2_3 = attrIds
        L2_3 = L2_3[L3_3]
        L0_3(L1_3, L2_3)
        L0_3 = self
        L1_3 = L0_3
        L0_3 = L0_3.RefreshFiltersView
        L0_3(L1_3)
      end
      
      L10_2(L11_2, L12_2, L13_2, L14_2, L15_2)
      L11_2 = A0_2
      L10_2 = A0_2.SetText
      L12_2 = L9_2.TextState
      L13_2 = ""
      L10_2(L11_2, L12_2, L13_2)
    end
  end
end

L0_1._FillMainAttrCell = L9_1

function L9_1(A0_2, A1_2, A2_2)
  local L3_2, L4_2, L5_2, L6_2, L7_2, L8_2
  L3_2 = _ENV
  L4_2 = "UI_Alchemy_Popup_ResolveMaterials_SiftTitleResource"
  L3_2 = L3_2[L4_2]
  L4_2 = A1_2.gameObject
  L3_2 = L3_2(L4_2)
  L5_2 = A0_2
  L4_2 = A0_2.SetText
  L6_2 = L3_2.Text_SiftTitle
  L7_2 = LT
  L7_2 = L7_2.Text
  L8_2 = "TrinketFilterSubAttrTitle"
  L7_2, L8_2 = L7_2(L8_2)
  L4_2(L5_2, L6_2, L7_2, L8_2)
  L4_2 = L3_2.UI_Common_Btn_Type_1
  L5_2 = L4_2
  L4_2 = L4_2.SetActive
  L6_2 = true
  L4_2(L5_2, L6_2)
  L5_2 = A0_2
  L4_2 = A0_2.AddButtonClickListener
  L6_2 = L3_2.UI_Common_Btn_Type_1
  
  function L7_2()
    local L0_3, L1_3, L2_3, L3_3, L4_3, L5_3, L6_3
    L0_3 = UIManager
    L0_3 = L0_3.Instance
    L1_3 = L0_3
    L0_3 = L0_3.Reopen
    L2_3 = Urls
    L2_3 = L2_3.TrinketFilterSubAttrsPanel
    L3_3 = self.filterSubAttrs
    
    function L4_3(A0_4)
      local L1_4, L2_4, L3_4
      L1_4 = self.trinketFilterModel
      L2_4 = L1_4
      L1_4 = L1_4.SetSubAttrsFilter
      L3_4 = A0_4
      L1_4(L2_4, L3_4)
      L1_4 = self
      L2_4 = L1_4
      L1_4 = L1_4.RefreshFiltersView
      L1_4(L2_4)
    end
    
    L5_3 = self
    L6_3 = L5_3
    L5_3 = L5_3._GetFilterAwakerTid
    L5_3, L6_3 = L5_3(L6_3)
    L0_3(L1_3, L2_3, L3_3, L4_3, L5_3, L6_3)
  end
  
  L4_2(L5_2, L6_2, L7_2)
end

L0_1._FillSubAttrTitleCell = L9_1

function L9_1(A0_2, A1_2, A2_2)
  local L3_2, L4_2, L5_2, L6_2, L7_2, L8_2, L9_2, L10_2, L11_2, L12_2, L13_2, L14_2, L15_2
  L3_2 = A2_2.attrIds
  L4_2 = 1
  L5_2 = 2
  L6_2 = 1
  for L7_2 = L4_2, L5_2, L6_2 do
    L8_2 = A1_2.transform
    L9_2 = L8_2
    L8_2 = L8_2.GetChild
    L10_2 = L7_2 - 1
    L8_2 = L8_2(L9_2, L10_2)
    L8_2 = L8_2.gameObject
    L10_2 = L8_2
    L9_2 = L8_2.SetActive
    L11_2 = L3_2[L7_2]
    L11_2 = nil ~= L11_2
    L9_2(L10_2, L11_2)
    L9_2 = L3_2[L7_2]
    if L9_2 then
      L9_2 = _ENV
      L10_2 = "UI_Alchemy_Popup_ResolveMaterials_Iten2Resource"
      L9_2 = L9_2[L10_2]
      L10_2 = L8_2
      L9_2 = L9_2(L10_2)
      L11_2 = A0_2
      L10_2 = A0_2._FillAttrItem
      L12_2 = L9_2
      L13_2 = L8_2
      L14_2 = L3_2[L7_2]
      
      function L15_2()
        local L0_3, L1_3, L2_3, L3_3
        L0_3 = self.trinketFilterModel
        L1_3 = L0_3
        L0_3 = L0_3.CancelSubAttr
        L3_3 = i
        L2_3 = attrIds
        L2_3 = L2_3[L3_3]
        L0_3(L1_3, L2_3)
        L0_3 = self
        L1_3 = L0_3
        L0_3 = L0_3.RefreshFiltersView
        L0_3(L1_3)
      end
      
      L10_2(L11_2, L12_2, L13_2, L14_2, L15_2)
      L10_2 = A0_2.filterSubAttrs
      L11_2 = L3_2[L7_2]
      L10_2 = L10_2[L11_2]
      L11_2 = TrinketFilterState.FilterExclude
      if L10_2 == L11_2 then
        L11_2 = A0_2
        L10_2 = A0_2.SetText
        L12_2 = L9_2.TextState
        L13_2 = LT
        L13_2 = L13_2.Text
        L14_2 = "SelectTrinketNo"
        L13_2, L14_2, L15_2 = L13_2(L14_2)
        L10_2(L11_2, L12_2, L13_2, L14_2, L15_2)
      else
        L11_2 = A0_2
        L10_2 = A0_2.SetText
        L12_2 = L9_2.TextState
        L13_2 = LT
        L13_2 = L13_2.Text
        L14_2 = "SelectTrinketHave"
        L13_2, L14_2, L15_2 = L13_2(L14_2)
        L10_2(L11_2, L12_2, L13_2, L14_2, L15_2)
      end
    end
  end
end

L0_1._FillSubAttrCell = L9_1

function L9_1(A0_2, A1_2, A2_2, A3_2, A4_2)
  local L5_2, L6_2, L7_2, L8_2, L9_2, L10_2
  L5_2 = DT
  L5_2 = L5_2.ActorAttrType
  L5_2 = L5_2[A3_2]
  L7_2 = A0_2
  L6_2 = A0_2.SetImage
  L8_2 = A1_2.Image_Icon
  L9_2 = L5_2.Icon
  L6_2(L7_2, L8_2, L9_2)
  L7_2 = A0_2
  L6_2 = A0_2.SetText
  L8_2 = A1_2.Text_JewelryName
  L9_2 = LT
  L9_2 = L9_2.Text
  L10_2 = L5_2.Text
  L9_2, L10_2 = L9_2(L10_2)
  L6_2(L7_2, L8_2, L9_2, L10_2)
  L6_2 = A1_2.Image_RecAttr
  L7_2 = L6_2
  L6_2 = L6_2.SetActive
  L8_2 = A0_2._recAttrMap
  L8_2 = L8_2[A3_2]
  L8_2 = true == L8_2
  L6_2(L7_2, L8_2)
  L7_2 = A0_2
  L6_2 = A0_2.AddButtonClickListener
  L8_2 = A1_2.Btn_Close
  L9_2 = A4_2
  L6_2(L7_2, L8_2, L9_2)
end

L0_1._FillAttrItem = L9_1

function L9_1(A0_2, A1_2)
  local L2_2, L3_2, L4_2, L5_2, L6_2, L7_2, L8_2, L9_2, L10_2, L11_2
  L2_2 = {}
  L3_2 = pairs
  L4_2 = A1_2
  L3_2, L4_2, L5_2, L6_2 = L3_2(L4_2)
  for L7_2, L8_2 in L3_2, L4_2, L5_2, L6_2 do
    L9_2 = TrinketFilterState.FilterInclude
    if L8_2 == L9_2 then
      L9_2 = table
      L9_2 = L9_2.insert
      L10_2 = L2_2
      L11_2 = L7_2
      L9_2(L10_2, L11_2)
    end
  end
  return L2_2
end

L0_1._KeysToArray = L9_1

function L9_1(A0_2, A1_2)
  local L2_2, L3_2, L4_2, L5_2, L6_2, L7_2, L8_2, L9_2, L10_2, L11_2
  L2_2 = {}
  L3_2 = pairs
  L4_2 = A1_2
  L3_2, L4_2, L5_2, L6_2 = L3_2(L4_2)
  for L7_2, L8_2 in L3_2, L4_2, L5_2, L6_2 do
    L9_2 = TrinketFilterState.FilterDefault
    if L8_2 ~= L9_2 then
      L9_2 = table
      L9_2 = L9_2.insert
      L10_2 = L2_2
      L11_2 = L7_2
      L9_2(L10_2, L11_2)
    end
  end
  return L2_2
end

L0_1._SubAttrKeysToArray = L9_1

function L9_1(A0_2)
  local L1_2, L2_2, L3_2, L4_2, L5_2, L6_2, L7_2
  L1_2 = pairs
  L2_2 = A0_2.filterSuitsMap
  L1_2, L2_2, L3_2, L4_2 = L1_2(L2_2)
  for L5_2, L6_2 in L1_2, L2_2, L3_2, L4_2 do
    L7_2 = A0_2.saveSuitsStatus
    L7_2 = L7_2[L5_2]
    if L7_2 ~= L6_2 then
      L7_2 = true
      return L7_2
    end
  end
  L1_2 = pairs
  L2_2 = A0_2.filterParts
  L1_2, L2_2, L3_2, L4_2 = L1_2(L2_2)
  for L5_2, L6_2 in L1_2, L2_2, L3_2, L4_2 do
    L7_2 = A0_2.savePartsStatus
    L7_2 = L7_2[L5_2]
    if L7_2 ~= L6_2 then
      L7_2 = true
      return L7_2
    end
  end
  L1_2 = pairs
  L2_2 = A0_2.filterMainAttrs
  L1_2, L2_2, L3_2, L4_2 = L1_2(L2_2)
  for L5_2, L6_2 in L1_2, L2_2, L3_2, L4_2 do
    L7_2 = A0_2.saveMainAttrsStatus
    L7_2 = L7_2[L5_2]
    if L7_2 ~= L6_2 then
      L7_2 = true
      return L7_2
    end
  end
  L1_2 = pairs
  L2_2 = A0_2.filterSubAttrs
  L1_2, L2_2, L3_2, L4_2 = L1_2(L2_2)
  for L5_2, L6_2 in L1_2, L2_2, L3_2, L4_2 do
    L7_2 = A0_2.saveSubAttrsStatus
    L7_2 = L7_2[L5_2]
    if L7_2 ~= L6_2 then
      L7_2 = true
      return L7_2
    end
  end
  L1_2 = false
  return L1_2
end

L0_1.IsFilterChanged = L9_1

function L9_1(A0_2)
  local L1_2, L2_2, L3_2
  L1_2 = A0_2.closeFunc
  if L1_2 then
    L1_2 = A0_2.closeFunc
    L3_2 = A0_2
    L2_2 = A0_2.IsFilterChanged
    L2_2, L3_2 = L2_2(L3_2)
    L1_2(L2_2, L3_2)
  end
  L2_2 = A0_2
  L1_2 = A0_2.Close
  L1_2(L2_2)
end

L0_1.OnClickClose = L9_1
return L0_1
