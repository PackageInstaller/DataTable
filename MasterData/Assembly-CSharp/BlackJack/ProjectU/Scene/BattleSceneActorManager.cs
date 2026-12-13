using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.Tick;
using BlackJack.ProjectU.Utility;
using EZ_Pooling;
using Google.Protobuf.Collections;
using UnityEngine;

namespace BlackJack.ProjectU.Scene;

public class BattleSceneActorManager
{
	private readonly List<DeadActorEffectData> m_executeDeadActorList = new List<DeadActorEffectData>();

	private readonly List<DeadActorInfo> m_deadActorInfoList = new List<DeadActorInfo>();

	private readonly Dictionary<int, SceneActorBase> m_sceneActors = new Dictionary<int, SceneActorBase>();

	[SerializeField]
	private readonly List<CharacterPoolItem> m_sceneActorPool = new List<CharacterPoolItem>();

	private int m_poolMinSize = 15;

	private int m_poolMaxSize = 20;

	public static BattleSceneActorManager Instance { get; private set; }

	private Transform SceneActorParent { get; set; }

	private GameObject SceneActorPoolParent { get; set; }

	public static BattleSceneActorManager CreateBattleSceneManager(GameObject _1)
	{
		if (Instance == null)
		{
			Instance = new BattleSceneActorManager(_1);
		}
		return Instance;
	}

	private BattleSceneActorManager(GameObject _1)
	{
		SceneActorParent = _1.transform;
		SceneActorPoolParent = new GameObject("SceneActorPool");
		SceneActorPoolParent.SetParent(SceneActorParent.gameObject);
		EventOnQualityChange((int)Singleton<QualityManager>.Instance.CurrentQuality);
		RegisterEvent();
	}

	public void Clear()
	{
		UnRegisterEvent();
		RemoveAllSceneActor();
		m_sceneActors.Clear();
		Instance = null;
	}

	private void RegisterEvent()
	{
		Singleton<EventManager>.Instance._0024oNb<int, int, int>(EventID.SceneAttachActorBuf, EventOnAttachBuff);
		Singleton<EventManager>.Instance._0024NNb<int, int>(EventID.SceneUpdateActorBufLevel, EventOnUpdateActorBufLevel);
		Singleton<EventManager>.Instance._0024oNb<int, int, int>(EventID.SceneDetachActorBuf, EventOnDetachBuff);
		Singleton<EventManager>.Instance._0024nNb<int>(EventID.Quality_Change, EventOnQualityChange);
		Singleton<EventManager>.Instance._0024nNb<bool>(EventID.BattleSceneFogOfWarUpdate, EventOnBattleSceneFogOfWarUpdate);
		Singleton<EventManager>.Instance._0024nNb<BattleActorInfo>(EventID.BattleFocusActor, EventOnFocusActor);
		Singleton<EventManager>.Instance._0024NNb<int, List<int>>(EventID.SceneActorBufDisableByNoSensation, EventOnBufDisabledByNoSensation);
	}

	private void UnRegisterEvent()
	{
		Singleton<EventManager>.Instance._0024QNb<int, int, int>(EventID.SceneAttachActorBuf, EventOnAttachBuff);
		Singleton<EventManager>.Instance._0024qNb<int, int>(EventID.SceneUpdateActorBufLevel, EventOnUpdateActorBufLevel);
		Singleton<EventManager>.Instance._0024QNb<int, int, int>(EventID.SceneDetachActorBuf, EventOnDetachBuff);
		Singleton<EventManager>.Instance._0024PNb<int>(EventID.Quality_Change, EventOnQualityChange);
		Singleton<EventManager>.Instance._0024PNb<bool>(EventID.BattleSceneFogOfWarUpdate, EventOnBattleSceneFogOfWarUpdate);
		Singleton<EventManager>.Instance._0024qNb<int, List<int>>(EventID.SceneActorBufDisableByNoSensation, EventOnBufDisabledByNoSensation);
	}

	public void Initialize(BattleBase _1, BattleCamp _1 = BattleCamp.Invalid)
	{
		List<BattleTeamBase> list = _1._0024hqC();
		List<BattleActorInfo> list2 = new List<BattleActorInfo>();
		foreach (BattleTeamBase item in list)
		{
			if (item._0024QHA() == _1)
			{
				continue;
			}
			foreach (BattleActorBase item2 in item._0024MHA(_1: true))
			{
				int num = item2._0024EbC();
				BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(num);
				if (actor != null)
				{
					list2.Add(actor);
				}
			}
		}
		InitBattleSceneActor(list2);
	}

	public void InitializeBattleSceneActorWithBattleCamp(BattleBase _1, BattleCamp _1)
	{
		List<BattleTeamBase> list = _1._0024hqC();
		List<BattleActorInfo> list2 = new List<BattleActorInfo>();
		foreach (BattleTeamBase item in list)
		{
			if (item._0024QHA() != _1)
			{
				continue;
			}
			foreach (BattleActorBase item2 in item._0024MHA(_1: true))
			{
				int num = item2._0024EbC();
				BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(num);
				if (actor != null)
				{
					list2.Add(actor);
				}
			}
		}
		InitBattleSceneActor(list2);
	}

	private void InitBattleSceneActor(List<BattleActorInfo> _1)
	{
		foreach (BattleActorInfo item in _1)
		{
			int characterId = item.CharacterId;
			int num = item.BattleActor._0024wDC();
			int characterShowId = item.CharacterShowId;
			LoaderCombatCharacter loaderCombatCharacter = new LoaderCombatCharacter(characterId, num, characterShowId);
			Singleton<LoaderManager>.Instance.AddLoader(loaderCombatCharacter);
			SceneActorBase sceneActorBase = AddSceneActor(item, item._0024Ttb() == SceneActorType.Character);
			sceneActorBase.SetActorPosition(item.Location, _1: true);
			UpdateSceneActorPhysicalDir(sceneActorBase);
		}
		Singleton<LoaderManager>.Instance.StartLoad(null);
	}

	public SceneActorBase GetSceneActorByType(int _1, ActorType _1)
	{
		foreach (SceneActorBase value in m_sceneActors.Values)
		{
			if (value.ActorId == _1 && value.ActorType == _1)
			{
				return value;
			}
		}
		return null;
	}

	public SceneActorBase GetSceneActor(int _1)
	{
		SceneActorBase value = null;
		m_sceneActors.TryGetValue(_1, out value);
		return value;
	}

	public T GetSceneActor<T>(int _1) where T : SceneActorBase
	{
		foreach (SceneActorBase value in m_sceneActors.Values)
		{
			if (value.ActorId == _1)
			{
				return value as T;
			}
		}
		return null;
	}

	public SceneActorBase GetSceneActor(Grid2D _1, ActorType _1, bool _1 = true)
	{
		if (Singleton<BattleManager>.HasInstance && Singleton<BattleManager>.Instance.curBattle != null)
		{
			BattleGrid battleGrid = Singleton<BattleManager>.Instance.curBattle._0024xwA(_1);
			if (battleGrid != null && battleGrid._0024JH())
			{
				battleGrid = battleGrid._0024kH();
				_1 = battleGrid._0024dH();
			}
		}
		foreach (KeyValuePair<int, SceneActorBase> sceneActor in m_sceneActors)
		{
			BattleSceneFacilitie battleSceneFacilitie = sceneActor.Value as BattleSceneFacilitie;
			if ((!(battleSceneFacilitie != null) || !battleSceneFacilitie.IsPendingSummon) && sceneActor.Value.ActorType == _1 && Grid2D._0024ZEb(_1 ? sceneActor.Value.BattleActorInfo.RawLocation : sceneActor.Value.BattleActorInfo.Location, _1))
			{
				return sceneActor.Value;
			}
		}
		return null;
	}

	public void GetSceneActors(Grid2D _1, ActorType _1, List<SceneActorBase> _1)
	{
		_1.Clear();
		foreach (KeyValuePair<int, SceneActorBase> sceneActor in m_sceneActors)
		{
			SceneActorBase value = sceneActor.Value;
			BattleSceneFacilitie battleSceneFacilitie = value as BattleSceneFacilitie;
			if ((!(battleSceneFacilitie != null) || !battleSceneFacilitie.IsPendingSummon) && Grid2D._0024ZEb(value.BattleActorInfo.RawLocation, _1) && value.ActorType == _1)
			{
				_1.Add(value);
			}
		}
	}

	public List<SceneActorBase> GetSceneActors(ActorType _1)
	{
		List<SceneActorBase> list = new List<SceneActorBase>();
		foreach (KeyValuePair<int, SceneActorBase> sceneActor in m_sceneActors)
		{
			if (sceneActor.Value.ActorType == _1)
			{
				list.Add(sceneActor.Value);
			}
		}
		return list;
	}

	public SceneActorBase GetSceneActorNearGrid(Grid2D _1)
	{
		SceneActorBase _2 = null;
		if (!TryGetSceneActor(_1.m_x + 1, _1.m_y, out _2) && !TryGetSceneActor(_1.m_x - 1, _1.m_y, out _2) && !TryGetSceneActor(_1.m_x, _1.m_y + 1, out _2) && !TryGetSceneActor(_1.m_x, _1.m_y - 1, out _2) && !TryGetSceneActor(_1.m_x + 1, _1.m_y - 1, out _2) && !TryGetSceneActor(_1.m_x + 1, _1.m_y + 1, out _2) && !TryGetSceneActor(_1.m_x - 1, _1.m_y - 1, out _2))
		{
			TryGetSceneActor(_1.m_x - 1, _1.m_y + 1, out _2);
		}
		return _2;
	}

	private bool TryGetSceneActor(int _1, int _1, out SceneActorBase _1)
	{
		_1 = GetSceneActor(new Grid2D(_1, _1), ActorType.Actor);
		return _1 != null;
	}

	public void ShowOrHideSceneActors(bool _1, List<int> _1, bool _1 = false)
	{
		if (_1 == null)
		{
			return;
		}
		foreach (int item in _1)
		{
			SceneActorBase sceneActor = GetSceneActor(item);
			if (sceneActor != null)
			{
				sceneActor.ShowOrHideActor(_1, _1);
			}
		}
	}

	public void ShowBattleSceneActorExcept(IList<int> _1, bool _1 = false)
	{
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, SceneActorBase> sceneActor in m_sceneActors)
		{
			if (_1 == null || !_1.Contains(sceneActor.Value.ActorId))
			{
				list.Add(sceneActor.Key);
			}
		}
		ShowOrHideSceneActors(_1: true, list, _1);
	}

	public void HideBattleSceneActorExcept(IList<int> _1, bool _1 = false)
	{
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, SceneActorBase> sceneActor in m_sceneActors)
		{
			if (_1 == null || !_1.Contains(sceneActor.Value.ActorId))
			{
				list.Add(sceneActor.Key);
			}
		}
		ShowOrHideSceneActors(_1: false, list, _1);
	}

	public void SetBattleSceneActorGrayStateExcept(IList<int> _1, bool _1)
	{
		foreach (KeyValuePair<int, SceneActorBase> sceneActor in m_sceneActors)
		{
			if (!(sceneActor.Value == null) && (_1 == null || !_1.Contains(sceneActor.Value.ActorId)))
			{
				if (sceneActor.Value == null)
				{
					break;
				}
				sceneActor.Value.SceneActorMaterialHandle.IsGray = _1;
			}
		}
	}

	public SceneActorBase AddSceneActor(BattleActorInfo _1, bool _1 = true, bool _1 = true)
	{
		if (m_sceneActors.ContainsKey(_1.ActorId))
		{
			return m_sceneActors.get_Item(_1.ActorId);
		}
		GameObject gameObject = SpawnSceneActor(_1.CharacterShowId);
		if (gameObject == null)
		{
			gameObject = SceneActorUtility.CreateBattleSceneActorObject(_1.CharacterId, _1.CharacterShowId, SceneActorParent).gameObject;
		}
		SceneActorBase sceneActorBase = CreateBattleActor(gameObject.transform, _1);
		m_sceneActors.Add(_1.ActorId, sceneActorBase);
		sceneActorBase.Initialize(_1, _1);
		if (sceneActorBase.AnimCtrl != null && sceneActorBase.AnimCtrl.HasParam("RandomCycleOffset"))
		{
			sceneActorBase.AnimCtrl.SetParam("RandomCycleOffset", Random.Range(0f, 1f));
		}
		if (_1)
		{
			Singleton<EventManager>.Instance._0024sNb(EventID.AddSceneActorBlood, _1.ActorId);
		}
		if (BattleSceneTask.Instance != null)
		{
			BattleSceneTask.Instance.NewCharacterManager.AddActor(_1.ActorId, sceneActorBase);
		}
		return sceneActorBase;
	}

	public void RemoveAllSceneActor()
	{
		List<SceneActorBase> list = new List<SceneActorBase>();
		foreach (KeyValuePair<int, SceneActorBase> sceneActor in m_sceneActors)
		{
			list.Add(sceneActor.Value);
		}
		foreach (SceneActorBase item in list)
		{
			RemoveSceneActor(item.ActorId);
		}
		m_sceneActors.Clear();
	}

	public void RemoveSceneActor(int _1)
	{
		if (m_sceneActors.TryGetValue(_1, out var value))
		{
			m_sceneActors.Remove(_1);
			TryRemovePredictEffectByActor(_1);
			Singleton<EventManager>.Instance._0024sNb(EventID.RemoveSceneActorBlood, _1);
			int iD = value.CharacterShowInfo.ID;
			value.UnInitialize();
			DeSpawnSceneActor(iD, value.gameObject);
			if (BattleSceneTask.Instance != null)
			{
				BattleSceneTask.Instance.NewCharacterManager.RemoveActor(_1);
			}
		}
	}

	private bool ExistOtherSameShowId(SceneActorBase _1)
	{
		int iD = _1.CharacterShowInfo.ID;
		foreach (SceneActorBase value in m_sceneActors.Values)
		{
			if (value.ActorId != _1.ActorId && value.CharacterShowInfo.ID == iD)
			{
				return true;
			}
		}
		return false;
	}

	public void ResetAllActorMorphAnim()
	{
		foreach (KeyValuePair<int, SceneActorBase> sceneActor in m_sceneActors)
		{
			if (sceneActor.Value != null && sceneActor.Value.ActorType == ActorType.Actor)
			{
				BattleSceneActor battleSceneActor = sceneActor.Value as BattleSceneActor;
				if (battleSceneActor != null)
				{
					battleSceneActor.ResetMorphAnimation();
				}
			}
		}
	}

	public void SetActorsBattlePosition(BattleSceneActor _1, BattleSceneActor _1)
	{
		Vector3 position = _1.transform.position;
		position.y = 0f;
		_1.transform.position = position;
		Vector3 position2 = _1.transform.position;
		position2.y = 0f;
		_1.transform.position = position2;
		_1.UpdateActorPhysicalDir(position - position2);
	}

	public void RevertAllActorNormalPosition()
	{
		foreach (KeyValuePair<int, SceneActorBase> sceneActor in m_sceneActors)
		{
			sceneActor.Value.ResumeActorNormalPosition();
		}
	}

	public void AdjustAllActorPhysicsHeight()
	{
		foreach (KeyValuePair<int, SceneActorBase> sceneActor in m_sceneActors)
		{
			sceneActor.Value.AdjustActorPhysicsHeight();
		}
	}

	public void RefreshSceneActorBufEffectAfterChangeScene()
	{
		foreach (KeyValuePair<int, SceneActorBase> sceneActor in m_sceneActors)
		{
			BattleSceneActor battleSceneActor = sceneActor.Value as BattleSceneActor;
			if (battleSceneActor != null)
			{
				battleSceneActor.RefreshBufEffectAfterChangeScene();
			}
		}
	}

	public void RevertAllActorActionState(BattleCamp _1)
	{
		foreach (KeyValuePair<int, SceneActorBase> sceneActor in m_sceneActors)
		{
			SceneActorBase value = sceneActor.Value;
			value.SceneActorMaterialHandle.IsActionEnd = false;
			if (_1 != BattleCamp.Invalid && value.BattleActorInfo != null)
			{
				BattleActorChar battleActor = value.BattleActorInfo.BattleActor;
				if (battleActor != null && battleActor._0024KbC()._0024QHA() == _1 && !battleActor._0024LbC())
				{
					value.SceneActorMaterialHandle.IsActionEnd = true;
				}
			}
		}
	}

	public void AppendToDeathList(DeadActorEffectData _1)
	{
		if (!m_executeDeadActorList.Contains(_1))
		{
			m_executeDeadActorList.Add(_1);
		}
	}

	public bool ExecuteDeadList(bool _1, out float _1)
	{
		_1 = 0f;
		if (m_executeDeadActorList.Count > 0)
		{
			for (int num = m_executeDeadActorList.Count - 1; num >= 0; num--)
			{
				if (GetSceneActor(m_executeDeadActorList.get_Item(num).DeadActorId) != null)
				{
					float b = RemoveDeadActor(m_executeDeadActorList.get_Item(num), _1);
					_1 = Mathf.Max(_1, b);
					m_executeDeadActorList.RemoveAt(num);
				}
				else
				{
					m_executeDeadActorList.RemoveAt(num);
				}
			}
			Singleton<EventManager>.Instance._0024RNb(EventID.BattleSceneActorDead);
			return true;
		}
		return false;
	}

	public void ClearDeadList(bool _1 = true)
	{
		m_executeDeadActorList.Clear();
		if (_1)
		{
			StopDeadActorTimer();
		}
	}

	public bool CheckAllDeadExecuteOver()
	{
		return m_deadActorInfoList.Count == 0;
	}

	public void StopAllMove()
	{
		foreach (SceneActorBase sceneActor in GetSceneActors(ActorType.Actor))
		{
			if (sceneActor.AnimCtrl != null)
			{
				sceneActor.AnimCtrl.SetParam("Move", _1: false);
			}
		}
	}

	public void ShowOrHideAllSceneBlood(bool _1)
	{
		foreach (SceneActorBase sceneActor in GetSceneActors(ActorType.Actor))
		{
			Singleton<EventManager>.Instance._0024sNb(_1 ? EventID.ShowSceneActorBlood : EventID.HideSceneActorBlood, sceneActor.ActorId);
		}
	}

	public void AttachToSceneActorRoot(SceneActorBase _1)
	{
		if (!(_1 == null))
		{
			_1.transform.SetParent(SceneActorParent);
		}
	}

	public void UpdateSceneActorInFogState(int _1)
	{
		if (!Singleton<BattleManager>.HasInstance || !Singleton<BattleManager>.Instance.curBattle._0024hYC() || !m_sceneActors.TryGetValue(_1, out var value))
		{
			return;
		}
		bool flag = true;
		List<Grid2D> visualFieldGridList = Singleton<BattleSceneManager>.Instance.GetVisualFieldGridList();
		if (visualFieldGridList != null && visualFieldGridList.Count > 0)
		{
			foreach (Grid2D item in visualFieldGridList)
			{
				if (Grid2D._0024ZEb(item, value.BattleActorInfo.RawLocation))
				{
					flag = false;
					break;
				}
			}
		}
		value.BattleActorInfo._0024uTb(!flag);
		value.SceneActorMaterialHandle.InFogState = (flag ? SceneActorMaterialHandle.FogState.ImmediatelyInFog : SceneActorMaterialHandle.FogState.ImmediatelyOutFog);
	}

	public void UpdateOtherActorPhysicsHeight(Grid2D _1)
	{
		SceneActorBase sceneActor = GetSceneActor(_1, ActorType.Actor);
		if (!(sceneActor == null))
		{
			sceneActor.AdjustActorPhysicsHeight();
		}
	}

	public void ClearUnusedActorResLowMemory()
	{
		if (DeviceInfoRatingHelper._0024INb())
		{
			Debug.Log("低内存时 角色死亡后卸载无用资源");
			ClearUnusedActorPool();
			Singleton<AnimClipLoader>.Instance.ReleaseUnusedClips();
		}
	}

	private float RemoveDeadActor(DeadActorEffectData _1, bool _1)
	{
		int actorId = _1.DeadActorId;
		SceneActorBase sceneActor = GetSceneActor(actorId);
		if (sceneActor == null)
		{
			return 0f;
		}
		BattleSceneActorOverride battleSceneActorOverride = sceneActor as BattleSceneActorOverride;
		if (_1)
		{
			sceneActor.IsDead = true;
			if (battleSceneActorOverride != null)
			{
				battleSceneActorOverride.PlayDeadPerformance(_1: true, null);
			}
			RemoveSceneActor(actorId);
			BattleActorInfoManager.Instance.RemoveBattleActorInfo(actorId);
			return 0f;
		}
		Debug.Log($"[BattleAction] {sceneActor.BattleActorInfo.Name} ({sceneActor.BattleActorInfo.CharacterId}_{sceneActor.BattleActorInfo.ActorId}), RawLocation {sceneActor.BattleActorInfo.RawLocation} already dead");
		string text = string.Empty;
		if (sceneActor.BattleActorInfo != null && sceneActor.BattleActorInfo.CharacterShowInfo != null)
		{
			text = sceneActor.BattleActorInfo.CharacterShowInfo.DeadVoice;
		}
		if (!string.IsNullOrEmpty(text))
		{
			GameObject gameObject = ResourceManager.Instance.LoadAssetSync<GameObject>("Assets/GameProject/RuntimeAssets/Characters/Common_ABS/DummySoundObj.prefab");
			if (gameObject != null)
			{
				Transform transform = EZ_PoolManager.Spawn(gameObject.transform);
				transform.position = sceneActor.transform.position;
				AudioPlayUtility.Play3DSound(text, transform.gameObject);
			}
		}
		if (sceneActor.IsDead || !sceneActor.playDead)
		{
			RemoveSceneActor(actorId);
			BattleActorInfoManager.Instance.RemoveBattleActorInfo(actorId);
			return 0f;
		}
		sceneActor.IsDead = true;
		if (battleSceneActorOverride != null)
		{
			battleSceneActorOverride.PlayDeadPerformance(_1: false, () =>
			{
				RemoveSceneActor(actorId);
				BattleActorInfoManager.Instance.RemoveBattleActorInfo(actorId);
				SetDeadActorDelayRemoveTimerId(actorId, -1);
			});
		}
		else
		{
			PlayActorKilledEffect(_1);
		}
		return BattlePipelineTimeSetting.Instance.m_waitTimeSceneDeadOver;
	}

	private void PlayActorKilledEffect(DeadActorEffectData _1)
	{
		int actorId = _1.DeadActorId;
		float num = 0f;
		float num2 = 0f;
		float killEfxPlayDuration = -1f;
		int SceneActorDeadEffectId = 0;
		if (_1.KillEffectId == 0)
		{
			num = BattlePipelineTimeSetting.Instance.m_waitTimeBeforeSceneDeadEffect;
			num2 = BattlePipelineTimeSetting.Instance.m_waitTimeBeforeSceneDeadActorRemove;
			SceneActorDeadEffectId = 10000007;
		}
		else
		{
			ConfigDataCharacterKillEffectInfo configDataCharacterKillEffectInfo = ConfigDataLoader.Instance.GetConfigDataCharacterKillEffectInfo(_1.KillEffectId);
			if (configDataCharacterKillEffectInfo == null)
			{
				Debug.LogError($"killEffectInfo 为空 KillEffectId:{_1.KillEffectId}");
				RemoveSceneActor(actorId);
				BattleActorInfoManager.Instance.RemoveBattleActorInfo(actorId);
				SetDeadActorDelayRemoveTimerId(actorId, -1);
				return;
			}
			num = (float)configDataCharacterKillEffectInfo.WaitTimeBeforeSceneDeadEffect * 1f / 1000f;
			num2 = (float)configDataCharacterKillEffectInfo.WaitTimeBeforeSceneDeadActorRemove * 1f / 1000f;
			killEfxPlayDuration = (float)configDataCharacterKillEffectInfo.KillEffectDurationTime * 1f / 1000f;
			SceneActorDeadEffectId = configDataCharacterKillEffectInfo.EfxConfigId;
		}
		if (num > 0f)
		{
			int num3 = Singleton<TimerManager>.Instance.Start(num, () =>
			{
				PlayKillEfx(SceneActorDeadEffectId, actorId, killEfxPlayDuration);
				SetDeadActorDelayEfxTimerId(actorId, -1);
			});
			SetDeadActorDelayEfxTimerId(actorId, num3);
		}
		else
		{
			PlayKillEfx(SceneActorDeadEffectId, actorId, killEfxPlayDuration);
		}
		int num4 = Singleton<TimerManager>.Instance.Start(num2, () =>
		{
			RemoveSceneActor(actorId);
			BattleActorInfoManager.Instance.RemoveBattleActorInfo(actorId);
			SetDeadActorDelayRemoveTimerId(actorId, -1);
		});
		SetDeadActorDelayRemoveTimerId(actorId, num4);
	}

	private void PlayKillEfx(int _1, int _1, float _1)
	{
		long num = Singleton<BattleSceneEffectManager>.Instance.PlayEfx(new EfxOptions
		{
			EfxId = _1,
			ActorId = _1,
			Offset = Vector3.zero,
			AddActorContainer = true
		});
		if (!(_1 < 0f) && (bool)Singleton<BattleSceneEffectManager>.Instance.GetEffect(num))
		{
			int num2 = Singleton<TimerManager>.Instance.Start(_1, () =>
			{
				SetDeadActorEfxPlayEndTimerId(_1, -1);
			});
			SetDeadActorEfxPlayEndTimerId(_1, num2);
		}
	}

	private void SetDeadActorDelayEfxTimerId(int _1, int _1)
	{
		int num = -1;
		for (int i = 0; i < m_deadActorInfoList.Count; i++)
		{
			if (m_deadActorInfoList.get_Item(i).actorId == _1)
			{
				num = i;
				break;
			}
		}
		if (num >= 0)
		{
			DeadActorInfo value = m_deadActorInfoList.get_Item(num);
			value.efxDelayTimerId = _1;
			m_deadActorInfoList.set_Item(num, value);
			if (value.IsEmpty())
			{
				m_deadActorInfoList.RemoveAt(num);
			}
		}
		else if (_1 >= 0)
		{
			DeadActorInfo item = new DeadActorInfo
			{
				actorId = _1,
				removeDelayTimerId = -1,
				efxPlayEndTimerId = -1,
				efxDelayTimerId = _1
			};
			m_deadActorInfoList.Add(item);
		}
	}

	private void SetDeadActorDelayRemoveTimerId(int _1, int _1)
	{
		int num = -1;
		for (int i = 0; i < m_deadActorInfoList.Count; i++)
		{
			if (m_deadActorInfoList.get_Item(i).actorId == _1)
			{
				num = i;
				break;
			}
		}
		if (num >= 0)
		{
			DeadActorInfo value = m_deadActorInfoList.get_Item(num);
			value.removeDelayTimerId = _1;
			m_deadActorInfoList.set_Item(num, value);
			if (value.IsEmpty())
			{
				m_deadActorInfoList.RemoveAt(num);
			}
		}
		else if (_1 >= 0)
		{
			DeadActorInfo item = new DeadActorInfo
			{
				actorId = _1,
				efxDelayTimerId = -1,
				efxPlayEndTimerId = -1,
				removeDelayTimerId = _1
			};
			m_deadActorInfoList.Add(item);
		}
	}

	private void SetDeadActorEfxPlayEndTimerId(int _1, int _1)
	{
		int num = -1;
		for (int i = 0; i < m_deadActorInfoList.Count; i++)
		{
			if (m_deadActorInfoList.get_Item(i).actorId == _1)
			{
				num = i;
				break;
			}
		}
		if (num >= 0)
		{
			DeadActorInfo value = m_deadActorInfoList.get_Item(num);
			value.efxPlayEndTimerId = _1;
			m_deadActorInfoList.set_Item(num, value);
			if (value.IsEmpty())
			{
				m_deadActorInfoList.RemoveAt(num);
			}
		}
		else if (_1 >= 0)
		{
			DeadActorInfo item = new DeadActorInfo
			{
				actorId = _1,
				efxDelayTimerId = -1,
				removeDelayTimerId = -1,
				efxPlayEndTimerId = _1
			};
			m_deadActorInfoList.Add(item);
		}
	}

	public void StopDeadActorTimer()
	{
		foreach (DeadActorInfo deadActorInfo in m_deadActorInfoList)
		{
			Singleton<TimerManager>.Instance.Stop(deadActorInfo.efxDelayTimerId);
			Singleton<TimerManager>.Instance.Stop(deadActorInfo.removeDelayTimerId);
			Singleton<TimerManager>.Instance.Stop(deadActorInfo.efxPlayEndTimerId);
		}
		m_deadActorInfoList.Clear();
	}

	private SceneActorBase CreateBattleActor(Transform _1, BattleActorInfo _1)
	{
		SceneActorType sceneActorType = _1._0024Ttb();
		SceneActorBase sceneActorBase = null;
		switch (sceneActorType)
		{
		case SceneActorType.Facility:
			return _1.gameObject.GetOrAddComponent<BattleSceneFacilitie>();
		case SceneActorType.GroundBuff:
			return _1.gameObject.GetOrAddComponent<BattleSceneGBuf>();
		case SceneActorType.Character:
			if (_1.GetComponent<BattleSceneActorOverrideConfig>() != null)
			{
				return _1.gameObject.GetOrAddComponent<BattleSceneActorOverride>();
			}
			if (_1.GetComponent<BattleSceneActorMultiFormConfig>() != null)
			{
				return _1.gameObject.GetOrAddComponent<BattleSceneActorMultiForm>();
			}
			return _1.gameObject.GetOrAddComponent<BattleSceneActor>();
		case SceneActorType.FaBaoActor:
			return _1.gameObject.GetOrAddComponent<BattleSceneFaBaoActor>();
		default:
			return _1.gameObject.GetOrAddComponent<BattleSceneActor>();
		}
	}

	private void EventOnAttachBuff(int _1, int _1, int _1)
	{
		SceneActorBase sceneActor = GetSceneActor(_1);
		if (sceneActor != null)
		{
			sceneActor.AttachBuf(_1, _1);
		}
		else
		{
			Debug.LogError("[Buff] 删除buff的角色不存在 id: " + _1);
		}
	}

	private void EventOnDetachBuff(int _1, int _1, int _1)
	{
		SceneActorBase sceneActor = GetSceneActor(_1);
		if (sceneActor != null)
		{
			sceneActor.DetachBuf(_1, _1);
		}
		else
		{
			Debug.LogError("[Buff] 删除buff的角色不存在 id: " + _1);
		}
	}

	private void EventOnBufDisabledByNoSensation(int _1, List<int> _1)
	{
		BattleSceneActor battleSceneActor = GetSceneActor(_1) as BattleSceneActor;
		if (battleSceneActor != null)
		{
			battleSceneActor.TryUpdateBuffLoopEffect(_1);
		}
		else
		{
			Debug.Log("[Buff] BufDisabledByNoSensation角色不存在 id: " + _1);
		}
	}

	private void EventOnUpdateActorBufLevel(int _1, int _1)
	{
		SceneActorBase sceneActor = GetSceneActor(_1);
		if (sceneActor != null)
		{
			sceneActor.UpdateActorBufLevel(_1);
		}
		else
		{
			Debug.LogError("[Buff] 刷新buff的角色不存在 id: " + _1);
		}
	}

	private void TryRemovePredictEffectByActor(int _1)
	{
		Singleton<BattlePredictManager>.Instance.RemovePredictEffectByActor(_1);
	}

	private void EventOnQualityChange(int _1)
	{
		switch ((QualityManager.EQuality)_1)
		{
		case QualityManager.EQuality.EHigh:
			m_poolMinSize = 16;
			m_poolMaxSize = 25;
			break;
		case QualityManager.EQuality.EMiddle:
			m_poolMinSize = 15;
			m_poolMaxSize = 21;
			break;
		case QualityManager.EQuality.ELow:
			m_poolMinSize = 14;
			m_poolMaxSize = 18;
			break;
		default:
			m_poolMinSize = 15;
			m_poolMaxSize = 21;
			break;
		}
		if (DeviceInfoRatingHelper._0024INb())
		{
			m_poolMinSize = 14;
			m_poolMaxSize = 18;
		}
		m_poolMinSize = 14;
		m_poolMaxSize = 18;
	}

	private void EventOnBattleSceneFogOfWarUpdate(bool _1)
	{
		foreach (KeyValuePair<int, SceneActorBase> sceneActor in m_sceneActors)
		{
			if (sceneActor.Value.BattleActorInfo.IsVisible)
			{
				sceneActor.Value.SceneActorMaterialHandle.InFogState = (_1 ? SceneActorMaterialHandle.FogState.ImmediatelyOutFog : SceneActorMaterialHandle.FogState.GraduallyOutFog);
			}
			else
			{
				sceneActor.Value.SceneActorMaterialHandle.InFogState = (_1 ? SceneActorMaterialHandle.FogState.ImmediatelyInFog : SceneActorMaterialHandle.FogState.GraduallyInFog);
			}
		}
	}

	private void EventOnFocusActor(BattleActorInfo _1)
	{
		if (Singleton<BattleWithdrawManager>.Instance.isWithdrawing)
		{
			return;
		}
		foreach (SceneActorBase value in m_sceneActors.Values)
		{
			BattleSceneActor battleSceneActor = value as BattleSceneActor;
			if ((bool)battleSceneActor)
			{
				BattlePoZhanHelper.UpdatePoZhanEffect(battleSceneActor, _1);
			}
		}
	}

	public void ClearUnusedActorPool()
	{
		Debug.Log("ClearUnusedActorPool");
		List<CharacterPoolItem> list = Singleton<ClassPoolManager>.Instance.Fetch<List<CharacterPoolItem>>();
		list.Clear();
		foreach (CharacterPoolItem item in m_sceneActorPool)
		{
			if (IsUnusedPoolItem(item.CharacterShowId))
			{
				list.Add(item);
			}
		}
		foreach (CharacterPoolItem item2 in list)
		{
			item2.Clear();
			m_sceneActorPool.Remove(item2);
			MonoSingleton<CharacterResourceManager>.Instance.RemoveCharacter(item2.CharacterShowId);
		}
		Singleton<ClassPoolManager>.Instance.Release(list, _1: true);
	}

	private GameObject SpawnSceneActor(int _1)
	{
		bool characterPoolItem = GetCharacterPoolItem(_1, out var _2);
		GameObject prefab = _2.GetPrefab();
		if (prefab != null)
		{
			prefab.SetParent(SceneActorParent.gameObject);
			prefab.SetActiveSafely(_1: true);
		}
		if (characterPoolItem)
		{
			TryDeleteCharacterPool();
		}
		return prefab;
	}

	private void DeSpawnSceneActor(int _1, GameObject _1)
	{
		_1.SetParent(SceneActorPoolParent);
		_1.SetActiveSafely(_1: false);
		GetCharacterPoolItem(_1, out var _2);
		_2.AddPrefab(_1);
	}

	private bool GetCharacterPoolItem(int _1, out CharacterPoolItem _1)
	{
		bool result = false;
		_1 = null;
		foreach (CharacterPoolItem item in m_sceneActorPool)
		{
			if (item.CharacterShowId == _1)
			{
				_1 = item;
				break;
			}
		}
		if (_1 == null)
		{
			_1 = new CharacterPoolItem(_1);
			m_sceneActorPool.Add(_1);
			result = true;
		}
		if (m_sceneActorPool.Count > 1)
		{
			m_sceneActorPool.Remove(_1);
			m_sceneActorPool.Add(_1);
		}
		return result;
	}

	public void TryDeleteCharacterPool()
	{
		if (!Singleton<BattleWithdrawManager>.Instance.IsInWithDrawChangeTurn || DeviceInfoRatingHelper._0024INb())
		{
			bool flag = false;
			Debug.Log($"sceneActorPool count = {m_sceneActorPool.Count} max={m_poolMaxSize}");
			if (m_sceneActorPool.Count > m_poolMaxSize)
			{
				flag = StartDeleteCharacterPool();
			}
			if (flag)
			{
				ResourceManager.Instance.UnloadUnusedResourceAll();
				ResourceManager.Instance.CleanUnusedAssetsCache();
			}
		}
	}

	private bool StartDeleteCharacterPool()
	{
		bool result = false;
		int num = 0;
		int count = m_sceneActorPool.Count;
		while (num < count && count > m_poolMinSize)
		{
			CharacterPoolItem characterPoolItem = m_sceneActorPool.get_Item(num);
			int characterShowId = characterPoolItem.CharacterShowId;
			if (characterPoolItem.PrefabCount > 0 && IsUnusedPoolItem(characterShowId))
			{
				Debug.Log($"sceneActorPool remove {characterShowId}");
				characterPoolItem.Clear();
				m_sceneActorPool.RemoveAt(num);
				CharacterResource characterResourceItem = MonoSingleton<CharacterResourceManager>.Instance.GetCharacterResourceItem(characterShowId);
				if (characterResourceItem != null)
				{
					List<string> list = new List<string>();
					characterResourceItem.GetAllResName(list);
					MonoSingleton<CharacterResourceManager>.Instance.RemoveCharacter(characterShowId);
					foreach (string item in list)
					{
						ResourceManager.Instance.UnloadBundleByAsset(item, _1: true);
					}
				}
				result = true;
			}
			else
			{
				num++;
			}
			count = m_sceneActorPool.Count;
		}
		return result;
	}

	private bool IsUnusedPoolItem(int _1)
	{
		bool result = true;
		foreach (KeyValuePair<int, SceneActorBase> sceneActor in m_sceneActors)
		{
			if (sceneActor.Value.CharacterShowInfo.ID == _1)
			{
				result = false;
				break;
			}
		}
		return result;
	}

	private void UpdateSceneActorPhysicalDir(SceneActorBase _1)
	{
		if (_1 == null)
		{
			return;
		}
		BattleBase battleInstance = Singleton<BattleManager>.Instance.curBattleState.battleInstance;
		if (battleInstance == null)
		{
			return;
		}
		BattleActorInfo actorInfo = _1.BattleActorInfo;
		if (actorInfo == null)
		{
			return;
		}
		int actorId = _1.ActorId;
		Vector3 vector = Vector3.forward;
		RepeatedField<BattleSceneActorSetupInfo> charActorSetups = battleInstance._0024eYC().CharActorSetups;
		RepeatedField<BattleSceneFaciliteActorSetupInfo> faciliteActorSetups = battleInstance._0024eYC().FaciliteActorSetups;
		BattleSceneActorSetupInfo battleSceneActorSetupInfo = charActorSetups.Find((BattleSceneActorSetupInfo battleSceneActorSetupInfo2) => battleSceneActorSetupInfo2.ActorId == actorId);
		if (battleSceneActorSetupInfo != null)
		{
			vector = new Vector3(battleSceneActorSetupInfo.DirX - battleSceneActorSetupInfo.X, 0f, battleSceneActorSetupInfo.DirY - battleSceneActorSetupInfo.Y);
		}
		else
		{
			BattleSceneFaciliteActorSetupInfo battleSceneFaciliteActorSetupInfo = faciliteActorSetups.Find((BattleSceneFaciliteActorSetupInfo battleSceneFaciliteActorSetupInfo2) => battleSceneFaciliteActorSetupInfo2.ActorId == actorId);
			if (battleSceneFaciliteActorSetupInfo != null)
			{
				vector = new Vector3(battleSceneFaciliteActorSetupInfo.DirX - battleSceneFaciliteActorSetupInfo.X, 0f, battleSceneFaciliteActorSetupInfo.DirY - battleSceneFaciliteActorSetupInfo.Y);
			}
			else
			{
				ConfActorPose confActorPose = battleInstance._0024eYC().AttackTeamFormationGrids.Find((ConfActorPose confActorPose2) => confActorPose2.X == actorInfo.RawLocation.m_x && confActorPose2.Y == actorInfo.RawLocation.m_y);
				if (confActorPose == null)
				{
					confActorPose = battleInstance._0024eYC().DefendTeamFormationGrids.Find((ConfActorPose confActorPose2) => confActorPose2.X == actorInfo.RawLocation.m_x && confActorPose2.Y == actorInfo.RawLocation.m_y);
				}
				if (confActorPose != null)
				{
					vector = new Vector3(confActorPose.DirX - confActorPose.X, 0f, confActorPose.DirY - confActorPose.Y);
				}
			}
		}
		_1.UpdateActorPhysicalDir(vector, 0, _1: true);
	}
}
