local RedDotSummonPoolListItemWork, Super = System.NewClass("RedDotSummonPoolListItemWork", RedDotSingleFlow)

function RedDotSummonPoolListItemWork:ctor(args)
  Super.ctor(self, "召唤卡池列表项红点")
  self.args = args
end

function RedDotSummonPoolListItemWork:Execute()
  local args = self.args
  if not args or not args.poolTidList then
    return nil
  end
  local redList = {}
  for i, tid in ipairs(args.poolTidList) do
    if not SummonDataUtils.IsLuckyBagPool(tid) then
      table.insert(redList, RedPointDataUtils.CheckSummonRed(tid))
    end
  end
  local rst = RedPointDataUtils.PickHighWeightRedData(redList)
  return RedDotDefine.OldRedAttrType2RedDotTypeDict[rst] or nil
end

return RedDotSummonPoolListItemWork
