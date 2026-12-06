using Framework.Helper;
using UnityEngine;

namespace GameLogic.GameModules.WorldModule;

public class TriggerFuncAirWallEffect : TriggerFunc
{
	private static readonly string _NAME_EFFECT = ActionEvent_effect.SRC_PATH + "Effect_Airwall_02";

	private static readonly float _EFFECT_HEIGHT = 0f;

	private CommonEffect _effect;

	private Transform _ccTransForm;

	public override void Dispose()
	{
	}

	public override void Update()
	{
		if (_trigger != null && _ccTransForm != null && _effect != null)
		{
			Vector3 vector = _trigger.transform.position + _trigger.transform.rotation * Vector3.left * _col.bounds.extents.x;
			Vector3 vector2 = _trigger.transform.position + _trigger.transform.rotation * Vector3.right * _col.bounds.extents.x;
			Vector3 vector3 = vector + Vector3.Project(_ccTransForm.position - vector, vector2 - vector);
			_effect.transform.position = new Vector3(vector3.x, _EFFECT_HEIGHT, vector3.z);
			_effect.transform.rotation = _col.transform.rotation;
		}
	}

	public override bool CharacterEnter(Character character, Collider other)
	{
		return true;
	}

	public override void CharacterExit(Character character, Collider other)
	{
	}

	public override void ColliderEnter(Collider other)
	{
		if (!(other == null) && !(_col == null))
		{
			_ccTransForm = other.transform;
			if (_effect != null)
			{
				_effect.Term();
				_effect = null;
			}
			_effect = MonoSingleton<EffectMgr>.Get().PlayEffect(_NAME_EFFECT, null);
			if (_effect == null)
			{
				_ccTransForm = null;
			}
			else if (_trigger != null && _ccTransForm != null)
			{
				Vector3 vector = _trigger.transform.position + _trigger.transform.rotation * Vector3.left * _col.bounds.extents.x;
				Vector3 vector2 = _trigger.transform.position + _trigger.transform.rotation * Vector3.right * _col.bounds.extents.x;
				Vector3 vector3 = vector + Vector3.Project(_ccTransForm.position - vector, vector2 - vector);
				_effect.transform.position = new Vector3(vector3.x, _EFFECT_HEIGHT, vector3.z);
				_effect.transform.rotation = _col.transform.rotation;
			}
		}
	}

	public override void ColliderExit(Collider other)
	{
		_ccTransForm = null;
		if (_effect != null)
		{
			_effect.Term();
			_effect = null;
		}
	}
}
