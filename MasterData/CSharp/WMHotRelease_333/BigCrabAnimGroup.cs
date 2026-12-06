using System.Collections.Generic;

public class BigCrabAnimGroup : UnitAnimGroup
{
	private static List<int> RIGHT_LEG = new List<int> { 90007, 90011 };

	private static List<int> LEFT_LEG = new List<int> { 90008, 90012 };

	private static List<int> CORE = new List<int> { 90009, 90013 };

	public static List<int> BACK = new List<int> { 90010, 90014 };

	private BaseUnitView _leftLeg;

	private BaseUnitView _rightLeg;

	private BaseUnitView _core;

	private BaseUnitView _back;

	protected override void Init()
	{
		base.Init();
		BattleEventSystem.Inst.AddEventListener(4, OnUnitDead, this);
	}

	public override void Clear()
	{
		base.Clear();
		BattleEventSystem.Inst.RemoveEventListener(4, OnUnitDead, this);
	}

	public override void AddUnit(BaseUnitView view)
	{
		base.AddUnit(view);
		int cardId = view.model.cardId;
		if (RIGHT_LEG.Contains(cardId))
		{
			_rightLeg = view;
			view.specialOffsetWhenLookDown = 1f;
		}
		else if (LEFT_LEG.Contains(cardId))
		{
			_leftLeg = view;
			view.specialOffsetWhenLookDown = 1f;
		}
		else if (CORE.Contains(cardId))
		{
			_core = view;
			view.specialOffsetWhenLookDown = 1.2f;
		}
		else if (BACK.Contains(cardId))
		{
			_back = view;
			view.specialOffsetWhenLookDown = 1f;
		}
	}

	public static bool IsInBigCrabGroup(BaseUnitView view)
	{
		int cardId = view.model.cardId;
		if (LEFT_LEG.Contains(cardId) || RIGHT_LEG.Contains(cardId) || CORE.Contains(cardId) || BACK.Contains(cardId))
		{
			return true;
		}
		return false;
	}

	public override AnimState GetAnimMap(AnimState state, BaseUnitView unitView)
	{
		if (!_unitViews.Contains(unitView))
		{
			return state;
		}
		bool isDead = _leftLeg.model.IsDead;
		bool isDead2 = _rightLeg.model.IsDead;
		bool isDead3 = _core.model.IsDead;
		if (state == AnimState.hit)
		{
			if (unitView == _leftLeg)
			{
				state = ((!isDead2) ? AnimState.hit_l : AnimState.hit_l2);
			}
			else if (unitView == _rightLeg)
			{
				state = ((!isDead) ? AnimState.hit_r : AnimState.hit_r2);
			}
			else if (unitView == _core)
			{
				if (isDead && isDead2)
				{
					state = AnimState.hit_2;
				}
				else if (!isDead && !isDead2)
				{
					state = AnimState.hit;
				}
				else if (isDead2)
				{
					state = AnimState.hit_l2;
				}
				else if (isDead)
				{
					state = AnimState.hit_r2;
				}
			}
		}
		else if (state == AnimState.die && !isDead3)
		{
			if (unitView == _leftLeg)
			{
				state = ((!isDead2) ? AnimState.pohuai_l : AnimState.pohuai_l2);
			}
			else if (unitView == _rightLeg)
			{
				state = ((!isDead) ? AnimState.pohuai_r : AnimState.pohuai_r2);
			}
		}
		else
		{
			switch (state)
			{
			case AnimState.attack01:
			case AnimState.attack02:
			case AnimState.attack03:
			case AnimState.attack04:
				if (!isDead2 && !isDead)
				{
					state = AnimState.attack01;
				}
				else if (isDead && !isDead2)
				{
					state = AnimState.attack02;
				}
				else if (!isDead && isDead2)
				{
					state = AnimState.attack03;
				}
				else if (isDead && isDead2)
				{
					state = AnimState.attack04;
				}
				break;
			case AnimState.att01_ready01:
			case AnimState.att02_ready01:
			case AnimState.att03_ready01:
			case AnimState.att04_ready01:
				if (!isDead2 && !isDead)
				{
					state = AnimState.att01_ready01;
				}
				else if (isDead && !isDead2)
				{
					state = AnimState.att02_ready01;
				}
				else if (!isDead && isDead2)
				{
					state = AnimState.att03_ready01;
				}
				else if (isDead && isDead2)
				{
					state = AnimState.att04_ready01;
				}
				break;
			case AnimState.skill01:
			case AnimState.skill01_01:
			case AnimState.skill01_02:
				if (!isDead2 && !isDead)
				{
					state = ((!(unitView == _leftLeg)) ? AnimState.skill01_02 : AnimState.skill01_01);
				}
				else if (isDead && !isDead2)
				{
					state = AnimState.skill01_r;
				}
				else if (!isDead && isDead2)
				{
					state = AnimState.skill01_l;
				}
				break;
			case AnimState.skill01_ready01:
			case AnimState.skill01_01_ready01:
			case AnimState.skill01_02_ready01:
				if (!isDead2 && !isDead)
				{
					bool flag = unitView == _leftLeg;
					state = ((!(unitView == _leftLeg)) ? AnimState.skill01_02_ready01 : AnimState.skill01_01_ready01);
				}
				else if (isDead && !isDead2)
				{
					state = AnimState.skill01_r_ready01;
				}
				else if (!isDead && isDead2)
				{
					state = AnimState.skill01_l_ready01;
				}
				break;
			case AnimState.skill02:
				if (!isDead2 && !isDead)
				{
					state = AnimState.skill02;
				}
				else if (isDead && !isDead2)
				{
					state = AnimState.skill02_l;
				}
				else if (!isDead && isDead2)
				{
					state = AnimState.skill02_r;
				}
				else if (isDead && isDead2)
				{
					state = AnimState.skill02_a;
				}
				break;
			case AnimState.skill02_ready01:
				if (!isDead2 && !isDead)
				{
					state = AnimState.skill02_ready01;
				}
				else if (isDead && !isDead2)
				{
					state = AnimState.skill02_l_ready01;
				}
				else if (!isDead && isDead2)
				{
					state = AnimState.skill02_r_ready01;
				}
				else if (isDead && isDead2)
				{
					state = AnimState.skill02_a_ready01;
				}
				break;
			case AnimState.skill03:
				if (!isDead2 && !isDead)
				{
					state = AnimState.skill03;
				}
				else if (isDead && !isDead2)
				{
					state = AnimState.skill03_l;
				}
				else if (!isDead && isDead2)
				{
					state = AnimState.skill03_r;
				}
				else if (isDead && isDead2)
				{
					state = AnimState.skill03_a;
				}
				break;
			case AnimState.skill03_ready01:
				if (!isDead2 && !isDead)
				{
					state = AnimState.skill03_ready01;
				}
				else if (isDead && !isDead2)
				{
					state = AnimState.skill03_l_ready01;
				}
				else if (!isDead && isDead2)
				{
					state = AnimState.skill03_r_ready01;
				}
				else if (isDead && isDead2)
				{
					state = AnimState.skill03_a_ready01;
				}
				break;
			case AnimState.skill04:
				if (!isDead2 && !isDead)
				{
					state = AnimState.skill04;
				}
				else if (isDead && !isDead2)
				{
					state = AnimState.skill04_l;
				}
				else if (!isDead && isDead2)
				{
					state = AnimState.skill04_r;
				}
				else if (isDead && isDead2)
				{
					state = AnimState.skill04_a;
				}
				break;
			case AnimState.skill04_ready01:
				if (!isDead2 && !isDead)
				{
					state = AnimState.skill04_ready01;
				}
				else if (isDead && !isDead2)
				{
					state = AnimState.skill04_l_ready01;
				}
				else if (!isDead && isDead2)
				{
					state = AnimState.skill04_r_ready01;
				}
				else if (isDead && isDead2)
				{
					state = AnimState.skill04_a_ready01;
				}
				break;
			}
		}
		return base.GetAnimMap(state, unitView);
	}

	private void OnUnitDead(int id, IParam param)
	{
		BattleUnitDeadEvtParam battleUnitDeadEvtParam = param as BattleUnitDeadEvtParam;
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(battleUnitDeadEvtParam.victimDynamicId);
		if (unitCtrl.view == _leftLeg)
		{
			RawTriggerCommand.CreateAndExcute(battleUnitDeadEvtParam.PerformData, unitCtrl, TriggerFrom.UnitAnimGroup, 0, 0, null, finishOnTrigger: false);
		}
		else if (unitCtrl.view == _rightLeg)
		{
			RawTriggerCommand.CreateAndExcute(battleUnitDeadEvtParam.PerformData, unitCtrl, TriggerFrom.UnitAnimGroup, 0, 1, null, finishOnTrigger: false);
		}
		else if (unitCtrl.view == _core)
		{
			RawTriggerCommand.CreateAndExcute(battleUnitDeadEvtParam.PerformData, unitCtrl, TriggerFrom.UnitAnimGroup, 0, 2, null, finishOnTrigger: false);
		}
	}

	public override void ExcuteTrigger(int index, TriggerParam param)
	{
		bool isDead = _leftLeg.model.IsDead;
		bool isDead2 = _rightLeg.model.IsDead;
		if (!_core.model.IsDead)
		{
			if (isDead && !isDead2)
			{
				ReplaceAnim(AnimState.idle_l, AnimState.idle);
			}
			else if (!isDead && isDead2)
			{
				ReplaceAnim(AnimState.idle_r, AnimState.idle);
			}
			else
			{
				ReplaceAnim(AnimState.idle_a, AnimState.idle);
				_core.model.SetAttackToLandTimeline("Attack_1b");
			}
		}
		switch (index)
		{
		case 0:
			CreateEffOnAnchor("VFX_11240201_smoke", "smoke", _leftLeg);
			break;
		case 1:
			CreateEffOnAnchor("VFX_11240201_smoke", "smoke", _rightLeg);
			break;
		case 2:
		{
			for (int i = 0; i < _unitViews.Count; i++)
			{
				BaseUnitView baseUnitView = _unitViews.get_Item(i);
				UnitBottomBarCtrl bottomBar = baseUnitView.bottomBar;
				if (bottomBar != null)
				{
					bottomBar.gameObject.SetActive(value: false);
				}
				baseUnitView.SetShadowState(show: false);
				baseUnitView.HideNoActionSign();
				baseUnitView.model.dontClear = false;
			}
			HideEffects(_core.animCtrl.GetAnimDuration(AnimState.die));
			break;
		}
		}
	}

	public BaseUnitView GetCore()
	{
		return _core;
	}

	public bool CheckHadLeg()
	{
		bool isDead = _leftLeg.model.IsDead;
		bool isDead2 = _rightLeg.model.IsDead;
		return !isDead || !isDead2;
	}

	public bool CheckIsSelf(int dynamicId)
	{
		return _leftLeg.model.dynamicId == dynamicId || _rightLeg.model.dynamicId == dynamicId || _core.model.dynamicId == dynamicId;
	}
}
