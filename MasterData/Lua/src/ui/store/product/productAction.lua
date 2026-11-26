local this = {}

local function getCSharpModule()
  return AzurWorld.HomeMgr:GetHomeStore().ProductModule
end

function this:req_CSProtoAccessoryProductStart(buildGuid, productId, accGuid, callback)
  getCSharpModule():ReqAccessoryProductStart(buildGuid, productId, accGuid, function(errorCode)
    if callback then
      callback(errorCode)
    end
    L_ProductStore:call(L_ProductStore.event.accessoryProductCb)
  end)
end

function this:req_CSProtoProductStartImmediately(param, callback)
  local data = {
    guid = param.guid,
    product_id = param.productId,
    count = param.count
  }
  L_Net:sendMessage(MsgGenCode.CSProtoProductStart, data, function(rspData, errorCode)
    if callback then
      callback(rspData, errorCode)
    end
    L_ProductStore:call(L_ProductStore.event.productFinish)
  end)
end

function this:req_CSProtoProductFinish(buildingGuid, callback)
  local data = {guid = buildingGuid, is_all = true}
  L_Net:sendMessage(MsgGenCode.CSProtoProductFinish, data, function(rspData, errorCode)
    if callback then
      callback(rspData, errorCode)
    end
    L_ProductStore:call(L_ProductStore.event.productFinish)
  end)
end

function this:req_CSProtoProductFinishByPGuidList(buildingGuid, productGuids, callback)
  local data = {
    guid = buildingGuid,
    product_guids = productGuids,
    is_all = false
  }
  L_Net:sendMessage(MsgGenCode.CSProtoProductFinish, data, function(rspData, errorCode)
    if errorCode == L_Const.errorCode.ErrCodeSucc then
      L_ProductStore:call(L_ProductStore.event.productFinish)
    end
    if callback then
      callback(rspData, errorCode)
    end
  end)
end

function this:req_CSProtoProductCancel(buildingGuid, productGuids, callback)
  getCSharpModule():ReqProductCancel(buildingGuid, productGuids, function(errorCode)
    if callback then
      callback(errorCode)
    end
    L_ProductStore:call(L_ProductStore.event.productCancel)
  end)
end

function this:req_CSProtoSimpleProductStart(productId, count, selectMaterial, callback)
  getCSharpModule():ReqSimpleProductStart(productId, count, selectMaterial, function()
    if callback then
      callback()
    end
    L_ProductStore:call(L_ProductStore.event.quickProductStart)
  end)
end

function this:req_CSProtoSimpleProductCancel(index, callback)
  getCSharpModule():ReqSimpleProductCancel(index, function()
    if callback then
      callback()
    end
    L_ProductStore:call(L_ProductStore.event.quickProductCancel)
  end)
end

function this:rsp_onPetFinishProduct(data)
end

function this:rsp_onSyncFastProductData(data, errorCode)
end

function this:rsp_onSyncHomeFormulaInfo(data)
end

return this
