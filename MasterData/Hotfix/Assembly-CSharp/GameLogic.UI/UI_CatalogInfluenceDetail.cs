using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UI_CatalogInfluenceDetail : UIBase
{
	private static readonly string TEXTURE_BG_PATH = "Catalog/Influence";

	public UILabel uiLabel_name;

	public UITexture uiTexture_bg;

	public UILabel uiLabel_intro;

	public GameObject uiObj_role;

	public UIGrid uiGrid_role;

	public GameObject uiObj_sub;

	public UILabel uiLabel_sub;

	public GameObject uiObj_relation;

	public UILabel uiLabel_relation;

	public UILayoutTable uiLayout;

	private List<UIComponent_CatalogRole> _listRole = new List<UIComponent_CatalogRole>();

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
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_CatalogInfluence_RefreshDetail>(CallBack_RefreshDetail);
		_ctrl = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_CatalogWorld>();
	}

	public override void RequestData()
	{
		base.RequestData();
		_ctrl.RP_RequestInfluenceDetail();
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_CatalogInfluence_RefreshDetail>(CallBack_RefreshDetail);
		ClearRoles();
	}

	protected override void ShowOverlayProcess()
	{
		base.ShowOverlayProcess();
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIOverlay_Title });
		Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitle>()?.Invoke("UI_CatalogWorld_Influence", PrefabName);
	}

	private void CallBack_RefreshDetail(GameData_CatalogInfluence influenceData, List<GameData_CatalogRoles> listMember)
	{
		if (influenceData != null)
		{
			RefreshInfo(influenceData);
			RefreshRoles(listMember);
			RefreshSub(influenceData.sub);
			RefreshRelation(influenceData.relation);
			uiLayout.Reposition();
		}
	}

	private void RefreshInfo(GameData_CatalogInfluence influenceData)
	{
		if (influenceData != null)
		{
			uiLabel_name.text = influenceData.name;
			uiTexture_bg.mainTexture = GLMisc.LoadUITexture(influenceData.logo, TEXTURE_BG_PATH);
			uiLabel_intro.text = influenceData.intro;
		}
	}

	private void RefreshRoles(List<GameData_CatalogRoles> listRole)
	{
		ClearRoles();
		if (listRole == null || listRole.Count == 0)
		{
			GLMisc.SetActive(uiObj_role, in_enable: false);
			return;
		}
		GLMisc.SetActive(uiObj_role, in_enable: true);
		UpdateRoles(listRole);
	}

	private void RefreshSub(string sub)
	{
		if (string.IsNullOrEmpty(sub))
		{
			GLMisc.SetActive(uiObj_sub, in_enable: false);
			return;
		}
		GLMisc.SetActive(uiObj_sub, in_enable: true);
		uiLabel_sub.text = sub.Replace("^^", "\n");
	}

	private void RefreshRelation(string relation)
	{
		if (string.IsNullOrEmpty(relation))
		{
			GLMisc.SetActive(uiObj_relation, in_enable: false);
			return;
		}
		GLMisc.SetActive(uiObj_relation, in_enable: true);
		uiLabel_relation.text = relation.Replace("^^?", "\n");
	}

	private void ClearRoles()
	{
		for (int i = 0; i < _listRole.Count; i++)
		{
			GLMisc.ReleaseUIComponent(_listRole.get_Item(i));
		}
		_listRole.Clear();
	}

	private void UpdateRoles(List<GameData_CatalogRoles> listRole)
	{
		if (listRole != null)
		{
			for (int i = 0; i < listRole.Count; i++)
			{
				CreateRoleComponent(listRole.get_Item(i));
			}
			uiGrid_role.Reposition();
		}
	}

	private void CreateRoleComponent(GameData_CatalogRoles role)
	{
		if (role != null)
		{
			UIComponent_CatalogRole uIComponent = GLMisc.GetUIComponent<UIComponent_CatalogRole>(Name_UIComponent.UIComponent_CatalogRole, uiGrid_role.transform);
			if (!(uIComponent == null))
			{
				uIComponent.RefreshData(role);
				_listRole.Add(uIComponent);
			}
		}
	}
}
