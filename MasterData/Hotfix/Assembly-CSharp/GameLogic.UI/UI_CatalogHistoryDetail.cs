using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UI_CatalogHistoryDetail : UIBase
{
	private static readonly float SHOW_ANIM_DELAY = 0.2f;

	private static readonly string TEXTURE_BG_PATH = "Catalog/History";

	public GameObject uiObj_tag;

	public UILabel uiLabel_tag;

	public UITexture uiTexture_bg;

	public UILabel uiLabel_time;

	public UILabel uiLabel_desc;

	public UILayoutTable uiLayout_context;

	private List<UIComponent_CatalogContext> _listContext = new List<UIComponent_CatalogContext>();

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
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_CatalogHistory_RefreshDetail>(CallBack_RefreshDetail);
		_ctrl = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_CatalogWorld>();
	}

	public override void RequestData()
	{
		base.RequestData();
		_ctrl.RP_RequestHistoryDetail();
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_CatalogHistory_RefreshDetail>(CallBack_RefreshDetail);
		ClearComponent();
	}

	protected override void ShowOverlayProcess()
	{
		base.ShowOverlayProcess();
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIOverlay_Title });
		Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitle>()?.Invoke("UI_CatalogWorld_History", PrefabName);
	}

	private void CallBack_RefreshDetail(GameData_CatalogHistory historyData)
	{
		if (historyData != null)
		{
			RefreshTitle(historyData);
			ClearComponent();
			UpdateUI(historyData);
		}
	}

	private void RefreshTitle(GameData_CatalogHistory historyData)
	{
		if (string.IsNullOrEmpty(historyData.tag))
		{
			GLMisc.SetActive(uiObj_tag, in_enable: false);
		}
		else
		{
			GLMisc.SetActive(uiObj_tag, in_enable: true);
			uiLabel_tag.text = historyData.tag;
		}
		uiTexture_bg.mainTexture = GLMisc.LoadUITexture(historyData.texture, TEXTURE_BG_PATH);
		uiLabel_time.text = historyData.time;
		uiLabel_desc.text = historyData.des;
	}

	private void ClearComponent()
	{
		for (int i = 0; i < _listContext.Count; i++)
		{
			GLMisc.ReleaseUIComponent(_listContext.get_Item(i));
		}
		_listContext.Clear();
	}

	private void UpdateUI(GameData_CatalogHistory historyData)
	{
		if (historyData == null || historyData.context == null)
		{
			return;
		}
		for (int i = 0; i < historyData.context.Length; i++)
		{
			if (!string.IsNullOrEmpty(historyData.context[i]))
			{
				string[] array = historyData.context[i].Split(';');
				if (array.Length >= 2)
				{
					CreateComponent(array[0], array[1]);
				}
			}
		}
		uiLayout_context.Reposition();
	}

	private void CreateComponent(string title, string content)
	{
		UIComponent_CatalogContext uIComponent = GLMisc.GetUIComponent<UIComponent_CatalogContext>(Name_UIComponent.UIComponent_CatalogContext, uiLayout_context.transform);
		if (!(uIComponent == null))
		{
			uIComponent.RefreshData(title, content);
			_listContext.Add(uIComponent);
		}
	}

	private void PlayShowAnim(List<UIComponent_CatalogContext> listContext)
	{
		if (listContext != null)
		{
			for (int i = 0; i < listContext.Count; i++)
			{
				listContext.get_Item(i).Show((float)i * SHOW_ANIM_DELAY);
			}
		}
	}
}
