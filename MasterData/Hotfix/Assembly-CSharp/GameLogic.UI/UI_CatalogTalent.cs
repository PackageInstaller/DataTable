using System;
using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Controller;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UI_CatalogTalent : UIBase
{
	private static readonly string SELECT_TALENT = "Select";

	[Header("天赋树")]
	public UICtrl_TalentGraph uiCtrl_graph;

	public Transform trans_desNode;

	public UILabel label_name;

	public UILabel label_des;

	private Ctrl_Talent _ctrl;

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
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Talent_InitTalentGraph>(CallBack_InitGraph);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Talent_RefreshTalentTreeData>(CallBack_RefreshTreeData);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Talent_RefreshSelect>(CallBack_RefreshSelect);
		GLMisc.SetActive(trans_desNode, in_enable: false);
		_ctrl = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Talent>();
	}

	protected override void ShowOverlayProcess()
	{
		base.ShowOverlayProcess();
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIOverlay_Title });
		Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitle>()?.Invoke("UI_CatalogTalentTitle", PrefabName);
	}

	public override void RequestData()
	{
		base.RequestData();
		_ctrl.RP_RequestData();
	}

	protected override void showEndProcess(bool withAnim, Action finish)
	{
		base.showEndProcess(withAnim, finish);
		Singleton<SignalManager>.Get().Find<Signal_Flush_GrowUp_ShowCharacterMiddle>()?.Invoke(isMiddle: false);
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Talent_InitTalentGraph>(CallBack_InitGraph);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Talent_RefreshTalentTreeData>(CallBack_RefreshTreeData);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Talent_RefreshSelect>(CallBack_RefreshSelect);
	}

	public void CB_CancelSelect()
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_Talent_CheckDetail>()?.Invoke(null);
	}

	private void CallBack_InitGraph(int graphId, int buddyId)
	{
		uiCtrl_graph.LoadTalentTrees(graphId, buddyId);
	}

	private void CallBack_RefreshTreeData(Dictionary<int, List<TalentNode>> treeData1, Dictionary<int, List<TalentNode>> treeData2, Dictionary<int, List<TalentNode>> treeData3)
	{
		uiCtrl_graph.RefreshTreeData(treeData1, treeData2, treeData3);
	}

	private void CallBack_RefreshSelect(TalentNode ori, TalentNode aft)
	{
		uiCtrl_graph.RefreshSelect(ori, aft);
		if (aft != null)
		{
			SetAnimState(SELECT_TALENT, val: true);
			GLMisc.SetActive(trans_desNode, in_enable: true);
			GLMisc.SetText(label_name, aft.Data.name);
			GLMisc.SetText(label_des, aft.Data.desc);
		}
		else
		{
			SetAnimState(SELECT_TALENT, val: false);
			GLMisc.SetActive(trans_desNode, in_enable: false);
		}
	}
}
