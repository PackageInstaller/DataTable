local Stackable = System.NewClass("Stackable", BaseItemDispatch)

function Stackable:GetItemCount(tid)
  return ItemDataUtils.GetBagItemNum(tid)
end

function Stackable:InitItem(item)
  ItemDataUtils.InitBagItem(item)
end

function Stackable:SyncItem(item, reason)
  ItemDataUtils.SyncBagItem(item, reason)
  if ItemDataUtils.IsResonanceParticle(item.tid) or "UpgradeTalent" == reason then
    RedPointDataUtils.UpdateMainStageResonanceByItemId(item.tid)
  end
end

function Stackable:GetItemByTid(tid)
  return ItemDataUtils.GetBagItemByTid(tid)
end

function Stackable:IsStackableItem(tid)
  return true
end

function Stackable:IsBagItem(tid)
  return true
end

return Stackable
