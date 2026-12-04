#define LOG_PUBLISH
using CSnap.Client;
using CSnap.Core;
using Google.Protobuf;
using ProtoCsmsg;

namespace Model;

public class ModelGM : ModelBase
{
	private bool _isTestPrologue;

	public bool IsTestPrologue
	{
		get
		{
			return _isTestPrologue;
		}
		set
		{
			_isTestPrologue = value;
		}
	}

	protected override void Ctor()
	{
		BindServerMessage(typeof(SC_GMCommand), On_SC_GMCommand);
		BindServerMessage(typeof(SC_GMNotifyServerTime), On_SC_GMNotifyServerTime);
	}

	protected override void Dtor()
	{
		UnbindServerMessage(typeof(SC_GMCommand), On_SC_GMCommand);
		UnbindServerMessage(typeof(SC_GMNotifyServerTime), On_SC_GMNotifyServerTime);
	}

	protected override void OnReset()
	{
		_isTestPrologue = false;
	}

	public void CS_GMCommand(string command)
	{
		CS_GMCommand cS_GMCommand = GenericPool<ProtoCsmsg.CS_GMCommand>.Get();
		cS_GMCommand.Param = command;
		NetManager.Instance.Send(cS_GMCommand);
		GenericPool<ProtoCsmsg.CS_GMCommand>.Release(cS_GMCommand, collectionCheck: false);
	}

	private void On_SC_GMCommand(IMessage iMsg)
	{
		SC_GMCommand sC_GMCommand = (SC_GMCommand)iMsg;
		if (sC_GMCommand.ErrorCode != 0)
		{
			CSnapLogInstance.Error("SC_GMCommand Error:{0}", sC_GMCommand.ErrorCode.ToString());
			MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_GMCommand.ErrorCode);
		}
	}

	private void On_SC_GMNotifyServerTime(IMessage iMsg)
	{
		Util.SetServerTime(((SC_GMNotifyServerTime)iMsg).NowTime);
	}

	public void On_CS_GMDelivery(int payId)
	{
		string command = string.Format($"recharge {payId}");
		CS_GMCommand(command);
	}
}
