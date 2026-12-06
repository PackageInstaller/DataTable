using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;

namespace GameLogic.UI;

public class UI_CatalogNouns : UIBase
{
	public UILayoutTable uiLayout;

	public UIPanel uiPanel;

	private List<UIComponent_CatalogNoun> _listNoun = new List<UIComponent_CatalogNoun>();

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
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_CatalogNouns_RefreshList>(CallBack_RefreshNouns);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_CatalogNouns_ClickDetail>(CallBack_ClickDetail);
		_ctrl = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_CatalogWorld>();
	}

	public override void RequestData()
	{
		base.RequestData();
		_ctrl.RP_RequestNouns();
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_CatalogNouns_RefreshList>(CallBack_RefreshNouns);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_CatalogNouns_ClickDetail>(CallBack_ClickDetail);
		ClearComponent();
	}

	protected override void ShowOverlayProcess()
	{
		base.ShowOverlayProcess();
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIOverlay_Title });
		Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitle>()?.Invoke("UI_CatalogWorld_Nouns", PrefabName);
	}

	private void CallBack_RefreshNouns(List<GameData_CatalogNouns> listNoun)
	{
		ClearComponent();
		UpdateUI(listNoun);
		PlayAnim();
	}

	private void CallBack_ClickDetail(int id)
	{
		if (_listNoun == null || _listNoun.Count == 0)
		{
			return;
		}
		for (int i = 0; i < _listNoun.Count; i++)
		{
			if (_listNoun.get_Item(i).ID == id)
			{
				_listNoun.get_Item(i).CheckFold();
			}
			else
			{
				_listNoun.get_Item(i).Fold();
			}
		}
		uiLayout.Reposition();
	}

	private void ClearComponent()
	{
		for (int i = 0; i < _listNoun.Count; i++)
		{
			GLMisc.ReleaseUIComponent(_listNoun.get_Item(i));
		}
		_listNoun.Clear();
	}

	private void UpdateUI(List<GameData_CatalogNouns> listNoun)
	{
		if (listNoun != null)
		{
			for (int i = 0; i < listNoun.Count; i++)
			{
				CreateComponent(listNoun.get_Item(i));
			}
			uiLayout.Reposition();
		}
	}

	private void CreateComponent(GameData_CatalogNouns nounData)
	{
		if (nounData != null)
		{
			UIComponent_CatalogNoun uIComponent = GLMisc.GetUIComponent<UIComponent_CatalogNoun>(Name_UIComponent.UIComponent_CatalogNoun, uiLayout.transform);
			if (!(uIComponent == null))
			{
				uIComponent.RefreshData(nounData, uiPanel.depth + 3);
				uIComponent.PlayHide();
				_listNoun.Add(uIComponent);
			}
		}
	}

	private void PlayAnim()
	{
		for (int i = 0; i < _listNoun.Count; i++)
		{
			int idx = i;
			DelayInvoke((float)idx * 0.05f + 0.1f, () =>
			{
				if (_listNoun.get_Item(idx) != null)
				{
					_listNoun.get_Item(idx).PlayShow();
				}
			});
		}
	}
}
