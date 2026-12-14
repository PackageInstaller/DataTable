local RedDotSummonRealmsWork, Super = System.NewClass("RedDotSummonRealmsWork", RedDotSingleFlow)

function RedDotSummonRealmsWork:ctor(args)
  Super.ctor(self, "召唤界域入口红点")
  self.args = args
end

function RedDotSummonRealmsWork:Execute()
  local args = self.args
  if not args or not args.poolId then
    return nil
  end
  if table.contains(SummonDataUtils.GetSelectCareerList(), args.poolId) then
    local redStatus = RedPointDataUtils.GetRedPointState(RedPointDataUtils.RedType.DrawCardChooseCareer)
    return RedDotDefine.OldRedAttrType2RedDotTypeDict[redStatus] or nil
  end
  local redStatus = RedPointDataUtils.IsShowNormalWeaponPoolTargetedRed(args.poolId)
  return RedDotDefine.OldRedAttrType2RedDotTypeDict[redStatus] or nil
end

return RedDotSummonRealmsWork
