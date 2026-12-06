using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule.DataCache;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UIComponent_MonthCard : UIComponentBase
{
	[Header("未购买")]
	public Transform trans_noActive;

	[Header("已购买")]
	public Transform trans_active;

	public UILabel label_time;

	private int _limit = -1;

	private bool _isLock;

	private bool _isSellOut;

	private int _boughtCount;

	public GameData_Item CItem { get; private set; }

	public CSV_shop Data { get; private set; }

	public override void DoClick()
	{
		base.DoClick();
		if (_isLock)
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
			{
				Localization.Get("UI_PlayerLevel_NotEnough"),
				string.Empty
			});
		}
		else if (_isSellOut)
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
			{
				Localization.Get("CS_AutoExportText164"),
				string.Empty
			});
		}
		else
		{
			BuyClick();
		}
	}

	public void RefreshData(CSV_shop protoData, int boughtCount)
	{
		Data = protoData;
		if (protoData == null)
		{
			GLMisc.SetActive(transform, in_enable: false);
			return;
		}
		if (!Singleton<SignRewardManager>.Get().MonthlyCardActive)
		{
			GLMisc.SetActive(trans_noActive, in_enable: true);
			GLMisc.SetActive(trans_active, in_enable: false);
			return;
		}
		GLMisc.SetActive(trans_noActive, in_enable: false);
		GLMisc.SetActive(trans_active, in_enable: true);
		long monthlyCardUntil = Singleton<SignRewardManager>.Get().MonthlyCardUntil;
		GLMisc.SetText(label_time, GLMisc.GetRemainDay(monthlyCardUntil));
	}

	private void BuyClick()
	{
		CommonUI.OpenMallItemBuyGiftPack(Data, null, _limit, _boughtCount);
	}

	public override void Reset()
	{
	}
}
