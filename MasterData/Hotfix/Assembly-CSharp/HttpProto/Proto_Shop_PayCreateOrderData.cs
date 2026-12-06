using System;

namespace HttpProto;

[Serializable]
public class Proto_Shop_PayCreateOrderData
{
	public SDKBridge.platformResult platformResult;

	public Proto_Shop_PayOderInof orderInfo;
}
