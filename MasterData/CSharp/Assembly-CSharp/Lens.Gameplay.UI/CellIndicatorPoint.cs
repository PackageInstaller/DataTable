using System;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellIndicatorPoint : UIModule
{
	private enum DistanceStateEnum
	{
		None,
		Small,
		Mid,
		Big
	}

	private enum AttackStateEnum
	{
		Idle = 0,
		AttackPrepare = 1,
		Attacking = 2,
		None = 4
	}

	protected class Const
	{
		public static string anchoredPos_small = "anchoredPos_small";

		public static string anchoredPos_noSmall = "anchoredPos_noSmall";

		public static string angel_small = "angel_small";

		public static string angel_noSmall = "angel_noSmall";

		public static string scale_medium = "scale_medium";

		public static string scale_big = "scale_big";

		public static string active_smallIcon = "active_smallIcon";

		public static string active_middleIcon = "active_middleIcon";

		public static string active_bigIcon = "active_bigIcon";

		public static string active_noSmall = "active_noSmall";

		public static string color_smallIcon = "color_smallIcon";

		public static string color_noSmall = "color_noSmall";

		public static string color_point1 = "color_point1";

		public static string color_point2 = "color_point2";
	}

	private static readonly Color ColorNormal = Color.white;

	private static readonly Color ColorAttackPrepare = new Color(250f / 255f, 79f / 255f, 80f / 255f);

	private static readonly Color ColorAttack = new Color(250f / 255f, 79f / 255f, 80f / 255f);

	private float _minDistance;

	private float _midDistance;

	private float _maxDistance;

	private DistanceStateEnum _distanceState;

	private AttackStateEnum _attackState = AttackStateEnum.None;

	private float _indicatorFlashFrequency;

	public MonsterEntity.IndicatorInfo indicatorInfo;

	private LIndicatorEllipseHudInfo _mediumIndicatorInfo;

	private LIndicatorEllipseHud _mediumIndicatorHud;

	private LIndicatorEllipseHudInfo _bigIndicatorInfo;

	private LIndicatorEllipseHud _bigIndicatorHud;

	private TimerComponent _timer;

	public override void Created()
	{
		_timer = AddComponent<TimerComponent>();
		_minDistance = TDGameTable.QueryInt(ConstType.INDICATOR_TYPE_DISTANCE_1);
		_midDistance = TDGameTable.QueryInt(ConstType.INDICATOR_TYPE_DISTANCE_2);
		_maxDistance = TDGameTable.QueryInt(ConstType.INDICATOR_TYPE_DISTANCE_3);
		_indicatorFlashFrequency = BattleConfigManager.Data.indicatorFlashFrequency;
		_mediumIndicatorInfo = bind.GetComponent<LIndicatorEllipseHudInfo>("mediumIndicatorInfo");
		_mediumIndicatorHud = bind.GetComponent<LIndicatorEllipseHud>("mediumIndicatorHud");
		_bigIndicatorInfo = bind.GetComponent<LIndicatorEllipseHudInfo>("bigIndicatorInfo");
		_bigIndicatorHud = bind.GetComponent<LIndicatorEllipseHud>("bigIndicatorHud");
	}

	public void RefreshView(MonsterEntity.IndicatorInfo indicatorInfo, RectTransform parentTrans)
	{
		this.indicatorInfo = indicatorInfo;
		bool distanceStateChange = RefreshIndicatorIcon(indicatorInfo.distance);
		RefreshIndicatorState((AttackStateEnum)indicatorInfo.state, distanceStateChange);
		RefreshIndicatorPosAndAngle(indicatorInfo.indicatorPosition, indicatorInfo.indicatorAngle, parentTrans);
	}

	public void Reset()
	{
		_distanceState = DistanceStateEnum.None;
		_attackState = AttackStateEnum.None;
		gameObject.ActiveTrans(isActive: false);
		ClearTimer();
	}

	private bool RefreshIndicatorIcon(float distance)
	{
		DistanceStateEnum distanceStateEnum = DistanceStateEnum.None;
		distanceStateEnum = ((distance < _minDistance) ? DistanceStateEnum.Big : ((!(distance < _midDistance)) ? DistanceStateEnum.Small : DistanceStateEnum.Mid));
		if (_distanceState == distanceStateEnum)
		{
			return false;
		}
		_distanceState = distanceStateEnum;
		bind.SetBool(Const.active_smallIcon, _distanceState == DistanceStateEnum.Small);
		bind.SetBool(Const.active_middleIcon, _distanceState == DistanceStateEnum.Mid);
		bind.SetBool(Const.active_bigIcon, _distanceState == DistanceStateEnum.Big);
		bind.SetBool(Const.active_noSmall, _distanceState != DistanceStateEnum.Small);
		return true;
	}

	private void RefreshIndicatorState(AttackStateEnum state, bool distanceStateChange)
	{
		if (_attackState != state || distanceStateChange)
		{
			ClearTimer();
			_attackState = state;
			switch (_distanceState)
			{
			case DistanceStateEnum.Small:
				RefreshSmallIconState();
				break;
			case DistanceStateEnum.Mid:
				RefreshMidIconState();
				break;
			case DistanceStateEnum.Big:
				RefreshBigIconState();
				break;
			}
		}
	}

	private void RefreshSmallIconState()
	{
		switch (_attackState)
		{
		case AttackStateEnum.Idle:
			bind.SetColor(Const.color_smallIcon, ColorNormal);
			break;
		case AttackStateEnum.AttackPrepare:
			StartAttackPrepareFlashTimer(DistanceStateEnum.Small);
			break;
		default:
			bind.SetColor(Const.color_smallIcon, ColorAttack);
			break;
		}
	}

	private void RefreshMidIconState()
	{
		switch (_attackState)
		{
		case AttackStateEnum.Idle:
			SetNoSmallColors(ColorNormal);
			SetMediumIndicatorState(isAttack: false, isAttackPrepare: false);
			break;
		case AttackStateEnum.AttackPrepare:
			StartAttackPrepareFlashTimer(DistanceStateEnum.Mid);
			SetMediumIndicatorState(isAttack: false, isAttackPrepare: true);
			break;
		default:
			SetNoSmallColors(ColorAttack);
			SetMediumIndicatorState(isAttack: true, isAttackPrepare: false);
			break;
		}
	}

	private void RefreshBigIconState()
	{
		switch (_attackState)
		{
		case AttackStateEnum.Idle:
			SetNoSmallColors(ColorNormal);
			SetMediumIndicatorState(isAttack: false, isAttackPrepare: false);
			break;
		case AttackStateEnum.AttackPrepare:
			StartAttackPrepareFlashTimer(DistanceStateEnum.Big);
			SetMediumIndicatorState(isAttack: false, isAttackPrepare: true);
			break;
		default:
			SetNoSmallColors(ColorAttack);
			SetMediumIndicatorState(isAttack: true, isAttackPrepare: false);
			break;
		}
	}

	private void SetNoSmallColors(Color color)
	{
		bind.SetColor(Const.color_noSmall, color);
		bind.SetColor(Const.color_point1, color);
		bind.SetColor(Const.color_point2, color);
	}

	private void SetMediumIndicatorState(bool isAttack, bool isAttackPrepare)
	{
		if (_mediumIndicatorInfo != null)
		{
			_mediumIndicatorInfo.isAttack = isAttack;
			_mediumIndicatorInfo.isAttackPrepare = isAttackPrepare;
		}
	}

	private void RefreshIndicatorPosAndAngle(Vector2 screenPos, float angleZ, RectTransform parentTrans)
	{
		RectTransformUtility.ScreenPointToLocalPointInRectangle(parentTrans, screenPos, CameraManager.uiCamera, out var localPoint);
		if (_mediumIndicatorInfo != null && _bigIndicatorInfo != null)
		{
			float angel = MathF.PI / 180f * (180f - angleZ) - MathF.PI / 2f;
			_mediumIndicatorInfo.angel = angel;
			_bigIndicatorInfo.angel = angel;
			if (_mediumIndicatorHud != null)
			{
				_mediumIndicatorHud.SetVerticesDirty();
			}
			if (_bigIndicatorHud != null)
			{
				_bigIndicatorHud.SetVerticesDirty();
			}
		}
		bind.SetVector2(Const.anchoredPos_small, localPoint);
		bind.SetVector2(Const.anchoredPos_noSmall, localPoint);
		bind.SetVector3(Const.angel_small, new Vector3(0f, 0f, 180f - angleZ));
		bind.SetVector3(Const.angel_noSmall, new Vector3(0f, 0f, 180f - angleZ));
	}

	private void StartAttackPrepareFlashTimer(DistanceStateEnum distanceState)
	{
		if (distanceState == DistanceStateEnum.Small)
		{
			_timer.AddTimer("AttackPrepareFlashTimer", (float deltaTime) =>
			{
				bind.SetColor(Const.color_smallIcon, ColorAttackPrepare);
				_timer.AddTimerOnce("AttackPrepareFlashOnceTimer", (float num) =>
				{
					bind.SetColor(Const.color_smallIcon, ColorNormal);
				}, _indicatorFlashFrequency);
			}, _indicatorFlashFrequency * 2f);
			return;
		}
		_timer.AddTimer("AttackPrepareFlashTimer", (float deltaTime) =>
		{
			SetNoSmallColors(ColorAttackPrepare);
			_timer.AddTimerOnce("AttackPrepareFlashOnceTimer", (float num) =>
			{
				SetNoSmallColors(ColorNormal);
			}, _indicatorFlashFrequency);
		}, _indicatorFlashFrequency * 2f);
	}

	private new void ClearTimer()
	{
		if (_timer.FindTimer("AttackPrepareFlashTimer"))
		{
			_timer.RemoveTimer("AttackPrepareFlashTimer");
		}
		if (_timer.FindTimer("AttackPrepareFlashOnceTimer"))
		{
			_timer.RemoveTimer("AttackPrepareFlashOnceTimer");
		}
	}

	public override void OnClose()
	{
		ClearTimer();
	}
}
