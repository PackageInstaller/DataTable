using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.OnlineModule;
using GameLogic.Helper;
using GameLogic.UI;
using HttpProto;
using UnityEngine;

namespace GameLogic.GameModules.PlayerModule;

public class TutorialManager : IDisposable
{
	private enum EnumTutoStatus
	{
		processing = 1,
		complete
	}

	public static readonly string NAME_SKIP_TUTO_PARAM = "SKIP_SIMPLE_TUTORIAL";

	private static readonly float _INTERVAL_CHECK_AUTO_START_BT = 0f;

	private List<int> _listProcessing = new List<int>();

	private List<int> _listCompleted = new List<int>();

	private Dictionary<int, List<List<TutoCondition>>> _dictProcessingTutoCondition = new Dictionary<int, List<List<TutoCondition>>>();

	private GameData_TutorialStep _nowProcessingTutoStep;

	private int _nowWaitNetCompleteTutoId = -1;

	private List<int> _disabledControl = new List<int>();

	private List<string> _listWaitUI = new List<string>();

	private TutorialManager()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_World__LoadEnd>(callback_WorldLoadEnd);
		Singleton<SignalManager>.Get().Subscribe<Signal_UI__CloseUICompletely>(callback_TutorialStepComplete);
		_listWaitUI.Clear();
	}

	public void Dispose()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_World__LoadEnd>(callback_WorldLoadEnd);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UI__CloseUICompletely>(callback_TutorialStepComplete);
		_listWaitUI.Clear();
	}

	public void UpdateMe()
	{
		if (!MonoSingleton<UIMgr>.Valid() || !GLMisc.IsTimeIntervalOk_careAboutKey("tutorial_update", _INTERVAL_CHECK_AUTO_START_BT))
		{
			return;
		}
		if (_nowProcessingTutoStep == null)
		{
			Vector3Int vector3Int = new Vector3Int(-1, -1, -1);
			for (int i = 0; i < _listProcessing.Count; i++)
			{
				int num = _listProcessing.get_Item(i);
				if (num == _nowWaitNetCompleteTutoId)
				{
					continue;
				}
				GameData_Tutorial data = Singleton<DataHub>.Get().GetData<GameData_Tutorial>(num);
				if (data != null && data.updateCheck == 1)
				{
					Vector3Int vector3Int2 = canBeginTutorial(num);
					if (vector3Int2.x > 0 && vector3Int2.y > vector3Int.y)
					{
						vector3Int = vector3Int2;
					}
				}
			}
			if (vector3Int.x > 0)
			{
				tryBeginTutorial(vector3Int.x, vector3Int.z);
			}
			return;
		}
		bool flag = true;
		string[] array = _nowProcessingTutoStep.finishCond.Split('|');
		for (int j = 0; j < array.Length; j++)
		{
			string[] array2 = array[j].Split(';');
			if (!int.TryParse(array2[0], out var result))
			{
				continue;
			}
			if (result == 1 && array2.Length >= 2)
			{
				if (int.TryParse(array2[1], out var result2) && result2 > 0 && Singleton<DataHub>.Get().GetData<GameData_Dungeon>(result2) != null && Singleton<DungeonDataManager>.Get().GetDungeonPassCount(result2) == 0)
				{
					flag = false;
					break;
				}
			}
			else if (result == 2 && array2.Length >= 2 && _listWaitUI != null && _listWaitUI.Count > 0)
			{
				flag = false;
				break;
			}
		}
		if (!(!MonoSingleton<UIMgr>.Get().IsUIOpenedOrPrepareOpen(Name_UI.UI_DungeonTutorial) & flag))
		{
			return;
		}
		List<GameData_TutorialStep> stepOfTutorial = DataMisc.GetStepOfTutorial(_nowProcessingTutoStep.tutorialId, _nowProcessingTutoStep.conditionId);
		int num2 = stepOfTutorial.IndexOf(_nowProcessingTutoStep);
		if (num2 >= 0)
		{
			if (num2 == stepOfTutorial.Count - 1)
			{
				Tutorial_end();
			}
			else
			{
				tryBeginTutorialStep(stepOfTutorial.get_Item(num2 + 1));
			}
		}
	}

	public bool IsAnyShowing()
	{
		return _nowProcessingTutoStep != null;
	}

	public bool IsProcessing(int in_tutoId)
	{
		return _listProcessing.Contains(in_tutoId);
	}

	public bool InBattleGuide()
	{
		if (!MonoSingleton<UIMgr>.Valid())
		{
			return false;
		}
		return MonoSingleton<UIMgr>.Get().IsUIOpenedOrPrepareOpen(Name_UI.UI_DungeonTutorial);
	}

	public bool IsComplete(int in_tutoId)
	{
		if (Singleton<DataHub>.Get().GetData<GameData_Tutorial>(in_tutoId) != null && Singleton<TaskManager>.Valid() && DataMisc.Param_get(NAME_SKIP_TUTO_PARAM) == 1)
		{
			return true;
		}
		return _listCompleted.Contains(in_tutoId);
	}

	public void CheckStartTutorial()
	{
		List<int> list = GlobalConfig.GetStr(GlobalConfigKey.GLOBAL_CONFIG_START_TUTORIAL).ParseIntFromStr_cache();
		for (int i = 0; i < list.Count; i++)
		{
			int in_tutoId = list.get_Item(i);
			if (!IsComplete(in_tutoId) && !IsProcessing(in_tutoId))
			{
				Tutorial_start(in_tutoId);
			}
		}
	}

	public void SetControl(int in_control, bool in_enable)
	{
		if (in_enable)
		{
			if (_disabledControl.Contains(in_control))
			{
				_disabledControl.Remove(in_control);
				Singleton<SignalManager>.Get().Find<Signal_Tutorial__controlChange>()?.Invoke(in_control, in_enable);
			}
		}
		else if (!_disabledControl.Contains(in_control))
		{
			_disabledControl.Add(in_control);
			Singleton<SignalManager>.Get().Find<Signal_Tutorial__controlChange>()?.Invoke(in_control, in_enable);
		}
	}

	public bool IsControlDisable(int in_control)
	{
		return _disabledControl.Contains(in_control);
	}

	public void Tutorial_start(int in_tutoId)
	{
		GameData_Tutorial data = Singleton<DataHub>.Get().GetData<GameData_Tutorial>(in_tutoId);
		if (data == null || (Singleton<TaskManager>.Valid() && DataMisc.Param_get(NAME_SKIP_TUTO_PARAM) == 1) || _listCompleted.Contains(in_tutoId))
		{
			return;
		}
		if (!_listProcessing.Contains(in_tutoId) && !_listCompleted.Contains(in_tutoId))
		{
			Proto_Tutorial__set(in_tutoId, 1);
		}
		if (data.updateCheck == 0)
		{
			Vector3Int vector3Int = canBeginTutorial(in_tutoId);
			if (vector3Int.x > 0)
			{
				tryBeginTutorial(vector3Int.x, vector3Int.z);
			}
		}
	}

	public void Tutorial_end()
	{
		if (_nowProcessingTutoStep != null && Singleton<DataHub>.Get().GetData<GameData_Tutorial>(_nowProcessingTutoStep.tutorialId) != null && (!Singleton<TaskManager>.Valid() || DataMisc.Param_get(NAME_SKIP_TUTO_PARAM) != 1))
		{
			if (IsComplete(_nowProcessingTutoStep.tutorialId))
			{
				Debug.LogError("重复完成新手：" + _nowProcessingTutoStep.tutorialId);
				return;
			}
			Proto_Tutorial__set(_nowProcessingTutoStep.tutorialId, 2);
			endTutorial();
		}
	}

	private void reinitTutorial()
	{
		UpdateMe();
		_nowProcessingTutoStep = null;
		_nowWaitNetCompleteTutoId = -1;
		_listWaitUI.Clear();
	}

	private Vector3Int canBeginTutorial(int in_tutoId)
	{
		Vector3Int zero = Vector3Int.zero;
		if (Singleton<TaskManager>.Valid() && DataMisc.Param_get(NAME_SKIP_TUTO_PARAM) == 1)
		{
			return zero;
		}
		if (_nowProcessingTutoStep != null)
		{
			return zero;
		}
		if (_listCompleted.Contains(in_tutoId))
		{
			return zero;
		}
		if (!MonoSingleton<UIMgr>.Valid())
		{
			return zero;
		}
		if (MonoSingleton<UIMgr>.Get().IsUIOpenedOrPrepareOpen(Name_UI.UI_Loading))
		{
			return zero;
		}
		if (MonoSingleton<UITransitionMgr>.Get().InFading)
		{
			return zero;
		}
		if (MonoSingleton<UIMgr>.Get().IsWaitActionKey(WaitPipe.CityOnly, Name_UI.UIPop_RewardList))
		{
			return zero;
		}
		if (MonoSingleton<UIMgr>.Get().IsWaitActionKey(WaitPipe.CityOnly, Name_UI.UIPop_PlayerUpgrade))
		{
			return zero;
		}
		if (!_dictProcessingTutoCondition.ContainsKey(in_tutoId))
		{
			return zero;
		}
		List<List<TutoCondition>> list = _dictProcessingTutoCondition.get_Item(in_tutoId);
		List<TutoCondition> list2 = null;
		int num = 0;
		if (list != null)
		{
			for (int i = 0; i < list.Count; i++)
			{
				List<TutoCondition> list3 = list.get_Item(i);
				if (list3.Count <= 0)
				{
					continue;
				}
				bool flag = true;
				for (int j = 0; j < list3.Count; j++)
				{
					if (!list3.get_Item(j).IsConditionFit())
					{
						flag = false;
						break;
					}
				}
				if (flag)
				{
					list2 = list3;
					num = i;
					break;
				}
			}
		}
		if (list2 == null)
		{
			return zero;
		}
		GameData_Tutorial data = Singleton<DataHub>.Get().GetData<GameData_Tutorial>(in_tutoId);
		if (data == null)
		{
			return zero;
		}
		bool flag2 = false;
		bool flag3 = false;
		for (int k = 0; k < list2.Count; k++)
		{
			if (list2.get_Item(k).Type == 4)
			{
				flag2 = true;
			}
			if (list2.get_Item(k).ConditionStr.Contains(Name_UI.UI_DungeonEntrance))
			{
				flag3 = true;
			}
		}
		if (flag2 && !MonoSingleton<UIMgr>.Get().IsWaitActionStage(WaitPipe.Main, WaitActionSort.SystemOpen))
		{
			return zero;
		}
		if (flag3 && !MonoSingleton<UIMgr>.Get().IsWaitActionStage(WaitPipe.DungeonEntrance, WaitActionSort.SystemOpen))
		{
			return zero;
		}
		if (DataMisc.GetStepOfTutorial(in_tutoId, num + 1).Count == 0)
		{
			return zero;
		}
		zero.x = in_tutoId;
		zero.y = data.priority;
		zero.z = num + 1;
		return zero;
	}

	private bool tryBeginTutorial(int in_tutoId, int in_conditionId)
	{
		List<GameData_TutorialStep> stepOfTutorial = DataMisc.GetStepOfTutorial(in_tutoId, in_conditionId);
		if (stepOfTutorial.Count == 0)
		{
			return false;
		}
		if (in_tutoId == 1051 || in_tutoId == 1052 || in_tutoId == 1102)
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_Main_OpenFunctionBar>()?.Invoke();
		}
		List<List<string>> list = stepOfTutorial.get_Item(0).finishCond.ParseCommonMultiStrFromStr_cache();
		for (int i = 0; i < list.Count; i++)
		{
			List<string> list2 = list.get_Item(i);
			if (int.TryParse(list2.get_Item(0), out var result) && result == 2 && list2.Count >= 2 && _listWaitUI != null && !_listWaitUI.Contains(list2.get_Item(1)))
			{
				_listWaitUI.Add(list2.get_Item(1));
			}
		}
		return tryBeginTutorialStep(stepOfTutorial.get_Item(0));
	}

	private bool tryBeginTutorialStep(GameData_TutorialStep in_step)
	{
		if (in_step == null)
		{
			return false;
		}
		_nowProcessingTutoStep = in_step;
		_ = in_step.portrait;
		string guideText = in_step.guideText1;
		string voice = in_step.voice;
		bool arrow = in_step.arrow == 1;
		bool pin = in_step.pin == 1;
		bool reverse = in_step.pinReverse == 1;
		PinDirection pinDir = (PinDirection)in_step.pinDir;
		int x = 0;
		int y = 0;
		int width = 0;
		int height = 0;
		List<string> list = in_step.guideText1Pos.ParseCommonStrFromStr_cache();
		if (list.Count >= 2)
		{
			x = list.get_Item(0).ToInt();
			y = list.get_Item(1).ToInt();
			if (list.Count >= 4)
			{
				width = list.get_Item(2).ToInt();
				height = list.get_Item(3).ToInt();
			}
		}
		Rect rect = new Rect(0f, 0f, 0f, 0f);
		list = in_step.guideHollowPos.ParseCommonStrFromStr_cache();
		if (list.Count >= 4)
		{
			rect = new Rect(list.get_Item(0).ToInt(), list.get_Item(1).ToInt(), list.get_Item(2).ToInt(), list.get_Item(3).ToInt());
		}
		else if (list.Count >= 2)
		{
			rect = new Rect(0f, 0f, list.get_Item(0).ToInt(), list.get_Item(1).ToInt());
		}
		UIAnchorPosition uIAnchorPosition = UIAnchorPosition.MiddleCenter;
		uIAnchorPosition = ((in_step.dialogAnchor <= 0) ? ((rect.y > 0f) ? UIAnchorPosition.TopCenter : UIAnchorPosition.BottomCenter) : ((UIAnchorPosition)(in_step.dialogAnchor - 1)));
		string guideHollowText = in_step.guideHollowText;
		float result = 0f;
		float result2 = 0f;
		string[] array = in_step.effectScale.Split(';');
		if (array.Length >= 2)
		{
			float.TryParse(array[0], out result);
			float.TryParse(array[1], out result2);
		}
		GLMisc.OpenTutorial(maskParam: new MaskParams(rect, in_step.highLightPath, mask: true, in_step.mask == 1, (TutorialEffect)in_step.guideFingerEnableEffect, result, result2, in_step.pathSearch == 1), dialogParam: new DialogParams(in_step.portrait, isEnemy: false, voice, guideText, width, height, x, y, arrow, pin, reverse, pinDir, uIAnchorPosition), id: in_step.ID, tips: guideHollowText, pause: true, closeType: in_step.clickContinue, duration: 0f, skip: in_step.canSkip == 1, endGoto: in_step.go_to);
		if (in_step.guideFingerEnable == 1)
		{
			Vector2 pos = Vector2.zero;
			list = in_step.guideFingerPos.ParseCommonStrFromStr_cache();
			if (list.Count > 1)
			{
				pos = new Vector2(list.get_Item(0).ToInt(), list.get_Item(1).ToInt());
			}
			Singleton<SignalManager>.Get().Find<Signal_Tutorial_Combat_ActivateAction>()?.Invoke(TutorialAction.Click, pos, in_step.guideFingerEnableEffect == 1, in_step.dialogAnchor);
		}
		SSReport.TutorialSystem(in_step.tutorialId, in_step.ID);
		return true;
	}

	private void endTutorial()
	{
		_nowProcessingTutoStep = null;
	}

	private void afterProcessingTutoChange()
	{
		_dictProcessingTutoCondition.Clear();
		for (int i = 0; i < _listProcessing.Count; i++)
		{
			int num = _listProcessing.get_Item(i);
			List<List<TutoCondition>> conditionOfId = getConditionOfId(num);
			if (conditionOfId.Count > 0 && !_dictProcessingTutoCondition.ContainsKey(num))
			{
				_dictProcessingTutoCondition.Add(num, conditionOfId);
			}
		}
	}

	private List<List<TutoCondition>> getConditionOfId(int in_tutorialId)
	{
		List<List<TutoCondition>> list = new List<List<TutoCondition>>();
		GameData_Tutorial data = Singleton<DataHub>.Get().GetData<GameData_Tutorial>(in_tutorialId);
		if (data == null)
		{
			return list;
		}
		for (int i = 0; i < data.startCondition.Length; i++)
		{
			string text = data.startCondition[i];
			if (text.IsNullOrEmpty())
			{
				continue;
			}
			List<TutoCondition> list2 = new List<TutoCondition>();
			List<List<string>> list3 = text.ParseCommonMultiStrFromStr_cache();
			List<int> list4 = new List<int>();
			for (int j = 0; j < list3.Count; j++)
			{
				List<string> list5 = list3.get_Item(j);
				if (list5 != null && list5.Count > 0)
				{
					if (list5.Count == 1)
					{
						list5.Add("");
						list5.Add("");
					}
					else if (list5.Count == 2)
					{
						list5.Add("");
					}
					int result = -1;
					int.TryParse(list5.get_Item(0), out result);
					if (!list4.Contains(result))
					{
						list4.Add(result);
					}
				}
			}
			for (int k = 0; k < list4.Count; k++)
			{
				TutoCondition tutoCondition = TutoCondition.CreateTutoCondition(list4.get_Item(k), text);
				if (tutoCondition != null)
				{
					list2.Add(tutoCondition);
				}
			}
			list.Add(list2);
		}
		return list;
	}

	public void ProtoParse_tutorialList(ProtoData_Tutorial__getList[] in_listTuto)
	{
		_listProcessing.Clear();
		_listCompleted.Clear();
		if (in_listTuto == null)
		{
			return;
		}
		foreach (ProtoData_Tutorial__getList protoData_Tutorial__getList in in_listTuto)
		{
			if (protoData_Tutorial__getList != null)
			{
				if (protoData_Tutorial__getList.s == 1)
				{
					_listProcessing.Add(protoData_Tutorial__getList.i);
				}
				else if (protoData_Tutorial__getList.s == 2)
				{
					_listCompleted.Add(protoData_Tutorial__getList.i);
				}
			}
		}
		for (int j = 0; j < _listCompleted.Count; j++)
		{
			GameData_Tutorial data = Singleton<DataHub>.Get().GetData<GameData_Tutorial>(_listCompleted.get_Item(j));
			if (data == null || data.autoNextId.IsNullOrEmpty())
			{
				continue;
			}
			List<int> list = data.autoNextId.ParseIntFromStr_noCache();
			for (int k = 0; k < list.Count; k++)
			{
				int num = list.get_Item(k);
				if (!_listCompleted.Contains(num) && !_listProcessing.Contains(num))
				{
					Tutorial_start(num);
				}
			}
		}
		afterProcessingTutoChange();
	}

	private void Proto_Tutorial__set(int in_id, int in_status)
	{
		GameData_Tutorial data = Singleton<DataHub>.Get().GetData<GameData_Tutorial>(in_id);
		if (data == null)
		{
			return;
		}
		if (in_status == 2)
		{
			_nowWaitNetCompleteTutoId = in_id;
		}
		string url = HttpProto.Proto_Tutorial__set.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Tutorial__set proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				if (in_status == 1)
				{
					if (!_listProcessing.Contains(in_id))
					{
						_listProcessing.Add(in_id);
					}
				}
				else if (in_status == 2)
				{
					if (_listProcessing.Contains(in_id))
					{
						_listProcessing.Remove(in_id);
					}
					if (!_listCompleted.Contains(in_id))
					{
						_listCompleted.Add(in_id);
					}
					if (!data.autoNextId.IsNullOrEmpty())
					{
						List<int> list = data.autoNextId.ParseIntFromStr_noCache();
						for (int i = 0; i < list.Count; i++)
						{
							Tutorial_start(list.get_Item(i));
						}
					}
					Singleton<SignalManager>.Get().Find<Signal_Tutorial__tutorialComplete>()?.Invoke(in_id);
				}
				afterProcessingTutoChange();
				Singleton<SystemOpenManager>.Get().CheckSystemUnlock();
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
			if (in_status == 2)
			{
				_nowWaitNetCompleteTutoId = -1;
			}
		}, in_id, in_status);
	}

	private void callback_WorldLoadEnd(int in_id, WorldSceneMgr.WorldSceneInitParam initParam)
	{
		_disabledControl.Clear();
		GameData_World data = Singleton<DataHub>.Get().GetData<GameData_World>(in_id);
		if (data != null && data.type == 1)
		{
			reinitTutorial();
		}
	}

	private void callback_TutorialStepComplete(UIBase ub)
	{
		if (!(ub == null))
		{
			_listWaitUI.Remove(ub.PrefabName);
			if (ub.PrefabName == Name_UI.UI_DungeonTutorial)
			{
				int tutNum = ((UI_DungeonTutorial)ub).TutNum;
				Singleton<SignalManager>.Get().Find<Signal_GuideDesignGraph__completed>()?.Invoke(tutNum);
			}
			else if (ub.PrefabName == Name_UI.UI_Guide)
			{
				int tutNum2 = ((UI_Guide)ub).TutNum;
				Singleton<SignalManager>.Get().Find<Signal_GuideDesignGraph__completed>()?.Invoke(tutNum2);
			}
		}
	}
}
