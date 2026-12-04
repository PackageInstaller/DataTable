using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class PlayerExtraSpeedBlock : MonoBehaviour
{
	private const int MaxLimit = 20;

	private static readonly HashSet<PlayerExtraSpeedBlock> _curComponents = new HashSet<PlayerExtraSpeedBlock>();

	[Header("速度角度")]
	[SerializeField]
	private Vector3 _speedEulerAngles;

	[Header("速率大小")]
	[SerializeField]
	private float _speedMagnitude;

	private Vector3 _speed;

	private LayerMask _targetLayer = 128;

	private Collider _collider;

	private void Awake()
	{
		_collider = GetComponent<Collider>();
		if (_collider == null)
		{
			LogGame.LogError("PlayerDetectBlock 配置错误，同节点上没有绑定任何Collider");
		}
		else
		{
			_collider.isTrigger = true;
		}
		_speed = Quaternion.Euler(_speedEulerAngles) * Vector3.forward * _speedMagnitude;
	}

	private void OnEnable()
	{
		if (Singleton<GameplayAreaManager>.Instance.curAreaType == GameplayAreaType.Level)
		{
			LogGame.LogError("PlayerExtraSpeedBlock 仅支持主城，不支持关卡。场景：" + gameObject.scene.name + "，对象：" + name);
		}
		MsgDispatcher.AddListener(MsgEventType.MainCityPlayerAvatarModelWillRelease, OnPlayerAvatarModelWillRelease);
	}

	private void OnTriggerEnter(Collider other)
	{
		if (((1 << other.gameObject.layer) & (int)_targetLayer) != 0)
		{
			_curComponents.Add(this);
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (((1 << other.gameObject.layer) & (int)_targetLayer) != 0)
		{
			_curComponents.Remove(this);
		}
	}

	private void OnDisable()
	{
		MsgDispatcher.RemoveListener(MsgEventType.MainCityPlayerAvatarModelWillRelease, OnPlayerAvatarModelWillRelease);
		_curComponents.Remove(this);
	}

	private void OnPlayerAvatarModelWillRelease()
	{
		_curComponents.Remove(this);
	}

	public static Vector3 GetPlayerExtraSpeed()
	{
		Vector3 zero = Vector3.zero;
		foreach (PlayerExtraSpeedBlock curComponent in _curComponents)
		{
			zero += curComponent._speed;
		}
		return zero;
	}
}
