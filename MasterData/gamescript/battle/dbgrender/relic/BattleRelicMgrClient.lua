local BattleRelicMgrClient, Super = System.NewClass("BattleRelicMgrClient", BattleEntity)

function BattleRelicMgrClient:ctor()
  Super.ctor(self)
  self.relicList = {}
  self._clientUidSeq = 0
end

function BattleRelicMgrClient:InitAllRelics(relicDataList)
  self.relicList = {}
  self._clientUidSeq = 0
  for _, relic in ipairs(relicDataList) do
    if relic.tid == DT.GetConstant("RelicKey") then
      RelicDataUtils.AddRelicKey(relic)
    else
      local cloneRelic = table.deepclone(relic)
      self:NormalizeRelicData(cloneRelic)
      table.insert(self.relicList, cloneRelic)
    end
  end
end

function BattleRelicMgrClient:GetAllRelicDatas()
  return self.relicList
end

function BattleRelicMgrClient:HasRelicUid(uid)
  for _, data in ipairs(self.relicList) do
    if data.uid == uid then
      return true
    end
  end
  return false
end

function BattleRelicMgrClient:GenUniqueRelicUid()
  self._clientUidSeq = (self._clientUidSeq or 0) + 1
  local uid = os.time() * 1000 + self._clientUidSeq
  while self:HasRelicUid(uid) do
    self._clientUidSeq = self._clientUidSeq + 1
    uid = os.time() * 1000 + self._clientUidSeq
  end
  return uid
end

function BattleRelicMgrClient:NormalizeRelicData(relic)
  if not relic then
    return
  end
  local tid = relic.tid or relic.relicTid
  relic.tid = tid
  relic.relicTid = tid
  if not relic.uid or self:HasRelicUid(relic.uid) then
    relic.uid = self:GenUniqueRelicUid()
  end
end

function BattleRelicMgrClient:OnAddNewRelic(relicOrTid)
  local tid, uid
  if type(relicOrTid) == "table" then
    tid = relicOrTid.tid or relicOrTid.relicTid
    uid = relicOrTid.uid
  else
    tid = relicOrTid
  end
  if not tid then
    return
  end
  local relic = {
    tid = tid,
    relicTid = tid,
    uid = uid
  }
  self:NormalizeRelicData(relic)
  table.insert(self.relicList, relic)
  EventMgr.Instance.OnRelicDataChange:Dispatch()
  EventMgr.Instance.OnRelicAdd:Dispatch(tid)
end

function BattleRelicMgrClient:OnRemoveRelic(tid)
  for i, data in ipairs(self.relicList) do
    if tid == data.tid then
      table.remove(self.relicList, i)
      break
    end
  end
  EventMgr.Instance.OnRelicDataChange:Dispatch()
  EventMgr.Instance.OnRelicRemove:Dispatch(tid)
end

return BattleRelicMgrClient
