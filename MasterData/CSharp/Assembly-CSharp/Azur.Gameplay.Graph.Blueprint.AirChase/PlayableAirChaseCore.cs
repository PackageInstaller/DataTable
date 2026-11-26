using System.Collections.Generic;
using System.Linq;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint.AirChase;

[Icon("Biking", false, "")]
[Color("FFB6C1")]
[Name("飞行追逐 核心", 0)]
[Category("世界/玩法")]
[Description("飞行追逐 核心")]
public class PlayableAirChaseCore : WorldUpdatableFlowNode
{
	public BBParameter<AirChaseMain> airChaseMain;

	[Name("功能选择", 0)]
	[GatherPortsCallback]
	public AirChaseFuncEnum funcEnum;

	private ValueInput<EntityHandle> m_MonsterEntity;

	private FlowOutput m_Output;

	private Dictionary<int, AirChaseNodeConfig> m_MonsterNodeConfig = new Dictionary<int, AirChaseNodeConfig>();

	private Dictionary<int, AirChaseNodeConfig> m_PlayerNodeConfig = new Dictionary<int, AirChaseNodeConfig>();

	private Vector3 m_PlayerStartPos;

	protected override void RegisterPorts()
	{
		switch (funcEnum)
		{
		case AirChaseFuncEnum.InitConfig:
			AddFlowInput("初始化配置", InitConfig);
			break;
		case AirChaseFuncEnum.InitPlayer:
			AddFlowInput("玩家初始化", InitPlayer);
			break;
		case AirChaseFuncEnum.InitMonster:
			AddFlowInput("凶鸟初始化", InitMonster);
			m_MonsterEntity = AddValueInput<EntityHandle>("凶鸟Entity");
			break;
		case AirChaseFuncEnum.FlyBegin:
			AddFlowInput("飞行开始", FlyBegin);
			break;
		case AirChaseFuncEnum.Reset:
			AddFlowInput("重置玩法", ResetPlayable);
			break;
		case AirChaseFuncEnum.SetTeam:
			AddFlowInput("设置编队", SetTeam);
			break;
		}
		m_Output = AddFlowOutput("out");
	}

	protected override void OnUpdate(float deltaTime)
	{
		airChaseMain.value.Update(deltaTime);
	}

	private void ResetPlayable(Flow flow)
	{
		airChaseMain.value.Reset();
		m_Output.Call(flow);
	}

	private void InitConfig(Flow f)
	{
		InitPlayerConfig();
		InitMonsterConfig();
		airChaseMain.value.InitConfig(m_PlayerNodeConfig, m_MonsterNodeConfig, m_PlayerStartPos);
		StartUpdateRunning();
		m_Output.Call(f);
	}

	private void InitPlayerConfig()
	{
		PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
		if (playableUnit == null)
		{
			return;
		}
		List<PlayableObject> list = playableUnit.FindPlayableObjects("Waypoint");
		list.Sort((PlayableObject x, PlayableObject y) => x.id.CompareTo(y.id));
		for (int num = 0; num < list.Count; num++)
		{
			PlayableObject playableObject2 = list.get_Item(num);
			AirChaseNodeConfig airChaseNodeConfig = new AirChaseNodeConfig
			{
				index = num + 1,
				location = playableObject2.Pos
			};
			List<KeyValuePair<string, string>> listKT = new List<KeyValuePair<string, string>>();
			playableObject2.GetBlueprintStringParam().ToKeyValueList(ref listKT);
			foreach (KeyValuePair<string, string> item in listKT)
			{
				switch (item.Key)
				{
				case "PlayerQTESuccessAnim":
					airChaseNodeConfig.playerSuccessAnim = item.Value;
					break;
				case "PlayerQTEFailAnim":
					airChaseNodeConfig.playerFailAnim = item.Value;
					break;
				case "MonsterQTESuccessAnim":
					airChaseNodeConfig.monsterSuccessAnim = item.Value;
					break;
				case "MonsterQTEFailAnim":
					airChaseNodeConfig.monsterFailAnim = item.Value;
					break;
				case "CameraBlendAnim":
					airChaseNodeConfig.cameraBlendAnim = item.Value;
					break;
				case "CameraQTESuccessAnim":
					airChaseNodeConfig.cameraSuccessAnim = item.Value;
					break;
				case "CameraQTEFailAnim":
					airChaseNodeConfig.cameraFailAnim = item.Value;
					break;
				}
			}
			List<KeyValuePair<string, int>> listKT2 = new List<KeyValuePair<string, int>>();
			playableObject2.GetBlueprintIntParam().ToKeyValueList(ref listKT2);
			foreach (KeyValuePair<string, int> item2 in listKT2)
			{
				switch (item2.Key)
				{
				case "Action":
					airChaseNodeConfig.action = (AirChaseNodeActionEnum)item2.Value;
					break;
				case "AlertStoryId":
					airChaseNodeConfig.storyAlertId = item2.Value;
					break;
				case "QTESuccessStoryId":
					airChaseNodeConfig.storySuccessId = item2.Value;
					break;
				case "QTEFailStoryId":
					airChaseNodeConfig.storyFailId = item2.Value;
					break;
				}
			}
			List<KeyValuePair<string, float>> listKT3 = new List<KeyValuePair<string, float>>();
			playableObject2.GetBlueprintFloatParam().ToKeyValueList(ref listKT3);
			foreach (KeyValuePair<string, float> item3 in listKT3)
			{
				if (item3.Key == "PlayerCameraBlendDelayTime")
				{
					airChaseNodeConfig.playerCameraBlendDelayTime = item3.Value;
				}
			}
			m_PlayerNodeConfig.Add(airChaseNodeConfig.index, airChaseNodeConfig);
		}
		list = playableUnit.FindPlayableObjects("PlayerStartPos");
		if (list.Count != 1)
		{
			MJLog.LogError("@@@@@ 飞行追逐 ");
		}
		else
		{
			m_PlayerStartPos = list.First().Pos;
		}
	}

	private void InitMonsterConfig()
	{
		PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
		if (playableUnit == null)
		{
			return;
		}
		List<PlayableObject> list = playableUnit.FindPlayableObjects("WaypointMonster");
		list.Sort((PlayableObject x, PlayableObject y) => x.id.CompareTo(y.id));
		for (int num = 0; num < list.Count; num++)
		{
			PlayableObject playableObject2 = list.get_Item(num);
			AirChaseNodeConfig airChaseNodeConfig = new AirChaseNodeConfig
			{
				index = num + 1,
				location = playableObject2.Pos
			};
			List<KeyValuePair<string, string>> listKT = new List<KeyValuePair<string, string>>();
			playableObject2.GetBlueprintStringParam().ToKeyValueList(ref listKT);
			foreach (KeyValuePair<string, string> item in listKT)
			{
				if (item.Key == "MonsterAttackAnim")
				{
					airChaseNodeConfig.monsterAttackAnim = item.Value;
				}
			}
			List<KeyValuePair<string, int>> listKT2 = new List<KeyValuePair<string, int>>();
			playableObject2.GetBlueprintIntParam().ToKeyValueList(ref listKT2);
			foreach (KeyValuePair<string, int> item2 in listKT2)
			{
				if (item2.Key == "Action")
				{
					airChaseNodeConfig.action = (AirChaseNodeActionEnum)item2.Value;
				}
			}
			List<KeyValuePair<string, float>> listKT3 = new List<KeyValuePair<string, float>>();
			playableObject2.GetBlueprintFloatParam().ToKeyValueList(ref listKT3);
			foreach (KeyValuePair<string, float> item3 in listKT3)
			{
				string key = item3.Key;
				if (!(key == "MonsterAttackDelayTime"))
				{
					if (key == "MonsterFlyTime")
					{
						airChaseNodeConfig.monsterFlyTime = item3.Value;
					}
				}
				else
				{
					airChaseNodeConfig.monsterAttackDelayTime = item3.Value;
				}
			}
			m_MonsterNodeConfig.Add(airChaseNodeConfig.index, airChaseNodeConfig);
		}
	}

	private void InitPlayer(Flow flow)
	{
		airChaseMain.value.InitPlayer();
		m_Output.Call(flow);
	}

	private void InitMonster(Flow flow)
	{
		EntityHandle entityHandle = m_MonsterEntity?.value;
		if (entityHandle == null || !(entityHandle.entity is MonsterEntity))
		{
			MJLog.LogError("@@@@@ 飞行追逐 凶鸟还未加载!");
			return;
		}
		airChaseMain.value.InitMonster(m_MonsterEntity.value);
		m_Output.Call(flow);
	}

	private void FlyBegin(Flow flow)
	{
		airChaseMain.value.FlyBegin();
		m_Output.Call(flow);
	}

	private void SetTeam(Flow flow)
	{
		m_Output.Call(flow);
	}
}
