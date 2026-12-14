local RedDotSummonPoolGroupItemWork, Super = System.NewClass("RedDotSummonPoolGroupItemWork", RedDotSingleFlow)

function RedDotSummonPoolGroupItemWork:ctor(args)
  Super.ctor(self, "召唤卡池组项红点")
  self.args = args
end

function RedDotSummonPoolGroupItemWork:Execute()
  local args = self.args
  if not args or not args.poolTid then
    return nil
  end
  if RedPointDataUtils.IsShowPoolCurrencyEnough(args.poolTid) then
    return RedDotDefine.RedDotType.Red
  end
  return nil
end

return RedDotSummonPoolGroupItemWork
