using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UI_CatalogMapDetail : UIBase
{
	private static readonly string TEXTURE_BG_PATH = "Catalog/Map";

	public UINode_areaTitle uiNode_inst;

	public UILabel uiLabel_name;

	public UILabel uiLabel_nameEn;

	public UITexture uiTexture_bg;

	public UILayoutTable uiLayout_context;

	private List<UIComponentBase> _listComp = new List<UIComponentBase>();

	private List<UINode_areaTitle> _listTitle = new List<UINode_areaTitle>();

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
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_CatalogMap_RefreshDetail>(CallBack_RefreshDetail);
		_ctrl = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_CatalogWorld>();
	}

	public override void RequestData()
	{
		base.RequestData();
		_ctrl.RP_RequestGeonomicsDetail();
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_CatalogMap_RefreshDetail>(CallBack_RefreshDetail);
		ClearComponent();
	}

	protected override void ShowOverlayProcess()
	{
		base.ShowOverlayProcess();
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIOverlay_Title });
		Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitle>()?.Invoke("UI_CatalogWorld_Geonomics", PrefabName);
	}

	private void CallBack_RefreshDetail(GameData_CatalogMap mapData, Dictionary<string, List<(int, string, string)>> dictContext)
	{
		if (mapData != null)
		{
			RefreshTitle(mapData);
			ClearComponent();
			UpdateUI(dictContext);
		}
	}

	private void RefreshTitle(GameData_CatalogMap mapData)
	{
		uiTexture_bg.mainTexture = GLMisc.LoadUITexture(mapData.texture, TEXTURE_BG_PATH);
		uiLabel_name.text = mapData.name;
		uiLabel_nameEn.text = mapData.nameEn;
	}

	private void ClearComponent()
	{
		for (int i = 0; i < _listComp.Count; i++)
		{
			GLMisc.ReleaseUIComponent(_listComp.get_Item(i));
		}
		_listComp.Clear();
		for (int j = 0; j < _listTitle.Count; j++)
		{
			Object.Destroy(_listTitle.get_Item(j).gameObject);
		}
		_listTitle.Clear();
	}

	private void UpdateUI(Dictionary<string, List<(int, string, string)>> dictContext)
	{
		if (dictContext == null || dictContext.Count == 0)
		{
			return;
		}
		foreach (KeyValuePair<string, List<(int, string, string)>> item in dictContext)
		{
			UINode_areaTitle uINode_areaTitle = Object.Instantiate(uiNode_inst, uiLayout_context.transform);
			uINode_areaTitle.RefreshData(item.Key);
			GLMisc.SetActive(uINode_areaTitle.gameObject, in_enable: true);
			_listTitle.Add(uINode_areaTitle);
			List<(int, string, string)> value = item.Value;
			if (value == null || value.Count <= 0)
			{
				continue;
			}
			for (int i = 0; i < value.Count; i++)
			{
				if (value.get_Item(i).Item1 == 1)
				{
					UIComponent_CatalogContext uIComponent = GLMisc.GetUIComponent<UIComponent_CatalogContext>(Name_UIComponent.UIComponent_CatalogContext, uiLayout_context.transform);
					if (uIComponent == null)
					{
						return;
					}
					uIComponent.RefreshData(value.get_Item(i).Item2, value.get_Item(i).Item3);
					_listComp.Add(uIComponent);
				}
				else if (value.get_Item(i).Item1 == 2)
				{
					UIComponent_CatalogArea uIComponent2 = GLMisc.GetUIComponent<UIComponent_CatalogArea>(Name_UIComponent.UIComponent_CatalogArea, uiLayout_context.transform);
					if (uIComponent2 == null)
					{
						return;
					}
					uIComponent2.RefreshData(value.get_Item(i).Item2, value.get_Item(i).Item3);
					_listComp.Add(uIComponent2);
				}
			}
		}
		uiLayout_context.Reposition();
	}
}
