using System.Collections.Generic;
using System.Text;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Controller;
using GameLogic.GameModules.CharacterModule;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using UnityEngine;

namespace GameLogic.UI;

public class UI_Talent : UIBase
{
	private static readonly string SELECT_TALENT = "Select";

	[Header("天赋树")]
	public UICtrl_TalentGraph uiCtrl_graph;

	private Ctrl_Talent _ctrl;

	private StringBuilder _sb = new StringBuilder(10);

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
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Talent_RefreshTalentUseCount>(CallBack_RefreshUseCount);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Talent_RefreshTalentAttr>(CallBack_RefreshAttr);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Talent_UpdateTalent>(CallBack_UpdateTalent);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Talent_DeactiveAllTalents>(CallBack_DeactiveAllTalents);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Talent_RefreshSelect>(CallBack_RefreshSelect);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Talent_RefreshTalentPoint>(CallBack_RefreshTalentPoint);
		_ctrl = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Talent>();
	}

	public override void RequestData()
	{
		base.RequestData();
		_ctrl.RP_RequestData();
	}

	protected override void ShowOverlayProcess()
	{
		base.ShowOverlayProcess();
		_ctrl.RP_ShowOverlay();
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Talent_InitTalentGraph>(CallBack_InitGraph);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Talent_RefreshTalentTreeData>(CallBack_RefreshTreeData);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Talent_RefreshTalentUseCount>(CallBack_RefreshUseCount);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Talent_RefreshTalentAttr>(CallBack_RefreshAttr);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Talent_UpdateTalent>(CallBack_UpdateTalent);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Talent_DeactiveAllTalents>(CallBack_DeactiveAllTalents);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Talent_RefreshSelect>(CallBack_RefreshSelect);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Talent_RefreshTalentPoint>(CallBack_RefreshTalentPoint);
		_sb.Clear();
		_sb = null;
	}

	public void CB_ResetTalent()
	{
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

	private void CallBack_RefreshUseCount(int group, int count)
	{
	}

	private void CallBack_RefreshAttr(CharacterAttribute attrs, List<Skill> skills)
	{
	}

	private void CallBack_RefreshTalentPoint(int current, int max)
	{
		_sb.Clear();
		_sb.Append(current);
		_sb.Append('/');
		_sb.Append(max);
	}

	private void CallBack_UpdateTalent()
	{
		uiCtrl_graph.ActiveNode();
	}

	private void CallBack_DeactiveAllTalents()
	{
		uiCtrl_graph.DeactiveAllNode();
	}

	private void CallBack_RefreshSelect(TalentNode ori, TalentNode aft)
	{
		uiCtrl_graph.RefreshSelect(ori, aft);
		if (aft != null)
		{
			SetAnimState(SELECT_TALENT, val: true);
		}
		else
		{
			SetAnimState(SELECT_TALENT, val: false);
		}
	}

	public override void OpenAnimCompleted()
	{
		base.OpenAnimCompleted();
		PlayAnim("UI_Talent_Loop", 2);
	}
}
