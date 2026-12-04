using System;

namespace IQIGame.Onigao.GamePlay;

[Serializable]
public class LoginRequesCreateOrderData : LoginRequestBaseData
{
	public string areaId;

	public string serverId;

	public string uid;

	public string pid;

	public string pname;

	public int goodsId;

	public string extraParams;

	public override string methodName => "/client/create_recharge_order";
}
