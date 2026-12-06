using System.Collections.Generic;
using Framework.Helper;
using GameLogic.GameModules.OnlineModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using HttpProto;

public class UIPop_ExchangeCode : UIBase
{
	public UIInput uiInput_sign;

	public override void Init()
	{
		base.Init();
		uiInput_sign.defaultText = GLMisc.StringText("UIPop_ExchangeCode_AutoExportText1");
	}

	public override void Term()
	{
		base.Term();
	}

	public void CB_Confirm()
	{
		string value = uiInput_sign.value;
		if (!string.IsNullOrEmpty(value))
		{
			Proto_ExchangeCode_CDK(value);
		}
	}

	private void Proto_ExchangeCode_CDK(string code)
	{
		string url = HttpProto.Proto_ExchangeCode_CDK.GetUrl(code);
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_ExchangeCode_CDK proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1 && proto.DATA != null)
			{
				if (proto.DATA.item_list != null)
				{
					Singleton<PlayerManager>.Get().Master.PackageSubSystem.UpdateData_numIncrease(proto.DATA.item_list);
					CommonUI.ShowRewardList(new List<ProtoData_Item>(proto.DATA.item_list));
				}
				uiInput_sign.value = "";
				uiInput_sign.defaultText = GLMisc.StringText("UIPop_ExchangeCode_AutoExportText1");
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		});
	}

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}
}
