using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.UI;
using BlackJack.ProjectU.Utility;
using BlackJack.Utils;
using EZ_Pooling;
using Google.Protobuf.Collections;
using UnityEngine;

namespace BlackJack.ProjectU.Battle;

public class BattleAutoCastSkillManager : Singleton<BattleAutoCastSkillManager>
{
	private enum State
	{
		Stop,
		Running,
		Pause
	}

	private int m_curSkillIndex;

	private List<int> m_curSkillIds;

	private BattleActorInfo m_curActorInfo;

	private BattleActorInfo m_hitterActorInfo;

	private BattleActorInfo m_friendActorInfo;

	private SceneActorBase m_friendActor;

	private Grid2D m_friendGrid;

	private Vector3 m_friendWorldPos;

	private List<IStaticActor> m_allStaticActors;

	private List<IFaBaoActor> m_allFaBaoActors;

	private int m_curActorIndex;

	private State m_state;

	private Grid2D m_fixedGrid2D = new Grid2D(7, 14);

	private Grid2D m_emptyGrid2D = new Grid2D(1, 1);

	private StringBuilder m_stringBuilder = new StringBuilder();

	private string m_logTitle = "[AutoCastSkill]";

	private TinyCorutineHelper m_coroutine = new TinyCorutineHelper();

	private Dictionary<int, int> m_angerSkillDict = new Dictionary<int, int>();

	protected override void Init()
	{
		base.Init();
		Debug.DisableLog(_1: true);
		if (Singleton<EZ_PoolManager>.HasInstance)
		{
			Singleton<EZ_PoolManager>.Instance.autoAddMissingPrefabPool = false;
			Singleton<EZ_PoolManager>.Instance.usePoolManager = false;
		}
		m_curSkillIds = new List<int>();
		List<SceneActorBase> sceneActors = BattleSceneActorManager.Instance.GetSceneActors(ActorType.Actor);
		SceneActorBase sceneActorBase = sceneActors.Find((SceneActorBase sceneActorBase2) => sceneActorBase2.BattleActorInfo != null && sceneActorBase2.BattleActorInfo.TeamType != BattleTeamType.TeamA);
		m_friendActor = sceneActors.Find((SceneActorBase sceneActorBase2) => sceneActorBase2.BattleActorInfo != null && sceneActorBase2.BattleActorInfo.CharacterId == 199999999);
		m_friendActorInfo = m_friendActor.BattleActorInfo;
		m_friendWorldPos = m_friendActor.transform.position;
		m_hitterActorInfo = sceneActorBase.BattleActorInfo;
		m_friendGrid = m_friendActorInfo.RawLocation;
		foreach (KeyValuePair<int, ConfigDataSkillAngerSlotInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSkillAngerSlotInfo())
		{
			RepeatedField<int> angerSkillIds = item.Value.AngerSkillIds;
			if (!angerSkillIds.IsNullOrEmpty() && !m_angerSkillDict.ContainsKey(angerSkillIds.First()))
			{
				m_angerSkillDict.set_Item(angerSkillIds.First(), angerSkillIds.Last());
			}
		}
	}

	protected override void UnInit()
	{
		base.UnInit();
		m_coroutine.CancelAll();
		Debug.DisableLog(_1: false);
		if (Singleton<EZ_PoolManager>.HasInstance)
		{
			Singleton<EZ_PoolManager>.Instance.autoAddMissingPrefabPool = true;
			Singleton<EZ_PoolManager>.Instance.usePoolManager = true;
		}
	}

	public void Begin(List<IStaticActor> _1, List<IFaBaoActor> _1)
	{
		if (Singleton<BattleManager>.Instance.curBattleStateType != EBattleStateType.MainBattleScene)
		{
			TipWindowUITask.ShowTipWindow("点击上阵后再点击释放技能");
			return;
		}
		m_allStaticActors = _1;
		m_allFaBaoActors = _1;
		m_curSkillIndex = 0;
		m_curActorIndex = 0;
		m_state = State.Running;
		m_coroutine.StartCorutine(BeginImpl);
	}

	public void ChangeState(bool _1)
	{
		if (_1)
		{
			m_state = State.Pause;
		}
		else if (m_state != State.Running)
		{
			m_state = State.Running;
			Next();
		}
	}

	public void Next()
	{
		if (m_state == State.Running)
		{
			if (m_curActorInfo != null && m_curSkillIndex < m_curSkillIds.Count)
			{
				int deviceLimitMemory = GameManager.GetDeviceLimitMemory();
				Log(StrExt.Format("[skillMemory]|end|actor={0}|skill={1}|memory={2}", m_curActorInfo.CharacterId, m_curSkillIds.get_Item(m_curSkillIndex), deviceLimitMemory));
			}
			m_coroutine.StartCorutine(NextImpl);
		}
	}

	public void End()
	{
		Log("auto cast skill end");
		m_state = State.Stop;
	}

	public void Tick()
	{
		m_coroutine.Tick();
	}

	public bool IsStop()
	{
		return m_state == State.Stop;
	}

	public static bool IsInAutoPlaying()
	{
		if (!GMManager.Instance.IsOpen)
		{
			return false;
		}
		if (!Singleton<BattleAutoCastSkillManager>.HasInstance)
		{
			return false;
		}
		return Singleton<BattleAutoCastSkillManager>.Instance.m_state == State.Running;
	}

	private IEnumerator BeginImpl()
	{
		IEnumerator itar = UpdateCurrentActor();
		while (itar.MoveNext())
		{
			yield return null;
		}
		UpdateSkillInfo();
		yield return CastSkill();
	}

	private IEnumerator NextImpl()
	{
		m_curSkillIndex++;
		if (m_curSkillIndex >= m_curSkillIds.Count)
		{
			m_curActorIndex++;
			IEnumerator iter = UpdateCurrentActor();
			while (iter.MoveNext())
			{
				yield return null;
			}
			if (m_curActorInfo == null)
			{
				End();
				yield break;
			}
			UpdateSkillInfo();
			m_curSkillIndex = 0;
		}
		yield return CastSkill();
	}

	private IEnumerator UpdateCurrentActor()
	{
		int ;
		if (m_allFaBaoActors.Count > 0)
		{
			if (m_curActorIndex < m_allFaBaoActors.Count)
			{
				IFaBaoActor faBaoActor = m_allFaBaoActors.get_Item(m_curActorIndex);
				if (m_curActorInfo != null && m_curActorInfo.BattleActor is BattleActorFaBao battleActorFaBao)
				{
					GameStaticVar.playerContext.RemoveFaBaoActorInFormation(ControllerId.ControllerId_AttackPlayer0, battleActorFaBao._0024Hj(), out );
				}
				GameStaticVar.playerContext.SetFaBaoActorInFormation(ControllerId.ControllerId_AttackPlayer0, faBaoActor._0024WKd(), 1, out );
				m_curActorInfo = BattleActorInfoManager.Instance.GetFaBaoActorInfo(faBaoActor._0024vjC());
				yield break;
			}
			m_allFaBaoActors.Clear();
			m_curActorIndex = 0;
			m_curActorInfo = null;
		}
		if (m_curActorIndex >= m_allStaticActors.Count)
		{
			m_curActorInfo = null;
			yield break;
		}
		IStaticActor staticActor = m_allStaticActors.get_Item(m_curActorIndex);
		staticActor._0024nHd();
		staticActor._0024PCC(staticActor._0024rCC().ToList());
		if (m_curActorInfo != null)
		{
			GameStaticVar.playerContext.RemovePlayerActorInFormation(ControllerId.ControllerId_AttackPlayer0, m_curActorInfo.ActorId, out );
		}
		if (!GameStaticVar.playerContext.SetPlayerActorInFormation(ControllerId.ControllerId_AttackPlayer0, staticActor._0024oGD(), m_fixedGrid2D, out ))
		{
			LogError($"UpdateCurrentActor error curActorIndex = {m_curActorIndex}, charactorId = {staticActor._0024QeC()}");
		}
		SceneActorBase sceneActor = null;
		while (sceneActor == null)
		{
			sceneActor = BattleSceneActorManager.Instance.GetSceneActor(m_fixedGrid2D, ActorType.Actor);
			yield return null;
		}
		foreach (SceneActorBase sceneActor2 in BattleSceneActorManager.Instance.GetSceneActors(ActorType.GroundBuf))
		{
			BattleSceneActorManager.Instance.RemoveSceneActor(sceneActor2.ActorId);
		}
		m_curActorInfo = sceneActor.BattleActorInfo;
	}

	private void UpdateSkillInfo()
	{
		if (m_curActorInfo == null)
		{
			LogError("UpdateSkillInfo curActorInfo is null");
			return;
		}
		m_curSkillIds.Clear();
		ActorSkillNormalAttackBase normalSkill = m_curActorInfo.NormalSkill;
		if (normalSkill != null)
		{
			m_curSkillIds.Add(normalSkill._0024AoC());
		}
		List<SkillWrap> positiveSkills = m_curActorInfo.PositiveSkills;
		int count = positiveSkills.Count;
		for (int i = 0; i < count; i++)
		{
			int num = positiveSkills.get_Item(i).SkillId;
			if (m_angerSkillDict.ContainsKey(num))
			{
				num = m_angerSkillDict.get_Item(num);
			}
			if (ConfigDataLoader.Instance.IsHomologySkillParentId(num))
			{
				LogError($"isHomologySkillParent id={num}");
				foreach (int item in ConfigDataLoader.Instance.GetHomologySkillChildIdsByParentId(num))
				{
					m_curSkillIds.Add(item);
				}
			}
			else
			{
				m_curSkillIds.Add(num);
			}
		}
	}

	private IEnumerator CastSkill()
	{
		if (m_curActorInfo == null)
		{
			LogError("castSkill error actor is null");
			Next();
			yield break;
		}
		ResetDefaultData();
		IEnumerator releaseMemHandle = ReleaseMemory();
		while (releaseMemHandle.MoveNext())
		{
			yield return null;
		}
		int num = m_curSkillIds.get_Item(m_curSkillIndex);
		ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(num);
		if (configDataSkillInfo == null || configDataSkillInfo.SkillFuncType == SkillFuncType.SkillFuncType_Teleport)
		{
			int deviceLimitMemory = GameManager.GetDeviceLimitMemory();
			Log(StrExt.Format("[skillMemory]|begin|actor={0}|skill={1}|memory={2}", m_curActorInfo.CharacterId, num, deviceLimitMemory));
			Next();
			yield break;
		}
		Grid2D grid2D = m_hitterActorInfo.Location;
		if (configDataSkillInfo.GridSelectCond.ContainsForSkillTargetGridSelectCondType(SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_Friendly) || configDataSkillInfo.GridSelectCond.ContainsForSkillTargetGridSelectCondType(SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_FriendlyExceptSelf) || configDataSkillInfo.GridSelectCond.ContainsForSkillTargetGridSelectCondType(SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_FriendlyActionEnd) || configDataSkillInfo.GridSelectCond.ContainsForSkillTargetGridSelectCondType(SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_SameTeamType) || configDataSkillInfo.GridSelectCond.ContainsForSkillTargetGridSelectCondType(SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_SameTeamType) || configDataSkillInfo.GridSelectCond.ContainsForSkillTargetGridSelectCondType(SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_FriendlyExceptSelfAndNotFriendly))
		{
			grid2D = m_friendActorInfo.Location;
		}
		else if (configDataSkillInfo.GridSelectCond.ContainsForSkillTargetGridSelectCondType(SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_OpenSpace) || configDataSkillInfo.GridSelectCond.ContainsForSkillTargetGridSelectCondType(SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_OpenSpaceNearFriendly) || configDataSkillInfo.GridSelectCond.ContainsForSkillTargetGridSelectCondType(SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_OpenSpace3by3))
		{
			grid2D = m_emptyGrid2D;
		}
		int deviceLimitMemory2 = GameManager.GetDeviceLimitMemory();
		Log(StrExt.Format("[skillMemory]|begin|actor={0}|skill={1}|memory={2}", m_curActorInfo.CharacterId, num, deviceLimitMemory2));
		BattleActorChar battleActor = m_curActorInfo.BattleActor;
		if (battleActor._0024XCC(num) == null)
		{
			battleActor._0024EdC(num);
		}
		if (!m_curActorInfo._0024FTb(num, grid2D, m_emptyGrid2D, out var _))
		{
			LogError("has error; next");
			Next();
		}
	}

	private IEnumerator ReleaseMemory()
	{
		if (BattleSceneActorManager.Instance != null)
		{
			BattleSceneActorManager.Instance.ClearUnusedActorResLowMemory();
		}
		if (Singleton<BattleSceneEffectManager>.HasInstance)
		{
			Singleton<BattleSceneEffectManager>.Instance.RemoveAllEffect();
		}
		if (Singleton<BattlePredictManager>.HasInstance)
		{
			Singleton<BattlePredictManager>.Instance.Clear();
		}
		if (Singleton<LoaderManager>.HasInstance)
		{
			Singleton<LoaderManager>.Instance.Clear();
		}
		if (MonoSingleton<CharacterResourceManager>.HasInstance())
		{
			MonoSingleton<CharacterResourceManager>.Instance.RemoveAllCharacter();
		}
		if (Singleton<ClassPoolManager>.HasInstance)
		{
			Singleton<ClassPoolManager>.Instance.Clear();
		}
		if (Singleton<EZ_PoolManager>.HasInstance)
		{
			Singleton<EZ_PoolManager>.Instance.ClearUnusedPool();
		}
		if (MonoSingleton<TimelineManager>.HasInstance())
		{
			MonoSingleton<TimelineManager>.Instance.Clear();
		}
		AssetUtility.Clear();
		yield return null;
		MonoSingleton<CharacterPrefabPoolManager>.Instance.CleanUnusedPool();
		yield return null;
		ResourceManager.Instance.UnloadUnusedResourceAll();
		yield return null;
		ResourceManager.Instance.CleanUnusedAssetsCache();
		yield return null;
		ResourceManager.Instance.UnloadAllBundle("BattleAutoCastSkillManager");
		GC.Collect();
		AsyncOperation operation = Resources.UnloadUnusedAssets();
		while (!operation.isDone)
		{
			yield return null;
		}
		GC.Collect();
		Resources.UnloadUnusedAssets();
	}

	private void ResetDefaultData()
	{
		m_friendActor.transform.position = m_friendWorldPos;
		m_friendActorInfo._0024jtb(m_friendGrid);
		SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(m_emptyGrid2D, ActorType.Facilitie);
		if (sceneActor != null && sceneActor.BattleActorInfo != null && sceneActor.BattleActorInfo.BattleActor != null)
		{
			sceneActor.BattleActorInfo.BattleActor._0024SEC();
			RemoveSceneActor(sceneActor.ActorId);
		}
		sceneActor = BattleSceneActorManager.Instance.GetSceneActor(m_emptyGrid2D, ActorType.Actor);
		if (sceneActor != null && sceneActor.BattleActorInfo != null && sceneActor.BattleActorInfo.BattleActor != null && sceneActor.BattleActorInfo != m_curActorInfo && sceneActor.BattleActorInfo != m_friendActorInfo)
		{
			sceneActor.BattleActorInfo.BattleActor._0024SEC();
			RemoveSceneActor(sceneActor.ActorId);
		}
	}

	private void RemoveSceneActor(int _1)
	{
		GameStaticVar.playerContext.RemovePlayerActorInFormation(ControllerId.ControllerId_AttackPlayer0, _1, out var _);
		BattleSceneActorManager.Instance.RemoveSceneActor(_1);
		BattleActorInfoManager.Instance.RemoveBattleActorInfo(_1);
	}

	private void LogError(string _1)
	{
		Debug.DisableLog(_1: false);
		m_stringBuilder.Empty();
		m_stringBuilder.Append(m_logTitle).Append(_1);
		Debug.LogError(m_stringBuilder.ToString());
		Debug.DisableLog(_1: true);
	}

	private void Log(string _1)
	{
		Debug.DisableLog(_1: false);
		m_stringBuilder.Empty();
		m_stringBuilder.Append(m_logTitle).Append(_1);
		Debug.Log(m_stringBuilder.ToString());
		Debug.DisableLog(_1: true);
	}
}
