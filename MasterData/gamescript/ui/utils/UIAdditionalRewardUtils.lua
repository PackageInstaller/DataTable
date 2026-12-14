local UIAdditionalRewardUtils = {}

function UIAdditionalRewardUtils.BindAdditionalReward(binder, textComp, imageComp, tid, num)
  binder:BindToText(textComp, function()
    return LT.Text(num)
  end)
  binder:BindToImage(imageComp, function()
    return ItemDataUtils.GetItemIcon(tid)
  end)
end

return UIAdditionalRewardUtils
