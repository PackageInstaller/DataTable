using System;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Controller;
using GameLogic.GameModules.MessageModule;
using UnityEngine;

namespace GameLogic.UI;

public class UI_CatalogWorld : UIBase
{
	public UIWidget[] arrWidget_entry = new UIWidget[3];

	public Animation[] arrAnim_entry = new Animation[3];

	private Ctrl_CatalogWorld _ctrl;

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
		_ctrl = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_CatalogWorld>();
	}

	protected override void showBeginProcess(bool withAnim, bool invisible, Action finish)
	{
		base.showBeginProcess(withAnim, invisible, finish);
		for (int i = 0; i < arrWidget_entry.Length; i++)
		{
			arrWidget_entry[i].alpha = 0f;
		}
		for (int j = 0; j < arrAnim_entry.Length; j++)
		{
			int idx = j;
			DelayInvoke((float)idx * 0.05f + 0.1f, () =>
			{
				if (arrAnim_entry[idx] != null)
				{
					arrAnim_entry[idx].Play();
				}
			});
		}
	}

	public override void Term()
	{
		base.Term();
		UI_CatalogMenu.ViewTime_world = Time.realtimeSinceStartup - _showBeginTime;
	}

	protected override void ShowOverlayProcess()
	{
		base.ShowOverlayProcess();
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIOverlay_Title });
		Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitle>()?.Invoke("UI_CatalogWorld", PrefabName);
	}

	public void CB_OpenHistory()
	{
		_ctrl.RP_GotoHistory();
	}

	public void CB_OpenGeonomics()
	{
		_ctrl.RP_GotoGeonomics();
	}

	public void CB_OpenInfluence()
	{
		_ctrl.RP_GotoInfluence();
	}

	public void CB_OpenNouns()
	{
		_ctrl.RP_GotoNouns();
	}
}
