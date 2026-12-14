local SummonIntroUpPageItem, Super = NewViewComponent("SummonIntroUpPageItem")

function SummonIntroUpPageItem:ctor(uiNode, view, info)
  Super.ctor(self, uiNode, view)
  self.ui = UI_Summon_Item_Awaker_NewResource(uiNode)
  self._info = info
end

function SummonIntroUpPageItem:OnEnterComponent()
  self:_RefreshView()
end

function SummonIntroUpPageItem:OnExitComponent()
  Super.OnExitComponent(self)
end

function SummonIntroUpPageItem:_RefreshView()
  self:SetText(self.ui.Text_Title, self._info.title)
  local tidList = self._info.tidList
  local selfRef = self
  if not self._tableView then
    self._tableView = self:CreateTableview(self.ui.ScrollView, function()
      return #tidList
    end, function(view, index)
      local cell = view:DequeueCell()
      cell = cell or view:AddChild(self.ui.UI_Summon_Item_Info)
      local tid = tidList[index]
      local config = ItemDataUtils.GetItemConfig(tid)
      local itemUI = UI_Summon_Item_InfoResource(cell.gameObject)
      selfRef:SetText(itemUI.Text_Name, LT.Text(config.Name))
      local itemData = {
        itemTid = tid,
        clickFunc = function()
          if ItemDataUtils.GetItemType(tid) == CommonDefine.ItemType.AwakerItem then
            local awakerTid = ItemDataUtils.GetAwakerTidByItemTid(tid)
            AwakerDataUtils.JumpToSingleAwakerPanel(CommonDefine.AwakerPage.Detail, awakerTid)
            return
          end
          ItemDataUtils.ShowItemDetailTips(itemUI.uiNode, nil, tid)
        end
      }
      selfRef:AddViewComponent(itemUI.UI_Common_Item_WuPin_Type2, CompPublicIconItemType2, itemData)
      return cell
    end, function(_, _)
      return 200, 100
    end)
  end
  self._tableView:ReloadData()
end

return SummonIntroUpPageItem
