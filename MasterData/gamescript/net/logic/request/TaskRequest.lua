local ProtoBase = require("Net.Base.ProtoBase")
local NetworkMgr = require("Network.NetworkMgr")
local TaskRequest, Super = System.NewClass("TaskRequest", ProtoBase)

function TaskRequest:OnTaskOpen()
  Logger.Proto("%s:OnTaskOpen: ", self.__name)
  return NetworkMgr.Instance.TaskModuleMgr:OnOpen()
end

function TaskRequest:OnTaskModuleOpen(taskSvrIdx)
  Logger.Proto("OnTaskModuleOpen:%s", taskSvrIdx)
  return NetworkMgr.Instance.TaskModuleMgr:OnOpenTaskModule(taskSvrIdx)
end

function TaskRequest:OnBatchGainPrize(modType, taskTidList)
  Logger.Proto("%s:OnBatchGainPrize: %s %s", self.__name, modType, table.tostring(taskTidList))
  return NetworkMgr.Instance.TaskModuleMgr:OnBatchGainPrize(modType, taskTidList)
end

function TaskRequest:OnTaskAwakerDelegate(uid, awakers)
  Logger.Proto("%s:OnTaskAwakerDelegate: %s %s", self.__name, uid, table.tostring(awakers, "", ""))
  return NetworkMgr.Instance.TaskModuleMgr:OnAwakerDelegate(uid, table.clone(awakers))
end

function TaskRequest:OnTaskRecallAwaker(uid)
  Logger.Proto("%s:OnTaskRecallAwaker: %s", self.__name, uid)
  return NetworkMgr.Instance.TaskModuleMgr:OnRecall(uid)
end

function TaskRequest:OnTaskGainPrize(uid, extraParams)
  Logger.Proto("%s:OnTaskGainPrize: %s, %s", self.__name, uid, table.tostring(extraParams))
  return NetworkMgr.Instance.TaskModuleMgr:OnGainPrize(uid, extraParams)
end

function TaskRequest:OnTaskGainAllPrize(taskSvrIdx)
  Logger.Proto("%s:OnTaskGainAllPrize: %s", self.__name, taskSvrIdx)
  return NetworkMgr.Instance.TaskModuleMgr:OnGainAllPrize(taskSvrIdx)
end

function TaskRequest:OnTaskAwakerDelegateBatch(tbl)
  Logger.Proto("%s:OnTaskAwakerDelegateBatch: %s", self.__name, table.tostring(tbl))
  return NetworkMgr.Instance.TaskModuleMgr:OnAwakerDelegateBatch(tbl)
end

return TaskRequest
