local lz4 = require("lz4")
local cmsgpack = require("cmsgpack")
local BattleReplaySeekUtils = {}

local function InsertRoleData(proj, roleData)
  if not (roleData and roleData.uid) or proj.roles[roleData.uid] then
    return
  end
  local role = table.deepclone(roleData)
  role.properties = role.properties or {}
  proj.roles[role.uid] = role
  if role.camp == bc.BattleCamp.Camp2 then
    table.insert(proj.monsterOrder, role.uid)
  else
    table.insert(proj.roleOrder, role.uid)
  end
end

local function RemoveRoleData(proj, roleUid)
  if not proj.roles[roleUid] then
    return
  end
  proj.roles[roleUid] = nil
  for i, uid in ipairs(proj.roleOrder) do
    if uid == roleUid then
      table.remove(proj.roleOrder, i)
      return
    end
  end
  for i, uid in ipairs(proj.monsterOrder) do
    if uid == roleUid then
      table.remove(proj.monsterOrder, i)
      return
    end
  end
end

local function FindPropertyOwner(proj, uid)
  local role = proj.roles[uid]
  if role then
    return role
  end
  for _, roleData in pairs(proj.roles) do
    local awakerList = roleData.awakerDataList
    for _, awakerData in ipairs(awakerList or {}) do
      if awakerData.uid == uid then
        return awakerData
      end
    end
  end
end

local function SetRoleOrAwakerProperty(proj, uid, propertyType, value)
  local owner = FindPropertyOwner(proj, uid)
  if owner then
    owner.properties = owner.properties or {}
    owner.properties[propertyType] = value
    return
  end
  local card = proj.cards[uid]
  if card then
    card.properties = card.properties or {}
    card.properties[propertyType] = value
  end
end

local function InsertState(proj, stateData)
  if not (stateData and stateData.stateUid) or proj.states[stateData.stateUid] then
    return
  end
  proj.states[stateData.stateUid] = table.deepclone(stateData)
  table.insert(proj.stateOrder, stateData.stateUid)
end

local function RemoveState(proj, stateUid)
  if not proj.states[stateUid] then
    return
  end
  proj.states[stateUid] = nil
  for i, uid in ipairs(proj.stateOrder) do
    if uid == stateUid then
      table.remove(proj.stateOrder, i)
      return
    end
  end
end

local function InsertCard(proj, cardData, camp)
  if not cardData or not cardData.uid then
    return
  end
  local oldCard = proj.cards[cardData.uid]
  if not oldCard then
    table.insert(proj.cardOrder, cardData.uid)
  end
  local card = table.deepclone(cardData)
  card.camp = camp or card.camp or oldCard and oldCard.camp
  proj.cards[card.uid] = card
  if proj.cardCampSet and card.camp then
    proj.cardCampSet[card.camp] = true
  end
end

local function InitCards(proj, cardDataList)
  cardDataList = cardDataList or {}
  local _, first = next(cardDataList)
  if first and not first.uid then
    proj.cardCampSet = {}
    for camp, cards in pairs(cardDataList) do
      proj.cardCampSet[camp] = true
      for _, cardData in ipairs(cards) do
        InsertCard(proj, cardData, camp)
      end
    end
  else
    for _, cardData in ipairs(cardDataList) do
      InsertCard(proj, cardData)
    end
  end
end

local function GetPlayerRole(proj)
  for _, uid in ipairs(proj.roleOrder) do
    if proj.roles[uid].roleType == bc.RoleType.Player then
      return proj.roles[uid]
    end
  end
  return proj.roles[proj.roleOrder[1]]
end

local function SetRoleTimes(proj, uid, fieldName, value)
  local owner = FindPropertyOwner(proj, uid)
  if owner then
    owner[fieldName] = value
  end
end

local function RemoveRelicByTid(proj, tid)
  for i, relic in ipairs(proj.relics) do
    if relic.tid == tid then
      table.remove(proj.relics, i)
      return
    end
  end
end

local FrameHandlers = {
  [BattleRenderEvent.PropertyChanged] = function(proj, data)
    SetRoleOrAwakerProperty(proj, data.uid, data.propertyType, data.value)
  end,
  [BattleRenderEvent.AwakerPropertyChanged] = function(proj, data)
    SetRoleOrAwakerProperty(proj, data.uid, data.propertyType, data.value)
  end,
  [BattleRenderEvent.MonsterIntention] = function(proj, data)
    local role = proj.roles[data.roleUid]
    if role then
      role.intention = data.intention
      role.damageInfo = data.damageInfo
      role.descArgs = data.descArgs
    end
  end,
  [BattleRenderEvent.SkillArgsChange] = function(proj, data)
    local owner = FindPropertyOwner(proj, data.roleUid)
    if owner then
      owner.skillArgs = data.args
      owner.descArgs = data.descArgs
    end
  end,
  [BattleRenderEvent.SilverKeyAwakeArgsChange] = function(proj, data)
    local role = proj.roles[data.roleUid]
    if role then
      role.silverKeyAwakeArgs = data.args
      role.silverKeyAwakeDescArgs = data.descArgs
    end
  end,
  [BattleRenderEvent.MonsterHpNumChange] = function(proj, data)
    local role = proj.roles[data.uid]
    if role then
      role.hpNum = data.hpNum
    end
  end,
  [BattleRenderEvent.ChangeMonsterAnim] = function(proj, data)
    local owner = FindPropertyOwner(proj, data.uid)
    if owner then
      owner.animIdx = data.animIdx
    end
  end,
  [BattleRenderEvent.ChangeMotion] = function(proj, data)
    local owner = FindPropertyOwner(proj, data.uid)
    if owner then
      owner.motion = table.deepclone(data.motion or {})
    end
  end,
  [BattleRenderEvent.MonsterChangeName] = function(proj, data)
    local owner = FindPropertyOwner(proj, data.uid)
    if owner then
      owner.showName = data.showName
    end
  end,
  [BattleRenderEvent.MonsterChangeMiniIcon] = function(proj, data)
    local owner = FindPropertyOwner(proj, data.uid)
    if owner then
      owner.miniIcon = data.miniIcon
    end
  end,
  [BattleRenderEvent.AddState] = function(proj, data)
    InsertState(proj, data)
  end,
  [BattleRenderEvent.AddCardState] = function(proj, data)
    InsertState(proj, data)
  end,
  [BattleRenderEvent.DelState] = function(proj, data)
    RemoveState(proj, data.stateUid)
  end,
  [BattleRenderEvent.ChangeStateLayer] = function(proj, data)
    local stateData = proj.states[data.stateUid]
    if stateData then
      stateData.layer = data.newLayer
    end
  end,
  [BattleRenderEvent.UpdateStateArgs] = function(proj, data)
    for stateUid, updateData in pairs(data.updateList or {}) do
      local stateData = proj.states[stateUid]
      if stateData then
        for k, v in pairs(updateData) do
          if type(v) == "table" then
            stateData[k] = table.deepclone(v)
          else
            stateData[k] = v
          end
        end
      end
    end
  end,
  [BattleRenderEvent.SpawnMonster] = function(proj, data)
    InsertRoleData(proj, data.roleData)
  end,
  [BattleRenderEvent.SpawnWaveMonster] = function(proj, data)
    for _, roleData in ipairs(data.roleDataList or {}) do
      InsertRoleData(proj, roleData)
    end
  end,
  [BattleRenderEvent.RemoveRole] = function(proj, data)
    RemoveRoleData(proj, data.roleUid)
  end,
  [BattleRenderEvent.MonsterChangePos] = function(proj, data)
    local role = proj.roles[data.roleUid]
    if role then
      role.battleFieldPos = data.battleFieldPos
    end
  end,
  [BattleRenderEvent.SwapAwaker] = function(proj, data)
    local role1 = proj.roles[data.awakerUid1]
    local role2 = proj.roles[data.awakerUid2]
    if role1 and role2 then
      role1.battleFieldPos, role2.battleFieldPos = role2.battleFieldPos, role1.battleFieldPos
    end
  end,
  [BattleRenderEvent.AddNewCard] = function(proj, data)
    for _, cardData in ipairs(data.cards or {}) do
      local clone = table.clone(cardData)
      if not clone.deck and data.deck then
        clone.deck = data.deck
      end
      InsertCard(proj, clone, data.camp)
    end
  end,
  [BattleRenderEvent.ChangeCardListDeck] = function(proj, data)
    for _, cardUid in ipairs(data.cardUidList or {}) do
      local card = proj.cards[cardUid]
      if card then
        card.deck = data.newDeck
      end
    end
  end,
  [BattleRenderEvent.MoveCardToDeck] = function(proj, data)
    local card = proj.cards[data.cardUid]
    if card then
      card.deck = data.targetDeck
    end
  end,
  [BattleRenderEvent.ChangeCardId] = function(proj, data)
    local clone = table.clone(data)
    clone.uid = data.cardUid
    InsertCard(proj, clone)
  end,
  [BattleRenderEvent.CardArgsChange] = function(proj, data)
    for cardUid, args in pairs(data) do
      local card = proj.cards[cardUid]
      if card then
        if args.cardArgs ~= nil then
          card.cardArgs = table.deepclone(args.cardArgs)
        end
        if nil ~= args.descArgs then
          card.descArgs = table.deepclone(args.descArgs)
        end
      end
    end
  end,
  [BattleRenderEvent.MoneyChange] = function(proj, data)
    if data.totalValue ~= nil then
      proj.money = data.totalValue
    end
  end,
  [BattleRenderEvent.SyncLives] = function(proj, data)
    if data.lives ~= nil then
      proj.lives = data.lives
    end
  end,
  [BattleRenderEvent.SyncFreeRewind] = function(proj, data)
    if data.freeRewindLeftTimes ~= nil then
      proj.freeRewindLeftTimes = data.freeRewindLeftTimes
    end
  end,
  [BattleRenderEvent.UpdateMonsterDamage] = function(proj, data)
    proj.monsterDamage = {
      totalDamage = data.monsterDamage,
      damageOrder = data.damageOrder
    }
  end,
  [BattleRenderEvent.SetCardHighlight] = function(proj, data)
    proj.highlightList = table.deepclone(data.highlightList or {})
  end,
  [BattleRenderEvent.SkillTimesChange] = function(proj, data)
    local times = data.isClear and 0 or data.times
    SetRoleTimes(proj, data.roleUid, "boutSkillTimes", times)
  end,
  [BattleRenderEvent.SilverKeyAwakeTimesChange] = function(proj, data)
    SetRoleTimes(proj, data.roleUid, "silverKeyAwakeTimes", data.times)
  end,
  [BattleRenderEvent.ChaosType2SkillTimesChange] = function(proj, data)
    SetRoleTimes(proj, data.roleUid, "chaosType2SkillTimes", data.times)
  end,
  [BattleRenderEvent.ChaosType2Skill2TimesChange] = function(proj, data)
    SetRoleTimes(proj, data.roleUid, "chaosType2Skill2Times", data.times)
  end,
  [BattleRenderEvent.BloodRecoverTimesChange] = function(proj, data)
    SetRoleTimes(proj, data.roleUid, "boutBloodRecoverTimes", data.times)
  end,
  [BattleRenderEvent.UpdateSchoolArgs] = function(proj, data)
    local owner = FindPropertyOwner(proj, data.roleUid)
    if owner then
      owner.schoolArgs = data.schoolArgs
    end
  end,
  [BattleRenderEvent.UpdateSchoolSpecialArgs] = function(proj, data)
    local owner = FindPropertyOwner(proj, data.roleUid)
    if owner then
      owner.schoolSpecialArgs = owner.schoolSpecialArgs or {}
      for k, v in pairs(data.schoolSpecialArgs or {}) do
        owner.schoolSpecialArgs[k] = v
      end
    end
  end,
  [BattleRenderEvent.ChangeBoutPhase] = function(proj, data)
    local config = data.config or {}
    proj.bout.camp = config.camp
    proj.bout.phase = data.newPhase
    if config.boutNumber then
      proj.bout.boutNumber = config.boutNumber
    end
  end,
  [BattleRenderEvent.ChangeExtraBout] = function(proj, data)
    proj.bout.isExtraBout = data.isExtraBout
  end,
  [BattleRenderEvent.ChangeKeeperSkill] = function(proj, data)
    local playerRole = GetPlayerRole(proj)
    if playerRole then
      playerRole.keeperSkill = data.tid
    end
  end,
  [BattleRenderEvent.AddNewRelic] = function(proj, data)
    local relic
    if type(data) == "table" then
      relic = data.relic or data
      if type(relic) == "table" and (relic.tid or relic.relicTid) then
        relic = table.deepclone(relic)
        relic.tid = relic.tid or relic.relicTid
        table.insert(proj.relics, relic)
      end
    elseif type(data) == "number" then
      table.insert(proj.relics, {tid = data})
    end
  end,
  [BattleRenderEvent.RemoveRelic] = function(proj, data)
    local tid = type(data) == "table" and (data.tid or data.relic and data.relic.tid) or data
    if tid then
      RemoveRelicByTid(proj, tid)
    end
  end,
  [BattleRenderEvent.SwitchOceanModel] = function(proj, data)
    local playerRole = GetPlayerRole(proj)
    if playerRole then
      playerRole.oceanModel = data.model
    end
  end
}

local function PackRoleList(proj, uidList)
  local list = {}
  for _, uid in ipairs(uidList) do
    table.insert(list, table.deepclone(proj.roles[uid]))
  end
  return list
end

local function PackRecoverData(proj)
  local stateDataList = {}
  for _, stateUid in ipairs(proj.stateOrder) do
    local stateData = proj.states[stateUid]
    if stateData then
      table.insert(stateDataList, table.deepclone(stateData))
    end
  end
  local cardDataList = {}
  for camp in pairs(proj.cardCampSet or {}) do
    cardDataList[camp] = {}
  end
  for _, cardUid in ipairs(proj.cardOrder) do
    local card = proj.cards[cardUid]
    local cardList = cardDataList
    if proj.cardCampSet then
      cardList = cardDataList[card.camp]
    end
    table.insert(cardList, table.deepclone(card))
  end
  return {
    battleUuid = proj.battleUuid,
    battleUid = proj.battleUuid,
    roleDataList = PackRoleList(proj, proj.roleOrder),
    monsterDataList = PackRoleList(proj, proj.monsterOrder),
    cardDataList = cardDataList,
    relicDataList = table.deepclone(proj.relics),
    stateDataList = stateDataList,
    boutDataList = {
      camp = proj.bout.camp,
      boutNumber = proj.bout.boutNumber,
      isExtraBout = proj.bout.isExtraBout,
      phase = proj.bout.phase
    },
    highlightList = table.deepclone(proj.highlightList),
    money = proj.money,
    stress = proj.stress,
    boutDamage = 0,
    lives = proj.lives,
    freeRewindLeftTimes = proj.freeRewindLeftTimes,
    gender = proj.gender,
    playerName = proj.playerName,
    camp = proj.bout.camp,
    monsterDamage = table.deepclone(proj.monsterDamage),
    initCamp = proj.initCamp,
    draftRelicTid = proj.draftRelicTid
  }
end

local function CreateProjection(initMsgData)
  local proj = {
    battleUuid = initMsgData.battleUuid,
    roles = {},
    roleOrder = {},
    monsterOrder = {},
    cards = {},
    cardOrder = {},
    states = {},
    stateOrder = {},
    relics = table.deepclone(initMsgData.relicDataList or {}),
    money = initMsgData.money or 0,
    stress = initMsgData.stress or 0,
    lives = initMsgData.lives,
    freeRewindLeftTimes = initMsgData.freeRewindLeftTimes,
    gender = initMsgData.gender,
    playerName = initMsgData.playerName,
    initCamp = initMsgData.initCamp,
    draftRelicTid = initMsgData.draftRelicTid,
    bout = {
      camp = initMsgData.initCamp,
      boutNumber = 0,
      isExtraBout = false,
      phase = bc.BoutPhase.None
    },
    monsterDamage = {
      totalDamage = 0,
      damageOrder = {}
    },
    highlightList = {}
  }
  for _, roleData in ipairs(initMsgData.roleDataList or {}) do
    InsertRoleData(proj, roleData)
  end
  for _, monsterData in ipairs(initMsgData.monsterDataList or {}) do
    InsertRoleData(proj, monsterData)
  end
  InitCards(proj, initMsgData.cardDataList)
  return proj
end

local function CreateProjectionFromRecover(recoverData)
  local boutData = recoverData.boutDataList or {}
  local proj = {
    battleUuid = recoverData.battleUuid or recoverData.battleUid,
    roles = {},
    roleOrder = {},
    monsterOrder = {},
    cards = {},
    cardOrder = {},
    states = {},
    stateOrder = {},
    relics = table.deepclone(recoverData.relicDataList or {}),
    money = recoverData.money or 0,
    stress = recoverData.stress or 0,
    lives = recoverData.lives,
    freeRewindLeftTimes = recoverData.freeRewindLeftTimes,
    gender = recoverData.gender,
    playerName = recoverData.playerName,
    initCamp = recoverData.initCamp,
    draftRelicTid = recoverData.draftRelicTid,
    bout = {
      camp = boutData.camp or recoverData.camp or recoverData.initCamp,
      boutNumber = boutData.boutNumber or 0,
      isExtraBout = boutData.isExtraBout or false,
      phase = boutData.phase or bc.BoutPhase.Action
    },
    monsterDamage = recoverData.monsterDamage and table.deepclone(recoverData.monsterDamage) or {
      totalDamage = 0,
      damageOrder = {}
    },
    highlightList = table.deepclone(recoverData.highlightList or {})
  }
  for _, roleData in ipairs(recoverData.roleDataList or {}) do
    InsertRoleData(proj, roleData)
  end
  for _, monsterData in ipairs(recoverData.monsterDataList or {}) do
    InsertRoleData(proj, monsterData)
  end
  InitCards(proj, recoverData.cardDataList)
  for _, stateData in ipairs(recoverData.stateDataList or {}) do
    InsertState(proj, stateData)
  end
  return proj
end

local function GetBoutAnchorNumber(frameList)
  for _, frameData in ipairs(frameList or {}) do
    if frameData.eventId == BattleRenderEvent.ChangeBoutPhase then
      local data = frameData.data or {}
      local config = data.config or {}
      if config.camp == bc.BattleCamp.Camp1 and (data.newPhase == bc.BoutPhase.Begin or data.newPhase == bc.BoutPhase.Action) then
        return data.boutNumber or config.boutNumber
      end
    end
  end
end

local function ApplyFrameList(proj, frameList)
  for _, frameData in ipairs(frameList or {}) do
    local handler = FrameHandlers[frameData.eventId]
    if handler then
      local ok, err = xpcall(function()
        handler(proj, frameData.data or {})
      end, debug.traceback)
      if not ok then
        Logger.Error("BattleReplaySeekUtils 投影事件失败 eventId=%s err=%s", tostring(frameData.eventId), tostring(err))
      end
    end
  end
end

local function MakeBoutRecoverData(proj, boutNumber)
  local recoverData = PackRecoverData(proj)
  recoverData.boutDataList = {
    camp = bc.BattleCamp.Camp1,
    boutNumber = boutNumber,
    isExtraBout = proj.bout.isExtraBout,
    phase = bc.BoutPhase.Action
  }
  recoverData.camp = bc.BattleCamp.Camp1
  return recoverData
end

local function NormalizeServerRecoverData(recoverData, boutNumber)
  local data = table.deepclone(recoverData)
  local boutData = data.boutDataList or {}
  data.boutDataList = {
    camp = bc.BattleCamp.Camp1,
    boutNumber = boutNumber,
    isExtraBout = boutData.isExtraBout or false,
    phase = bc.BoutPhase.Action
  }
  data.camp = bc.BattleCamp.Camp1
  data.battleUuid = data.battleUuid or data.battleUid
  data.battleUid = data.battleUid or data.battleUuid
  return data
end

local function UnpackSnapShotZips(snapShotZips)
  local result = {}
  if not snapShotZips then
    return result
  end
  for boutKey, compressed in pairs(snapShotZips) do
    local boutNumber = tonumber(boutKey)
    if boutNumber and compressed then
      local ok, recoverData = xpcall(function()
        return cmsgpack.unpack(lz4.decompress(compressed))
      end, debug.traceback)
      if ok and recoverData then
        result[boutNumber] = recoverData
      else
        Logger.Error("BattleReplaySeekUtils 解压服务器回合快照失败 bout=%s err=%s", tostring(boutNumber), tostring(recoverData))
      end
    end
  end
  return result
end

local function GetSortedServerBoutList(serverRecoverMap)
  local boutList = {}
  for boutNumber in pairs(serverRecoverMap) do
    table.insert(boutList, boutNumber)
  end
  table.sort(boutList)
  return boutList
end

local function FindBoutAnchorRecordIndex(recordList, boutNumber)
  for recordIndex, record in ipairs(recordList) do
    local msgId = record.msgId
    if msgId == BattleCommand.rd_BattleCut or msgId == BattleCommand.rd_BattleInstantCut then
      local frameList = record.msgData and record.msgData.frameList
      if GetBoutAnchorNumber(frameList) == boutNumber then
        return recordIndex
      end
    end
  end
end

local function ProjectFromRecords(proj, recordList, startIndex, maxBout, snapshotMap)
  for recordIndex = startIndex, #recordList do
    local record = recordList[recordIndex]
    local msgId = record.msgId
    if msgId == BattleCommand.rd_BattleCut or msgId == BattleCommand.rd_BattleInstantCut then
      local frameList = record.msgData and record.msgData.frameList
      local anchorBout = GetBoutAnchorNumber(frameList)
      if anchorBout and not snapshotMap[anchorBout] and maxBout and maxBout < anchorBout then
        return
      end
      ApplyFrameList(proj, frameList)
      if anchorBout and not snapshotMap[anchorBout] then
        snapshotMap[anchorBout] = {
          recordIndex = recordIndex + 1,
          recoverData = MakeBoutRecoverData(proj, anchorBout)
        }
      end
    end
  end
end

function BattleReplaySeekUtils.BuildBoutSnapshots(initMsgData, recordList, snapShotZips)
  if not initMsgData or not recordList then
    return {}
  end
  local snapshotMap = {}
  local serverRecoverMap = UnpackSnapShotZips(snapShotZips)
  local serverBoutList = GetSortedServerBoutList(serverRecoverMap)
  if 0 == #serverBoutList then
    ProjectFromRecords(CreateProjection(initMsgData), recordList, 1, nil, snapshotMap)
    return snapshotMap
  end
  local firstServerBout = serverBoutList[1]
  ProjectFromRecords(CreateProjection(initMsgData), recordList, 1, firstServerBout - 1, snapshotMap)
  for i, serverBout in ipairs(serverBoutList) do
    local anchorIndex = FindBoutAnchorRecordIndex(recordList, serverBout)
    if not anchorIndex then
      Logger.Warn("BattleReplaySeekUtils 服务器快照回合在录像中无锚点 bout=%s，跳过该快照", tostring(serverBout))
    else
      local recoverData = NormalizeServerRecoverData(serverRecoverMap[serverBout], serverBout)
      snapshotMap[serverBout] = {
        recordIndex = anchorIndex + 1,
        recoverData = recoverData
      }
      local nextServerBout = serverBoutList[i + 1]
      local maxBout = nextServerBout and nextServerBout - 1 or nil
      ProjectFromRecords(CreateProjectionFromRecover(recoverData), recordList, anchorIndex + 1, maxBout, snapshotMap)
    end
  end
  local hasHole = false
  for _, serverBout in ipairs(serverBoutList) do
    if not snapshotMap[serverBout] then
      hasHole = true
      break
    end
  end
  if hasHole then
    Logger.Warn("BattleReplaySeekUtils 服务器快照未完全对齐，回退 InitData 全量投影补齐")
    local fallbackMap = {}
    ProjectFromRecords(CreateProjection(initMsgData), recordList, 1, nil, fallbackMap)
    for boutNumber, snap in pairs(fallbackMap) do
      if not snapshotMap[boutNumber] then
        snapshotMap[boutNumber] = snap
      end
    end
  end
  return snapshotMap
end

function BattleReplaySeekUtils.GetBoutList(snapshotMap)
  local boutList = {}
  for boutNumber in pairs(snapshotMap or {}) do
    table.insert(boutList, boutNumber)
  end
  table.sort(boutList)
  return boutList
end

function BattleReplaySeekUtils.UnpackSnapShotZips(snapShotZips)
  return UnpackSnapShotZips(snapShotZips)
end

function BattleReplaySeekUtils.FindNearestServerBout(serverRecoverMap, targetBout)
  if not serverRecoverMap or not targetBout then
    return nil
  end
  local nearest
  for boutNumber in pairs(serverRecoverMap) do
    if boutNumber <= targetBout and (not nearest or boutNumber > nearest) then
      nearest = boutNumber
    end
  end
  return nearest
end

function BattleReplaySeekUtils.FindBoutAnchorRecordIndex(recordList, boutNumber)
  return FindBoutAnchorRecordIndex(recordList, boutNumber)
end

function BattleReplaySeekUtils.NormalizeServerRecoverData(recoverData, boutNumber)
  return NormalizeServerRecoverData(recoverData, boutNumber)
end

function BattleReplaySeekUtils.BuildSegmentBoutSnapshots(baseRecoverData, initMsgData, recordList, maxBout, presetSnapshotMap)
  local snapshotMap = {}
  if presetSnapshotMap then
    for boutNumber, snap in pairs(presetSnapshotMap) do
      snapshotMap[boutNumber] = snap
    end
  end
  if not recordList then
    return snapshotMap
  end
  local proj
  if baseRecoverData then
    proj = CreateProjectionFromRecover(baseRecoverData)
  elseif initMsgData then
    proj = CreateProjection(initMsgData)
  else
    return snapshotMap
  end
  ProjectFromRecords(proj, recordList, 1, maxBout, snapshotMap)
  return snapshotMap
end

function BattleReplaySeekUtils.BuildLazySeekableBoutList(maxBout)
  local boutList = {}
  for boutNumber = 1, maxBout or 0 do
    table.insert(boutList, boutNumber)
  end
  return boutList
end

return BattleReplaySeekUtils
