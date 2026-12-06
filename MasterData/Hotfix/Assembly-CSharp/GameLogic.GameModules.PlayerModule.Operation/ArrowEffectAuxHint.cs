using Framework.Helper;
using GameLogic.GameModules.CombatModule;
using GameLogic.UI;
using UnityEngine;

namespace GameLogic.GameModules.PlayerModule.Operation;

public class ArrowEffectAuxHint : AuxHintBase
{
	private static readonly string CHARGE_EFFECT_PATH = "Prefab/Effect/";

	private DCombater _owner;

	private float _smooth0;

	private float _smooth1 = GlobalConfig.GetFloat(GlobalConfigKey.GLOBAL_CONFIG_LONGPRESS_MOVE_SENSITIVITY);

	private Transform _currentHit;

	private CommonEffect _effect;

	public override void InitData(DCombater owner, OpHintGroup group)
	{
		base.InitData(owner, group);
		_owner = owner;
		FixAngle();
		_inited = true;
	}

	protected override void Draw(OpHintData data)
	{
		if (_effect != null)
		{
			Object.Destroy(_effect.gameObject);
		}
		_effect = MonoSingleton<EffectMgr>.Get().PlayEffect(CHARGE_EFFECT_PATH + data.show, gameObject.transform);
	}

	protected override void Move()
	{
		_angle = 0f;
		Transform transform = _owner.BindChar?.ActiveModel?.transform;
		if (transform == null)
		{
			return;
		}
		Vector2 axis = (_owner.InManual ? MonoSingleton<WorldTargetInput>.Get().GetControlAxis(ControlAxis.Left, _owner.BindChar) : Vector2.zero);
		Vector2 vector = Vector2.zero;
		if (MonoSingleton<VrJoyStick>.Valid())
		{
			vector = MonoSingleton<VrJoyStick>.Get().LatestDir;
		}
		if (vector.magnitude > VrJoyStick.THRESHOLD)
		{
			Vector3 normalized = MonoSingleton<WorldCameraCradle>.Get().AxisToDirInWorld(axis).normalized;
			_angle = Vector3.SignedAngle(base.transform.forward, normalized, base.transform.up);
			_angle = ((_angle > 0f) ? (_angle - 180f) : (_angle + 180f));
			_sensitivity = _smooth0;
			return;
		}
		if (_currentHit != null)
		{
			_sensitivity = _smooth0;
		}
		else
		{
			_sensitivity = _smooth0;
		}
		Vector3 zero = Vector3.zero;
		float angle = Vector3.SignedAngle(to: (_mgr.HitPoint != null) ? (_mgr.HitBody.position - transform.position) : ((!(_currentHit != null)) ? transform.forward : base.transform.forward), from: base.transform.forward, axis: base.transform.up);
		if ((_mgr.HitPoint != null && _currentHit != _mgr.HitPoint) || _mgr.HitPoint == null)
		{
			_currentHit = _mgr.HitPoint;
			_angle = angle;
		}
	}

	protected override void Dispose()
	{
		base.Dispose();
		if (_effect != null)
		{
			Object.Destroy(_effect.gameObject);
		}
	}

	private void FixAngle()
	{
		Move();
		transform.Rotate(0f, _angle, 0f);
		_angle = 0f;
	}
}
