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

	public static BattleSceneActorManager CreateBattleSceneManager(GameObject p1)
	{
		if (Instance == null)
		{
			Instance = new BattleSceneActorManager(p1);
		}
		return Instance;
	}

	private BattleSceneActorManager(GameObject p1)
	{
		SceneActorParent = p1.transform;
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
		Singleton<EventManager>.Instance._0024Xob<int, int, int>(EventID.SceneAttachActorBuf, EventOnAttachBuff);
		Singleton<EventManager>.Instance._0024xob<int, int>(EventID.SceneUpdateActorBufLevel, EventOnUpdateActorBufLevel);
		Singleton<EventManager>.Instance._0024Xob<int, int, int>(EventID.SceneDetachActorBuf, EventOnDetachBuff);
		Singleton<EventManager>.Instance._0024Wob<int>(EventID.Quality_Change, EventOnQualityChange);
		Singleton<EventManager>.Instance._0024Wob<bool>(EventID.BattleSceneFogOfWarUpdate, EventOnBattleSceneFogOfWarUpdate);
		Singleton<EventManager>.Instance._0024Wob<BattleActorInfo>(EventID.BattleFocusActor, EventOnFocusActor);
		Singleton<EventManager>.Instance._0024xob<int, List<int>>(EventID.SceneActorBufDisableByNoSensation, EventOnBufDisabledByNoSensation);
	}

	private void UnRegisterEvent()
	{
		Singleton<EventManager>.Instance._0024aOb<int, int, int>(EventID.SceneAttachActorBuf, EventOnAttachBuff);
		Singleton<EventManager>.Instance._0024Zob<int, int>(EventID.SceneUpdateActorBufLevel, EventOnUpdateActorBufLevel);
		Singleton<EventManager>.Instance._0024aOb<int, int, int>(EventID.SceneDetachActorBuf, EventOnDetachBuff);
		Singleton<EventManager>.Instance._0024zob<int>(EventID.Quality_Change, EventOnQualityChange);
		Singleton<EventManager>.Instance._0024zob<bool>(EventID.BattleSceneFogOfWarUpdate, EventOnBattleSceneFogOfWarUpdate);
		Singleton<EventManager>.Instance._0024Zob<int, List<int>>(EventID.SceneActorBufDisableByNoSensation, EventOnBufDisabledByNoSensation);
	}

	public void Initialize(BattleBase p1, BattleCamp p2 = BattleCamp.Invalid)
	{
		List<BattleTeamBase> list = p1._0024kVC();
		List<BattleActorInfo> list2 = new List<BattleActorInfo>();
		foreach (BattleTeamBase item in list)
		{
			if (item._0024ciA() == p2)
			{
				continue;
			}
			foreach (BattleActorBase item2 in item._0024yHA(p1: true))
			{
				int p3 = item2._0024wgC();
				BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(p3);
				if (actor != null)
				{
					list2.Add(actor);
				}
			}
		}
		InitBattleSceneActor(list2);
	}

	public void InitializeBattleSceneActorWithBattleCamp(BattleBase p1, BattleCamp p2)
	{
		List<BattleTeamBase> list = p1._0024kVC();
		List<BattleActorInfo> list2 = new List<BattleActorInfo>();
		foreach (BattleTeamBase item in list)
		{
			if (item._0024ciA() != p2)
			{
				continue;
			}
			foreach (BattleActorBase item2 in item._0024yHA(p1: true))
			{
				int p3 = item2._0024wgC();
				BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(p3);
				if (actor != null)
				{
					list2.Add(actor);
				}
			}
		}
		InitBattleSceneActor(list2);
	}

	private void InitBattleSceneActor(List<BattleActorInfo> p1)
	{
		foreach (BattleActorInfo item in p1)
		{
			int characterId = item.CharacterId;
			int p2 = item.BattleActor._0024NjC();
			int characterShowId = item.CharacterShowId;
			LoaderCombatCharacter p3 = new LoaderCombatCharacter(characterId, p2, characterShowId);
			Singleton<LoaderManager>.Instance.AddLoader(p3);
			SceneActorBase sceneActorBase = AddSceneActor(item, item._0024Fub() == SceneActorType.Character);
			sceneActorBase.SetActorPosition(item.Location, p2: true);
			UpdateSceneActorPhysicalDir(sceneActorBase);
		}
		Singleton<LoaderManager>.Instance.StartLoad(null);
	}

	public SceneActorBase GetSceneActorByType(int p1, ActorType p2)
	{
		foreach (SceneActorBase value in m_sceneActors.Values)
		{
			if (value.ActorId == p1 && value.ActorType == p2)
			{
				return value;
			}
		}
		return null;
	}

	public SceneActorBase GetSceneActor(int p1)
	{
		SceneActorBase value = null;
		m_sceneActors.TryGetValue(p1, out value);
		return value;
	}

	public T GetSceneActor<T>(int p1) where T : SceneActorBase
	{
		foreach (SceneActorBase value in m_sceneActors.Values)
		{
			if (value.ActorId == p1)
			{
				return value as T;
			}
		}
		return null;
	}

	public SceneActorBase GetSceneActor(Grid2D p1, ActorType p2, bool p3 = true)
	{
		if (Singleton<BattleManager>.HasInstance && Singleton<BattleManager>.Instance.curBattle != null)
		{
			BattleGrid battleGrid = Singleton<BattleManager>.Instance.curBattle._0024SWA(p1);
			if (battleGrid != null && battleGrid._0024kH())
			{
				battleGrid = battleGrid._0024KH();
				p1 = battleGrid._0024DH();
			}
		}
		foreach (KeyValuePair<int, SceneActorBase> sceneActor in m_sceneActors)
		{
			BattleSceneFacilitie battleSceneFacilitie = sceneActor.Value as BattleSceneFacilitie;
			if ((!(battleSceneFacilitie != null) || !battleSceneFacilitie.IsPendingSummon) && sceneActor.Value.ActorType == p2 && Grid2D._0024hFb(p3 ? sceneActor.Value.BattleActorInfo.RawLocation : sceneActor.Value.BattleActorInfo.Location, p1))
			{
				return sceneActor.Value;
			}
		}
		return null;
	}

	public void GetSceneActors(Grid2D p1, ActorType p2, List<SceneActorBase> p3)
	{
		p3.Clear();
		foreach (KeyValuePair<int, SceneActorBase> sceneActor in m_sceneActors)
		{
			SceneActorBase value = sceneActor.Value;
			BattleSceneFacilitie battleSceneFacilitie = value as BattleSceneFacilitie;
			if ((!(battleSceneFacilitie != null) || !battleSceneFacilitie.IsPendingSummon) && Grid2D._0024hFb(value.BattleActorInfo.RawLocation, p1) && value.ActorType == p2)
			{
				p3.Add(value);
			}
		}
	}

	public List<SceneActorBase> GetSceneActors(ActorType p1)
	{
		List<SceneActorBase> list = new List<SceneActorBase>();
		foreach (KeyValuePair<int, SceneActorBase> sceneActor in m_sceneActors)
		{
			if (sceneActor.Value.ActorType == p1)
			{
				list.Add(sceneActor.Value);
			}
		}
		return list;
	}

	public SceneActorBase GetSceneActorNearGrid(Grid2D p1)
	{
		SceneActorBase p2 = null;
		if (!TryGetSceneActor(p1.m_x + 1, p1.m_y, out p2) && !TryGetSceneActor(p1.m_x - 1, p1.m_y, out p2) && !TryGetSceneActor(p1.m_x, p1.m_y + 1, out p2) && !TryGetSceneActor(p1.m_x, p1.m_y - 1, out p2) && !TryGetSceneActor(p1.m_x + 1, p1.m_y - 1, out p2) && !TryGetSceneActor(p1.m_x + 1, p1.m_y + 1, out p2) && !TryGetSceneActor(p1.m_x - 1, p1.m_y - 1, out p2))
		{
			TryGetSceneActor(p1.m_x - 1, p1.m_y + 1, out p2);
		}
		return p2;
	}

	private bool TryGetSceneActor(int p1, int p2, out SceneActorBase p3)
	{
		p3 = GetSceneActor(new Grid2D(p1, p2), ActorType.Actor);
		return p3 != null;
	}

	public void ShowOrHideSceneActors(bool p1, List<int> p2, bool p3 = false)
	{
		if (p2 == null)
		{
			return;
		}
		foreach (int item in p2)
		{
			SceneActorBase sceneActor = GetSceneActor(item);
			if (sceneActor != null)
			{
				sceneActor.ShowOrHideActor(p1, p3);
			}
		}
	}

	public void ShowBattleSceneActorExcept(IList<int> p1, bool p2 = false)
	{
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, SceneActorBase> sceneActor in m_sceneActors)
		{
			if (p1 == null || !p1.Contains(sceneActor.Value.ActorId))
			{
				list.Add(sceneActor.Key);
			}
		}
		ShowOrHideSceneActors(p1: true, list, p2);
	}

	public void HideBattleSceneActorExcept(IList<int> p1, bool p2 = false)
	{
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, SceneActorBase> sceneActor in m_sceneActors)
		{
			if (p1 == null || !p1.Contains(sceneActor.Value.ActorId))
			{
				list.Add(sceneActor.Key);
			}
		}
		ShowOrHideSceneActors(p1: false, list, p2);
	}

	public void SetBattleSceneActorGrayStateExcept(IList<int> p1, bool p2)
	{
		foreach (KeyValuePair<int, SceneActorBase> sceneActor in m_sceneActors)
		{
			if (!(sceneActor.Value == null) && (p1 == null || !p1.Contains(sceneActor.Value.ActorId)))
			{
				if (sceneActor.Value == null)
				{
					break;
				}
				sceneActor.Value.SceneActorMaterialHandle.IsGray = p2;
			}
		}
	}

	public SceneActorBase AddSceneActor(BattleActorInfo p1, bool p2 = true, bool p3 = true)
	{
		if (m_sceneActors.ContainsKey(p1.ActorId))
		{
			return m_sceneActors.get_Item(p1.ActorId);
		}
		GameObject gameObject = SpawnSceneActor(p1.CharacterShowId);
		if (gameObject == null)
		{
			gameObject = SceneActorUtility.CreateBattleSceneActorObject(p1.CharacterId, p1.CharacterShowId, SceneActorParent).gameObject;
		}
		SceneActorBase sceneActorBase = CreateBattleActor(gameObject.transform, p1);
		m_sceneActors.Add(p1.ActorId, sceneActorBase);
		sceneActorBase.Initialize(p1, p3);
		if (sceneActorBase.AnimCtrl != null && sceneActorBase.AnimCtrl.HasParam("RandomCycleOffset"))
		{
			sceneActorBase.AnimCtrl.SetParam("RandomCycleOffset", Random.Range(0f, 1f));
		}
		if (p2)
		{
			Singleton<EventManager>.Instance._0024BOb(EventID.AddSceneActorBlood, p1.ActorId);
		}
		if (BattleSceneTask.Instance != null)
		{
			BattleSceneTask.Instance.NewCharacterManager.AddActor(p1.ActorId, sceneActorBase);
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

	public void RemoveSceneActor(int p1)
	{
		if (m_sceneActors.TryGetValue(p1, out var value))
		{
			m_sceneActors.Remove(p1);
			TryRemovePredictEffectByActor(p1);
			Singleton<EventManager>.Instance._0024BOb(EventID.RemoveSceneActorBlood, p1);
			int iD = value.CharacterShowInfo.ID;
			value.UnInitialize();
			DeSpawnSceneActor(iD, value.gameObject);
			if (BattleSceneTask.Instance != null)
			{
				BattleSceneTask.Instance.NewCharacterManager.RemoveActor(p1);
			}
		}
	}

	private bool ExistOtherSameShowId(SceneActorBase p1)
	{
		int iD = p1.CharacterShowInfo.ID;
		foreach (SceneActorBase value in m_sceneActors.Values)
		{
			if (value.ActorId != p1.ActorId && value.CharacterShowInfo.ID == iD)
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

	public void SetActorsBattlePosition(BattleSceneActor p1, BattleSceneActor p2)
	{
		Vector3 position = p1.transform.position;
		position.y = 0f;
		p1.transform.position = position;
		Vector3 position2 = p2.transform.position;
		position2.y = 0f;
		p2.transform.position = position2;
		p2.UpdateActorPhysicalDir(position - position2);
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

	public void RevertAllActorActionState(BattleCamp p1)
	{
		foreach (KeyValuePair<int, SceneActorBase> sceneActor in m_sceneActors)
		{
			SceneActorBase value = sceneActor.Value;
			value.SceneActorMaterialHandle.IsActionEnd = false;
			if (p1 != BattleCamp.Invalid && value.BattleActorInfo != null)
			{
				BattleActorChar battleActor = value.BattleActorInfo.BattleActor;
				if (battleActor != null && battleActor._0024cGC()._0024ciA() == p1 && !battleActor._0024dGC())
				{
					value.SceneActorMaterialHandle.IsActionEnd = true;
				}
			}
		}
	}

	public void AppendToDeathList(DeadActorEffectData p1)
	{
		if (!m_executeDeadActorList.Contains(p1))
		{
			m_executeDeadActorList.Add(p1);
		}
	}

	public bool ExecuteDeadList(bool p1, out float p2)
	{
		p2 = 0f;
		if (m_executeDeadActorList.Count > 0)
		{
			for (int num = m_executeDeadActorList.Count - 1; num >= 0; num--)
			{
				if (GetSceneActor(m_executeDeadActorList.get_Item(num).DeadActorId) != null)
				{
					float b = RemoveDeadActor(m_executeDeadActorList.get_Item(num), p1);
					p2 = Mathf.Max(p2, b);
					m_executeDeadActorList.RemoveAt(num);
				}
				else
				{
					m_executeDeadActorList.RemoveAt(num);
				}
			}
			Singleton<EventManager>.Instance._0024bOb(EventID.BattleSceneActorDead);
			return true;
		}
		return false;
	}

	public void ClearDeadList(bool p1 = true)
	{
		m_executeDeadActorList.Clear();
		if (p1)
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
				sceneActor.AnimCtrl.SetParam("Move", p2: false);
			}
		}
	}

	public void ShowOrHideAllSceneBlood(bool p1)
	{
		foreach (SceneActorBase sceneActor in GetSceneActors(ActorType.Actor))
		{
			Singleton<EventManager>.Instance._0024BOb(p1 ? EventID.ShowSceneActorBlood : EventID.HideSceneActorBlood, sceneActor.ActorId);
		}
	}

	public void AttachToSceneActorRoot(SceneActorBase p1)
	{
		if (!(p1 == null))
		{
			p1.transform.SetParent(SceneActorParent);
		}
	}

	public void UpdateSceneActorInFogState(int p1)
	{
		if (!Singleton<BattleManager>.HasInstance || !Singleton<BattleManager>.Instance.curBattle._0024led() || !m_sceneActors.TryGetValue(p1, out var value))
		{
			return;
		}
		bool flag = true;
		List<Grid2D> visualFieldGridList = Singleton<BattleSceneManager>.Instance.GetVisualFieldGridList();
		if (visualFieldGridList != null && visualFieldGridList.Count > 0)
		{
			foreach (Grid2D item in visualFieldGridList)
			{
				if (Grid2D._0024hFb(item, value.BattleActorInfo.RawLocation))
				{
					flag = false;
					break;
				}
			}
		}
		value.BattleActorInfo._0024gUb(!flag);
		value.SceneActorMaterialHandle.InFogState = (flag ? SceneActorMaterialHandle.FogState.ImmediatelyInFog : SceneActorMaterialHandle.FogState.ImmediatelyOutFog);
	}

	public void UpdateOtherActorPhysicsHeight(Grid2D p1)
	{
		SceneActorBase sceneActor = GetSceneActor(p1, ActorType.Actor);
		if (!(sceneActor == null))
		{
			sceneActor.AdjustActorPhysicsHeight();
		}
	}

	public void ClearUnusedActorResLowMemory()
	{
		if (DeviceInfoRatingHelper._0024sob())
		{
			Debug.Log("低内存时 角色死亡后卸载无用资源");
			ClearUnusedActorPool();
			Singleton<AnimClipLoader>.Instance.ReleaseUnusedClips();
		}
	}

	private float RemoveDeadActor(DeadActorEffectData p1, bool p2)
	{
		int actorId = p1.DeadActorId;
		SceneActorBase sceneActor = GetSceneActor(actorId);
		if (sceneActor == null)
		{
			return 0f;
		}
		BattleSceneActorOverride battleSceneActorOverride = sceneActor as BattleSceneActorOverride;
		if (p2)
		{
			sceneActor.IsDead = true;
			if (battleSceneActorOverride != null)
			{
				battleSceneActorOverride.PlayDeadPerformance(p1: true, null);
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
			battleSceneActorOverride.PlayDeadPerformance(p1: false, () =>
			{
				RemoveSceneActor(actorId);
				BattleActorInfoManager.Instance.RemoveBattleActorInfo(actorId);
				SetDeadActorDelayRemoveTimerId(actorId, -1);
			});
		}
		else
		{
			PlayActorKilledEffect(p1);
		}
		return BattlePipelineTimeSetting.Instance.m_waitTimeSceneDeadOver;
	}

	private void PlayActorKilledEffect(DeadActorEffectData p1)
	{
		int actorId = p1.DeadActorId;
		float num = 0f;
		float num2 = 0f;
		float killEfxPlayDuration = -1f;
		int SceneActorDeadEffectId = 0;
		if (p1.KillEffectId == 0)
		{
			num = BattlePipelineTimeSetting.Instance.m_waitTimeBeforeSceneDeadEffect;
			num2 = BattlePipelineTimeSetting.Instance.m_waitTimeBeforeSceneDeadActorRemove;
			SceneActorDeadEffectId = 10000007;
		}
		else
		{
			ConfigDataCharacterKillEffectInfo configDataCharacterKillEffectInfo = ConfigDataLoader.Instance.GetConfigDataCharacterKillEffectInfo(p1.KillEffectId);
			if (configDataCharacterKillEffectInfo == null)
			{
				Debug.LogError($"killEffectInfo 为空 KillEffectId:{p1.KillEffectId}");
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
			int p2 = Singleton<TimerManager>.Instance.Start(num, () =>
			{
				PlayKillEfx(SceneActorDeadEffectId, actorId, killEfxPlayDuration);
				SetDeadActorDelayEfxTimerId(actorId, -1);
			});
			SetDeadActorDelayEfxTimerId(actorId, p2);
		}
		else
		{
			PlayKillEfx(SceneActorDeadEffectId, actorId, killEfxPlayDuration);
		}
		int p3 = Singleton<TimerManager>.Instance.Start(num2, () =>
		{
			RemoveSceneActor(actorId);
			BattleActorInfoManager.Instance.RemoveBattleActorInfo(actorId);
			SetDeadActorDelayRemoveTimerId(actorId, -1);
		});
		SetDeadActorDelayRemoveTimerId(actorId, p3);
	}

	private void PlayKillEfx(int p1, int p2, float p3)
	{
		long p4 = Singleton<BattleSceneEffectManager>.Instance.PlayEfx(new EfxOptions
		{
			EfxId = p1,
			ActorId = p2,
			Offset = Vector3.zero,
			AddActorContainer = true
		});
		if (!(p3 < 0f) && (bool)Singleton<BattleSceneEffectManager>.Instance.GetEffect(p4))
		{
			int p5 = Singleton<TimerManager>.Instance.Start(p3, () =>
			{
				SetDeadActorEfxPlayEndTimerId(p2, -1);
			});
			SetDeadActorEfxPlayEndTimerId(p2, p5);
		}
	}

	private void SetDeadActorDelayEfxTimerId(int p1, int p2)
	{
		int num = -1;
		for (int i = 0; i < m_deadActorInfoList.Count; i++)
		{
			if (m_deadActorInfoList.get_Item(i).actorId == p1)
			{
				num = i;
				break;
			}
		}
		if (num >= 0)
		{
			DeadActorInfo value = m_deadActorInfoList.get_Item(num);
			value.efxDelayTimerId = p2;
			m_deadActorInfoList.set_Item(num, value);
			if (value.IsEmpty())
			{
				m_deadActorInfoList.RemoveAt(num);
			}
		}
		else if (p2 >= 0)
		{
			DeadActorInfo item = new DeadActorInfo
			{
				actorId = p1,
				removeDelayTimerId = -1,
				efxPlayEndTimerId = -1,
				efxDelayTimerId = p2
			};
			m_deadActorInfoList.Add(item);
		}
	}

	private void SetDeadActorDelayRemoveTimerId(int p1, int p2)
	{
		int num = -1;
		for (int i = 0; i < m_deadActorInfoList.Count; i++)
		{
			if (m_deadActorInfoList.get_Item(i).actorId == p1)
			{
				num = i;
				break;
			}
		}
		if (num >= 0)
		{
			DeadActorInfo value = m_deadActorInfoList.get_Item(num);
			value.removeDelayTimerId = p2;
			m_deadActorInfoList.set_Item(num, value);
			if (value.IsEmpty())
			{
				m_deadActorInfoList.RemoveAt(num);
			}
		}
		else if (p2 >= 0)
		{
			DeadActorInfo item = new DeadActorInfo
			{
				actorId = p1,
				efxDelayTimerId = -1,
				efxPlayEndTimerId = -1,
				removeDelayTimerId = p2
			};
			m_deadActorInfoList.Add(item);
		}
	}

	private void SetDeadActorEfxPlayEndTimerId(int p1, int p2)
	{
		int num = -1;
		for (int i = 0; i < m_deadActorInfoList.Count; i++)
		{
			if (m_deadActorInfoList.get_Item(i).actorId == p1)
			{
				num = i;
				break;
			}
		}
		if (num >= 0)
		{
			DeadActorInfo value = m_deadActorInfoList.get_Item(num);
			value.efxPlayEndTimerId = p2;
			m_deadActorInfoList.set_Item(num, value);
			if (value.IsEmpty())
			{
				m_deadActorInfoList.RemoveAt(num);
			}
		}
		else if (p2 >= 0)
		{
			DeadActorInfo item = new DeadActorInfo
			{
				actorId = p1,
				efxDelayTimerId = -1,
				removeDelayTimerId = -1,
				efxPlayEndTimerId = p2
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

	private SceneActorBase CreateBattleActor(Transform p1, BattleActorInfo p2)
	{
		SceneActorType sceneActorType = p2._0024Fub();
		SceneActorBase sceneActorBase = null;
		switch (sceneActorType)
		{
		case SceneActorType.Facility:
			return p1.gameObject.GetOrAddComponent<BattleSceneFacilitie>();
		case SceneActorType.GroundBuff:
			return p1.gameObject.GetOrAddComponent<BattleSceneGBuf>();
		case SceneActorType.Character:
			if (p1.GetComponent<BattleSceneActorOverrideConfig>() != null)
			{
				return p1.gameObject.GetOrAddComponent<BattleSceneActorOverride>();
			}
			if (p1.GetComponent<BattleSceneActorMultiFormConfig>() != null)
			{
				return p1.gameObject.GetOrAddComponent<BattleSceneActorMultiForm>();
			}
			return p1.gameObject.GetOrAddComponent<BattleSceneActor>();
		case SceneActorType.FaBaoActor:
			return p1.gameObject.GetOrAddComponent<BattleSceneFaBaoActor>();
		default:
			return p1.gameObject.GetOrAddComponent<BattleSceneActor>();
		}
	}

	private void EventOnAttachBuff(int p1, int p2, int p3)
	{
		SceneActorBase sceneActor = GetSceneActor(p1);
		if (sceneActor != null)
		{
			sceneActor.AttachBuf(p2, p3);
		}
		else
		{
			Debug.LogError("[Buff] 删除buff的角色不存在 id: " + p1);
		}
	}

	private void EventOnDetachBuff(int p1, int p2, int p3)
	{
		SceneActorBase sceneActor = GetSceneActor(p1);
		if (sceneActor != null)
		{
			sceneActor.DetachBuf(p2, p3);
		}
		else
		{
			Debug.LogError("[Buff] 删除buff的角色不存在 id: " + p1);
		}
	}

	private void EventOnBufDisabledByNoSensation(int p1, List<int> p2)
	{
		BattleSceneActor battleSceneActor = GetSceneActor(p1) as BattleSceneActor;
		if (battleSceneActor != null)
		{
			battleSceneActor.TryUpdateBuffLoopEffect(p2);
		}
		else
		{
			Debug.Log("[Buff] BufDisabledByNoSensation角色不存在 id: " + p1);
		}
	}

	private void EventOnUpdateActorBufLevel(int p1, int p2)
	{
		SceneActorBase sceneActor = GetSceneActor(p1);
		if (sceneActor != null)
		{
			sceneActor.UpdateActorBufLevel(p2);
		}
		else
		{
			Debug.LogError("[Buff] 刷新buff的角色不存在 id: " + p1);
		}
	}

	private void TryRemovePredictEffectByActor(int p1)
	{
		Singleton<BattlePredictManager>.Instance.RemovePredictEffectByActor(p1);
	}

	private void EventOnQualityChange(int p1)
	{
		switch ((QualityManager.EQuality)p1)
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
		if (DeviceInfoRatingHelper._0024sob())
		{
			m_poolMinSize = 14;
			m_poolMaxSize = 18;
		}
		m_poolMinSize = 14;
		m_poolMaxSize = 18;
	}

	private void EventOnBattleSceneFogOfWarUpdate(bool p1)
	{
		foreach (KeyValuePair<int, SceneActorBase> sceneActor in m_sceneActors)
		{
			if (sceneActor.Value.BattleActorInfo.IsVisible)
			{
				sceneActor.Value.SceneActorMaterialHandle.InFogState = (p1 ? SceneActorMaterialHandle.FogState.ImmediatelyOutFog : SceneActorMaterialHandle.FogState.GraduallyOutFog);
			}
			else
			{
				sceneActor.Value.SceneActorMaterialHandle.InFogState = (p1 ? SceneActorMaterialHandle.FogState.ImmediatelyInFog : SceneActorMaterialHandle.FogState.GraduallyInFog);
			}
		}
	}

	private void EventOnFocusActor(BattleActorInfo p1)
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
				BattlePoZhanHelper.UpdatePoZhanEffect(battleSceneActor, p1);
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
		Singleton<ClassPoolManager>.Instance.Release(list, p2: true);
	}

	private GameObject SpawnSceneActor(int p1)
	{
		bool characterPoolItem = GetCharacterPoolItem(p1, out var p2);
		GameObject prefab = p2.GetPrefab();
		if (prefab != null)
		{
			prefab.SetParent(SceneActorParent.gameObject);
			prefab.SetActiveSafely(p2: true);
		}
		if (characterPoolItem)
		{
			TryDeleteCharacterPool();
		}
		return prefab;
	}

	private void DeSpawnSceneActor(int p1, GameObject p2)
	{
		p2.SetParent(SceneActorPoolParent);
		p2.SetActiveSafely(p2: false);
		GetCharacterPoolItem(p1, out var p3);
		p3.AddPrefab(p2);
	}

	private bool GetCharacterPoolItem(int p1, out CharacterPoolItem p2)
	{
		bool result = false;
		p2 = null;
		foreach (CharacterPoolItem item in m_sceneActorPool)
		{
			if (item.CharacterShowId == p1)
			{
				p2 = item;
				break;
			}
		}
		if (p2 == null)
		{
			p2 = new CharacterPoolItem(p1);
			m_sceneActorPool.Add(p2);
			result = true;
		}
		if (m_sceneActorPool.Count > 1)
		{
			m_sceneActorPool.Remove(p2);
			m_sceneActorPool.Add(p2);
		}
		return result;
	}

	public void TryDeleteCharacterPool()
	{
		if (!Singleton<BattleWithdrawManager>.Instance.IsInWithDrawChangeTurn || DeviceInfoRatingHelper._0024sob())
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
						ResourceManager.Instance.UnloadBundleByAsset(item, p2: true);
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

	private bool IsUnusedPoolItem(int p1)
	{
		bool result = true;
		foreach (KeyValuePair<int, SceneActorBase> sceneActor in m_sceneActors)
		{
			if (sceneActor.Value.CharacterShowInfo.ID == p1)
			{
				result = false;
				break;
			}
		}
		return result;
	}

	private void UpdateSceneActorPhysicalDir(SceneActorBase p1)
	{
		if (p1 == null)
		{
			return;
		}
		BattleBase battleInstance = Singleton<BattleManager>.Instance.curBattleState.battleInstance;
		if (battleInstance == null)
		{
			return;
		}
		BattleActorInfo actorInfo = p1.BattleActorInfo;
		if (actorInfo == null)
		{
			return;
		}
		int actorId = p1.ActorId;
		Vector3 vector = Vector3.forward;
		RepeatedField<BattleSceneActorSetupInfo> charActorSetups = battleInstance._0024ied().CharActorSetups;
		RepeatedField<BattleSceneFaciliteActorSetupInfo> faciliteActorSetups = battleInstance._0024ied().FaciliteActorSetups;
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
				ConfActorPose confActorPose = battleInstance._0024ied().AttackTeamFormationGrids.Find((ConfActorPose confActorPose2) => confActorPose2.X == actorInfo.RawLocation.m_x && confActorPose2.Y == actorInfo.RawLocation.m_y);
				if (confActorPose == null)
				{
					confActorPose = battleInstance._0024ied().DefendTeamFormationGrids.Find((ConfActorPose confActorPose2) => confActorPose2.X == actorInfo.RawLocation.m_x && confActorPose2.Y == actorInfo.RawLocation.m_y);
				}
				if (confActorPose != null)
				{
					vector = new Vector3(confActorPose.DirX - confActorPose.X, 0f, confActorPose.DirY - confActorPose.Y);
				}
			}
		}
		if (vector == Vector3.zero)
		{
			vector = Vector3.forward;
		}
		p1.UpdateActorPhysicalDir(vector, 0, p3: true);
	}
}
