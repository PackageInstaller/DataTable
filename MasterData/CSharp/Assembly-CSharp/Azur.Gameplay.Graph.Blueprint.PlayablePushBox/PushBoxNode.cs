using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.Log;
using Azur.Gameplay.WorldPlayable;
using Azur.Gameplay.WorldPlayable.PushBox;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint.PlayablePushBox;

[Serializable]
[Name("推箱子玩法 主模块", 0)]
[Category("世界/玩法")]
[Description("推箱子玩法主要模块 用以初始化和提供玩法中事件回调")]
public class PushBoxNode : BasePlayableFlowNode
{
	[Name("交互id-开启玩法", 0)]
	public BBParameter<int> interactionIdBox;

	[Name("交互id-箱子移动", 0)]
	public BBParameter<int> boxMoveInteractId;

	[Name("交互id-按压板", 0)]
	public BBParameter<int> interactionIdObstacle;

	[Name("交互btnName-开启玩法", 0)]
	public BBParameter<string> btnNameBox;

	[Name("交互btnName-箱子移动", 0)]
	public BBParameter<string> btnNameBoxMove;

	[Name("交互btnName-按压板", 0)]
	public BBParameter<string> btnNameObstacle;

	[Name("相机震动-箱子受击", 0)]
	public BBParameter<PushBoxCameraShakeData> shakeHit;

	[Name("相机震动-箱子停止", 0)]
	public BBParameter<PushBoxCameraShakeData> shakeStop;

	[Name("相机震动-箱子受阻", 0)]
	public BBParameter<PushBoxCameraShakeData> shakeHitBlock;

	[Name("箱子-总数", 0)]
	public BBParameter<int> boxShowCount;

	[Name("箱子-初始", 0)]
	public BBParameter<string> animBoxInit;

	[Name("箱子-升起", 0)]
	public BBParameter<string> animBoxRise;

	[Name("箱子-漂浮", 0)]
	public BBParameter<string> animBoxFloat;

	[Name("箱子-左移", 0)]
	public BBParameter<string> animBoxLeft;

	[Name("箱子-右移", 0)]
	public BBParameter<string> animBoxRight;

	[Name("箱子-前移", 0)]
	public BBParameter<string> animBoxForward;

	[Name("箱子-后移", 0)]
	public BBParameter<string> animBoxBack;

	[Name("箱子-停止", 0)]
	public BBParameter<string> animBoxStop;

	[Name("箱子-到终点", 0)]
	public BBParameter<string> animBoxEnd;

	[Name("箱子-受击抖动", 0)]
	public BBParameter<string> animBoxHit;

	[Name("移动曲线", 0)]
	public BBParameter<AnimationCurve> moveCurve;

	[Name("按压板-上升", 0)]
	public BBParameter<string> animObstacleUp;

	[Name("按压板-下降", 0)]
	public BBParameter<string> animObstacleDown;

	[Name("按压板-下砸", 0)]
	public BBParameter<string> animObstacleHitDown;

	[Name("终点-出现", 0)]
	public BBParameter<string> animDesAppear;

	[Name("终点-消失", 0)]
	public BBParameter<string> animDesDisappear;

	private FlowOutput m_OnModuleInit;

	private FlowOutput m_OnModuleStart;

	private FlowOutput m_OnBoxArrive;

	private FlowOutput m_OnModuleStop;

	private FlowOutput m_OnModuleFinish;

	private PushBox m_PushBox;

	protected override void RegisterPorts()
	{
		base.RegisterPorts();
		AddFlowInput("初始化", OnInitInput);
		AddFlowInput("重置", OnResetInput);
		m_OnModuleInit = AddFlowOutput("初始化完成时");
		m_OnModuleStart = AddFlowOutput("交互开始玩法时");
		m_OnBoxArrive = AddFlowOutput("箱子到达终点时");
		m_OnModuleStop = AddFlowOutput("中止玩法时");
		m_OnModuleFinish = AddFlowOutput("完成时");
		AddValueOutput("箱子总数", () => boxShowCount.value);
	}

	protected override void OnStart()
	{
		base.OnStart();
		if (Playable == null)
		{
			MJLog.LogError("{0} onStart找不到所属的玩法unit,这个节点只能被使用在玩法蓝图内!graph:{1},graphTarget:{2}", GetType().Name, graph?.name, graph?.graphTarget, ELogModule.Playable);
			return;
		}
		PlayableModuleComponent component = Playable.GetComponent<PlayableModuleComponent>();
		if (component == null)
		{
			MJLog.LogError("{0} onStart获取不到PlayableModuleComponent,添加玩法module失败!graph:{1},graphTarget:{2}", GetType().Name, graph?.name, graph?.graphTarget, ELogModule.Playable);
		}
		else
		{
			m_PushBox = component.AddPlayableModule<PushBox>();
		}
	}

	protected override void OnStop()
	{
		base.OnStop();
		m_PushBox = null;
	}

	private void OnResetInput(Flow flow)
	{
		m_PushBox.Restart();
	}

	private void OnInitInput(Flow flow)
	{
		PushBox pushBox = m_PushBox;
		if (pushBox != null && pushBox.CurState == EPbState.None)
		{
			List<PushBoxObjectConfig> playableObjConfigs = GetPlayableObjConfigs();
			PushBoxCfgData pushBoxCfgData = PushBoxCfgConverter.ConvertToPushBoxCfgData(Playable.node.m_StringParams, Playable.node.m_FloatParams, playableObjConfigs);
			pushBoxCfgData.boxInitInteractId = interactionIdBox.value;
			pushBoxCfgData.boxMoveInteractId = boxMoveInteractId.value;
			pushBoxCfgData.obstacleInteractId = interactionIdObstacle.value;
			pushBoxCfgData.boxInitBtnName = btnNameBox.value;
			pushBoxCfgData.boxMoveBtnName = btnNameBoxMove.value;
			pushBoxCfgData.obstacleBtnName = btnNameObstacle.value;
			pushBoxCfgData.boxMoveSpeedCurve = moveCurve.value;
			pushBoxCfgData.cameraShakeHit = shakeHit.value;
			pushBoxCfgData.cameraShakeStop = shakeStop.value;
			pushBoxCfgData.cameraShakeHitBlock = shakeHitBlock.value;
			PushBoxCfgData pushBoxCfgData2 = pushBoxCfgData;
			if (pushBoxCfgData2.stateData == null)
			{
				pushBoxCfgData2.stateData = new PushBoxStateData();
			}
			pushBoxCfgData.stateData.InitFromNode(animBoxInit.value, animBoxRise.value, animBoxFloat.value, animBoxLeft.value, animBoxRight.value, animBoxForward.value, animBoxBack.value, animBoxStop.value, animBoxEnd.value, animBoxHit.value, animObstacleUp.value, animObstacleDown.value, animObstacleHitDown.value, animDesAppear.value, animDesDisappear.value);
			pushBoxCfgData.onInit = OnModuleInit;
			pushBoxCfgData.onStart = OnModuleStart;
			pushBoxCfgData.onArrive = OnBoxArrive;
			pushBoxCfgData.onStop = OnModuleStop;
			pushBoxCfgData.onFinish = OnModuleFinish;
			m_PushBox.Init(pushBoxCfgData);
		}
	}

	private List<PushBoxObjectConfig> GetPlayableObjConfigs()
	{
		List<PushBoxObjectConfig> list = new List<PushBoxObjectConfig>();
		IEnumerable<PlayableObjectBase> values = Playable.node.unit.playableObjectDic.Values;
		List<KeyValuePair<string, string>> stringList = AzurCollectionPool<List<KeyValuePair<string, string>>, KeyValuePair<string, string>>.Get();
		List<KeyValuePair<string, bool>> boolList = AzurCollectionPool<List<KeyValuePair<string, bool>>, KeyValuePair<string, bool>>.Get();
		foreach (PlayableObjectBase item2 in values)
		{
			stringList.Clear();
			boolList.Clear();
			Dictionary<string, string> stringDic = GetStringDic(item2, ref stringList);
			Dictionary<string, bool> boolDic = GetBoolDic(item2, ref boolList);
			PushBoxObjectConfig item = new PushBoxObjectConfig
			{
				id = item2.id,
				tag = item2.tag,
				stringParams = stringDic,
				boolParams = boolDic
			};
			list.Add(item);
		}
		AzurCollectionPool<List<KeyValuePair<string, string>>, KeyValuePair<string, string>>.Release(stringList);
		AzurCollectionPool<List<KeyValuePair<string, bool>>, KeyValuePair<string, bool>>.Release(boolList);
		return list;
	}

	private Dictionary<string, bool> GetBoolDic(PlayableObjectBase obj, ref List<KeyValuePair<string, bool>> boolList)
	{
		string blueprintBoolParam = obj.GetBlueprintBoolParam();
		if (blueprintBoolParam != null)
		{
			blueprintBoolParam.ToKeyValueList(ref boolList);
			if (boolList.Count > 0)
			{
				Dictionary<string, bool> dictionary = AzurCollectionPool<Dictionary<string, bool>, KeyValuePair<string, bool>>.Get();
				dictionary.Clear();
				{
					foreach (KeyValuePair<string, bool> @bool in boolList)
					{
						if (!string.IsNullOrEmpty(@bool.Key))
						{
							dictionary.TryAdd(@bool.Key, @bool.Value);
						}
					}
					return dictionary;
				}
			}
		}
		return null;
	}

	private Dictionary<string, string> GetStringDic(PlayableObjectBase obj, ref List<KeyValuePair<string, string>> stringList)
	{
		string blueprintStringParam = obj.GetBlueprintStringParam();
		if (blueprintStringParam != null)
		{
			blueprintStringParam.ToKeyValueList(ref stringList);
			if (stringList.Count > 0)
			{
				Dictionary<string, string> dictionary = AzurCollectionPool<Dictionary<string, string>, KeyValuePair<string, string>>.Get();
				dictionary.Clear();
				{
					foreach (KeyValuePair<string, string> @string in stringList)
					{
						if (!string.IsNullOrEmpty(@string.Key))
						{
							dictionary.TryAdd(@string.Key, @string.Value);
						}
					}
					return dictionary;
				}
			}
		}
		return null;
	}

	private void OnModuleInit(int showCount)
	{
		boxShowCount.value = showCount;
		m_OnModuleInit.Call(default);
	}

	private void OnModuleStart()
	{
		m_OnModuleStart.Call(default);
	}

	private void OnBoxArrive()
	{
		m_OnBoxArrive.Call(default);
	}

	private void OnModuleStop()
	{
		m_OnModuleStop.Call(default);
	}

	private void OnModuleFinish()
	{
		m_OnModuleFinish.Call(default);
	}
}
