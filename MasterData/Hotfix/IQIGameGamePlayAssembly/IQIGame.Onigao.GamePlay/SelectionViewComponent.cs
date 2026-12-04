using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

public class SelectionViewComponent : TComponent
{
	private UnitView _unit;

	private Dictionary<int, int> _selectedTeamIndexByCollision = new Dictionary<int, int>();

	private readonly Dictionary<object, int> _selectedTeamIndexBySingle = new Dictionary<object, int>();

	private int _lastSelected = -1;

	private string _selectedSignName;

	private BattleSceneEntityView _selectedSign;

	private int selectedByTeamId
	{
		get
		{
			using (Dictionary<int, int>.ValueCollection.Enumerator enumerator = _selectedTeamIndexByCollision.Values.GetEnumerator())
			{
				if (enumerator.MoveNext())
				{
					return enumerator.Current;
				}
			}
			using (Dictionary<object, int>.ValueCollection.Enumerator enumerator2 = _selectedTeamIndexBySingle.Values.GetEnumerator())
			{
				if (enumerator2.MoveNext())
				{
					return enumerator2.Current;
				}
			}
			return -1;
		}
	}

	private BattleSceneEntityView selectedSign
	{
		get
		{
			return _selectedSign;
		}
		set
		{
			if (_selectedSign != null)
			{
				BattleSceneEntityView battleSceneEntityView = _selectedSign;
				_selectedSign = null;
				battleSceneEntityView.Put();
			}
			_selectedSign = value;
		}
	}

	protected override void OnDispose()
	{
		MsgDispatcher.RemoveListener<UnitView, bool>(MsgEventType.BattleView_UnitActive, OnUnitActive);
		_selectedTeamIndexByCollision.Clear();
		_selectedTeamIndexBySingle.Clear();
		_lastSelected = -1;
		_selectedSignName = null;
		selectedSign = null;
		_unit = null;
	}

	public override void OnCreate(TEntity entity)
	{
		_unit = entity as UnitView;
		MsgDispatcher.AddListener<UnitView, bool>(MsgEventType.BattleView_UnitActive, OnUnitActive);
	}

	public override void OnUpdate(float deltaTime)
	{
		base.OnUpdate(deltaTime);
		UnitViewComponent component = _unit.GetComponent<UnitViewComponent>(ETComponentType.UnitViewComponent);
		int num = selectedByTeamId;
		bool flag = _lastSelected >= 0;
		bool flag2 = num >= 0;
		if (flag != flag2)
		{
			if (flag2)
			{
				component.OnSkillSelected();
			}
			else
			{
				component.OnStopSkillSelected();
			}
		}
		string selectedSignName = GetSelectedSignName(num);
		if (_selectedSignName != selectedSignName)
		{
			_selectedSignName = selectedSignName;
			selectedSign = null;
			if (!string.IsNullOrEmpty(selectedSignName))
			{
				BattleSceneEntityView battleSceneEntityView = (selectedSign = ManagerCenter.Entity.Get(PathConstant.GetBattleCommonPrefabPath(selectedSignName), 5) as BattleSceneEntityView);
				if (battleSceneEntityView != null)
				{
					LoadSelected(battleSceneEntityView, selectedSignName).Forget();
				}
			}
		}
		_lastSelected = num;
		if ((bool)selectedSign?.gameObject)
		{
			selectedSign.gameObject.transform.position = component.position;
		}
	}

	private string GetSelectedSignName(int teamIndex)
	{
		if (teamIndex < 0)
		{
			return null;
		}
		if (BattleUtil.CheckTeamRelation(_unit.teamIndex, teamIndex) != ETargetRelation.Enemy)
		{
			return "SelectedFriend";
		}
		return "Selected";
	}

	private void OnUnitActive(UnitView unit, bool active)
	{
		if (_unit == unit && selectedSign != null && (bool)selectedSign.gameObject)
		{
			selectedSign.gameObject.SetActive(active);
		}
	}

	private async UniTaskVoid LoadSelected(BattleSceneEntityView entity, string signName)
	{
		EntityLoadState entityLoadState = await entity.Load();
		if (selectedSign != entity || _selectedSignName != signName)
		{
			return;
		}
		if (entityLoadState == EntityLoadState.Error || _unit == null || entity.gameObject == null || selectedByTeamId < 0)
		{
			selectedSign = null;
			return;
		}
		UnitViewComponent component = _unit.GetComponent<UnitViewComponent>(ETComponentType.UnitViewComponent);
		entity.gameObject.transform.position = component.position;
		ExCircleRegion component2 = entity.gameObject.GetComponent<ExCircleRegion>();
		if (component2 != null)
		{
			component2.Radius = _unit.radius;
		}
	}

	public static void UpdateCollisionSelection(BattleRenderCollisionController collisionCtrl, UnitView sourceUnit, int collisionID, Predicate<UnitView> condition, ref HashSet<UnitView> prevHits, ref HashSet<UnitView> currHits)
	{
		if (collisionID == 0)
		{
			return;
		}
		currHits.Clear();
		collisionCtrl.TryGetHit(collisionID, out var hits);
		if (hits != null)
		{
			foreach (UnitView item in hits)
			{
				if (condition == null || condition(item))
				{
					currHits.Add(item);
				}
			}
		}
		foreach (UnitView currHit in currHits)
		{
			if (!prevHits.Contains(currHit))
			{
				currHit.GetComponent<SelectionViewComponent>(ETComponentType.SelectionViewComponent)?.AddSelection(collisionID, sourceUnit.teamIndex);
			}
		}
		foreach (UnitView prevHit in prevHits)
		{
			if (!currHits.Contains(prevHit))
			{
				prevHit.GetComponent<SelectionViewComponent>(ETComponentType.SelectionViewComponent)?.RemoveSelection(collisionID);
			}
		}
		HashSet<UnitView> hashSet = currHits;
		HashSet<UnitView> hashSet2 = prevHits;
		prevHits = hashSet;
		currHits = hashSet2;
	}

	public static void ClearCollisionSelection(int collisionID, HashSet<UnitView> prevHits, HashSet<UnitView> currHits)
	{
		foreach (UnitView prevHit in prevHits)
		{
			prevHit?.GetComponent<SelectionViewComponent>(ETComponentType.SelectionViewComponent)?.RemoveSelection(collisionID);
		}
		prevHits.Clear();
		currHits.Clear();
	}

	public void AddSelection(int collisionID, int teamIndex)
	{
		_selectedTeamIndexByCollision.set_Item(collisionID, teamIndex);
	}

	public void RemoveSelection(int collisionID)
	{
		_selectedTeamIndexByCollision.Remove(collisionID);
	}

	public void AddSingleSelection(object source, int teamIndex)
	{
		_selectedTeamIndexBySingle.set_Item(source, teamIndex);
	}

	public void RemoveSingleSelection(object source)
	{
		_selectedTeamIndexBySingle.Remove(source);
	}
}
