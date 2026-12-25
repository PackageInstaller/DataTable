using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using DG.Tweening;
using UnityEngine;

namespace BlackJack.ProjectU.Scene;

public class BattleSceneManager : Singleton<BattleSceneManager>
{
	private EclipseState m_eclipseState;

	public SceneRectEclipseEffect m_sceneRectEclipseEffect;

	private BattleSceneMoveLimitEfx m_moveLimitEfx = new BattleSceneMoveLimitEfx();

	private Tweener m_tweener;

	private List<byte> m_playingSceneOverlayTypeList = new List<byte>();

	private SceneType m_sceneType;

	public GameObject SceneEffectRoot
	{
		get
		{
			if (m_sceneType != SceneType.Battle)
			{
				return ArenaSceneTask.Instance.SceneEffectRoot;
			}
			return BattleSceneTask.Instance.SceneEffectRoot;
		}
	}

	public ConfigDataBattleMapInfo BattleMapInfo { get; protected set; }

	public ConfigDataBattleSceneInfo BattleSceneInfo { get; protected set; }

	public ConfigDataBattleSceneInfo PreBattleSceneInfo { get; private set; }

	public ConfigDataBattleSceneInfo PostBattleSceneInfo { get; private set; }

	public BattleSceneOverlay SceneOverlay
	{
		get
		{
			if (m_sceneType != SceneType.Battle)
			{
				return ArenaSceneTask.Instance.SceneOverlay;
			}
			return BattleSceneTask.Instance.SceneOverlay;
		}
	}

	public MapType CurrentMapType { get; private set; }

	public bool Valid => m_sceneType != SceneType.None;

	public bool Start(int p1, SceneType p2, Action p3 = null)
	{
		Debug.Log($"[BattleSceneManager] StartLoadBattleScene. ID = {p1}");
		switch (p2)
		{
		case SceneType.Battle:
			BattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(p1);
			BattleSceneTask.StartBattleSceneTask(p1, p3);
			m_sceneType = SceneType.Battle;
			break;
		case SceneType.Arena:
		case SceneType.SBSect:
		case SceneType.Guild:
			BattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(p1);
			ArenaSceneTask.StartArenaSceneTask(p1, p2, p3);
			m_sceneType = SceneType.Arena;
			break;
		default:
			return false;
		}
		BattleSceneEclipse.ClearEclipseShader();
		UpdateBattleMapInfo();
		PreBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(BattleSceneInfo.PreBattleSceneId);
		PostBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(BattleSceneInfo.PostBattleSceneId);
		Singleton<EventManager>.Instance._0024Wob<EBattleStateType>(EventID.BattleStateTypeChange, EventOnResumeSceneDefaultEclipse);
		Singleton<EventManager>.Instance._0024xob<GameObjectType, bool>(EventID.Timeline_GameObjectHide, EventOnTimelineGameObjectHide);
		Singleton<EventManager>.Instance._0024Wob<bool>(EventID.Battle_SetAllSceneObjActive, EventOnSetAllSceneObjActive);
		Singleton<EventManager>.Instance._0024wob(EventID.BattleWinConditionChange, EventOnBattleWinConditionChange);
		m_moveLimitEfx.Init(BattleSceneInfo);
		return true;
	}

	public void Stop()
	{
		BattleMapInfo = null;
		PreBattleSceneInfo = null;
		PostBattleSceneInfo = null;
		if (BattleSceneTask.Instance != null)
		{
			BattleSceneTask.Instance.Stop();
		}
		if (ArenaSceneTask.Instance != null)
		{
			ArenaSceneTask.Instance.Stop();
		}
		BattleSceneEclipse.ClearEclipseShader();
		BattleSceneOverlay.ClearSceneColorShader();
		Singleton<EventManager>.Instance._0024zob<EBattleStateType>(EventID.BattleStateTypeChange, EventOnResumeSceneDefaultEclipse);
		Singleton<EventManager>.Instance._0024Zob<GameObjectType, bool>(EventID.Timeline_GameObjectHide, EventOnTimelineGameObjectHide);
		Singleton<EventManager>.Instance._0024zob<bool>(EventID.Battle_SetAllSceneObjActive, EventOnSetAllSceneObjActive);
		Singleton<EventManager>.Instance._0024Yob(EventID.BattleWinConditionChange, EventOnBattleWinConditionChange);
		Singleton<BattleSceneManager>.DestroyInstance();
		m_moveLimitEfx.UnInit();
		m_sceneType = SceneType.None;
	}

	public void Reset()
	{
		m_moveLimitEfx.Reset();
		BattleSceneEclipse.ClearEclipseShader();
		BattleSceneOverlay.ClearSceneColorShader();
		if (m_sceneRectEclipseEffect != null)
		{
			m_sceneRectEclipseEffect.Clear();
		}
	}

	public void RestartBattle()
	{
		GetCurBattleSceneTask().ResetAllSceneObjs();
	}

	public void LoadBattleSceneObjects()
	{
		if (BattleSceneTask.Instance != null)
		{
			BattleSceneTask.Instance.LoadSceneObjs();
		}
	}

	public void ShowOrHideAllTreasureBox(bool p1)
	{
		if (m_sceneType == SceneType.Battle)
		{
			BattleSceneTask.Instance.ShowOrHideAllTreasureBox(p1);
		}
	}

	public void DestroyTreasureBox(int p1)
	{
		if (m_sceneType == SceneType.Battle)
		{
			BattleSceneTask.Instance.DestroyTreasureBox(p1);
		}
	}

	public void UpdateSceneEffectObject()
	{
		if (m_sceneType == SceneType.Battle)
		{
			BattleSceneTask.Instance.ReviveAllTreasureBox();
			BattleSceneTask.Instance.UpdateBattleWinConditionGrid();
		}
	}

	public void ToggleScene(MapType p1, bool p2 = false)
	{
		CurrentMapType = p1;
		if (m_sceneType == SceneType.Battle)
		{
			BattleSceneTask.Instance.ToggleScene(p1, p2);
			switch (p1)
			{
			case MapType.E_MAIN:
				if (!m_eclipseState.m_isCircle)
				{
					UpdateSceneEclipse(m_eclipseState);
				}
				ShowOrHideFogOfWar(p1: true);
				break;
			case MapType.E_BATTLE:
				if (!m_eclipseState.m_isCircle)
				{
					UpdateSceneEclipse(EclipseState.Default);
				}
				ShowOrHideFogOfWar(p1: false);
				break;
			}
		}
		else if (m_sceneType == SceneType.Arena)
		{
			ArenaSceneTask.Instance.ToggleScene(p1, p2);
		}
	}

	public void UpdateBattleSceneCamera(BattleBase p1, bool p2 = false)
	{
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = p1._0024ied();
		Grid2D p3 = ((BattleStaticVar.hostTeamCamp != BattleCamp.Defend) ? configDataBattleSceneInfo.GetAttackBattleCampCameraDefaultPos() : configDataBattleSceneInfo.GetDefendBattleCampCameraDefaultPos());
		Vector3 posFollowGrid2D = BattleMapInfo.GetPosFollowGrid2D(p3);
		UpdateBattleSceneCamera(posFollowGrid2D, p2);
	}

	public void UpdateBattleSceneCamera(Vector3 p1, bool p2 = false)
	{
		MonoSingleton<BattleSceneCameraManager>.Instance.SetCameraLookAtPos(p1, p2);
	}

	public void UpdateCombatSceneOffset(Vector3 p1, Vector3 p2, float p3)
	{
		if (m_sceneType == SceneType.Battle)
		{
			BattleSceneTask.Instance.UpdateCombatSceneOffset(p1, p2, p3);
		}
	}

	public Transform GetBattleSceneActorRootTransform()
	{
		Transform result = null;
		if (m_sceneType == SceneType.Battle)
		{
			result = BattleSceneTask.Instance.GetSceneActorRootTransform();
		}
		else if (m_sceneType == SceneType.Arena)
		{
			result = ArenaSceneTask.Instance.GetSceneActorRootTransform();
		}
		return result;
	}

	public MapSceneBase GetBattleSceneTask()
	{
		MapSceneBase result = null;
		if (m_sceneType == SceneType.Battle)
		{
			result = BattleSceneTask.Instance;
		}
		else if (m_sceneType == SceneType.Arena)
		{
			result = ArenaSceneTask.Instance;
		}
		return result;
	}

	public GameObject GetSceneObj(string p1)
	{
		if (m_sceneType == SceneType.Battle)
		{
			return BattleSceneTask.Instance.GetSceneObj(p1);
		}
		return null;
	}

	public CombatOverridePosition GetCombatOverridePosition()
	{
		if (m_sceneType == SceneType.Battle)
		{
			return BattleSceneTask.Instance.GetCombatOverridePosition();
		}
		return null;
	}

	public void EnableSceneOverlay(float p1, float p2, float p3, float p4)
	{
		if (!SceneOverlay.IsFadeIn)
		{
			if (m_tweener != null)
			{
				m_tweener.Kill();
			}
			SceneOverlay.mfIntensity = p1;
			SceneOverlay.mfInTime = p2;
			SceneOverlay.FadeIn();
			int m = 0;
			m_tweener = DOTween.To(() => m, (int num) =>
			{
				m = num;
			}, 1, p2 + p3).SetUpdate(UpdateType.Normal, isIndependentUpdate: true).OnComplete(() =>
			{
				SceneOverlay.mfOutTime = p4;
				SceneOverlay.FadeOut();
			});
		}
	}

	public void StartSceneOverlay(float p1, float p2, SceneOverlayType p3)
	{
		bool flag = m_playingSceneOverlayTypeList.Count == 0;
		if (!m_playingSceneOverlayTypeList.Contains((byte)p3))
		{
			m_playingSceneOverlayTypeList.Add((byte)p3);
		}
		if (flag)
		{
			if (SceneOverlay.IsFadeIn)
			{
				SceneOverlay.Reset();
			}
			if (m_tweener != null)
			{
				m_tweener.Kill();
			}
			SceneOverlay.mfIntensity = p1;
			SceneOverlay.mfInTime = p2;
			SceneOverlay.FadeIn();
		}
	}

	public void FinishSceneOverlay(float p1, SceneOverlayType p2)
	{
		if (m_playingSceneOverlayTypeList.Remove((byte)p2) && m_playingSceneOverlayTypeList.Count == 0)
		{
			if (m_tweener != null)
			{
				m_tweener.Kill();
			}
			if (SceneOverlay.IsFadeIn)
			{
				SceneOverlay.mfOutTime = p1;
				SceneOverlay.FadeOut();
			}
		}
	}

	public void UpdateSceneEclipse(Vector3 p1, float p2, bool p3 = false, int p4 = 0)
	{
		m_eclipseState.m_enable = p3;
		m_eclipseState.m_style = p4;
		m_eclipseState.m_isCircle = true;
		m_eclipseState.m_center = p1;
		m_eclipseState.m_radius = p2;
		UpdateSceneEclipse(m_eclipseState);
	}

	public void UpdateSceneEclipse(Grid2D p1, Grid2D p2, bool p3 = true, int p4 = 0)
	{
		m_eclipseState.m_enable = p3;
		m_eclipseState.m_style = p4;
		m_eclipseState.m_isCircle = false;
		m_eclipseState.m_startGrid = p1;
		m_eclipseState.m_endGrid = p2;
		if (m_sceneRectEclipseEffect == null)
		{
			m_sceneRectEclipseEffect = new SceneRectEclipseEffect();
		}
		m_sceneRectEclipseEffect.UpdateEffectPosition(p1, p2);
		UpdateSceneEclipse(m_eclipseState);
	}

	public void UpdateSceneEclipse(EclipseState p1)
	{
		BattleSceneEclipse[] sceneEclipses;
		if (p1.m_isCircle)
		{
			sceneEclipses = BattleSceneTask.Instance.SceneEclipses;
			foreach (BattleSceneEclipse battleSceneEclipse in sceneEclipses)
			{
				if (battleSceneEclipse != null)
				{
					battleSceneEclipse.UpdateSceneEclipseWithCircle(p1.m_enable, p1.m_style, p1.m_center, p1.m_radius);
				}
			}
			return;
		}
		Grid2D startGrid = p1.m_startGrid;
		Grid2D endGrid = p1.m_endGrid;
		sceneEclipses = BattleSceneTask.Instance.SceneEclipses;
		foreach (BattleSceneEclipse battleSceneEclipse2 in sceneEclipses)
		{
			if (battleSceneEclipse2 != null)
			{
				int num = Mathf.Abs(startGrid.m_x - endGrid.m_x) + 1;
				int num2 = Mathf.Abs(startGrid.m_y - endGrid.m_y) + 1;
				battleSceneEclipse2.UpdateSceneEclipseWithRect(p3: new Vector3((float)(startGrid.m_x + endGrid.m_x) / 2f, 0f, (float)(startGrid.m_y + endGrid.m_y) / 2f), p1: p1.m_enable, p2: p1.m_style, p4: new Vector2(num, num2) / 2f);
			}
		}
	}

	public void UpdateBattleMapInfo(int p1 = 0)
	{
		int p2 = ((p1 == 0) ? BattleSceneInfo.BattleMapId : ConfigDataLoader.Instance.GetConfigDataBattleMapResInfo(p1).BattleMapId);
		BattleMapInfo = ConfigDataBattleMapLoader.Instance.GetConfigDataBattleMapInfo(p2);
	}

	public void UpdateFogOfWar(List<BattleGrid> p1, bool p2 = false)
	{
		if (m_sceneType == SceneType.Battle && BattleSceneTask.Instance != null && BattleSceneTask.Instance.SceneFogOfWarHandler != null)
		{
			ShowOrHideFogOfWar(BattleStaticVar.HasPveWarFog);
			BattleSceneTask.Instance.SceneFogOfWarHandler.UpdateFogOfWar(p1, p2);
		}
	}

	public void UpdateFogOfWarWithGrid2D(List<Grid2D> p1, bool p2 = false)
	{
		if (m_sceneType == SceneType.Battle && BattleSceneTask.Instance != null && BattleSceneTask.Instance.SceneFogOfWarHandler != null)
		{
			ShowOrHideFogOfWar(BattleStaticVar.HasPveWarFog);
			BattleSceneTask.Instance.SceneFogOfWarHandler.UpdateFogOfWarWithGrid2D(p1, p2);
		}
	}

	public void ShowOrHideFogOfWar(bool p1)
	{
		if (m_sceneType == SceneType.Battle && BattleSceneTask.Instance != null && BattleSceneTask.Instance.SceneFogOfWarHandler != null)
		{
			BattleSceneTask.Instance.SceneFogOfWarHandler.ShowOrHideFogOfWar(p1 && BattleStaticVar.HasPveWarFog);
		}
	}

	public List<Grid2D> GetVisualFieldGridList()
	{
		if (m_sceneType == SceneType.Battle && BattleSceneTask.Instance != null && BattleSceneTask.Instance.SceneFogOfWarHandler != null)
		{
			return BattleSceneTask.Instance.SceneFogOfWarHandler.GetVisualFieldGridList();
		}
		return null;
	}

	public void StartMoveLimitEfx(Grid2D p1, bool p2, Action p3)
	{
		m_moveLimitEfx.StartMove(p1, p2, p3);
	}

	private void EventOnTimelineGameObjectHide(GameObjectType p1, bool p2)
	{
		switch (p1)
		{
		case GameObjectType.BlackDragon:
			if (m_sceneType == SceneType.Battle)
			{
				BattleSceneTask.Instance.SetSceneObjActive(!p2);
			}
			break;
		case GameObjectType.SceneActor:
			if (m_sceneType == SceneType.Battle)
			{
				if (p2)
				{
					BattleSceneActorManager.Instance.HideBattleSceneActorExcept(null, p2: true);
				}
				else
				{
					BattleSceneActorManager.Instance.ShowBattleSceneActorExcept(null, p2: true);
				}
			}
			break;
		}
	}

	private void EventOnSetAllSceneObjActive(bool p1)
	{
		if (m_sceneType == SceneType.Battle)
		{
			BattleSceneTask.Instance.SetSceneObjActive(p1);
		}
	}

	private void EventOnResumeSceneDefaultEclipse(EBattleStateType p1)
	{
		int num = 0;
		switch (p1)
		{
		case EBattleStateType.PreCutScene:
			num = PreBattleSceneInfo.SceneEclipse;
			break;
		case EBattleStateType.Prepare:
		case EBattleStateType.MainBattleScene:
			num = BattleSceneInfo.SceneEclipse;
			break;
		case EBattleStateType.PostCutScene:
			num = PostBattleSceneInfo.SceneEclipse;
			break;
		}
		bool flag = num != 0;
		float p2 = (flag ? (-10000) : 0);
		UpdateSceneEclipse(Vector3.zero, p2, flag, num);
	}

	private void EventOnBattleWinConditionChange()
	{
		if (m_sceneType == SceneType.Battle)
		{
			BattleSceneTask.Instance.UpdateBattleWinConditionGrid();
		}
	}

	public MapSceneBase GetCurBattleSceneTask()
	{
		if (m_sceneType == SceneType.Battle)
		{
			return BattleSceneTask.Instance;
		}
		return ArenaSceneTask.Instance;
	}
}
