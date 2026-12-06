using Framework.Helper;
using Framework.Signal;
using GameLogic.Controller;
using GameLogic.GameModules.MessageModule;
using UnityEngine;

namespace GameLogic.UI;

public class UIPop_SearchID : UIBase
{
	[Header("自身ID")]
	public UILabel uiLabel_selfId;

	[Header("ID搜索")]
	public UILabel uiLabel_search;

	public UIInput uiInput_search;

	private Ctrl_Tips _ctrl;

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Friend_SearchID>(CallBack_RefreshData);
		_ctrl = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Tips>();
		uiInput_search.value = string.Empty;
		uiInput_search.defaultText = Localization.Get("UI_InputID");
	}

	public override void RequestData()
	{
		base.RequestData();
		_ctrl.RP_RequestSearchIDData();
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Friend_SearchID>(CallBack_RefreshData);
	}

	public void CB_Confirm()
	{
		if (string.IsNullOrEmpty(uiInput_search.value))
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
			{
				Name_FloatText.InvalidID,
				string.Empty
			});
		}
		else
		{
			_ctrl.RP_SearchFriend(uiInput_search.value);
			closeMe();
		}
	}

	public void CB_Cancel()
	{
		closeMe();
	}

	private void CallBack_RefreshData(string id)
	{
		uiLabel_selfId.text = id;
	}
}
