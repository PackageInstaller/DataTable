using System.Collections.Generic;
using Azur.Gameplay.Condition;
using Azur.Gameplay.Rogue;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("肉鸽 获取肉鸽房间目标条件配置数值", 0)]
[Category("世界/肉鸽")]
[Description("肉鸽 从dungeon表中读取当前肉鸽房间胜利/失败条件的配置值")]
public class GetRogueChallengeConfig : WorldFlowNode
{
	public enum ERogueChallengeType
	{
		[InspectorName("无")]
		None,
		[InspectorName("失败条件")]
		Fail,
		[InspectorName("胜利条件")]
		Success
	}

	[Name("肉鸽条件类型", 0)]
	public ERogueChallengeType challengeType;

	[Name("条件配置值", 0)]
	public BBParameter<List<int>> m_ChallengConfigValue;

	private int m_Value;

	private bool m_Found;

	private ValueInput<int> m_ChallengeId;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnInput);
		AddValueOutput("成功获取", () => m_Found);
		AddValueOutput("配置值", () => m_Value);
		m_ChallengeId = AddValueInput<int>("条件id");
	}

	private void OnInput(Flow f)
	{
		m_Found = false;
		if (challengeType == ERogueChallengeType.None)
		{
			return;
		}
		TDDungeon curRoomDungeonConfig = RogueUtil.GetCurRoomDungeonConfig();
		if (curRoomDungeonConfig == null)
		{
			return;
		}
		string text = ((challengeType == ERogueChallengeType.Fail) ? curRoomDungeonConfig.failCondition : curRoomDungeonConfig.victoryCondition);
		if (string.IsNullOrWhiteSpace(text))
		{
			return;
		}
		ECondType value = (ECondType)m_ChallengeId.value;
		List<int> list = ConditionLogicStringParser.FindFirstConditionParams(text, value);
		if (list == null || list.Count < 2)
		{
			return;
		}
		if (m_ChallengConfigValue != null && m_ChallengConfigValue.value != null)
		{
			m_ChallengConfigValue.value.Clear();
			for (int i = 1; i < list.Count; i++)
			{
				m_ChallengConfigValue.value.Add(list.get_Item(i));
			}
		}
		m_Found = true;
		m_Value = list.get_Item(1);
	}
}
