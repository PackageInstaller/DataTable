using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;

namespace GameLogic.UI;

public class UI_CatalogHistory : UIBase
{
	public UIGrid uiGrid;

	private List<UIComponent_CatalogHistory> _listHistory = new List<UIComponent_CatalogHistory>();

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
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_CatalogHistory_RefreshList>(CallBack_RefreshHistory);
		_ctrl = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_CatalogWorld>();
	}

	public override void RequestData()
	{
		base.RequestData();
		_ctrl.RP_RequestHistory();
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_CatalogHistory_RefreshList>(CallBack_RefreshHistory);
		ClearComponent();
	}

	protected override void ShowOverlayProcess()
	{
		base.ShowOverlayProcess();
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIOverlay_Title });
		Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitle>()?.Invoke("UI_CatalogWorld_History", PrefabName);
	}

	private void CallBack_RefreshHistory(List<GameData_CatalogHistory> listHistory)
	{
		ClearComponent();
		UpdateUI(listHistory);
		PlayAnim();
	}

	private void ClearComponent()
	{
		for (int i = 0; i < _listHistory.Count; i++)
		{
			GLMisc.ReleaseUIComponent(_listHistory.get_Item(i));
		}
		_listHistory.Clear();
	}

	private void UpdateUI(List<GameData_CatalogHistory> listHistory)
	{
		if (listHistory != null)
		{
			for (int i = 0; i < listHistory.Count; i++)
			{
				CreateComponent(listHistory.get_Item(i), i < listHistory.Count - 1);
			}
			uiGrid.Reposition();
		}
	}

	private void CreateComponent(GameData_CatalogHistory historyData, bool next)
	{
		if (historyData != null)
		{
			UIComponent_CatalogHistory uIComponent = GLMisc.GetUIComponent<UIComponent_CatalogHistory>(Name_UIComponent.UIComponent_CatalogHistory, uiGrid.transform);
			if (!(uIComponent == null))
			{
				uIComponent.RefreshData(historyData, next);
				uIComponent.PlayHide();
				_listHistory.Add(uIComponent);
			}
		}
	}

	private void PlayAnim()
	{
		for (int i = 0; i < _listHistory.Count; i++)
		{
			int idx = i;
			DelayInvoke((float)idx * 0.05f + 0.1f, () =>
			{
				if (_listHistory.get_Item(idx) != null)
				{
					_listHistory.get_Item(idx).PlayShow();
				}
			});
		}
	}
}
