using Framework.Helper;
using GameLogic.GameModules.CombatModule;
using UnityEngine;

public class AirWallTouchControl : MonoBehaviour
{
	private static readonly string SHADER_PROPERTY_CHARACTERPOS = "_MaskCenter";

	private Material _mat;

	private DCombater _player;

	private Vector4 _basePos = Vector4.zero;

	private Vector4 _rtPos = Vector4.zero;

	private void Awake()
	{
		Renderer component = GetComponent<Renderer>();
		_mat = component.material;
		_player = Singleton<DCombatManager>.Get().GetManualCombater();
		if (_mat != null)
		{
			_basePos = new Vector4(0f, 1.5f, float.PositiveInfinity, 0f);
			_rtPos = _basePos;
		}
	}

	private void Update()
	{
		CheckInRange();
	}

	private void CheckInRange()
	{
		if (!(_mat == null))
		{
			if (_player == null || !_player.InManual || !_player.Alive)
			{
				_player = Singleton<DCombatManager>.Get().GetManualCombater();
			}
			if (_player != null && _player.BindChar != null && _player.BindChar.ActiveModel != null)
			{
				CommonModel activeModel = _player.BindChar.ActiveModel;
				_rtPos.x = activeModel.transform.position.x;
				_rtPos.z = activeModel.transform.position.z;
				_mat.SetVector(SHADER_PROPERTY_CHARACTERPOS, _rtPos);
			}
			else
			{
				_rtPos = _basePos;
				_mat.SetVector(SHADER_PROPERTY_CHARACTERPOS, _rtPos);
			}
		}
	}
}
