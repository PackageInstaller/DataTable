local RankDataUtils = {}

function RankDataUtils.GetRankKey(rankType, subTid)
  if nil == subTid then
    return rankType
  end
  return string.format("%s_%s", rankType, subTid or 0)
end

local levelRankTypeGroup = {
  RankDefine.RankType.Level,
  SocialDefine.FriendRankTypePrefix .. RankDefine.RankType.Level
}

function RankDataUtils.GetRankText(rankInfo)
  local rankText = 0
  if rankInfo.rewardRankIndex and rankInfo.rewardRankIndex > 0 then
    rankText = rankInfo.rewardRankIndex
  end
  if rankInfo.type and table.contains(levelRankTypeGroup, rankInfo.type) then
    rankText = rankInfo.rank
  end
  return rankText and rankText > 0 and rankText or LT.Text("Unranked")
end

function RankDataUtils.ResetAll()
  RankModel.Instance:ResetAllRankData()
end

function RankDataUtils.ResetRankType(rankType, subTid)
  RankModel.Instance:ResetRankType(rankType, subTid)
end

function RankDataUtils.GetRankList(rankType, subTid)
  return RankModel.Instance:GetRankListData(rankType, subTid)
end

function RankDataUtils.GetSelfRank(rankType, subTid)
  return RankModel.Instance:GetSelfRankData(rankType, subTid)
end

function RankDataUtils.GetSelfRankTid(rankType, subTid)
  return RankModel.Instance:GetSelfRankTid(rankType, subTid)
end

function RankDataUtils.GetRankLength(rankType, subTid)
  return RankModel.Instance:GetRankLengthData(rankType, subTid)
end

function RankDataUtils.GetRankCountInterval(rankType, subTid, rankTid)
  return RankModel.Instance:GetRankCountIntervalData(rankType, subTid, rankTid)
end

function RankDataUtils.GetRankCfgByRewardIndex(rankType, subTid, rewardIndex)
  return RankModel.Instance:GetRankCfgByRewardIndex(rankType, subTid, rewardIndex)
end

function RankDataUtils.GetPlayerCntInfo(rankType, subTid)
  return RankModel.Instance:GetPlayerCntInfoData(rankType, subTid)
end

function RankDataUtils.GetRankSettling(rankType, subTid)
  return RankModel.Instance:GetRankSettlingData(rankType, subTid)
end

function RankDataUtils.GetIsWinByRankType(rankType, subTid)
  return RankModel.Instance:GetIsWinByRankType(rankType, subTid)
end

function RankDataUtils.GetSortedCfg(rankCfg)
  return RankModel.Instance:GetSortedCfg(rankCfg)
end

function RankDataUtils.ApplyQueryRankResult(rankType, subTid, startIndex, svrData, count)
  RankModel.Instance:ApplyQueryRankResult(rankType, subTid, startIndex, svrData, count)
end

function RankDataUtils.ApplyOpenRankData(rankType, subTid, data)
  RankModel.Instance:ApplyOpenRankData(rankType, subTid, data)
end

function RankDataUtils.ReqRankingData(rankType, callback)
  RankController.Instance:ReqRankingData(rankType, callback)
end

return RankDataUtils
