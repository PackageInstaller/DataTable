using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Other;
using UnityEngine;

namespace BlackJack.ProjectU.Scene;

public class BattleSceneGridManager : Singleton<BattleSceneGridManager>, ITickable
{
	private class BattleGridHelper
	{
		public BattleGrid m_battleGrid;

		public BattleGridDecalType m_gridDecalType;

		public bool m_isCanAttack;

		public float m_rotation;

		public float m_delayTime;

		public void Reset()
		{
			m_battleGrid = null;
			m_gridDecalType = BattleGridDecalType.Move;
			m_isCanAttack = false;
			m_delayTime = 0f;
			m_rotation = 0f;
		}
	}

	private class BattleGridEfx
	{
		public GridEffectType m_gridEffectType;

		public float m_delayTime;

		public int m_rotation;

		public GameObject m_dynamicEffect;
	}

	private GameObject m_mineSetupPrefab;

	private GameObject m_mineSetupArrowPrefab;

	private GameObject m_enemySetupPrefab;

	private GameObject m_enemySetupArrowPrefab;

	private GameObject m_actorActivablePrefab;

	private GameObject m_actorActivePrefab;

	private GameObject m_attackablePrefab;

	private GameObject m_skillHurtRangePrefab;

	private GameObject m_skillDirHurtRangePrefab;

	private GameObject m_skillCureRangePrefab;

	private GameObject m_skillMoveRangePrefab;

	private GameObject m_specialSkillSign1;

	private GameObject m_redAimRangePrefab;

	private GameObject m_blueAimRangePrefab;

	private GameObject m_decalRoot;

	private GameObject m_dynamicGridRoot;

	private Material m_gridMatOfSelected;

	private Material m_gridMatOfNormalDecal;

	private Material m_girdMatOfGuidePath;

	private Material m_gridMatOfDangerRange;

	private Material m_gridMatOfSkillBounceDamage;

	private Dictionary<int, BattleSceneGridItem> m_gridItemDic = new Dictionary<int, BattleSceneGridItem>();

	private readonly Dictionary<int, Dictionary<int, BattleSceneGridItem>> m_mapGridDic = new Dictionary<int, Dictionary<int, BattleSceneGridItem>>();

	private readonly Dictionary<Grid2D, BattleGridHelper> m_gridDic = new Dictionary<Grid2D, BattleGridHelper>();

	private readonly Dictionary<Grid2D, BattleGridEfx> m_battleGridEffectDic = new Dictionary<Grid2D, BattleGridEfx>();

	private BattleGridSelected m_battleGridSelected;

	private float m_maxDelayShowTime;

	private int m_hideGridRootReferenceCount;

	private bool m_isShowGridPosText;

	private static int m_itemKeyConstValue = 10000;

	public void Initialize(GameObject _1, GameObject _1)
	{
		m_isShowGridPosText = false;
		m_decalRoot = _1;
		m_dynamicGridRoot = _1;
		InitializeEffectPrefab();
		InitializeMaterial();
		InitializeDecalGrid();
		ShowOrHideGridBorderLine(_1: false);
		if (m_battleGridSelected == null)
		{
			GameObject gameObject = new GameObject("SelectItemDecal");
			m_battleGridSelected = new BattleGridSelected(gameObject);
			m_battleGridSelected.UpdateGridMaterial(ref m_gridMatOfSelected);
			m_battleGridSelected.Hide();
		}
		m_battleGridSelected.SetParent(m_dynamicGridRoot.transform);
	}

	public void Reset()
	{
		RemoveAllGridAllEfx();
		RefreshGridEfx2Scene();
		HideAllGrid();
		m_dynamicGridRoot = null;
	}

	public void UnInitByIndex(int _1)
	{
		if (!m_mapGridDic.TryGetValue(_1, out var value))
		{
			return;
		}
		foreach (KeyValuePair<int, BattleSceneGridItem> item in value)
		{
			item.Value.Dispose();
		}
		value.Clear();
		m_mapGridDic.Remove(_1);
	}

	protected override void UnInit()
	{
		m_isShowGridPosText = false;
		foreach (KeyValuePair<int, BattleSceneGridItem> item in m_gridItemDic)
		{
			item.Value.Dispose();
		}
		m_gridItemDic.Clear();
		m_mapGridDic.Clear();
		if (m_battleGridSelected != null)
		{
			m_battleGridSelected.Dispose();
			m_battleGridSelected = null;
		}
		foreach (KeyValuePair<Grid2D, BattleGridEfx> item2 in m_battleGridEffectDic)
		{
			item2.Value.m_gridEffectType = GridEffectType.None;
			item2.Value.m_delayTime = 0f;
		}
		Singleton<ClassPoolManager>.Instance.ReleaseCollection(m_gridDic.Values, _1: true);
		m_gridDic.Clear();
	}

	public void AddGirdSomeEfx(Grid2D _1, GridEffectType _1, float _1 = 0f, int _1 = 0, GameObject _1 = null)
	{
		if (!m_battleGridEffectDic.ContainsKey(_1))
		{
			m_battleGridEffectDic.set_Item(_1, new BattleGridEfx
			{
				m_gridEffectType = GridEffectType.None
			});
		}
		m_battleGridEffectDic.get_Item(_1).m_gridEffectType |= _1;
		m_battleGridEffectDic.get_Item(_1).m_delayTime = _1;
		m_battleGridEffectDic.get_Item(_1).m_rotation = _1;
		m_battleGridEffectDic.get_Item(_1).m_dynamicEffect = _1;
	}

	public void RemoveGridSomeEfx(Grid2D _1, GridEffectType _1)
	{
		if (m_battleGridEffectDic.ContainsKey(_1))
		{
			m_battleGridEffectDic.get_Item(_1).m_gridEffectType &= ~_1;
		}
	}

	public void RemoveAllGridSomeEfx(GridEffectType _1)
	{
		foreach (KeyValuePair<Grid2D, BattleGridEfx> item in m_battleGridEffectDic)
		{
			RemoveGridSomeEfx(item.Key, _1);
		}
	}

	public void RemoveAllGridAllEfx()
	{
		foreach (KeyValuePair<Grid2D, BattleGridEfx> item in m_battleGridEffectDic)
		{
			item.Value.m_gridEffectType = GridEffectType.None;
		}
	}

	public BattleSceneGridItem GetGridItem(Grid2D _1)
	{
		if (m_gridItemDic.TryGetValue(GetGridKey(_1), out var value))
		{
			return value;
		}
		return null;
	}

	public void RefreshGridEfx2Scene()
	{
		foreach (KeyValuePair<Grid2D, BattleGridEfx> item in m_battleGridEffectDic)
		{
			if (!m_gridItemDic.TryGetValue(GetGridKey(item.Key), out var value))
			{
				Debug.LogWarning("Decal初始化失败：" + item.Key.ToString());
				continue;
			}
			float delayTime = item.Value.m_delayTime;
			GridEffectType gridEffectType = item.Value.m_gridEffectType;
			value.ShowOrHideGridEffect(m_mineSetupPrefab, "MineSetupPrefab", ContainEfx(gridEffectType, GridEffectType.MineSetup), delayTime, _1: true, item.Value.m_rotation);
			value.ShowOrHideGridEffect(m_mineSetupArrowPrefab, "MineSetupArrowPrefab", ContainEfx(gridEffectType, GridEffectType.MineSetupArrow), delayTime, _1: true, item.Value.m_rotation);
			value.ShowOrHideGridEffect(m_enemySetupPrefab, "EnemySetupPrefab", ContainEfx(gridEffectType, GridEffectType.EnemySetup), delayTime, _1: true, item.Value.m_rotation);
			value.ShowOrHideGridEffect(m_enemySetupArrowPrefab, "EnemySetupArrowPrefab", ContainEfx(gridEffectType, GridEffectType.EnemySetupArrow), delayTime, _1: true, item.Value.m_rotation);
			value.ShowOrHideGridEffect(m_actorActivablePrefab, "ActorActivablePrefab", ContainEfx(gridEffectType, GridEffectType.Activable), delayTime, _1: true, item.Value.m_rotation);
			value.ShowOrHideGridEffect(m_actorActivePrefab, "ActorActivePrefab", ContainEfx(gridEffectType, GridEffectType.Active), delayTime, _1: true, item.Value.m_rotation);
			value.ShowOrHideGridEffect(m_attackablePrefab, "AttackablePrefab", ContainEfx(gridEffectType, GridEffectType.Attackable), delayTime, _1: true, item.Value.m_rotation);
			value.ShowOrHideGridEffect(m_skillHurtRangePrefab, "SkillHurtRangePrefab", ContainEfx(gridEffectType, GridEffectType.SkillHurtRange), delayTime, _1: true, item.Value.m_rotation);
			value.ShowOrHideGridEffect(m_skillCureRangePrefab, "SkillCureRangePrefab", ContainEfx(gridEffectType, GridEffectType.SkillCureRange), delayTime, _1: true, item.Value.m_rotation);
			value.ShowOrHideGridEffect(m_skillMoveRangePrefab, "SkillMoveRangePrefab", ContainEfx(gridEffectType, GridEffectType.SkillMoveRange), delayTime, _1: true, item.Value.m_rotation);
			value.ShowOrHideGridEffect(m_skillDirHurtRangePrefab, "SkillDirHurtRangePrefab", ContainEfx(gridEffectType, GridEffectType.SkillDirHurtRange), delayTime, _1: true, item.Value.m_rotation);
			value.ShowOrHideGridEffect(m_specialSkillSign1, "SpecialSkillSign1", ContainEfx(gridEffectType, GridEffectType.SpecialSkillSign1), delayTime);
			GameObject dynamicEffect = item.Value.m_dynamicEffect;
			string text = ((dynamicEffect == null) ? string.Empty : dynamicEffect.name);
			value.ShowOrHideGridEffect(dynamicEffect, text, ContainEfx(gridEffectType, GridEffectType.DynamicSetUp), delayTime);
		}
	}

	private bool ContainEfx(GridEffectType _1, GridEffectType _1)
	{
		return (_1 & _1) == _1;
	}

	public void ShowInteractionBornGrid(IEnumerable<BattleGrid> _1)
	{
		HideAllInteractionGird(_1: true);
		Singleton<ClassPoolManager>.Instance.ReleaseCollection(m_gridDic.Values, _1: true);
		m_gridDic.Clear();
		foreach (BattleGrid item in _1)
		{
			BattleGridHelper battleGridHelper = Singleton<ClassPoolManager>.Instance.Fetch<BattleGridHelper>();
			battleGridHelper.Reset();
			battleGridHelper.m_battleGrid = item;
			battleGridHelper.m_gridDecalType = BattleGridDecalType.Skill;
			battleGridHelper.m_delayTime = 0f;
			SetGridDic(new Grid2D(item._0024YZc(), item._0024zZc()), battleGridHelper);
		}
		ShowInteractionGrid(m_gridDic);
	}

	public void ShowSummonBeastTargetGrid(BattleGrid _1)
	{
		HideAllInteractionGird(_1: true);
		Singleton<ClassPoolManager>.Instance.ReleaseCollection(m_gridDic.Values, _1: true);
		m_gridDic.Clear();
		BattleGridHelper battleGridHelper = Singleton<ClassPoolManager>.Instance.Fetch<BattleGridHelper>();
		battleGridHelper.Reset();
		battleGridHelper.m_battleGrid = _1;
		battleGridHelper.m_gridDecalType = BattleGridDecalType.GreenGrid;
		battleGridHelper.m_delayTime = 0f;
		SetGridDic(new Grid2D(_1._0024YZc(), _1._0024zZc()), battleGridHelper);
		ShowInteractionGrid(m_gridDic);
	}

	public void ShowOrHideClickGrid(bool _1, Grid2D _1 = default(Grid2D))
	{
		BattleSceneGridItem value;
		if (!_1 && m_battleGridSelected != null)
		{
			m_battleGridSelected.Hide();
		}
		else if (m_gridItemDic.TryGetValue(GetGridKey(_1.m_x, _1.m_y), out value))
		{
			Mesh sharedMesh = value.BattleGridDecal.DecalMeshFilter.sharedMesh;
			m_battleGridSelected.UpdateGridMeshAndPosition(sharedMesh, value.BattleGridDecal.Position, GetNormalGridVertexColor(BattleGridDecalType.GridSelected));
			m_battleGridSelected.Show();
		}
	}

	public void HideInteractionGrid()
	{
		HideAllInteractionGird();
	}

	public void ShowInteractionGrid(List<BattleGrid> _1, List<BattleGridInfo4Move> _1, List<BattleGridInfo4Select> _1, OtherGridSet _1, bool _1 = false)
	{
		HideAllInteractionGird(_1: true);
		if (_1 == null || _1.Count == 0)
		{
			return;
		}
		Grid2D grid2D = _1.get_Item(0).m_battleGrid._0024dH();
		Singleton<ClassPoolManager>.Instance.ReleaseCollection(m_gridDic.Values, _1: true);
		m_gridDic.Clear();
		if (_1 != null)
		{
			foreach (BattleGridInfo4Select item in _1)
			{
				Grid2D grid2D2 = item.m_battleGrid._0024dH();
				float num = (float)Grid2D._0024YEb(grid2D, grid2D2) * 0.05f;
				BattleGridHelper battleGridHelper = Singleton<ClassPoolManager>.Instance.Fetch<BattleGridHelper>();
				battleGridHelper.m_battleGrid = item.m_battleGrid;
				battleGridHelper.m_isCanAttack = item.m_selectable;
				battleGridHelper.m_gridDecalType = BattleGridDecalType.Attack;
				battleGridHelper.m_delayTime = num;
				SetGridDic(grid2D2, battleGridHelper);
				if (_1 && item.m_selectable)
				{
					AddGirdSomeEfx(item.m_battleGrid._0024dH(), GridEffectType.Attackable, num);
				}
			}
		}
		foreach (BattleGrid item2 in _1)
		{
			Grid2D grid2D3 = item2._0024dH();
			if (!m_gridDic.TryGetValue(item2._0024dH(), out var value))
			{
				value = Singleton<ClassPoolManager>.Instance.Fetch<BattleGridHelper>();
				value.Reset();
				SetGridDic(grid2D3, value);
			}
			value.m_delayTime = (float)Grid2D._0024YEb(grid2D, grid2D3) * 0.05f;
			value.m_battleGrid = item2;
			value.m_gridDecalType = BattleGridDecalType.Move;
		}
		foreach (BattleGridInfo4Move item3 in _1)
		{
			Grid2D grid2D4 = item3.m_battleGrid._0024dH();
			if (!m_gridDic.TryGetValue(item3.m_battleGrid._0024dH(), out var value2))
			{
				value2 = Singleton<ClassPoolManager>.Instance.Fetch<BattleGridHelper>();
				value2.Reset();
				SetGridDic(grid2D4, value2);
			}
			value2.m_delayTime = (float)Grid2D._0024YEb(grid2D, grid2D4) * 0.05f;
			value2.m_battleGrid = item3.m_battleGrid;
			if (item3.m_stayable)
			{
				value2.m_gridDecalType = ((value2.m_battleGrid._0024CH().WalkCost == int.MaxValue) ? BattleGridDecalType.MoveJump : BattleGridDecalType.Move);
			}
			else
			{
				value2.m_gridDecalType = BattleGridDecalType.Attack;
			}
		}
		if (_1 != null)
		{
			if (_1.m_cooperateGrids != null && _1.m_cooperateGrids.Count > 0)
			{
				foreach (BattleGrid cooperateGrid in _1.m_cooperateGrids)
				{
					Grid2D key = cooperateGrid._0024dH();
					if (m_gridDic.TryGetValue(key, out var value3) && (value3.m_gridDecalType == BattleGridDecalType.Move || value3.m_gridDecalType == BattleGridDecalType.MoveJump))
					{
						value3.m_gridDecalType = BattleGridDecalType.CooperateGrid;
					}
				}
			}
			if (_1.m_countlessTiesGrids != null && _1.m_countlessTiesGrids.Count > 0)
			{
				foreach (BattleGrid countlessTiesGrid in _1.m_countlessTiesGrids)
				{
					Grid2D grid2D5 = countlessTiesGrid._0024dH();
					if (m_gridDic.TryGetValue(grid2D5, out var value4) && (value4.m_gridDecalType == BattleGridDecalType.Move || value4.m_gridDecalType == BattleGridDecalType.MoveJump))
					{
						AddGirdSomeEfx(grid2D5, GridEffectType.SpecialSkillSign1, value4.m_delayTime);
					}
				}
			}
		}
		ShowInteractionGrid(m_gridDic);
	}

	public void ShowInteractionSkillGrid(Grid2D _1, List<BattleGridInfo4Select> _1, SkillEffectType _1, bool _1 = false, Grid2D? _1 = null)
	{
		HideAllInteractionGird(_1: true);
		if (_1 == null || _1.Count == 0)
		{
			return;
		}
		Singleton<ClassPoolManager>.Instance.ReleaseCollection(m_gridDic.Values, _1: true);
		m_gridDic.Clear();
		foreach (BattleGridInfo4Select item in _1)
		{
			if (item.m_battleGrid == null)
			{
				continue;
			}
			Grid2D grid2D = item.m_battleGrid._0024dH();
			float num = (_1 ? 0f : ((float)Grid2D._0024YEb(_1, grid2D) * 0.05f));
			BattleGridHelper battleGridHelper = Singleton<ClassPoolManager>.Instance.Fetch<BattleGridHelper>();
			battleGridHelper.Reset();
			battleGridHelper.m_battleGrid = item.m_battleGrid;
			battleGridHelper.m_gridDecalType = BattleGridDecalType.Skill;
			battleGridHelper.m_delayTime = num;
			SetGridDic(grid2D, battleGridHelper);
			if (item.m_selectable)
			{
				switch (_1)
				{
				case SkillEffectType.SkillEffectType_Damage:
				case SkillEffectType.SkillEffectType_BounceDamage:
				case SkillEffectType.SkillEffectType_None:
					AddGirdSomeEfx(item.m_battleGrid._0024dH(), GridEffectType.SkillHurtRange, num);
					break;
				case SkillEffectType.SkillEffectType_Heal:
				case SkillEffectType.SkillEffectType_BounceHeal:
					AddGirdSomeEfx(item.m_battleGrid._0024dH(), GridEffectType.SkillCureRange, num);
					break;
				case SkillEffectType.SkillEffectType_ExtraMove:
				case SkillEffectType.SkillEffectType_ExtraMoveHeal:
				case SkillEffectType.SkillEffectType_ExtraMoveDamage:
					AddGirdSomeEfx(item.m_battleGrid._0024dH(), GridEffectType.SkillMoveRange, num);
					break;
				case SkillEffectType.SkillEffectType_DirDamage:
				{
					Grid2D grid2D2 = Grid2D._0024dfb(grid2D, _1);
					int num2;
					if (grid2D2.m_x != 0)
					{
						num2 = ((grid2D2.m_x > 0) ? 90 : 270);
					}
					else
					{
						num2 = ((grid2D2.m_y <= 0) ? 180 : 0);
					}
					AddGirdSomeEfx(item.m_battleGrid._0024dH(), GridEffectType.SkillDirHurtRange, num, num2);
					break;
				}
				}
			}
			if (_1.HasValue && Grid2D._0024ZEb(_1.Value, grid2D))
			{
				SetGridDecalType(_1, battleGridHelper);
			}
		}
		ShowInteractionGrid(m_gridDic);
	}

	public void ShowInteractionGrid(Grid2D _1, List<BattleGrid> _1)
	{
		if (_1 == null || _1.Count == 0)
		{
			return;
		}
		Singleton<ClassPoolManager>.Instance.ReleaseCollection(m_gridDic.Values, _1: true);
		m_gridDic.Clear();
		foreach (BattleGrid item in _1)
		{
			Grid2D grid2D = item._0024dH();
			float delayTime = (float)Grid2D._0024YEb(_1, grid2D) * 0.05f;
			BattleGridHelper battleGridHelper = Singleton<ClassPoolManager>.Instance.Fetch<BattleGridHelper>();
			battleGridHelper.Reset();
			battleGridHelper.m_battleGrid = item;
			battleGridHelper.m_gridDecalType = BattleGridDecalType.Skill;
			battleGridHelper.m_delayTime = delayTime;
			SetGridDic(grid2D, battleGridHelper);
		}
		ShowInteractionGrid(m_gridDic);
	}

	public void ShowInteractionSkillAttackGrid(List<BattleGridInfo4Attack> _1, Grid2D _1, SkillEffectType _1 = SkillEffectType.SkillEffectType_Damage, Grid2D? _1 = null)
	{
		HideAllInteractionGird(_1: true);
		if (_1 == null || _1.Count == 0)
		{
			return;
		}
		Singleton<ClassPoolManager>.Instance.ReleaseCollection(m_gridDic.Values, _1: true);
		m_gridDic.Clear();
		Grid2D grid2D = _1.get_Item(0).m_battleGrid._0024dH();
		foreach (BattleGridInfo4Attack item in _1)
		{
			Grid2D grid2D2 = item.m_battleGrid._0024dH();
			float delayTime = (float)Grid2D._0024YEb(grid2D, grid2D2) * 0.05f;
			BattleGridHelper battleGridHelper = Singleton<ClassPoolManager>.Instance.Fetch<BattleGridHelper>();
			battleGridHelper.Reset();
			battleGridHelper.m_battleGrid = item.m_battleGrid;
			battleGridHelper.m_gridDecalType = BattleGridDecalType.Skill;
			battleGridHelper.m_delayTime = delayTime;
			SetGridDic(grid2D2, battleGridHelper);
			SetGridDecalType(_1, battleGridHelper);
			if (item.m_extraLogic)
			{
				battleGridHelper.m_gridDecalType = BattleGridDecalType.ExtraLogicGrid;
			}
			switch (item.m_gridInfoType)
			{
			case GridInfoType.Arrow:
				battleGridHelper.m_gridDecalType = BattleGridDecalType.ArrowGrid;
				battleGridHelper.m_rotation = item.m_dir * 90;
				break;
			case GridInfoType.DoubleDamage:
				battleGridHelper.m_gridDecalType = BattleGridDecalType.DoubleDamageGrid;
				break;
			}
			if (item.m_gridInfoType == GridInfoType.None && (Grid2D._0024ZEb(_1, grid2D2) || (_1.HasValue && Grid2D._0024ZEb(_1.Value, grid2D2))))
			{
				switch (_1)
				{
				case SkillEffectType.SkillEffectType_BounceDamage:
					battleGridHelper.m_gridDecalType = BattleGridDecalType.Attack;
					break;
				case SkillEffectType.SkillEffectType_BounceHeal:
					battleGridHelper.m_gridDecalType = BattleGridDecalType.SkillCureRange;
					break;
				}
			}
		}
		ShowInteractionGrid(m_gridDic);
	}

	public void ShowGridDecal(List<GridDecalData> _1, bool _1 = false)
	{
		HideAllInteractionGird(_1: true);
		Singleton<ClassPoolManager>.Instance.ReleaseCollection(m_gridDic.Values, _1: true);
		m_gridDic.Clear();
		if (_1 != null)
		{
			foreach (GridDecalData item in _1)
			{
				Grid2D grid2D = item.m_grid2D;
				BattleGridHelper battleGridHelper = Singleton<ClassPoolManager>.Instance.Fetch<BattleGridHelper>();
				battleGridHelper.Reset();
				battleGridHelper.m_gridDecalType = item.m_gridDecalType;
				battleGridHelper.m_delayTime = item.m_delayTime;
				SetGridDic(grid2D, battleGridHelper);
			}
		}
		ShowInteractionGrid(m_gridDic, _1);
	}

	public void HideAllGrid()
	{
		ShowGuidePath(null);
		ShowDangerRange(null);
		HideAllInteractionGird();
	}

	public void AbsolutelyShowOrHideGridEffect(bool _1)
	{
		if (!(m_dynamicGridRoot == null))
		{
			if (_1)
			{
				m_hideGridRootReferenceCount = Mathf.Max(0, m_hideGridRootReferenceCount - 1);
			}
			else
			{
				m_hideGridRootReferenceCount++;
			}
			m_dynamicGridRoot.SetActiveSafely(m_hideGridRootReferenceCount == 0);
			m_decalRoot.SetActiveSafely(m_hideGridRootReferenceCount == 0);
		}
	}

	public void SwitchShowPositionText()
	{
		m_isShowGridPosText = !m_isShowGridPosText;
		foreach (KeyValuePair<int, BattleSceneGridItem> item in m_gridItemDic)
		{
			item.Value.ShowOrHidePositionText(m_isShowGridPosText);
		}
		ShowOrHideGridBorderLine(m_isShowGridPosText);
	}

	public void SetRedGrid(Grid2D _1)
	{
		if (m_gridItemDic.TryGetValue(GetGridKey(_1.m_x, _1.m_y), out var value))
		{
			Color normalGridVertexColor = GetNormalGridVertexColor(BattleGridDecalType.RedGrid);
			value.UpdateGirdVertexColor(normalGridVertexColor, ref m_gridMatOfNormalDecal);
		}
	}

	public void SetGreenGrid(Grid2D _1)
	{
		if (m_gridItemDic.TryGetValue(GetGridKey(_1.m_x, _1.m_y), out var value))
		{
			Color normalGridVertexColor = GetNormalGridVertexColor(BattleGridDecalType.GreenGrid);
			value.UpdateGirdVertexColor(normalGridVertexColor, ref m_gridMatOfNormalDecal);
		}
	}

	public void Tick()
	{
		foreach (KeyValuePair<int, BattleSceneGridItem> item in m_gridItemDic)
		{
			item.Value.BattleGridDecal.Tick();
		}
	}

	public void ShowGuidePath(List<BattleGrid> _1)
	{
		foreach (KeyValuePair<int, BattleSceneGridItem> item in m_gridItemDic)
		{
			item.Value.HideGuidePath();
		}
		if (_1 == null || _1.Count <= 1)
		{
			return;
		}
		for (int i = 0; i < _1.Count; i++)
		{
			if (m_gridItemDic.TryGetValue(GetGridKey(_1.get_Item(i)._0024dH()), out var value))
			{
				GuideGridType guideGridType;
				if (i != 0)
				{
					guideGridType = ((i != _1.Count - 1) ? value.BattleGridGuidePath.CalculateGridTypeAndRotation(_1.get_Item(i - 1), _1.get_Item(i), _1.get_Item(i + 1)) : value.BattleGridGuidePath.CalculateGridTypeAndRotation(_1.get_Item(i - 1), _1.get_Item(i), null));
				}
				else
				{
					guideGridType = value.BattleGridGuidePath.CalculateGridTypeAndRotation(null, _1.get_Item(i), _1.get_Item(i + 1));
				}
				value.ShowGuidePath(GetPathGridVertexColor(guideGridType), ref m_girdMatOfGuidePath);
			}
		}
	}

	public void ShowBattleAimRange(List<Grid2D> _1, List<Grid2D> _1)
	{
		foreach (KeyValuePair<int, BattleSceneGridItem> item in m_gridItemDic)
		{
			item.Value.HideAllAimRangeGridEffect();
		}
		if (_1 != null && _1.Count > 0)
		{
			foreach (Grid2D item2 in _1)
			{
				if (m_gridItemDic.TryGetValue(GetGridKey(item2), out var value))
				{
					value.ShowOrHideAimRangeGridEffect(m_redAimRangePrefab, "RedAimRangePrefab", true, true);
				}
			}
		}
		if (_1 == null || _1.Count <= 0)
		{
			return;
		}
		foreach (Grid2D item3 in _1)
		{
			if (m_gridItemDic.TryGetValue(GetGridKey(item3), out var value2))
			{
				value2.ShowOrHideAimRangeGridEffect(m_blueAimRangePrefab, "BlueAimRangePrefab", true, true);
			}
		}
	}

	public void ShowDangerRange(List<BattleGrid> _1)
	{
		foreach (KeyValuePair<int, BattleSceneGridItem> item in m_gridItemDic)
		{
			item.Value.HideDangerRange();
		}
		Dictionary<Grid2D, BattleGrid> dictionary = Singleton<BattleObjectPool>.Instance.Fetch<Dictionary<Grid2D, BattleGrid>>();
		dictionary.Clear();
		if (_1 != null && _1.Count > 0)
		{
			foreach (BattleGrid item2 in _1)
			{
				dictionary.set_Item(item2._0024dH(), item2);
				if (!item2._0024nH())
				{
					continue;
				}
				foreach (BattleGrid item3 in item2._0024lH())
				{
					dictionary.set_Item(item3._0024dH(), item3);
				}
			}
		}
		Singleton<BattleObjectPool>.Instance.Recycle(dictionary);
		foreach (KeyValuePair<int, BattleSceneGridItem> item4 in m_gridItemDic)
		{
			Grid2D gridPosition = item4.Value.m_gridPosition;
			DangerRangeGridType dangerRangeGridType = DangerRangeGridType.None;
			if (dictionary.ContainsKey(gridPosition))
			{
				dictionary.TryGetValue(Grid2D._0024Cfb(gridPosition, new Grid2D(0, 1)), out var value);
				dictionary.TryGetValue(Grid2D._0024Cfb(gridPosition, new Grid2D(0, -1)), out var value2);
				dictionary.TryGetValue(Grid2D._0024Cfb(gridPosition, new Grid2D(-1, 0)), out var value3);
				dictionary.TryGetValue(Grid2D._0024Cfb(gridPosition, new Grid2D(1, 0)), out var value4);
				dictionary.TryGetValue(Grid2D._0024Cfb(gridPosition, new Grid2D(1, 1)), out var value5);
				dictionary.TryGetValue(Grid2D._0024Cfb(gridPosition, new Grid2D(-1, 1)), out var value6);
				dictionary.TryGetValue(Grid2D._0024Cfb(gridPosition, new Grid2D(1, -1)), out var value7);
				dictionary.TryGetValue(Grid2D._0024Cfb(gridPosition, new Grid2D(-1, -1)), out var value8);
				dangerRangeGridType = item4.Value.BattleGridDangerRange.CalculateGridTypeAndRotation(value, value2, value3, value4, value5, value6, value7, value8);
			}
			Color _2 = GetDangerRangeGridVertexColor(dangerRangeGridType);
			item4.Value.ShowDangerRange(ref _2, ref m_gridMatOfDangerRange);
		}
	}

	public void ShowOrHideGridBorderLine(bool _1)
	{
		Shader.SetGlobalFloat("_Global_BorderLineRatio", _1 ? 1 : 0);
	}

	private void InitializeEffectPrefab()
	{
		Object resource = Singleton<LoaderManager>.Instance.GetResource("Assets/GameProject/RuntimeAssets/FX/CommonFX/GridFX_ABS/Prefab/SetupPrefab_Mine.prefab", _1: false);
		if (resource != null)
		{
			m_mineSetupPrefab = resource as GameObject;
		}
		resource = Singleton<LoaderManager>.Instance.GetResource("Assets/GameProject/RuntimeAssets/FX/CommonFX/GridFX_ABS/Prefab/SetupArrowPrefab_Mine.prefab", _1: false);
		if (resource != null)
		{
			m_mineSetupArrowPrefab = resource as GameObject;
		}
		resource = Singleton<LoaderManager>.Instance.GetResource("Assets/GameProject/RuntimeAssets/FX/CommonFX/GridFX_ABS/Prefab/SetupPrefab_Enemy.prefab", _1: false);
		if (resource != null)
		{
			m_enemySetupPrefab = resource as GameObject;
		}
		resource = Singleton<LoaderManager>.Instance.GetResource("Assets/GameProject/RuntimeAssets/FX/CommonFX/GridFX_ABS/Prefab/SetupArrowPrefab_Enemy.prefab", _1: false);
		if (resource != null)
		{
			m_enemySetupArrowPrefab = resource as GameObject;
		}
		resource = Singleton<LoaderManager>.Instance.GetResource("Assets/GameProject/RuntimeAssets/FX/CommonFX/GridFX_ABS/Prefab/Activable.prefab", _1: false);
		if (resource != null)
		{
			m_actorActivablePrefab = resource as GameObject;
		}
		resource = Singleton<LoaderManager>.Instance.GetResource("Assets/GameProject/RuntimeAssets/FX/CommonFX/GridFX_ABS/Prefab/Active.prefab", _1: false);
		if (resource != null)
		{
			m_actorActivePrefab = resource as GameObject;
		}
		resource = Singleton<LoaderManager>.Instance.GetResource("Assets/GameProject/RuntimeAssets/FX/CommonFX/GridFX_ABS/Prefab/Attackable.prefab", _1: false);
		if (resource != null)
		{
			m_attackablePrefab = resource as GameObject;
		}
		resource = Singleton<LoaderManager>.Instance.GetResource("Assets/GameProject/RuntimeAssets/FX/CommonFX/GridFX_ABS/Prefab/SkillRangeOfRed.prefab", _1: false);
		if (resource != null)
		{
			m_skillHurtRangePrefab = resource as GameObject;
		}
		resource = Singleton<LoaderManager>.Instance.GetResource("Assets/GameProject/RuntimeAssets/FX/CommonFX/GridFX_ABS/Prefab/SkillDirRange.prefab", _1: false);
		if (resource != null)
		{
			m_skillDirHurtRangePrefab = resource as GameObject;
		}
		resource = Singleton<LoaderManager>.Instance.GetResource("Assets/GameProject/RuntimeAssets/FX/CommonFX/GridFX_ABS/Prefab/SkillRangeOfGreen.prefab", _1: false);
		if (resource != null)
		{
			m_skillCureRangePrefab = resource as GameObject;
		}
		resource = Singleton<LoaderManager>.Instance.GetResource("Assets/GameProject/RuntimeAssets/FX/CommonFX/GridFX_ABS/Prefab/SkillRangeOfBlue.prefab", _1: false);
		if (resource != null)
		{
			m_skillMoveRangePrefab = resource as GameObject;
		}
		resource = Singleton<LoaderManager>.Instance.GetResource("Assets/GameProject/RuntimeAssets/FX/CommonFX/GridFX_ABS/Prefab/SkillRangeOfdiamond.prefab", _1: false);
		if (resource != null)
		{
			m_redAimRangePrefab = resource as GameObject;
		}
		resource = Singleton<LoaderManager>.Instance.GetResource("Assets/GameProject/RuntimeAssets/FX/CommonFX/GridFX_ABS/Prefab/SkillRangeOfdiamond2.prefab", _1: false);
		if (resource != null)
		{
			m_blueAimRangePrefab = resource as GameObject;
		}
		resource = Singleton<LoaderManager>.Instance.GetResource("Assets/GameProject/RuntimeAssets/FX/SkillFX_ABS/Hero1041/Prefab/PlayEFx_Hero1041_Caution.prefab", _1: false);
		if (resource != null)
		{
			m_specialSkillSign1 = resource as GameObject;
		}
	}

	private void InitializeMaterial()
	{
		Object resource = Singleton<LoaderManager>.Instance.GetResource("Assets/GameProject/RuntimeAssets/Materials_ABS/GridMaterial/GridMatPathOfSelected.mat", _1: false);
		if (resource != null)
		{
			m_gridMatOfSelected = resource as Material;
		}
		resource = Singleton<LoaderManager>.Instance.GetResource("Assets/GameProject/RuntimeAssets/Materials_ABS/GridMaterial/GridMatPathOfNormalDecal.mat", _1: false);
		if (resource != null)
		{
			m_gridMatOfNormalDecal = resource as Material;
		}
		resource = Singleton<LoaderManager>.Instance.GetResource("Assets/GameProject/RuntimeAssets/Materials_ABS/GridMaterial/GridMatPathOfGuidePath.mat", _1: false);
		if (resource != null)
		{
			m_girdMatOfGuidePath = resource as Material;
		}
		resource = Singleton<LoaderManager>.Instance.GetResource(ConstDefine.GridMatPathOfDangerRange, _1: false);
		if (resource != null)
		{
			m_gridMatOfDangerRange = resource as Material;
		}
		resource = Singleton<LoaderManager>.Instance.GetResource(ConstDefine.GridMatPathOfBounceDamageRange, _1: false);
		if (resource != null)
		{
			m_gridMatOfSkillBounceDamage = resource as Material;
		}
	}

	private Color GetNormalGridVertexColor(BattleGridDecalType _1, float _1 = 0f)
	{
		Color result = new Color(0f, 0f, 0f);
		switch (_1)
		{
		case BattleGridDecalType.Move:
			result = new Color(2f, 0f, 0f);
			break;
		case BattleGridDecalType.MoveJump:
			result = new Color(0f, 0f, 0f);
			break;
		case BattleGridDecalType.Attack:
		case BattleGridDecalType.SkillHurtRange:
			result = new Color(1f, 0f, 0f);
			break;
		case BattleGridDecalType.AttackJump:
			result = new Color(3f, 1f, 0f);
			break;
		case BattleGridDecalType.Skill:
			result = new Color(1f, 1f, 0f);
			break;
		case BattleGridDecalType.SkillCureRange:
		case BattleGridDecalType.GreenGrid:
			result = new Color(2f, 1f, 0f);
			break;
		case BattleGridDecalType.SkillMoveRange:
			result = new Color(0f, 1f, 0f);
			break;
		case BattleGridDecalType.GridSelected:
			result = new Color(3f, 2f, 0f);
			break;
		case BattleGridDecalType.CooperateGrid:
			result = new Color(0f, 3f, 0f);
			break;
		case BattleGridDecalType.AimGrid:
			result = new Color(3f, 0f, 0f);
			break;
		case BattleGridDecalType.ExtraLogicGrid:
			result = new Color(0f, 2f, 0f);
			break;
		case BattleGridDecalType.RedGrid:
			result = new Color(1f, 2f, 0f);
			break;
		case BattleGridDecalType.ArrowGrid:
			result = new Color(2f, 2f, _1);
			break;
		case BattleGridDecalType.DoubleDamageGrid:
			result = new Color(1f, 3f, 0f);
			break;
		}
		return result;
	}

	private Color GetPathGridVertexColor(GuideGridType _1)
	{
		Color result = Color.black;
		switch (_1)
		{
		case GuideGridType.Begin:
			result = new Color(1f, 1f, 0f, 1f);
			break;
		case GuideGridType.Straight:
			result = new Color(0f, 0f, 0f, 1f);
			break;
		case GuideGridType.Turn:
			result = new Color(1f, 0f, 0f, 1f);
			break;
		case GuideGridType.End:
			result = new Color(0f, 1f, 0f, 1f);
			break;
		}
		return result;
	}

	private Color GetDangerRangeGridVertexColor(DangerRangeGridType _1)
	{
		Color result = Color.black;
		switch (_1)
		{
		case DangerRangeGridType.Edge0Corner0:
			result = new Color(2f, 2f, 0f);
			break;
		case DangerRangeGridType.Edge0Corner1:
			result = new Color(3f, 2f, 0f);
			break;
		case DangerRangeGridType.Edge0Corner2Neighbor:
			result = new Color(1f, 0f, 0f);
			break;
		case DangerRangeGridType.Edge0Corner2Opposite:
			result = new Color(0f, 0f, 0f);
			break;
		case DangerRangeGridType.Edge0Corner3:
			result = new Color(2f, 0f, 0f);
			break;
		case DangerRangeGridType.Edge0Corner4:
			result = new Color(3f, 0f, 0f);
			break;
		case DangerRangeGridType.Edge1Corner0:
			result = new Color(1f, 2f, 0f);
			break;
		case DangerRangeGridType.Edge1Corner1Right:
			result = new Color(0f, 1f, 0f);
			break;
		case DangerRangeGridType.Edge1Corner1Left:
			result = new Color(1f, 1f, 0f);
			break;
		case DangerRangeGridType.Edge1Corner2:
			result = new Color(2f, 1f, 0f);
			break;
		case DangerRangeGridType.Edge2NeighborCorner0:
			result = new Color(0f, 2f, 0f);
			break;
		case DangerRangeGridType.Edge2NeighborCorner1:
			result = new Color(3f, 1f, 0f);
			break;
		case DangerRangeGridType.Edge2OppositeCorner0:
			result = new Color(1f, 3f, 0f);
			break;
		case DangerRangeGridType.Edge3Corner0:
			result = new Color(3f, 3f, 0f);
			break;
		case DangerRangeGridType.Edge4Corner0:
			result = new Color(2f, 3f, 0f);
			break;
		case DangerRangeGridType.None:
			result = new Color(0f, 3f, 0f);
			break;
		}
		return result;
	}

	private void ShowInteractionGrid(Dictionary<Grid2D, BattleGridHelper> _1, bool _1 = false)
	{
		foreach (KeyValuePair<Grid2D, BattleGridHelper> item in _1)
		{
			Grid2D key = item.Key;
			if (m_gridItemDic.TryGetValue(GetGridKey(key.m_x, key.m_y), out var value))
			{
				if (item.Value.m_gridDecalType == BattleGridDecalType.SkillBounceDamageRange)
				{
					value.ShowDecal(ref m_gridMatOfSkillBounceDamage, item.Value.m_delayTime, _1);
				}
				else
				{
					Color normalGridVertexColor = GetNormalGridVertexColor(item.Value.m_gridDecalType, item.Value.m_rotation);
					value.ShowDecal(normalGridVertexColor, ref m_gridMatOfNormalDecal, item.Value.m_delayTime, _1);
				}
				m_maxDelayShowTime = ((m_maxDelayShowTime < item.Value.m_delayTime) ? item.Value.m_delayTime : m_maxDelayShowTime);
			}
		}
	}

	private void HideAllInteractionGird(bool _1 = false)
	{
		if (m_gridDic.Count > 0)
		{
			_ = m_gridDic.First().Value;
			Grid2D key = m_gridDic.First().Key;
			foreach (KeyValuePair<int, BattleSceneGridItem> item in m_gridItemDic)
			{
				float num = m_maxDelayShowTime - (float)Grid2D._0024YEb(key, item.Value.m_gridPosition) * 0.05f;
				item.Value.HideDecal(num * 0.5f, _1);
			}
		}
		m_maxDelayShowTime = 0f;
	}

	private void SetGridDic(Grid2D _1, BattleGridHelper _1)
	{
		if (m_gridDic.TryGetValue(_1, out var value))
		{
			Singleton<ClassPoolManager>.Instance.Release(value, _1: true);
			m_gridDic.set_Item(_1, _1);
		}
		else
		{
			m_gridDic.Add(_1, _1);
		}
	}

	private int GetGridKey(int _1, int _1)
	{
		return _1 * m_itemKeyConstValue + _1;
	}

	private int GetGridKey(Grid2D _1)
	{
		return _1.m_x * m_itemKeyConstValue + _1.m_y;
	}

	private void InitializeDecalGrid()
	{
		if (BattleSceneTask.Instance != null && BattleSceneTask.Instance.IsMultiScene)
		{
			int curMapIndex = BattleSceneTask.Instance.CurMapIndex;
			if (!m_mapGridDic.TryGetValue(curMapIndex, out m_gridItemDic))
			{
				m_gridItemDic = new Dictionary<int, BattleSceneGridItem>();
				InitializeDecalGrid(m_gridItemDic);
				m_mapGridDic.set_Item(curMapIndex, m_gridItemDic);
			}
		}
		else
		{
			InitializeDecalGrid(m_gridItemDic);
		}
	}

	private void InitializeDecalGrid(Dictionary<int, BattleSceneGridItem> _1)
	{
		_1.Clear();
		MeshFilter[] componentsInChildren = m_decalRoot.GetComponentsInChildren<MeshFilter>();
		foreach (MeshFilter meshFilter in componentsInChildren)
		{
			string[] array = meshFilter.gameObject.name.Split('_');
			Grid2D grid2D = new Grid2D(int.Parse(array[0]), int.Parse(array[1]));
			BattleSceneGridItem battleSceneGridItem = new BattleSceneGridItem(m_dynamicGridRoot.transform, grid2D);
			battleSceneGridItem.InitDecalGameObject(meshFilter.gameObject);
			_1.set_Item(GetGridKey(grid2D), battleSceneGridItem);
		}
	}

	private void SetGridDecalType(SkillEffectType _1, BattleGridHelper _1)
	{
		switch (_1)
		{
		case SkillEffectType.SkillEffectType_Damage:
		case SkillEffectType.SkillEffectType_ExtraMoveDamage:
		case SkillEffectType.SkillEffectType_None:
			_1.m_gridDecalType = BattleGridDecalType.Attack;
			break;
		case SkillEffectType.SkillEffectType_Heal:
		case SkillEffectType.SkillEffectType_ExtraMoveHeal:
			_1.m_gridDecalType = BattleGridDecalType.SkillCureRange;
			break;
		case SkillEffectType.SkillEffectType_ExtraMove:
			_1.m_gridDecalType = BattleGridDecalType.Move;
			break;
		case SkillEffectType.SkillEffectType_DirDamage:
			_1.m_gridDecalType = BattleGridDecalType.Attack;
			break;
		case SkillEffectType.SkillEffectType_BounceDamage:
		case SkillEffectType.SkillEffectType_BounceHeal:
			_1.m_gridDecalType = BattleGridDecalType.SkillBounceDamageRange;
			break;
		}
	}
}
