using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.Dungeon;
using Azur.Gameplay.GameEvent;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("显示战斗挑战目标", 0)]
[Category("世界/副本")]
[Description("显示战斗挑战目标,由战斗驱动显示下一个目标，全部目标都成功")]
public class TeachingChallengeNode : WorldFlowNode
{
	private ValueInput<string> m_ChallengeString;

	private FlowOutput m_FailOut;

	private FlowOutput m_SuccessOut;

	private ValueInput<int> m_MaxStage;

	private Dictionary<int, string> m_ChallengeShowStrList = new Dictionary<int, string>();

	private Flow m_Flow;

	private int m_CurrentStage;

	private int m_MaxCount;

	private List<int> m_IdList = new List<int>();

	private List<int> m_GuideList = new List<int>();

	private List<int> m_FinallyList = new List<int>();

	private int m_Index;

	protected override void RegisterPorts()
	{
		m_ChallengeString = AddValueInput<string>("需要显示的挑战目标");
		m_MaxStage = AddValueInput<int>("显示的最大挑战数量");
		m_FailOut = AddFlowOutput("挑战目标失败");
		m_SuccessOut = AddFlowOutput("挑战目标成功");
		AddFlowInput("挑战目标显示开始", OnInput);
	}

	private void OnInput(Flow f)
	{
		m_Flow = f;
		m_CurrentStage = 0;
		UnpackChallengeStr(m_ChallengeString.value, ref m_ChallengeShowStrList);
		if (m_ChallengeShowStrList == null || m_ChallengeShowStrList.Count == 0)
		{
			m_FailOut.Call(f);
			return;
		}
		status = Status.Running;
		EventAdapter<EBattleEvents>.instance.Listen(EBattleEvents.DungeonConditionBattle, OnChallenge);
	}

	private bool UnpackChallengeStr(string str, ref Dictionary<int, string> challenge)
	{
		str.ToDict(ref challenge, ';', ':');
		return true;
	}

	private void OnChallenge(EBattleEvents id, VarList args)
	{
		if (id != EBattleEvents.DungeonConditionBattle)
		{
			return;
		}
		int num = args.GetInt(0);
		int num2 = args.GetInt(1);
		if (m_CurrentStage != num)
		{
			m_Index = 0;
			m_GuideList.Clear();
			ClearChallenge();
			m_CurrentStage = num;
			m_MaxCount = args.GetInt(2);
			if (m_MaxCount == 0)
			{
				m_MaxCount = 1;
			}
			RefreshChallenge(m_Index, num2);
			m_GuideList.Add(num2);
			m_IdList.Add(m_Index);
			if (m_CurrentStage + 1 >= m_MaxStage.value)
			{
				m_FinallyList.Add(m_Index);
			}
			m_Index++;
		}
		else if (!m_GuideList.Contains(num2))
		{
			m_MaxCount = args.GetInt(2);
			if (m_MaxCount == 0)
			{
				m_MaxCount = 1;
			}
			RefreshChallenge(m_Index, num2);
			m_GuideList.Add(num2);
			m_IdList.Add(m_Index);
			if (m_CurrentStage + 1 >= m_MaxStage.value)
			{
				m_FinallyList.Add(m_Index);
			}
			m_Index++;
		}
	}

	private void RefreshChallenge(int index, int guide)
	{
		IDungeonPlayingManager dungeonPlayingManager = AzurWorld.DungeonMgr.GetDungeonPlayingManager();
		if (dungeonPlayingManager == null)
		{
			m_FailOut.Call(m_Flow);
			return;
		}
		IDungeonComponent component = dungeonPlayingManager.GetComponent(EDungeonComponentType.DungeonTarget);
		if (component == null)
		{
			m_FailOut.Call(m_Flow);
			return;
		}
		DungeonTargetSetData dungeonTargetSetData = ClassManager.Get<DungeonTargetSetData>();
		dungeonTargetSetData.groupType = EChallengeType.TimeLimited;
		dungeonTargetSetData.index = index;
		dungeonTargetSetData.languageKey = m_ChallengeShowStrList.get_Item(guide);
		dungeonTargetSetData.condition = 60015 + "#" + m_CurrentStage + "#" + guide + "#" + m_MaxCount;
		dungeonTargetSetData.callback = OnSuccessCallback;
		component.Refresh(dungeonTargetSetData);
		ClassManager.Free(dungeonTargetSetData);
	}

	private void ClearChallenge()
	{
		for (int i = 0; i < m_IdList.Count; i++)
		{
			IDungeonPlayingManager dungeonPlayingManager = AzurWorld.DungeonMgr.GetDungeonPlayingManager();
			if (dungeonPlayingManager == null)
			{
				m_IdList.Clear();
				return;
			}
			IDungeonComponent component = dungeonPlayingManager.GetComponent(EDungeonComponentType.DungeonTarget);
			if (component == null)
			{
				m_IdList.Clear();
				return;
			}
			DungeonTargetSetStatus dungeonTargetSetStatus = ClassManager.Get<DungeonTargetSetStatus>();
			dungeonTargetSetStatus.index = m_IdList.get_Item(i);
			dungeonTargetSetStatus.state = EChallengeState.Hide;
			component.Refresh(dungeonTargetSetStatus);
			ClassManager.Free(dungeonTargetSetStatus);
		}
		m_IdList.Clear();
	}

	private void OnSuccessCallback(int idx, bool isSuccess)
	{
		if (isSuccess && m_CurrentStage + 1 >= m_MaxStage.value && CheckSuccess(idx))
		{
			status = Status.Success;
			m_SuccessOut.Call(m_Flow);
		}
	}

	private bool CheckSuccess(int idx)
	{
		if (m_FinallyList.Contains(idx))
		{
			m_FinallyList.Remove(idx);
		}
		return m_FinallyList.Count == 0;
	}

	protected override void OnStop()
	{
		EventAdapter<EBattleEvents>.instance.Cancel(EBattleEvents.DungeonConditionBattle, OnChallenge);
		m_ChallengeShowStrList.Clear();
		m_CurrentStage = 0;
		m_MaxCount = 0;
		ClearChallenge();
		m_GuideList.Clear();
		m_Index = 0;
	}
}
