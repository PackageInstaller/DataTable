using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Setting;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;

namespace Lens.Gameplay.UI;

public class CommonParser : IServerParser
{
	private HashSet<uint> m_ErrorCodes = new HashSet<uint> { 15465u, 15466u, 15467u };

	public void Dispose()
	{
	}

	public void OnSocket_503(int errorCode, SCPing o)
	{
	}

	public void OnSocket_9533(int errorCode, CSUint32 rsp)
	{
		if (rsp != null)
		{
			string errorCodeName = TDErrorCodeTable.GetErrorCodeName((int)rsp.u32);
			AzurWorld.FlymsgManager.ShowNormalMsg(errorCodeName);
		}
	}

	public void OnSocket_9568(int errorCode, CSUint32 rsp)
	{
		EventAdapter<ECommonNetEvent>.instance.Dispatch(ECommonNetEvent.sendErrCodeV2, VarList.Get() < (int)rsp.u32);
	}

	public void OnSocket_6134(int errorCode, SCExchangeGiftCode rsp)
	{
		uint statusCode = rsp.statusCode;
		if (statusCode == 0)
		{
			GameUtil.LogClientADEvent("gifrcode_redeem");
		}
		GameSettingUtil.ShowCDKResult(statusCode);
	}
}
