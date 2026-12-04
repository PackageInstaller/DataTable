#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Gameplay;
using CSnap.Setting;
using CustomGamePlay;
using Main.Client;
using Newtonsoft.Json;
using UnityEngine;
using cfg.client;
using cfg.common;

namespace CSnap.Client;

public class GuideManager : CSnap.Core.MonoSingleton<GuideManager>
{
	public enum GUIDE_TYPE
	{
		GUIDE_COMMON
	}

	private int guideFlowPrepareData;

	public string FlowName;

	public int GuideGroupId;

	public int GuideStepId;

	public List<int> GuideDataList = new List<int>();

	public eNoviceOrVeteran NoviceOrVeteran;

	private bool _guiding;

	private List<int> _lstCompleteGuide;

	private Dictionary<int, List<int>> _dcCompleteBattleGuide;

	private FlowCreateParamStruct lobbyFlowParam;

	private Dictionary<int, int> _dcCompleteGuideModeCount;

	private Dictionary<int, ModeCountRecord> _dcModePlayCountDic;

	private bool m_HasRoleLoginInitDta;

	public static bool FlowLegal = true;

	private PlayerInputType btnIndex;

	private bool battleBtnForcePoint;

	private InputService_Mobile _inputServiceMobile;

	private InputButtonInfo btnInfo;

	private int delayTimeMs;

	private long triggerMilliseconds;

	private Dictionary<int, int> _dcGuideTargetMode;

	private HashSet<int> _setGuideGameMode = new HashSet<int>();

	private Dictionary<int, LobbyGuideNodeBase> _dcLobbyGuideNodes = new Dictionary<int, LobbyGuideNodeBase>();

	private LobbyGuideNodeGroup _currentLobbyGuideNodeGroup;

	private Dictionary<int, int> _dcLobbyGuideStartId = new Dictionary<int, int>();

	private Dictionary<int, List<int>> _dcLobbyGuideIdsByGroup = new Dictionary<int, List<int>>();

	private List<int> _lstLobbyGuideGroupIdSorted = new List<int>();

	public bool Guiding
	{
		get
		{
			return _guiding;
		}
		set
		{
			_guiding = value;
		}
	}

	public int CurGuideTargetMode
	{
		get
		{
			if (_dcGuideTargetMode.TryGetValue(GuideGroupId, out var value))
			{
				return value;
			}
			return 0;
		}
	}

	public bool HasRoleLoginInitDta
	{
		set
		{
			m_HasRoleLoginInitDta = true;
		}
	}

	protected override void Init()
	{
		guideFlowPrepareData = 0;
		_lstCompleteGuide = new List<int>();
		_dcCompleteBattleGuide = new Dictionary<int, List<int>>();
		_dcCompleteGuideModeCount = new Dictionary<int, int>();
		_dcModePlayCountDic = new Dictionary<int, ModeCountRecord>();
		_dcGuideTargetMode = new Dictionary<int, int>();
		lobbyFlowParam = new FlowCreateParamStruct
		{
			Path = "Client_Guide_Flow",
			FlowType = EFlowControllerType.Guide,
			IntParam = 0,
			ForceChange = false
		};
		Signals.Get<GuideCompleteDataInit>().AddListener(InitGuideDataList);
		Signals.Get<FlowGuideCompleteSignal>().AddListener(GuideDataRefresh);
		foreach (Guide data in PbConfigManager.GetTables().TbGuide.DataList)
		{
			if (data.TargetGameMode > 0)
			{
				_dcGuideTargetMode.Add(data.GroupId, data.TargetGameMode);
				_setGuideGameMode.Add(data.TargetGameMode);
			}
		}
		Signals.Get<FlowGuideGroupStepJump>().AddListener(OnJumpLobbyGuide);
	}

	protected override void Dispose()
	{
		Signals.Get<GuideCompleteDataInit>().RemoveListener(InitGuideDataList);
		Signals.Get<FlowGuideCompleteSignal>().RemoveListener(GuideDataRefresh);
		Signals.Get<FlowGuideGroupStepJump>().RemoveListener(OnJumpLobbyGuide);
		ClearGuideData();
		guideFlowPrepareData = 0;
		_dcGuideTargetMode.Clear();
		_setGuideGameMode.Clear();
	}

	public FlowCreateParamStruct GetLobbyGuideParamStruct()
	{
		return lobbyFlowParam;
	}

	public void StartLobbyGuideFlow()
	{
		if (RuntimeSetting<GameSetting>.inst.enableGuide)
		{
			InitLobbyGuide();
		}
	}

	public void InitGuideDataList(List<int> data)
	{
		GuideDataList = data;
	}

	public void GuideDataRefresh(int guideGroupId, bool force)
	{
		if (GuideDataList == null)
		{
			return;
		}
		bool flag = GuideDataList.Contains(guideGroupId);
		if (!(!force & flag))
		{
			if (!flag)
			{
				GuideDataList.Add(guideGroupId);
			}
			int typeId = (int)((Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() == 6) ? DSConnectionBlackBoard.GameMapId : 0);
			CheckGuideGroupNext(guideGroupId, typeId);
		}
	}

	public void SetCurrentFlowName(string flowName)
	{
		Reset();
		FlowName = flowName;
		Signals.Get<WaitGuideServerRecord>().Dispatch(flowName);
	}

	public void SetCurrentGuideStep(int guideGroupId, int guideStepId)
	{
		GuideGroupId = guideGroupId;
		GuideStepId = guideStepId;
		Signals.Get<FlowGuideSetCurrentStepSignal>().Dispatch(guideGroupId, guideStepId);
	}

	public void Reset()
	{
		FlowName = null;
		GuideGroupId = 0;
		GuideStepId = 0;
		_guiding = false;
		GuideDataList.Clear();
		guideFlowPrepareData = 0;
		btnIndex = PlayerInputType.ButtonNum;
		btnInfo = null;
		battleBtnForcePoint = false;
		delayTimeMs = 0;
		triggerMilliseconds = 0L;
	}

	public void ClearGuideData()
	{
		Reset();
		_lstCompleteGuide.Clear();
		_dcCompleteBattleGuide.Clear();
		_dcCompleteGuideModeCount.Clear();
		_dcModePlayCountDic.Clear();
		ReleaseCurrrentGuideGroup();
		_dcLobbyGuideIdsByGroup.Clear();
		_dcLobbyGuideStartId.Clear();
		_lstLobbyGuideGroupIdSorted.Clear();
		m_HasRoleLoginInitDta = false;
	}

	public void BeginGuide(int groupId, int stepId = 1, int typeId = 0)
	{
		if (!Guiding && CheckGuideGroupOpen(groupId, typeId))
		{
			Signals.Get<FlowGuideGroupStepJump>().Dispatch(groupId, stepId);
		}
	}

	public bool TryBeginGuide(int groupId, int stepId = 1, int typeId = 0)
	{
		if (Guiding)
		{
			return false;
		}
		if (CheckGuideGroupOpen(groupId, typeId))
		{
			Signals.Get<FlowGuideGroupStepJump>().Dispatch(groupId, stepId);
			return true;
		}
		return false;
	}

	public void BeginGuideByBusiness(int groupId, int stepId = 1, int typeId = 0)
	{
		if (!Guiding && CheckGuideGroupOpen(groupId, typeId))
		{
			Signals.Get<FlowGuideGroupStepJump>().Dispatch(groupId, stepId);
		}
	}

	public void FinishAllGuideGroup()
	{
		Signals.Get<FlowGuideJumpCurrentGuideStep>().Dispatch();
		Signals.Get<FlowForceCompleteCurrentSignal>().Dispatch();
		if (GuideGroupId > 0)
		{
			Signals.Get<FlowGuideCompleteSignal>().Dispatch(GuideGroupId, arg2: true);
		}
		GuideGroupId = 0;
		Guiding = false;
		foreach (Guide data in PbConfigManager.GetTables().TbGuide.DataList)
		{
			if (data.TypeId == 0)
			{
				RecordGuideData(data.GroupId, 0);
			}
		}
		Signals.Get<FlowGuideCompleteSignalToServer>().Dispatch(1, 0);
	}

	public void FinishCurrentGuideGroup()
	{
		if (GuideGroupId > 0 && !IsGuideGroupFinish(GuideGroupId))
		{
			Signals.Get<FlowForceCompleteCurrentSignal>().Dispatch();
			Guiding = false;
			Signals.Get<FlowGuideCompleteSignal>().Dispatch(GuideGroupId, arg2: true);
			int arg = (int)((Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() == 6) ? DSConnectionBlackBoard.GameMapId : 0);
			Signals.Get<FlowGuideCompleteSignalToServer>().Dispatch(GuideGroupId, arg);
		}
	}

	public bool IsGuideGroupFinish(int guideGroupId)
	{
		int typeId = (int)((Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() == 6) ? DSConnectionBlackBoard.GameMapId : 0);
		return IsGuideGroupFinish(guideGroupId, typeId);
	}

	public bool IsGuideGroupFinish(int guideGroupId, int typeId)
	{
		if (typeId == 0)
		{
			return _lstCompleteGuide.Contains(guideGroupId);
		}
		if (_dcCompleteBattleGuide.TryGetValue(typeId, out var value))
		{
			if (guideGroupId == -1)
			{
				return true;
			}
			return value.Contains(guideGroupId);
		}
		return false;
	}

	public bool IsGuideFinished(int guideGroupId, int typeId = 0)
	{
		if (RuntimeSetting<GameSetting>.inst.enableGuide)
		{
			return IsGuideGroupFinish(guideGroupId, typeId);
		}
		return true;
	}

	public bool HasFinishedPostGuide(int guideGroupId)
	{
		int num = _lstLobbyGuideGroupIdSorted.IndexOf(guideGroupId);
		if (num != -1)
		{
			for (int i = 0; i < num; i++)
			{
				if (IsGuideGroupFinish(_lstLobbyGuideGroupIdSorted.get_Item(i), 0))
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool IsGuideTargetMode(int modeId)
	{
		return _setGuideGameMode.Contains(modeId);
	}

	public int GuideTargetMode(int groupId)
	{
		int value = 0;
		_dcGuideTargetMode.TryGetValue(groupId, out value);
		return value;
	}

	public void RecordGuideData(int guideGroupId, int typeId)
	{
		if (typeId == 0)
		{
			if (!_lstCompleteGuide.Contains(guideGroupId))
			{
				_lstCompleteGuide.Add(guideGroupId);
			}
			return;
		}
		if (!_dcCompleteBattleGuide.ContainsKey(typeId))
		{
			_dcCompleteBattleGuide.Add(typeId, new List<int>());
		}
		List<int> list = _dcCompleteBattleGuide.get_Item(typeId);
		if (!list.Contains(guideGroupId))
		{
			list.Add(guideGroupId);
		}
	}

	public void GMRecordGuideDataClear(int typeId)
	{
		if (typeId == 0)
		{
			CSnapLogInstance.Error("[引导][GuideManager] 清空局外标记，重登恢复");
			_lstCompleteGuide.Clear();
		}
		else if (_dcCompleteBattleGuide.ContainsKey(typeId))
		{
			CSnapLogInstance.Error($"[引导][GuideManager] 清空{typeId}标记，重登恢复");
			_dcCompleteBattleGuide.set_Item(typeId, (List<int>)null);
		}
	}

	public void DeSerializeGuideData(string serverSource)
	{
		foreach (KeyValuePair<int, List<int>> item in JsonConvert.DeserializeObject<Dictionary<int, List<int>>>(serverSource))
		{
			if (item.Key == 0)
			{
				foreach (int item2 in item.Value)
				{
					if (!_lstCompleteGuide.Contains(item2))
					{
						_lstCompleteGuide.Add(item2);
					}
				}
				continue;
			}
			if (!_dcCompleteBattleGuide.ContainsKey(item.Key))
			{
				_dcCompleteBattleGuide.Add(item.Key, new List<int>());
			}
			List<int> list = _dcCompleteBattleGuide.get_Item(item.Key);
			foreach (int item3 in item.Value)
			{
				if (!list.Contains(item3))
				{
					list.Add(item3);
				}
			}
		}
	}

	public string SerializeGuideStringData()
	{
		Dictionary<int, List<int>> dictionary = new Dictionary<int, List<int>>();
		dictionary.set_Item(0, new List<int>(_lstCompleteGuide));
		foreach (KeyValuePair<int, List<int>> item in _dcCompleteBattleGuide)
		{
			dictionary.set_Item(item.Key, new List<int>(item.Value));
		}
		return JsonConvert.SerializeObject(dictionary).Replace(" ", "").Replace("\r", "")
			.Replace("\n", "");
	}

	public bool CheckGuideGroupOpen(int guideGroupId, int typeId)
	{
		Guide guide = PbConfigManager.GetTables().TbGuide.Get(guideGroupId, typeId);
		if (guide == null)
		{
			return false;
		}
		foreach (int item in guide.PreGroup)
		{
			if (!IsGuideGroupFinish(item, typeId))
			{
				return false;
			}
		}
		return true;
	}

	public bool IsForceGuideMap(int mapId)
	{
		foreach (GuideMap data in PbConfigManager.GetTables().TbGuideMap.DataList)
		{
			if (data.MapId == mapId && data.IngameGuide)
			{
				if (data.IngameOnlyOnce && IsGuideGroupFinish(-1, mapId))
				{
					return false;
				}
				return true;
			}
		}
		return false;
	}

	public bool IsSettlementGuideMap(int mapId, out int guideGroupId, out bool onlyWin)
	{
		guideGroupId = -1;
		onlyWin = false;
		foreach (GuideMap data in PbConfigManager.GetTables().TbGuideMap.DataList)
		{
			if (data.MapId == mapId && data.SettlementGuid)
			{
				guideGroupId = data.SettlementGuidId;
				onlyWin = data.OnlyWin;
				if (data.SettlementOnlyOnce && IsGuideGroupFinish(guideGroupId))
				{
					return false;
				}
				return true;
			}
		}
		return false;
	}

	private bool CheckGuideGroupNext(int guideGroupId, int typeId)
	{
		Guide guide = PbConfigManager.GetTables().TbGuide.Get(guideGroupId, typeId);
		if (guide == null)
		{
			return false;
		}
		if (guide.PostGroup <= 0)
		{
			return false;
		}
		if (!IsGuideGroupFinish(guide.PostGroup, typeId))
		{
			return TryBeginGuide(guide.PostGroup, 1, typeId);
		}
		return false;
	}

	private void InitLobbyGuide()
	{
		if (_dcLobbyGuideStartId.Count == 0)
		{
			TbGuideNode tbGuideNode = PbConfigManager.GetTables().TbGuideNode;
			foreach (GuideNode data2 in tbGuideNode.DataList)
			{
				if (data2.GuideGroupId > 0 && data2.GuideStepId == 1 && !_dcLobbyGuideStartId.ContainsKey(data2.GuideGroupId))
				{
					_dcLobbyGuideStartId.set_Item(data2.GuideGroupId, data2.ID);
					_dcLobbyGuideIdsByGroup.set_Item(data2.GuideGroupId, new List<int>());
					CollectOutputNodeIds(data2, _dcLobbyGuideIdsByGroup.get_Item(data2.GuideGroupId), tbGuideNode);
				}
			}
		}
		if (_lstLobbyGuideGroupIdSorted.Count != 0)
		{
			return;
		}
		List<Guide> dataList = PbConfigManager.GetTables().TbGuide.DataList;
		Dictionary<int, int> dctPostGroup = new Dictionary<int, int>(dataList.Count);
		int num = -1;
		foreach (Guide data in dataList)
		{
			if (data.TypeId != 0)
			{
				continue;
			}
			if (data.PreGroup.Count > 0)
			{
				data.PreGroup.ForEach((int preGroupId) =>
				{
					if (!dctPostGroup.ContainsKey(preGroupId))
					{
						dctPostGroup.set_Item(preGroupId, data.GroupId);
					}
				});
			}
			else
			{
				num = data.GroupId;
			}
		}
		HashSet<int> visited = new HashSet<int>();
		if (num != -1)
		{
			TopoSort(num);
		}
		void TopoSort(int groupId)
		{
			if (!visited.Contains(groupId))
			{
				visited.Add(groupId);
				if (dctPostGroup.TryGetValue(groupId, out var value))
				{
					TopoSort(value);
				}
				_lstLobbyGuideGroupIdSorted.Add(groupId);
			}
		}
	}

	private void CollectOutputNodeIds(GuideNode curData, List<int> lst, TbGuideNode tb)
	{
		if (lst.Contains(curData.ID))
		{
			return;
		}
		lst.Add(curData.ID);
		if (curData.PostNodes.Count == 0)
		{
			return;
		}
		foreach (KeyValuePair<string, int> postNode in curData.PostNodes)
		{
			GuideNode guideNode = tb.Get(postNode.Value);
			if (guideNode != null)
			{
				CollectOutputNodeIds(guideNode, lst, tb);
			}
		}
	}

	public void GMJumpLobbyGuideForce(int guideGroupId, int guideStepId)
	{
		if (Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() != 3)
		{
			return;
		}
		if (guideStepId != 1)
		{
			CSnapLogInstance.Error($"[引导][GuideManager]局外引导不支持跳转至中途步骤 GroupId[{guideGroupId}], StepId[{guideStepId}]");
			return;
		}
		InitLobbyGuide();
		if (!_dcLobbyGuideStartId.ContainsKey(guideGroupId))
		{
			CSnapLogInstance.Error($"[引导][GuideManager]不存在的引导 GroupId[{guideGroupId}]");
			return;
		}
		if (_currentLobbyGuideNodeGroup != null && _currentLobbyGuideNodeGroup.GuideGroupId != guideGroupId)
		{
			ReleaseCurrrentGuideGroup();
		}
		DoStartGuideGroup(guideGroupId);
	}

	private void OnJumpLobbyGuide(int guideGroupId, int guideStepId)
	{
		if (Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() != 3)
		{
			return;
		}
		if (guideStepId != 1)
		{
			CSnapLogInstance.Error($"[引导][GuideManager]局外引导不支持跳转至中途步骤 GroupId[{guideGroupId}], StepId[{guideStepId}]");
			return;
		}
		if (_currentLobbyGuideNodeGroup != null && _currentLobbyGuideNodeGroup.GuideGroupId != guideGroupId)
		{
			ReleaseCurrrentGuideGroup();
		}
		if (IsGuideGroupFinish(guideGroupId))
		{
			CSnapLogInstance.Error($"[引导][GuideManager]已完成的引导 GroupId[{guideGroupId}]");
		}
		else if (!_dcLobbyGuideStartId.ContainsKey(guideGroupId))
		{
			CSnapLogInstance.Error($"[引导][GuideManager]不存在的引导 GroupId[{guideGroupId}]");
		}
		else
		{
			DoStartGuideGroup(guideGroupId);
		}
	}

	private void DoStartGuideGroup(int guideGroupId)
	{
		_currentLobbyGuideNodeGroup = GenericPool<LobbyGuideNodeGroup>.Get();
		_currentLobbyGuideNodeGroup.Init(guideGroupId, _dcLobbyGuideStartId.get_Item(guideGroupId));
		ContinueLobbyGuide(_dcLobbyGuideStartId.get_Item(guideGroupId));
	}

	public void ContinueLobbyGuide(int nodeId)
	{
		GenLobbyGuideNode(nodeId);
		if (!_dcLobbyGuideNodes.TryGetValue(nodeId, out var value))
		{
			CSnapLogInstance.Error($"[引导][GuideManager]ContinueLobbyGuide 未生成的局外引导节点: nodeId[{nodeId}]");
		}
		value.DoStart();
	}

	private void GenLobbyGuideNode(int id)
	{
		if (_dcLobbyGuideNodes.TryGetValue(id, out var value) && value != null)
		{
			return;
		}
		GuideNode guideNode = PbConfigManager.GetTables().TbGuideNode.Get(id);
		if (guideNode == null)
		{
			CSnapLogInstance.Error($"[引导][GuideManager]GetLobbyGuideNode 不存在的局外引导节点id[{id}]");
			return;
		}
		LobbyGuideNodeBase node = LobbyGuideNodePoolUtil.GetNode(guideNode.Type);
		if (node == null)
		{
			CSnapLogInstance.Error("[引导][GuideManager]GetLobbyGuideNode 不支持的局外引导节点类型[" + guideNode.Type + "]\n新增节点没有跑[导出引导节点类型映射]?");
			return;
		}
		node.Initialize(guideNode);
		_dcLobbyGuideNodes.Add(id, node);
	}

	private void ReleaseCurrrentGuideGroup()
	{
		if (_currentLobbyGuideNodeGroup == null)
		{
			return;
		}
		if (_dcLobbyGuideIdsByGroup.TryGetValue(_currentLobbyGuideNodeGroup.GuideGroupId, out var value))
		{
			foreach (int item in value)
			{
				if (_dcLobbyGuideNodes.TryGetValue(item, out var value2))
				{
					LobbyGuideNodePoolUtil.ReleaseNode(value2);
					_dcLobbyGuideNodes.Remove(item);
				}
			}
		}
		GenericPool<LobbyGuideNodeGroup>.Release(_currentLobbyGuideNodeGroup);
		_currentLobbyGuideNodeGroup = null;
	}

	public void AddRunnningNode(LobbyGuideNodeBase node)
	{
		if (_currentLobbyGuideNodeGroup != null)
		{
			Guiding = _currentLobbyGuideNodeGroup.AddNodeCount();
		}
	}

	public void RemoveRunningNode(LobbyGuideNodeBase node)
	{
		if (_currentLobbyGuideNodeGroup != null)
		{
			Guiding = _currentLobbyGuideNodeGroup.ReduceNodeCount();
		}
	}

	public void DeSerializeGuideModeCountData(string serverSource)
	{
		foreach (KeyValuePair<int, int> item in JsonConvert.DeserializeObject<Dictionary<int, int>>(serverSource))
		{
			_dcCompleteGuideModeCount.set_Item(item.Key, item.Value);
		}
	}

	public string SerializeGuideModeCountStringData()
	{
		return JsonConvert.SerializeObject(_dcCompleteGuideModeCount).Replace(" ", "").Replace("\r", "")
			.Replace("\n", "");
	}

	public bool CheckPlayerGuideCountByMode(int mode)
	{
		ModeSceneConfig modeSceneConfig = PbConfigManager.GetTables().TbModeSceneConfig.Get(mode);
		if (modeSceneConfig == null)
		{
			return true;
		}
		if (_dcCompleteGuideModeCount.TryGetValue(mode, out var value) && value >= ((NoviceOrVeteran == eNoviceOrVeteran.Novice) ? modeSceneConfig.GuideCountNovice : modeSceneConfig.GuideCount))
		{
			return false;
		}
		return true;
	}

	public bool IsFirstGuideGame()
	{
		foreach (int value in _dcCompleteGuideModeCount.Values)
		{
			if (value > 0)
			{
				Debug.LogFormat($"Test ModeStore IsFirstGuideGame:{value}");
				return false;
			}
		}
		return true;
	}

	public void SetPlayerGuideCountByMode(int mode)
	{
		ModeSceneConfig modeSceneConfig = PbConfigManager.GetTables().TbModeSceneConfig.Get(mode);
		if (modeSceneConfig != null && modeSceneConfig.GuideCount > 0)
		{
			if (_dcCompleteGuideModeCount.ContainsKey(mode))
			{
				_dcCompleteGuideModeCount.get_Item(mode)++;
			}
			else
			{
				_dcCompleteGuideModeCount.set_Item(mode, 1);
			}
			Signals.Get<FlowGuideModeRecordSignalToServer>().Dispatch();
		}
	}

	public void DeSerializeModePlayCountData(string serverSource)
	{
		foreach (KeyValuePair<int, ModeCountRecord> item in JsonConvert.DeserializeObject<Dictionary<int, ModeCountRecord>>(serverSource))
		{
			_dcModePlayCountDic.set_Item(item.Key, item.Value);
		}
	}

	public string SerializeModePlayCountStringData()
	{
		return JsonConvert.SerializeObject(_dcModePlayCountDic).Replace(" ", "").Replace("\r", "")
			.Replace("\n", "");
	}

	public (int, int) GetPlayerPlayCountByMode(int mode)
	{
		if (!m_HasRoleLoginInitDta)
		{
			return (100, 0);
		}
		if (_dcModePlayCountDic.TryGetValue(mode, out var value))
		{
			return (value.Count, value.LastBattleId);
		}
		return (0, 0);
	}

	public void AddModePlayeCountByMode(int mode, int battleId)
	{
		if (!_dcModePlayCountDic.TryGetValue(mode, out var value))
		{
			value = new ModeCountRecord();
			_dcModePlayCountDic.Add(mode, value);
		}
		if (value.LastBattleId != battleId)
		{
			value.LastBattleId = battleId;
			value.Count++;
			Signals.Get<FlowAddModePlayCountSignal>().Dispatch();
			CSnapLogInstance.Publish($"[引导]AddModePlayeCountByMode curCount:{value.Count}");
		}
	}

	public void WaitLoad(FlowPrepareCompleteEnum prepareCompleteEnum)
	{
		guideFlowPrepareData |= (int)prepareCompleteEnum;
	}

	public void CheckActiveGuideFlow(int mapId, FlowPrepareCompleteEnum prepareCompleteEnum)
	{
		if (mapId == 0)
		{
			return;
		}
		guideFlowPrepareData &= (int)(~prepareCompleteEnum);
		if (guideFlowPrepareData <= 0)
		{
			World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
			if (world != null)
			{
				world.GetService<IFlowService>("FlowService").ActiveFlow(world, EFlowControllerType.Guide, 0);
				int gameMode = (int)LevelUtils.GetGameMode(world);
				SetPlayerGuideCountByMode(gameMode);
				Signals.Get<FlowGuideCompleteSignalToServer>().Dispatch(-1, mapId);
			}
		}
	}

	public void SetGuideBattleBtn(PlayerInputType btnIdx, int delayTime, bool forcePoint = false)
	{
		delayTimeMs = delayTime;
		triggerMilliseconds = DateTime.Now.Ticks / 10000;
		battleBtnForcePoint = forcePoint;
		btnIndex = btnIdx;
		btnInfo = null;
		if (_inputServiceMobile == null)
		{
			_inputServiceMobile = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld().GetService<IInputService>(EServiceType.Input) as InputService_Mobile;
		}
		btnInfo = _inputServiceMobile.GetMobileGameHandle().GetInputButton(btnIndex);
	}

	public bool CheckHaveGuideBattleBtn()
	{
		return btnInfo != null;
	}

	public bool CheckGuideBattleBtn(Vector2 touchPos)
	{
		if (btnInfo == null)
		{
			return true;
		}
		if (!CheckDelayTime())
		{
			return false;
		}
		if (battleBtnForcePoint && !btnInfo.InButtonRange(touchPos))
		{
			return false;
		}
		Signals.Get<PlayerInputClickSignal>().Dispatch(null, btnIndex);
		btnIndex = PlayerInputType.ButtonNum;
		btnInfo = null;
		battleBtnForcePoint = false;
		delayTimeMs = 0;
		triggerMilliseconds = 0L;
		return true;
	}

	public bool CheckDelayTime()
	{
		if (delayTimeMs > 0 && DateTime.Now.Ticks / 10000 - triggerMilliseconds < delayTimeMs)
		{
			return false;
		}
		return true;
	}
}
