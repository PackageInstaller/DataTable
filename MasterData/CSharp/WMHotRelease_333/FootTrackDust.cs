using UnityEngine;

public class FootTrackDust : HotBehaviour
{
	public ParticleSystem PSTrack;

	public ParticleSystem PSDust;

	private float _trackOffset = 0.2f;

	private float _startSize = 0.2f;

	private float _footdist = 0.15f;

	private float _fowardOffset = 0.2f;

	public bool needShow;

	private Transform _unit;

	private float _lastPlayTime = -1f;

	private bool _destroyed;

	public static FootTrackDust Create(Transform parent, Transform unit)
	{
		Transform transform = Common.AddChild(parent, "Battle/FootTrackAndDust/FootTrackAndDust");
		FootTrackDust hotComponent = transform.gameObject.GetHotComponent<FootTrackDust>();
		hotComponent.Init(unit);
		return hotComponent;
	}

	private void Init(Transform unit)
	{
		_unit = unit;
	}

	private void Emit()
	{
		Vector3 position = _unit.position;
		if (Physics.Raycast(position + new Vector3(0f, 5f, 0f), -_unit.up * 5f, out var hitInfo, 10f, 1 << LayerDefine.LayerMap))
		{
			ParticleSystem.EmitParams emitParams = new ParticleSystem.EmitParams
			{
				rotation3D = (Quaternion.FromToRotation(-_unit.forward, hitInfo.normal) * _unit.rotation).eulerAngles,
				position = new Vector3(position.x, hitInfo.point.y + _trackOffset, position.z) + _unit.forward * _fowardOffset + _unit.right * _footdist,
				startSize = _startSize
			};
			PSTrack.Emit(emitParams, 1);
			ParticleSystem.EmitParams emitParams2 = new ParticleSystem.EmitParams
			{
				rotation3D = (Quaternion.FromToRotation(-_unit.forward, hitInfo.normal) * _unit.rotation).eulerAngles,
				position = new Vector3(position.x, hitInfo.point.y + _trackOffset, position.z) - _unit.forward * _fowardOffset - _unit.right * _footdist,
				startSize = _startSize
			};
			PSTrack.Emit(emitParams2, 1);
			ParticleSystem.EmitParams emitParams3 = new ParticleSystem.EmitParams
			{
				position = new Vector3(position.x, hitInfo.point.y + _trackOffset, position.z) + _unit.forward * _fowardOffset * Random.Range(2, -2) + _unit.right * _footdist * Random.Range(2, -2),
				startSize = 0.4f
			};
			PSDust.Emit(emitParams3, 3);
			ParticleSystem.EmitParams emitParams4 = new ParticleSystem.EmitParams
			{
				position = new Vector3(position.x, hitInfo.point.y + _trackOffset, position.z) - _unit.forward * _fowardOffset * Random.Range(2, -2) - _unit.right * _footdist * Random.Range(2, -2),
				startSize = 0.4f
			};
			PSDust.Emit(emitParams4, 3);
		}
	}

	public override void Update()
	{
		if (_unit == null && !_destroyed)
		{
			_destroyed = true;
			Object.Destroy(gameObject);
		}
		else if (needShow)
		{
			float tick = Common.Tick;
			if (!(_lastPlayTime > 0f) || !(tick - _lastPlayTime < 0.3f))
			{
				_lastPlayTime = tick;
				transform.position = _unit.transform.position;
				Emit();
			}
		}
	}
}
