using System;
using System.Collections.Generic;
using System.Linq;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.Enum;
using NetProtocol.POD;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class GuideModule : Singleton<GuideModule>
{
	private Dictionary<GuideStepTemplateType, FindObjTask> _findObjTasks = new Dictionary<GuideStepTemplateType, FindObjTask>();

	private Dictionary<int, BaseGuideTriggerParam> _triggerParamMap = new Dictionary<int, BaseGuideTriggerParam>();

	private HashSet<BaseGuideTriggerParam> _allTriggerParams = new HashSet<BaseGuideTriggerParam>();

	private GuideModuleData guideModuleData => GameDataCenter.PlayerData?.guide;

	public bool enabled { get; private set; }

	public List<CfgGuide> triggerGuideSortList { get; set; }

	public int recoveryGuideID { get; set; }

	public CfgGuide currentGuideCfg { get; set; }

	public int currentGuideSubID { get; set; }

	public bool isGuidePanelOpen { get; set; }

	public bool isGuideLoading { get; set; }

	public bool isGuideBlockingInput
	{
		get
		{
			if (!isGuidePanelOpen)
			{
				return isGuideLoading;
			}
			return true;
		}
	}

	private float lastUpdateTime { get; set; }

	private GuideModule()
	{
	}

	public void InitModule(PlayerPOD playerPOD)
	{
		GameDataCenter.PlayerData.guide = new GuideModuleData(playerPOD.currentGuide, playerPOD.finishGuide, playerPOD.disableGuide);
		InitGuide();
		AddMsgListener();
		UIManager.escapeBlockChecker = IsEscapeBlocked;
	}

	private bool IsEscapeBlocked()
	{
		return isGuideLoading;
	}

	public bool IsFinishGuide(int guideID)
	{
		return guideModuleData.finishGuide.ContainsKey(guideID);
	}

	public void SkipGuide(int skipGuideId)
	{
		CfgGuide cfgGuide = TableCenter.guide.Get(skipGuideId);
		if (cfgGuide.Unlimited)
		{
			return;
		}
		guideModuleData.currentGuide.Remove(skipGuideId);
		guideModuleData.finishGuide.set_Item(skipGuideId, cfgGuide.SubIDList.get_Item(cfgGuide.SubIDList.Count - 1));
		if (cfgGuide.GuideGroupId != 0)
		{
			foreach (CfgGuide data in TableCenter.guide.DataList)
			{
				if (data.GuideGroupId == cfgGuide.GuideGroupId && data.Id != cfgGuide.Id)
				{
					guideModuleData.currentGuide.Remove(data.Id);
					guideModuleData.finishGuide.set_Item(data.Id, data.SubIDList.get_Item(data.SubIDList.Count - 1));
				}
			}
		}
		UploadGuideState(skipGuideId, 0, TriggerGuideType.SKIP);
	}

	public UniTask<GameObject> FindTargetObject(GuideStepTemplateType guideStepType, string guidePath)
	{
		if (_findObjTasks.TryGetValue(guideStepType, out var _))
		{
			LogGame.LogWarning($"引导步骤类型的查找对象任务重复: {guideStepType}");
		}
		else
		{
			_findObjTasks.set_Item(guideStepType, new FindObjTask
			{
				ts = AutoResetUniTaskCompletionSource<GameObject>.Create(),
				path = guidePath,
				startTime = Time.realtimeSinceStartup
			});
		}
		return _findObjTasks.get_Item(guideStepType).ts.Task;
	}

	public void CancelFindTargetObject(GuideStepTemplateType guideStepType)
	{
		if (_findObjTasks.Remove(guideStepType, out var value))
		{
			value.ts.TrySetCanceled();
		}
	}

	public async UniTaskVoid GuideSubEnd(int guideSubID)
	{
		if (currentGuideCfg == null)
		{
			return;
		}
		CfgGuideStep cfgGuideStep = TableCenter.guideStep.Get(guideSubID);
		_ = cfgGuideStep.FunctionID;
		_ = 0;
		if (cfgGuideStep.GuideEndStory > 0)
		{
			await Singleton<StoryManager>.Instance.StartPlayStoryById(cfgGuideStep.GuideEndStory);
		}
		if (currentGuideSubID != guideSubID)
		{
			return;
		}
		int num = currentGuideCfg.SubIDList.IndexOf(guideSubID) + 1;
		if (num < currentGuideCfg.SubIDList.Count)
		{
			TriggerGuideType type = ((guideSubID == currentGuideCfg.KeyID) ? TriggerGuideType.FINISH : TriggerGuideType.UPDATE);
			_ = 3;
			int guideSubID2 = currentGuideCfg.SubIDList.get_Item(num);
			GuideSubStart(guideSubID2, type).Forget();
			return;
		}
		int id = currentGuideCfg.Id;
		CfgGuide cfgGuide = currentGuideCfg;
		UpdateGuide(currentGuideCfg.Id, guideSubID, TriggerGuideType.FINISH);
		currentGuideCfg = null;
		currentGuideSubID = 0;
		isGuideLoading = false;
		int nextGuide = cfgGuide.NextGuide;
		int nextGuideStep = cfgGuide.NextGuideStep;
		if (nextGuide > 0 && CheckInactivatedGuide(nextGuide))
		{
			CfgGuide cfgGuide2 = TableCenter.guide.Get(nextGuide);
			StartGuide(cfgGuide2, nextGuideStep);
		}
		else
		{
			TryTriggerGuide(GuideTriggerType.GuideComplete, ClassPool.Get<IntGuideTriggerParam>().Init(id));
		}
	}

	public void ClearModule()
	{
		RemoveMsgListener();
		triggerGuideSortList.Clear();
		guideModuleData.Clear();
		_triggerParamMap.Clear();
		_allTriggerParams.Clear();
		currentGuideCfg = null;
		currentGuideSubID = 0;
		isGuideLoading = false;
		UIManager.escapeBlockChecker = null;
		List<FindObjTask> list = ListPool<FindObjTask>.Get();
		list.AddRange(_findObjTasks.Values);
		_findObjTasks.Clear();
		try
		{
			foreach (FindObjTask item in list)
			{
				item.ts.TrySetCanceled();
			}
		}
		finally
		{
			ListPool<FindObjTask>.Put(list);
		}
	}

	private void InitGuide()
	{
		enabled = !guideModuleData.disableGuide && !Singleton<DevelopSettingModule>.Instance.GetIsOn(DevelopSettingModule.DevelopSettingType.CloseGuide);
		GuideTriggerOperationType[] array = (GuideTriggerOperationType[])Enum.GetValues(typeof(GuideTriggerOperationType));
		Dictionary<string, GuideTriggerOperationType> dictionary = new Dictionary<string, GuideTriggerOperationType>();
		GuideTriggerOperationType[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			GuideTriggerOperationType value = array2[i];
			dictionary.Add(value.ToString(), value);
		}
		triggerGuideSortList = new List<CfgGuide>();
		_triggerParamMap.Clear();
		_allTriggerParams.Clear();
		foreach (CfgGuide data in TableCenter.guide.DataList)
		{
			if (IsGuideEnable(data) && !IsFinishGuide(data.Id))
			{
				triggerGuideSortList.Add(data);
				BaseGuideTriggerParam baseGuideTriggerParam = InitParseTriggerParam(data.TriggerType, dictionary, data.TriggerValues);
				if (baseGuideTriggerParam != null)
				{
					_triggerParamMap.Add(data.Id, baseGuideTriggerParam);
					_allTriggerParams.Add(baseGuideTriggerParam);
				}
			}
		}
		triggerGuideSortList.Sort((CfgGuide a, CfgGuide b) => a.Order.CompareTo(b.Order));
		recoveryGuideID = 0;
		if (guideModuleData.currentGuide.Count > 0)
		{
			CfgGuide cfgGuide = (from item in guideModuleData.currentGuide.OrderBy((KeyValuePair<int, int> item) => item.Key).ToList()
				select TableCenter.guide.Get(item.Key)).FirstOrDefault((CfgGuide guide) => IsGuideEnable(guide));
			if (cfgGuide != null)
			{
				recoveryGuideID = cfgGuide.Id;
			}
		}
	}

	private BaseGuideTriggerParam InitParseTriggerParam(GuideTriggerType triggerType, Dictionary<string, GuideTriggerOperationType> operationTypeMap, string triggerValues)
	{
		switch (triggerType)
		{
		case GuideTriggerType.OpenUI:
		case GuideTriggerType.CloseUI:
		case GuideTriggerType.UILeftBack:
			return new StrGuideTriggerParam().Init(triggerValues);
		case GuideTriggerType.GuideComplete:
		case GuideTriggerType.QuestCommited:
		{
			if (!int.TryParse(triggerValues, out var result))
			{
				LogGame.LogError("解析TriggerValue " + triggerValues + " 出错，解析int失败。");
				return null;
			}
			return new IntGuideTriggerParam().Init(result);
		}
		case GuideTriggerType.ChangeScene:
		{
			string[] array2 = triggerValues.Split('|');
			int param5 = int.Parse(array2[0]);
			int param6 = int.Parse(array2[1]);
			return new IntListGuideTriggerParam().Init(param5, param6);
		}
		case GuideTriggerType.Custom:
		{
			string[] array = triggerValues.Split('_');
			string text = array[0];
			if (!operationTypeMap.TryGetValue(text, out var value))
			{
				LogGame.LogError("自定义触发类型参数解析错误。枚举GuideTriggerOperationType当前不支持" + text);
				return null;
			}
			int param = ConvertIntParamInTriggerValue(triggerValues, array, 1);
			int param2 = ConvertIntParamInTriggerValue(triggerValues, array, 2);
			int param3 = ConvertIntParamInTriggerValue(triggerValues, array, 3);
			int param4 = ConvertIntParamInTriggerValue(triggerValues, array, 4);
			return new CustomGuideTriggerParam().Init(value, param, param2, param3, param4);
		}
		default:
			return null;
		}
	}

	private int ConvertIntParamInTriggerValue(string text, string[] param, int index)
	{
		if (index >= param.Length)
		{
			return 0;
		}
		if (!int.TryParse(param[index], out var result))
		{
			LogGame.LogError("解析TriggerValue " + text + " 出错，" + param[index] + "解析int失败。");
			return 0;
		}
		return result;
	}

	private void AddMsgListener()
	{
		ManagerCenter.MonoDriver.updateEvent += OnUpdate;
		MsgDispatcher.AddListener(MsgEventType.GameplayAreaSceneLoaded, OnEnterAreaScene);
		MsgDispatcher.AddListener<Type, IUICreateConfig, bool, int>(MsgEventType.UIShowHide, OnUIShowHide);
		MsgDispatcher.AddListener<Type, string>(MsgEventType.UILeftBack, OnUILeftBack);
		MsgDispatcher.AddListener<List<int>>(MsgEventType.QuestCommit, OnQuestCommited);
		MsgDispatcher.AddListener<int, bool>(MsgEventType.RepoGuidePointCollision, OnRepoGuidePointCollision);
	}

	private void RemoveMsgListener()
	{
		ManagerCenter.MonoDriver.updateEvent -= OnUpdate;
		MsgDispatcher.RemoveListener(MsgEventType.GameplayAreaSceneLoaded, OnEnterAreaScene);
		MsgDispatcher.RemoveListener<Type, IUICreateConfig, bool, int>(MsgEventType.UIShowHide, OnUIShowHide);
		MsgDispatcher.RemoveListener<Type, string>(MsgEventType.UILeftBack, OnUILeftBack);
		MsgDispatcher.RemoveListener<List<int>>(MsgEventType.QuestCommit, OnQuestCommited);
		MsgDispatcher.RemoveListener<int, bool>(MsgEventType.RepoGuidePointCollision, OnRepoGuidePointCollision);
	}

	private bool IsGuideEnable(CfgGuide cfgGuide)
	{
		if (!enabled)
		{
			return false;
		}
		return cfgGuide.Enable;
	}

	private bool CheckInactivatedGuide(int guideID)
	{
		if (IsFinishGuide(guideID))
		{
			return false;
		}
		if (currentGuideCfg != null && currentGuideCfg.Id == guideID)
		{
			return false;
		}
		if (recoveryGuideID == guideID)
		{
			return false;
		}
		return true;
	}

	private void OnEnterAreaScene()
	{
		GameplayAreaType curAreaType = Singleton<GameplayAreaManager>.Instance.curAreaType;
		TryTriggerGuide(GuideTriggerType.ChangeScene, ClassPool<IntListGuideTriggerParam>.Get().Init((int)curAreaType, 0));
		switch (curAreaType)
		{
		case GameplayAreaType.MainCity:
		{
			int id = Singleton<MainCityModule>.Instance.mainController.regionCtrl.cfgRegion.Id;
			TryTriggerGuide(GuideTriggerType.ChangeScene, ClassPool<IntListGuideTriggerParam>.Get().Init((int)curAreaType, id));
			break;
		}
		case GameplayAreaType.Level:
		{
			int curRegionCid = Singleton<LevelPlayModule>.Instance.curRegionCid;
			TryTriggerGuide(GuideTriggerType.ChangeScene, ClassPool<IntListGuideTriggerParam>.Get().Init((int)curAreaType, curRegionCid));
			break;
		}
		}
	}

	private void OnQuestCommited(List<int> questList)
	{
		foreach (int quest in questList)
		{
			TryTriggerGuide(GuideTriggerType.QuestCommited, ClassPool<IntGuideTriggerParam>.Get().Init(quest));
		}
	}

	private void OnUILeftBack(Type windowType, string uiName)
	{
		TryTriggerGuide(GuideTriggerType.UILeftBack, ClassPool<StrGuideTriggerParam>.Get().Init(uiName));
	}

	private void OnUIShowHide(Type windowType, IUICreateConfig createConfig, bool isShow, int curVisualFullScreenCount)
	{
		if (isShow)
		{
			TryTriggerGuide(GuideTriggerType.OpenUI, ClassPool<StrGuideTriggerParam>.Get().Init(createConfig.prefabName));
		}
		else
		{
			TryTriggerGuide(GuideTriggerType.CloseUI, ClassPool<StrGuideTriggerParam>.Get().Init(createConfig.prefabName));
		}
	}

	public void TryTrigger(CustomGuideTriggerParam param)
	{
		TryTriggerGuide(GuideTriggerType.Custom, param);
	}

	private void OnRepoGuidePointCollision(int guideCid, bool isNear)
	{
		if (isNear)
		{
			TryStartGuide(guideCid);
		}
	}

	private void TryStartGuide(int guideCid)
	{
		if (!CheckSystemIsOccupied())
		{
			CfgGuide cfgGuide = TableCenter.guide.Get(guideCid);
			if (IsAvailableGuide(cfgGuide))
			{
				StartGuide(cfgGuide);
			}
		}
	}

	private bool IsAvailableGuide(CfgGuide cfgGuide)
	{
		if (IsFinishGuide(cfgGuide.Id))
		{
			return false;
		}
		if (!IsGuideEnable(cfgGuide))
		{
			return false;
		}
		if (Singleton<GameplayAreaManager>.Instance.curSceneArea == null && Singleton<CreateRoleModule>.Instance.isCreateRoleComplete)
		{
			return false;
		}
		return ConditionSystemUtil.Check(cfgGuide.Condition).Item1;
	}

	private void TryTriggerGuide(GuideTriggerType triggertype, BaseGuideTriggerParam param)
	{
		if (!_allTriggerParams.Contains(param))
		{
			ClassPool.PutAutoType(param);
			return;
		}
		if (CheckSystemIsOccupied())
		{
			ClassPool.PutAutoType(param);
			return;
		}
		CfgGuide cfgGuide = CheckTriggerGuide(triggertype, param);
		if (cfgGuide == null)
		{
			ClassPool.PutAutoType(param);
			return;
		}
		ClassPool.PutAutoType(param);
		StartGuide(cfgGuide);
	}

	private void StartGuide(CfgGuide cfgGuide, int subId = 0)
	{
		currentGuideCfg = cfgGuide;
		int guideSubID = ((subId == 0) ? cfgGuide.SubIDList.get_Item(0) : subId);
		GuideSubStart(guideSubID, TriggerGuideType.ADD).Forget();
	}

	private bool CheckSystemIsOccupied()
	{
		if (!enabled)
		{
			return true;
		}
		if (currentGuideCfg != null)
		{
			return true;
		}
		if (recoveryGuideID > 0)
		{
			return true;
		}
		return false;
	}

	private CfgGuide CheckTriggerGuide(GuideTriggerType triggertype, BaseGuideTriggerParam param)
	{
		foreach (CfgGuide triggerGuideSort in triggerGuideSortList)
		{
			if (triggerGuideSort.TriggerType == triggertype && _triggerParamMap.TryGetValue(triggerGuideSort.Id, out var value) && value.Equals(param) && IsAvailableGuide(triggerGuideSort))
			{
				return triggerGuideSort;
			}
		}
		return null;
	}

	public async UniTask RecoveryGuide()
	{
		if (recoveryGuideID <= 0)
		{
			return;
		}
		CfgGuide recoverGuide = TableCenter.guide.Get(recoveryGuideID);
		recoveryGuideID = 0;
		currentGuideCfg = recoverGuide;
		GameplayAreaType gameplayAreaType = ((recoverGuide.ReturnScene <= 0) ? GameplayAreaType.MainCity : ((GameplayAreaType)recoverGuide.ReturnScene));
		if (gameplayAreaType != Singleton<GameplayAreaManager>.Instance.curAreaType)
		{
			await RecoveryArea(gameplayAreaType);
		}
		List<UniTask> tasks = ListPool<UniTask>.Get();
		if (!string.IsNullOrEmpty(recoverGuide.ReturnUI))
		{
			string[] array = recoverGuide.ReturnUI.Split("|");
			foreach (string text in array)
			{
				if (!string.IsNullOrEmpty(text))
				{
					try
					{
						tasks.Add(OpenRecoveryUI(text));
					}
					catch (Exception ex)
					{
						LogGame.LogError("Guide Module: Failed to open UI " + text + ": " + ex.Message);
					}
				}
			}
		}
		await UniTask.WhenAll(tasks);
		ListPool<UniTask>.Put(tasks);
		GuideSubStart(recoverGuide.SubIDList.get_Item(0), TriggerGuideType.None).Forget();
	}

	private async UniTaskVoid GuideSubStart(int guideSubID, TriggerGuideType type)
	{
		if (currentGuideCfg == null)
		{
			LogGame.LogError($"OpenGuideStep 当前没有进行中的引导 guideSubID:{guideSubID}");
			return;
		}
		isGuideLoading = true;
		currentGuideSubID = guideSubID;
		UpdateGuide(currentGuideCfg.Id, guideSubID, type);
		ManagerCenter.UI.CloseWindow<UIConfirmExitGame>();
		CfgGuideStep cfgGuideStep = TableCenter.guideStep.Get(guideSubID);
		if (cfgGuideStep.GuideStartStory > 0)
		{
			await Singleton<StoryManager>.Instance.StartPlayStoryById(cfgGuideStep.GuideStartStory);
			isGuideLoading = false;
			GuideSubEnd(guideSubID).Forget();
		}
		else
		{
			ManagerCenter.UI.LockUIInput(2);
			UD_Guide data = UD_Guide.NewFromPool().Sync(currentGuideCfg.Id, guideSubID);
			ManagerCenter.UI.ShowWindow<UIGuide>(data);
			isGuideLoading = false;
		}
		if (currentGuideCfg.KeyID == -1)
		{
			UpdateGuide(currentGuideCfg.Id, guideSubID, TriggerGuideType.FINISH);
		}
	}

	private async UniTask RecoveryArea(GameplayAreaType areaType)
	{
		if (areaType == GameplayAreaType.MainCity)
		{
			await Singleton<GameplayAreaManager>.Instance.SwitchToMainCityDefaultRegion();
		}
		else
		{
			LogGame.LogError($"{areaType} 类型游戏区域不支持引导还原到指定场景。");
		}
	}

	private async UniTask OpenRecoveryUI(string UIName)
	{
		Type type = Type.GetType("IQIGame.Onigao.GamePlay." + UIName);
		await ManagerCenter.UI.ShowWindowAsync(type);
	}

	private void UpdateGuide(int guideID, int stepId, TriggerGuideType type)
	{
		if (type == TriggerGuideType.None || TableCenter.guide.Get(guideID).Unlimited)
		{
			return;
		}
		switch (type)
		{
		case TriggerGuideType.FINISH:
			guideModuleData.currentGuide.Remove(guideID);
			guideModuleData.finishGuide.set_Item(guideID, stepId);
			break;
		case TriggerGuideType.ADD:
		case TriggerGuideType.UPDATE:
			if (!guideModuleData.finishGuide.ContainsKey(guideID))
			{
				guideModuleData.currentGuide.set_Item(guideID, stepId);
			}
			break;
		}
		UploadGuideState(guideID, stepId, type);
	}

	private void OnUpdate(float deltaTime, float unscaledDeltaTime)
	{
		if (Time.time - lastUpdateTime < 0.1f)
		{
			return;
		}
		lastUpdateTime = Time.time;
		if (_findObjTasks.Count == 0)
		{
			return;
		}
		List<KeyValuePair<GuideStepTemplateType, FindObjTask>> list = ListPool<KeyValuePair<GuideStepTemplateType, FindObjTask>>.Get();
		list.AddRange(_findObjTasks);
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		try
		{
			foreach (KeyValuePair<GuideStepTemplateType, FindObjTask> item in list)
			{
				if (!_findObjTasks.TryGetValue(item.Key, out var value) || value != item.Value)
				{
					continue;
				}
				GameObject gameObject = GameObject.Find(value.path);
				int num;
				int num2;
				if (gameObject != null && gameObject.activeInHierarchy)
				{
					num = (gameObject.activeSelf ? 1 : 0);
					if (num != 0)
					{
						num2 = ((gameObject.transform.position.x < UIBaseWindow.InvisibleOffset.x / 2f) ? 1 : 0);
						goto IL_00d4;
					}
				}
				else
				{
					num = 0;
				}
				num2 = 0;
				goto IL_00d4;
				IL_00d4:
				bool flag = (byte)num2 != 0;
				if (num != 0 && !flag)
				{
					if (!value.isPausedByStory)
					{
						value.isPausedByStory = true;
						value.pauseStartTime = realtimeSinceStartup;
					}
					continue;
				}
				if (value.isPausedByStory)
				{
					value.pausedDuration += realtimeSinceStartup - value.pauseStartTime;
					value.isPausedByStory = false;
				}
				if (flag)
				{
					_findObjTasks.Remove(item.Key);
					value.ts.TrySetResult(gameObject);
				}
				else if (realtimeSinceStartup - value.startTime - value.pausedDuration > 5f)
				{
					_findObjTasks.Remove(item.Key);
					value.ts.TrySetException(new TimeoutException("引导查找对象超时 path: " + value.path));
				}
			}
		}
		finally
		{
			ListPool<KeyValuePair<GuideStepTemplateType, FindObjTask>>.Put(list);
		}
	}

	public void OpenGuideByGM(int guideCid)
	{
		CfgGuide cfgGuide = TableCenter.guide.Get(guideCid);
		StartGuide(cfgGuide);
	}

	private void UploadGuideState(int guideID, int stepId, TriggerGuideType type)
	{
		MsgDispatcher.Broadcast(MsgEventType.GuideChangeState, guideID, stepId, type);
		PlayerModule.NetCore.CS_uploadGuideStatus(guideID, stepId, type);
	}
}
