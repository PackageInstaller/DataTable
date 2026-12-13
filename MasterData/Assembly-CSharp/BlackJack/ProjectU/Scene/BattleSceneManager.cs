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

	public bool Start(int _1, SceneType _1, Action _1 = null)
	{
		Debug.Log($"[BattleSceneManager] StartLoadBattleScene. ID = {_1}");
		switch (_1)
		{
		case SceneType.Battle:
			BattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(_1);
			BattleSceneTask.StartBattleSceneTask(_1, _1);
			m_sceneType = SceneType.Battle;
			break;
		case SceneType.Arena:
		case SceneType.SBSect:
		case SceneType.Guild:
			BattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(_1);
			ArenaSceneTask.StartArenaSceneTask(_1, _1, _1);
			m_sceneType = SceneType.Arena;
			break;
		default:
			return false;
		}
		BattleSceneEclipse.ClearEclipseShader();
		UpdateBattleMapInfo();
		PreBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(BattleSceneInfo.PreBattleSceneId);
		PostBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(BattleSceneInfo.PostBattleSceneId);
		Singleton<EventManager>.Instance._0024nNb<EBattleStateType>(EventID.BattleStateTypeChange, EventOnResumeSceneDefaultEclipse);
		Singleton<EventManager>.Instance._0024NNb<GameObjectType, bool>(EventID.Timeline_GameObjectHide, EventOnTimelineGameObjectHide);
		Singleton<EventManager>.Instance._0024nNb<bool>(EventID.Battle_SetAllSceneObjActive, EventOnSetAllSceneObjActive);
		Singleton<EventManager>.Instance._0024MNb(EventID.BattleWinConditionChange, EventOnBattleWinConditionChange);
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
		Singleton<EventManager>.Instance._0024PNb<EBattleStateType>(EventID.BattleStateTypeChange, EventOnResumeSceneDefaultEclipse);
		Singleton<EventManager>.Instance._0024qNb<GameObjectType, bool>(EventID.Timeline_GameObjectHide, EventOnTimelineGameObjectHide);
		Singleton<EventManager>.Instance._0024PNb<bool>(EventID.Battle_SetAllSceneObjActive, EventOnSetAllSceneObjActive);
		Singleton<EventManager>.Instance._0024pNb(EventID.BattleWinConditionChange, EventOnBattleWinConditionChange);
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

	public void ShowOrHideAllTreasureBox(bool _1)
	{
		if (m_sceneType == SceneType.Battle)
		{
			BattleSceneTask.Instance.ShowOrHideAllTreasureBox(_1);
		}
	}

	public void DestroyTreasureBox(int _1)
	{
		if (m_sceneType == SceneType.Battle)
		{
			BattleSceneTask.Instance.DestroyTreasureBox(_1);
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

	public void ToggleScene(MapType _1, bool _1 = false)
	{
		CurrentMapType = _1;
		if (m_sceneType == SceneType.Battle)
		{
			BattleSceneTask.Instance.ToggleScene(_1, _1);
			switch (_1)
			{
			case MapType.E_MAIN:
				if (!m_eclipseState.m_isCircle)
				{
					UpdateSceneEclipse(m_eclipseState);
				}
				ShowOrHideFogOfWar(_1: true);
				break;
			case MapType.E_BATTLE:
				if (!m_eclipseState.m_isCircle)
				{
					UpdateSceneEclipse(EclipseState.Default);
				}
				ShowOrHideFogOfWar(_1: false);
				break;
			}
		}
		else if (m_sceneType == SceneType.Arena)
		{
			ArenaSceneTask.Instance.ToggleScene(_1, _1);
		}
	}

	public void UpdateBattleSceneCamera(BattleBase _1, bool _1 = false)
	{
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = _1._0024eYC();
		Grid2D grid2D = ((BattleStaticVar.hostTeamCamp != BattleCamp.Defend) ? configDataBattleSceneInfo.GetAttackBattleCampCameraDefaultPos() : configDataBattleSceneInfo.GetDefendBattleCampCameraDefaultPos());
		Vector3 posFollowGrid2D = BattleMapInfo.GetPosFollowGrid2D(grid2D);
		UpdateBattleSceneCamera(posFollowGrid2D, _1);
	}

	public void UpdateBattleSceneCamera(Vector3 _1, bool _1 = false)
	{
		MonoSingleton<BattleSceneCameraManager>.Instance.SetCameraLookAtPos(_1, _1);
	}

	public void UpdateCombatSceneOffset(Vector3 _1, Vector3 _1, float _1)
	{
		if (m_sceneType == SceneType.Battle)
		{
			BattleSceneTask.Instance.UpdateCombatSceneOffset(_1, _1, _1);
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

	public GameObject GetSceneObj(string _1)
	{
		if (m_sceneType == SceneType.Battle)
		{
			return BattleSceneTask.Instance.GetSceneObj(_1);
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

	public void EnableSceneOverlay(float _1, float _1, float _1, float _1)
	{
		if (!SceneOverlay.IsFadeIn)
		{
			if (m_tweener != null)
			{
				m_tweener.Kill();
			}
			SceneOverlay.mfIntensity = _1;
			SceneOverlay.mfInTime = _1;
			SceneOverlay.FadeIn();
			int m = 0;
			m_tweener = DOTween.To(() => m, (int num) =>
			{
				m = num;
			}, 1, _1 + _1).SetUpdate(UpdateType.Normal, isIndependentUpdate: true).OnComplete(() =>
			{
				SceneOverlay.mfOutTime = _1;
				SceneOverlay.FadeOut();
			});
		}
	}

	public void StartSceneOverlay(float _1, float _1, SceneOverlayType _1)
	{
		bool flag = m_playingSceneOverlayTypeList.Count == 0;
		if (!m_playingSceneOverlayTypeList.Contains((byte)_1))
		{
			m_playingSceneOverlayTypeList.Add((byte)_1);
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
			SceneOverlay.mfIntensity = _1;
			SceneOverlay.mfInTime = _1;
			SceneOverlay.FadeIn();
		}
	}

	public void FinishSceneOverlay(float _1, SceneOverlayType _1)
	{
		if (m_playingSceneOverlayTypeList.Remove((byte)_1) && m_playingSceneOverlayTypeList.Count == 0)
		{
			if (m_tweener != null)
			{
				m_tweener.Kill();
			}
			if (SceneOverlay.IsFadeIn)
			{
				SceneOverlay.mfOutTime = _1;
				SceneOverlay.FadeOut();
			}
		}
	}

	public void UpdateSceneEclipse(Vector3 _1, float _1, bool _1 = false, int _1 = 0)
	{
		m_eclipseState.m_enable = _1;
		m_eclipseState.m_style = _1;
		m_eclipseState.m_isCircle = true;
		m_eclipseState.m_center = _1;
		m_eclipseState.m_radius = _1;
		UpdateSceneEclipse(m_eclipseState);
	}

	public void UpdateSceneEclipse(Grid2D _1, Grid2D _1, bool _1 = true, int _1 = 0)
	{
		m_eclipseState.m_enable = _1;
		m_eclipseState.m_style = _1;
		m_eclipseState.m_isCircle = false;
		m_eclipseState.m_startGrid = _1;
		m_eclipseState.m_endGrid = _1;
		if (m_sceneRectEclipseEffect == null)
		{
			m_sceneRectEclipseEffect = new SceneRectEclipseEffect();
		}
		m_sceneRectEclipseEffect.UpdateEffectPosition(_1, _1);
		UpdateSceneEclipse(m_eclipseState);
	}

	public void UpdateSceneEclipse(EclipseState _1)
	{
		BattleSceneEclipse[] sceneEclipses;
		if (_1.m_isCircle)
		{
			sceneEclipses = BattleSceneTask.Instance.SceneEclipses;
			foreach (BattleSceneEclipse battleSceneEclipse in sceneEclipses)
			{
				if (battleSceneEclipse != null)
				{
					battleSceneEclipse.UpdateSceneEclipseWithCircle(_1.m_enable, _1.m_style, _1.m_center, _1.m_radius);
				}
			}
			return;
		}
		Grid2D startGrid = _1.m_startGrid;
		Grid2D endGrid = _1.m_endGrid;
		sceneEclipses = BattleSceneTask.Instance.SceneEclipses;
		foreach (BattleSceneEclipse battleSceneEclipse2 in sceneEclipses)
		{
			if (battleSceneEclipse2 != null)
			{
				int num = Mathf.Abs(startGrid.m_x - endGrid.m_x) + 1;
				int num2 = Mathf.Abs(startGrid.m_y - endGrid.m_y) + 1;
				Vector3 vector = new Vector3((float)(startGrid.m_x + endGrid.m_x) / 2f, 0f, (float)(startGrid.m_y + endGrid.m_y) / 2f);
				battleSceneEclipse2.UpdateSceneEclipseWithRect(_1.m_enable, _1.m_style, vector, new Vector2(num, num2) / 2f);
			}
		}
	}

	public void UpdateBattleMapInfo(int _1 = 0)
	{
		int num = ((_1 == 0) ? BattleSceneInfo.BattleMapId : ConfigDataLoader.Instance.GetConfigDataBattleMapResInfo(_1).BattleMapId);
		BattleMapInfo = ConfigDataBattleMapLoader.Instance.GetConfigDataBattleMapInfo(num);
	}

	public void UpdateFogOfWar(List<BattleGrid> _1, bool _1 = false)
	{
		if (m_sceneType == SceneType.Battle && BattleSceneTask.Instance != null && BattleSceneTask.Instance.SceneFogOfWarHandler != null)
		{
			ShowOrHideFogOfWar(BattleStaticVar.HasPveWarFog);
			BattleSceneTask.Instance.SceneFogOfWarHandler.UpdateFogOfWar(_1, _1);
		}
	}

	public void UpdateFogOfWarWithGrid2D(List<Grid2D> _1, bool _1 = false)
	{
		if (m_sceneType == SceneType.Battle && BattleSceneTask.Instance != null && BattleSceneTask.Instance.SceneFogOfWarHandler != null)
		{
			ShowOrHideFogOfWar(BattleStaticVar.HasPveWarFog);
			BattleSceneTask.Instance.SceneFogOfWarHandler.UpdateFogOfWarWithGrid2D(_1, _1);
		}
	}

	public void ShowOrHideFogOfWar(bool _1)
	{
		if (m_sceneType == SceneType.Battle && BattleSceneTask.Instance != null && BattleSceneTask.Instance.SceneFogOfWarHandler != null)
		{
			BattleSceneTask.Instance.SceneFogOfWarHandler.ShowOrHideFogOfWar(_1 && BattleStaticVar.HasPveWarFog);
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

	public void StartMoveLimitEfx(Grid2D _1, bool _1, Action _1)
	{
		m_moveLimitEfx.StartMove(_1, _1, _1);
	}

	private void EventOnTimelineGameObjectHide(GameObjectType _1, bool _1)
	{
		switch (_1)
		{
		case GameObjectType.BlackDragon:
			if (m_sceneType == SceneType.Battle)
			{
				BattleSceneTask.Instance.SetSceneObjActive(!_1);
			}
			break;
		case GameObjectType.SceneActor:
			if (m_sceneType == SceneType.Battle)
			{
				if (_1)
				{
					BattleSceneActorManager.Instance.HideBattleSceneActorExcept(null, _1: true);
				}
				else
				{
					BattleSceneActorManager.Instance.ShowBattleSceneActorExcept(null, _1: true);
				}
			}
			break;
		}
	}

	private void EventOnSetAllSceneObjActive(bool _1)
	{
		if (m_sceneType == SceneType.Battle)
		{
			BattleSceneTask.Instance.SetSceneObjActive(_1);
		}
	}

	private void EventOnResumeSceneDefaultEclipse(EBattleStateType _1)
	{
		int num = 0;
		switch (_1)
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
		float num2 = (flag ? (-10000) : 0);
		UpdateSceneEclipse(Vector3.zero, num2, flag, num);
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
