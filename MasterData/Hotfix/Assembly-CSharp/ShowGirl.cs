using System;
using System.Collections;
using System.Collections.Generic;
using Animancer;
using App.Framework.Source.Resource;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.GameModules.CharacterModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class ShowGirl
{
	public static readonly string CITY_SHOWGIRL_VOICE = "UI_Main_ShowGirlVoice";

	private static readonly float SHOW_GIRL_IDLE_TIME = GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_SHOW_GIRL_IDLE_TIME);

	private Character _core;

	private Dictionary<ShowScene, List<GameData_ShowGirl>> _showPool = new Dictionary<ShowScene, List<GameData_ShowGirl>>();

	private WorldMarker _marker;

	private ShowScene _currentScene = ShowScene.None;

	private List<GameData_ShowGirl> _touchShowQueue = new List<GameData_ShowGirl>();

	private List<GameData_ShowGirl> _randomShowQueue = new List<GameData_ShowGirl>();

	private List<GameData_ShowGirl> _cutShowQueue = new List<GameData_ShowGirl>();

	private GameData_ShowGirl _idleShow;

	private Coroutine _corutinePlay;

	private Coroutine _corutineTimer;

	public Character Core => _core;

	public CommonModel ActiveModel
	{
		get
		{
			if (!(_core != null))
			{
				return null;
			}
			return _core.ActiveModel;
		}
	}

	public GameData_Model ActiveModelData
	{
		get
		{
			if (!(_core != null))
			{
				return null;
			}
			return _core.ActiveModelData;
		}
	}

	public ShowScene Scene => _currentScene;

	public ShowGirl(Character core)
	{
		_core = core;
		GenShowPool();
	}

	public void Term()
	{
		_marker = null;
		ClearShowPool();
		if (_corutinePlay != null)
		{
			if (_core != null)
			{
				_core.StopCoroutine(_corutinePlay);
			}
			_corutinePlay = null;
		}
		if (_corutineTimer != null)
		{
			if (_core != null)
			{
				_core.StopCoroutine(_corutineTimer);
			}
			_corutineTimer = null;
		}
		Deactivate();
	}

	public void Rebind(Character core)
	{
		if (_core != null)
		{
			_core.Deactivate(dontDestroyAvatarModels: false);
		}
		_core = core;
	}

	public void Activate(bool needCreateAvatarModels, ModelType type, bool alreadyOnFieldUsingSwitchSkill = false)
	{
		if (_core != null)
		{
			_core.Activate(needCreateAvatarModels, type, alreadyOnFieldUsingSwitchSkill);
		}
		if (ActiveModel != null)
		{
			Transform transform = ActiveModel.appearance.Find("face");
			if (transform != null && transform.gameObject.GetComponent<BlinkModel>() == null)
			{
				transform.gameObject.AddComponent<BlinkModel>().InitActor(ActiveModelData.actor);
			}
			if (ActiveModel.gameObject.name.Contains("Avatar_Qin_01_show"))
			{
				ActiveModel.gameObject.SafeAddComponent<ModelScaleReset>();
			}
		}
		if (GLMisc.InCity())
		{
			PlayIdleShow(immediately: true);
		}
	}

	public void InitMarker(WorldMarker marker)
	{
		if (!(marker == null))
		{
			_marker = marker;
		}
	}

	public void Deactivate()
	{
		if (_core != null)
		{
			_core.Deactivate(dontDestroyAvatarModels: false);
			_core = null;
		}
	}

	public void SetShowScene(ShowScene scene)
	{
		_currentScene = scene;
	}

	public void PlayTouchShow(bool reset = false)
	{
		if ((_touchShowQueue != null && _touchShowQueue.Count == 0) | reset)
		{
			_touchShowQueue.Clear();
			if (_showPool.TryGetValue(_currentScene, out var value))
			{
				for (int i = 0; i < value.Count; i++)
				{
					if (value.get_Item(i).type == 1 || value.get_Item(i).type == 3)
					{
						_touchShowQueue.Add(value.get_Item(i));
					}
				}
			}
		}
		if (_touchShowQueue != null && _touchShowQueue.Count > 0 && ActiveModel != null && ActiveModel.InAction(ActiveModel.defaultActionName))
		{
			int index = UnityEngine.Random.Range(0, _touchShowQueue.Count);
			GameData_ShowGirl showData = _touchShowQueue.get_Item(index);
			if (_corutinePlay != null && _core != null)
			{
				_core.StopCoroutine(_corutinePlay);
			}
			if (_core != null)
			{
				_corutinePlay = _core.StartCoroutine(PlayShow(showData));
			}
			else
			{
				_corutinePlay = null;
			}
			_touchShowQueue.RemoveAt(index);
		}
	}

	public void PlayCutShow(bool reset = false)
	{
		if ((_cutShowQueue != null && _cutShowQueue.Count == 0) | reset)
		{
			_cutShowQueue.Clear();
			if (_showPool.TryGetValue(_currentScene, out var value))
			{
				for (int i = 0; i < value.Count; i++)
				{
					if (value.get_Item(i).type == 2)
					{
						_cutShowQueue.Add(value.get_Item(i));
					}
				}
			}
		}
		if (!(ActiveModel != null))
		{
			return;
		}
		if (_cutShowQueue != null && _cutShowQueue.Count > 0)
		{
			int index = UnityEngine.Random.Range(0, _cutShowQueue.Count);
			GameData_ShowGirl showData = _cutShowQueue.get_Item(index);
			if (_corutinePlay != null && _core != null)
			{
				_core.StopCoroutine(_corutinePlay);
			}
			if (_core != null)
			{
				_corutinePlay = _core.StartCoroutine(PlayShow(showData));
			}
			else
			{
				_corutinePlay = null;
			}
			_cutShowQueue.RemoveAt(index);
		}
		else
		{
			PlayIdleShow(immediately: true);
			_corutineTimer = _core.StartCoroutine(StartRandomShow(SHOW_GIRL_IDLE_TIME));
		}
	}

	public void PlayRandomShow(bool reset = false)
	{
		if ((_randomShowQueue != null && _randomShowQueue.Count == 0) | reset)
		{
			_randomShowQueue.Clear();
			if (_showPool.TryGetValue(_currentScene, out var value))
			{
				for (int i = 0; i < value.Count; i++)
				{
					if (value.get_Item(i).type == 3)
					{
						_randomShowQueue.Add(value.get_Item(i));
					}
				}
			}
		}
		if (_randomShowQueue != null && _randomShowQueue.Count > 0 && ActiveModel != null && ((_idleShow == null && ActiveModel.InAction(ActiveModel.defaultActionName)) || (_idleShow != null && ActiveModel.InAction(_idleShow.action))) && MonoSingleton<SceneImageMgr>.Valid() && MonoSingleton<SceneImageMgr>.Get().CurrentSchema != null && MonoSingleton<SceneImageMgr>.Get().CurrentSchema.IsContains(_currentScene))
		{
			int index = UnityEngine.Random.Range(0, _randomShowQueue.Count);
			GameData_ShowGirl showData = _randomShowQueue.get_Item(index);
			if (_corutinePlay != null && _core != null)
			{
				_core.StopCoroutine(_corutinePlay);
			}
			if (_core != null)
			{
				_corutinePlay = _core.StartCoroutine(PlayShow(showData));
			}
			else
			{
				_corutinePlay = null;
			}
			_randomShowQueue.RemoveAt(index);
		}
	}

	public void PlayIdleShow(bool immediately)
	{
		if (ActiveModel == null)
		{
			return;
		}
		if (_corutinePlay != null && _core != null)
		{
			_core.StopCoroutine(_corutinePlay);
		}
		_idleShow = null;
		if (_showPool.TryGetValue(_currentScene, out var value))
		{
			for (int i = 0; i < value.Count; i++)
			{
				if (MonoSingleton<SceneImageMgr>.Get().CurrentSchema != null && MonoSingleton<SceneImageMgr>.Get().CurrentSchema.IsContains(_currentScene))
				{
					if (value.get_Item(i).type == 4)
					{
						_idleShow = value.get_Item(i);
						break;
					}
				}
				else if (value.get_Item(i).type == 0 || value.get_Item(i).type == 4)
				{
					_idleShow = value.get_Item(i);
					break;
				}
			}
		}
		string empty = string.Empty;
		string text = string.Empty;
		if (_idleShow != null)
		{
			empty = _idleShow.action;
			text = _idleShow.face;
		}
		else
		{
			empty = ActiveModel.defaultActionName;
		}
		if (immediately)
		{
			ActiveModel.PlayAnimation(empty, loop: true);
			if (string.IsNullOrEmpty(text))
			{
				ActiveModel.StopAnimation(AnimationLayer.Emotion);
				Singleton<SignalManager>.Get().Find<Signal_Scenario__changeCharacterEmotion>()?.Invoke(_core.Name, string.Empty, in_loop: true, 0f);
			}
			else
			{
				ActiveModel.PlayAnimation(text, loop: true, 0f, 0f, AnimationLayer.Emotion);
			}
		}
		else
		{
			ActiveModel.PlayAnimationQueue(empty, loop: true, 0.3f, 0f, AnimationLayer.BaseLayer, clearQuene: true);
			if (string.IsNullOrEmpty(text))
			{
				Singleton<SignalManager>.Get().Find<Signal_Scenario__changeCharacterEmotion>()?.Invoke(_core.Name, string.Empty, in_loop: true, 0.3f);
			}
			else
			{
				ActiveModel.PlayAnimationQueue(text, loop: true, 0.3f, 0f, AnimationLayer.Emotion);
			}
		}
	}

	public void PlaySfxVoice(string effName, float delay)
	{
		GameTimer.ClearOnce(CITY_SHOWGIRL_VOICE, ignoreAction: true);
		GameTimer.CreateOnce(CITY_SHOWGIRL_VOICE, delay, null, () =>
		{
			if (MonoSingleton<WwiseAudioMgr>.Valid())
			{
				MonoSingleton<WwiseAudioMgr>.Get().PlayVoice("Voice/" + effName);
			}
		});
	}

	public void AdjustPositionInScene()
	{
		if (_core == null || ActiveModel == null)
		{
			return;
		}
		string text = string.Empty;
		string text2 = string.Empty;
		if (_showPool.ContainsKey(_currentScene))
		{
			List<GameData_ShowGirl> list = _showPool.get_Item(_currentScene);
			if (list != null && list.Count > 0)
			{
				for (int i = 0; i < list.Count; i++)
				{
					if (!string.IsNullOrEmpty(list.get_Item(i).pos) && string.IsNullOrEmpty(text))
					{
						text = list.get_Item(i).pos;
					}
					if (!string.IsNullOrEmpty(list.get_Item(i).rot) && string.IsNullOrEmpty(text2))
					{
						text2 = list.get_Item(i).rot;
					}
				}
			}
		}
		Vector3 pos = Vector3.zero;
		Quaternion rot = Quaternion.identity;
		if (_marker != null)
		{
			pos = _marker.CachedTrans.position;
			rot = _marker.CachedTrans.rotation;
		}
		if (!string.IsNullOrEmpty(text2))
		{
			string[] array = text2.Split(';');
			if (array.Length >= 3)
			{
				float num = (float)Convert.ToDouble(array[0]);
				float num2 = (float)Convert.ToDouble(array[1]);
				float num3 = (float)Convert.ToDouble(array[2]);
				Vector3 eulerAngles = rot.eulerAngles;
				rot = Quaternion.Euler(eulerAngles.x + num, eulerAngles.y + num2, eulerAngles.z + num3);
			}
		}
		if (!string.IsNullOrEmpty(text))
		{
			string[] array2 = text.Split(';');
			if (array2.Length >= 3)
			{
				float x = (float)Convert.ToDouble(array2[0]);
				float y = (float)Convert.ToDouble(array2[1]);
				float z = (float)Convert.ToDouble(array2[2]);
				if (_marker != null)
				{
					pos = _marker.transform.TransformPoint(x, y, z);
				}
				else
				{
					pos += new Vector3(x, y, z);
				}
			}
		}
		_core.SetLocation(pos, rot);
	}

	private void GenShowPool()
	{
		if (!_core.Trait.Check(TagEnum.Master, TagEnum.Buddy, TagEnum.NPC, TagEnum.Player))
		{
			return;
		}
		ClearShowPool();
		Singleton<DataHub>.Get().GetDataList(out List<GameData_ShowGirl> dataList);
		for (int i = 0; i < dataList.Count; i++)
		{
			if (dataList.get_Item(i) == null || _core.Data == null || _core.Data.ID != dataList.get_Item(i).characterId)
			{
				continue;
			}
			string[] array = dataList.get_Item(i).scene.Split('|');
			if (array == null || array.Length == 0)
			{
				continue;
			}
			for (int j = 0; j < array.Length; j++)
			{
				if (!string.IsNullOrEmpty(array[j]))
				{
					ShowScene key = (ShowScene)Convert.ToInt32(array[j]);
					if (_showPool.ContainsKey(key))
					{
						_showPool.get_Item(key).Add(dataList.get_Item(i));
						continue;
					}
					_showPool.Add(key, new List<GameData_ShowGirl> { dataList.get_Item(i) });
				}
			}
		}
	}

	private void ClearShowPool()
	{
		if (_showPool == null)
		{
			return;
		}
		foreach (KeyValuePair<ShowScene, List<GameData_ShowGirl>> item in _showPool)
		{
			if (item.Value != null)
			{
				item.Value.Clear();
			}
		}
		_showPool.Clear();
		_touchShowQueue.Clear();
		_randomShowQueue.Clear();
		_cutShowQueue.Clear();
	}

	private IEnumerator PlayShow(GameData_ShowGirl showData)
	{
		if (showData == null || ActiveModel == null)
		{
			yield break;
		}
		if (_corutineTimer != null && _core != null)
		{
			_core.StopCoroutine(_corutineTimer);
		}
		if (Singleton<PlayerManager>.Get().Master.ShowGirlSystem.Toggle || MonoSingleton<UIMgr>.Get().IsUIOpenedOrPrepareOpen(Name_UI.UI_ShowGirl, ignoreInvisible: true))
		{
			PlaySfxVoice(showData.voice, (float)showData.delay / 60f);
			GameData_Character data = Singleton<DataHub>.Get().GetData<GameData_Character>(showData.characterId);
			if (data != null && MonoSingleton<SceneImageMgr>.Get().CurrentSchema != null && MonoSingleton<SceneImageMgr>.Get().CurrentSchema.IsContains(_currentScene))
			{
				Singleton<SignalManager>.Get().Find<Signal_UI_PlayShowGirl>()?.Invoke(data.name, _core, showData.word, _currentScene);
			}
			AnimancerState animancerState = ((showData.type != 2) ? ActiveModel.PlayAnimation(showData.action, loop: false, 0.3f) : ActiveModel.PlayAnimation(showData.action));
			if (animancerState != null)
			{
				float remainingDuration = animancerState.RemainingDuration;
				ActiveModel.PlayAnimation(showData.face, loop: true, 0.1f, 0f, AnimationLayer.Emotion);
				PlayIdleShow(immediately: false);
				yield return new WaitForSeconds(remainingDuration);
				Singleton<SignalManager>.Get().Find<Signal_Scenario__changeCharacterEmotion>()?.Invoke(_core.Name, string.Empty, in_loop: true, 0.3f);
			}
			else
			{
				yield return new WaitForSeconds(5f);
			}
			Singleton<SignalManager>.Get().Find<Signal_UI_PlayShowGirl>()?.Invoke(string.Empty, null, string.Empty, _currentScene);
		}
		else
		{
			yield return new WaitForSeconds(5f);
		}
		_corutineTimer = _core.StartCoroutine(StartRandomShow(SHOW_GIRL_IDLE_TIME));
	}

	private IEnumerator StartRandomShow(float ms)
	{
		yield return new WaitForSeconds(ms / 1000f);
		CheckStartRandomShow();
	}

	private void CheckStartRandomShow()
	{
		if (_core != null)
		{
			UI_Main uI = MonoSingleton<UIMgr>.Get().GetUI<UI_Main>(Name_UI.UI_Main);
			if (uI == null || uI.Page != UI_Main.PageLabel.Gacha)
			{
				PlayRandomShow();
			}
			else
			{
				_corutineTimer = _core.StartCoroutine(StartRandomShow(SHOW_GIRL_IDLE_TIME));
			}
		}
		else
		{
			_corutineTimer = _core.StartCoroutine(StartRandomShow(SHOW_GIRL_IDLE_TIME));
		}
	}
}
