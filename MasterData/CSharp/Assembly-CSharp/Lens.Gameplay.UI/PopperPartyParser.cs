using Protocal.Cs;

namespace Lens.Gameplay.UI;

public class PopperPartyParser : IServerParser
{
	private PopperPartyStore Store => StoreManager.GetStore<PopperPartyStore>();

	public void SCProtoPopperPartyStateSync(int errorCode, PopperPartyStateInfo rsp)
	{
		Store.SCProtoPopperPartyStateSync(errorCode, rsp);
	}

	public void SCProtoPopperPartySkillSync(int errorCode, PopperPartySkill rsp)
	{
		Store.SCProtoPopperPartySkillSync(errorCode, rsp);
	}

	public void SCProtoPopperPartyPlayerStateSync(int errorCode, PopperPartyPlayerStateInfo rsp)
	{
		Store.SCProtoPopperPartyPlayerStateSync(errorCode, rsp);
	}

	public void SCProtoPopperPartyBompSync(int errorCode, PopperPartyBompInfo rsp)
	{
		Store.SCProtoPopperPartyBompSync(errorCode, rsp);
	}

	public void SCProtoToastNotify(int errorCode, ToastNotify rsp)
	{
		Store.SCProtoToastNotify(errorCode, rsp);
	}

	public void OnSCProtoPopperPartySettlementSync(int errorCode, PopperPartySettlementSync rsp)
	{
		Store.OnSCProtoPopperPartySettlementSync(errorCode, rsp);
	}

	public void CSProtoPopperPartyMonitorSync(int errorCode, PopperPartyMonitorSync rsp)
	{
		Store.CSProtoPopperPartyMonitorSync(errorCode, rsp);
	}

	public void CSProtoPopperPartyKickNotify(int errorCode, ProtoNullRsp rsp)
	{
		Store.CSProtoPopperPartyKickNotify(errorCode, rsp);
	}

	public void SCProtoPopperPartyOutsideDataSync(int errorCode, PopperPartyOutsideData rsp)
	{
		Store.SCProtoPopperPartyOutsideDataSync(errorCode, rsp);
	}

	public void Dispose()
	{
	}
}
