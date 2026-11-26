local this = {}

function this:req_towerScoreReward(rewardId, callback)
end

function this:rsp_towerSync(rspMsg)
  self.data.towerId = rspMsg.tower_id
  self.data.towerTime = rspMsg.tower_time
  self.data.firstRewardRecord = rspMsg.first_reward_record or {}
  self:call(self.event.refreshTowerData)
end

function this:rsp_towerScoreSync(rspMsg)
  self.data.score = rspMsg.cur_score
  self.data.scoreTime = rspMsg.score_time
  self.data.scoreRewardRecord = rspMsg.score_reward_record or {}
  self:call(self.event.refreshTowerScore)
end

return this
