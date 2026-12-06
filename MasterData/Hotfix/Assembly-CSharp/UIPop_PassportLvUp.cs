using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UIPop_PassportLvUp : UIBase
{
	public UILabel label_level;

	public GameObject uiObj_main;

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_PassportLvUp_RefreshPanel>(CallBack_RefreshPanel);
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_PassportLvUp_RefreshPanel>(CallBack_RefreshPanel);
	}

	public void CallBack_RefreshPanel(int _level)
	{
		GLMisc.SetText(label_level, _level.ToString());
		PlayAnim("UIPop_PassportLvUp_Loop", 1);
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
