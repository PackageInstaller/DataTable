using System;
using System.Collections.Generic;
using UnityEngine;

namespace GF.DarKov.Test;

public class ShootTest : MonoBehaviour
{
	[Serializable]
	public class AttributeData
	{
		public KPNIDJECOML type;

		public uint value;

		public AttributeData(KPNIDJECOML PAPJDGEPNMB, uint IMBDBDFDNLH)
		{
			type = PAPJDGEPNMB;
			value = IMBDBDFDNLH;
		}
	}

	public enum KOGDONPMIGF
	{
		AverageRandom,
		ContinuousShaking
	}

	public Transform firePoint;

	public List<AttributeData> attributes = new List<AttributeData>
	{
		new AttributeData(KPNIDJECOML.Fusillade, 1u),
		new AttributeData(KPNIDJECOML.BulletOneShot, 1u),
		new AttributeData(KPNIDJECOML.BulletSpeed, 100u),
		new AttributeData(KPNIDJECOML.FireRate, 20u),
		new AttributeData(KPNIDJECOML.AimSpeed, 1000u),
		new AttributeData(KPNIDJECOML.HipFireSpreadIni, 300u),
		new AttributeData(KPNIDJECOML.HipFireSpreadMax, 500u),
		new AttributeData(KPNIDJECOML.AdsFireSpreadIni, 100u),
		new AttributeData(KPNIDJECOML.AdsFireSpreadMax, 250u),
		new AttributeData(KPNIDJECOML.CrosshairsSpread, 1200u),
		new AttributeData(KPNIDJECOML.CrosshairsShrinkSpeed, 500u)
	};

	public Vector2Int recoilHorizontalRandom = new Vector2Int(-800, 800);

	public Vector2Int recoilVerticalRandom = new Vector2Int(-800, 1200);

	public KOGDONPMIGF spreadCalType;

	private Dictionary<KPNIDJECOML, AttributeData> IJNNMEGECHA = new Dictionary<KPNIDJECOML, AttributeData>();

	[Space]
	[Header("以下为运行变量，无法修改")]
	public bool _isFire;

	public bool _fireCooldown;

	public float _fireCountDown;

	public float _bulletLifeTime = 1f;

	public bool _isAim;

	public float _aimTime;

	public uint _spreadMin;

	public uint _spreadMax;

	public uint _currentHorizontalSpreadRange;

	private int KHMJNBDLJNL;

	public float _currentHorizontalPercent;

	public float _currentVerticalPercent;

	private void OLDDPPFABDO(bool PBCPLAOCKAP)
	{
		if (PBCPLAOCKAP)
		{
			if (_currentHorizontalSpreadRange > _spreadMax)
			{
				_currentHorizontalSpreadRange = _spreadMax;
			}
			else if (_currentHorizontalSpreadRange < _spreadMax)
			{
				_currentHorizontalSpreadRange = _currentHorizontalSpreadRange * IJNNMEGECHA.get_Item(KPNIDJECOML.CrosshairsSpread).value / 1000;
			}
			float num = (float)UnityEngine.Random.Range(recoilHorizontalRandom.x, recoilHorizontalRandom.y) / 1000f;
			float num2 = (float)UnityEngine.Random.Range(recoilVerticalRandom.x, recoilVerticalRandom.y) / 1000f;
			if (spreadCalType == KOGDONPMIGF.ContinuousShaking)
			{
				_currentHorizontalPercent += num / 2f;
				if (_currentHorizontalPercent <= (float)recoilHorizontalRandom.x / 1000f || _currentHorizontalPercent >= (float)recoilHorizontalRandom.y / 1000f)
				{
					_currentHorizontalPercent -= num;
				}
				_currentVerticalPercent += num2 / 2f;
				if (_currentVerticalPercent <= (float)recoilVerticalRandom.x / 1000f || _currentVerticalPercent >= (float)recoilVerticalRandom.y / 1000f)
				{
					_currentVerticalPercent -= num2;
				}
			}
			else
			{
				_currentHorizontalPercent = num;
				_currentVerticalPercent = num2;
			}
		}
		else if (_currentHorizontalSpreadRange < _spreadMin)
		{
			_currentHorizontalSpreadRange = _spreadMin;
		}
		else if (_currentHorizontalSpreadRange > _spreadMin)
		{
			_currentHorizontalSpreadRange -= (uint)((float)IJNNMEGECHA.get_Item(KPNIDJECOML.CrosshairsShrinkSpeed).value * Time.deltaTime);
		}
	}

	private void Awake()
	{
		foreach (AttributeData attribute in attributes)
		{
			IJNNMEGECHA.Add(attribute.type, attribute);
		}
		_spreadMin = IJNNMEGECHA.get_Item(KPNIDJECOML.HipFireSpreadIni).value;
		_spreadMax = IJNNMEGECHA.get_Item(KPNIDJECOML.HipFireSpreadMax).value;
	}

	private void MGKGKLHBNBM()
	{
		if (IJNNMEGECHA.get_Item(KPNIDJECOML.Fusillade).value == 0)
		{
			_fireCountDown = -1f;
		}
		else
		{
			_fireCountDown = 1f / (float)IJNNMEGECHA.get_Item(KPNIDJECOML.FireRate).value;
		}
		for (int i = 0; i < IJNNMEGECHA.get_Item(KPNIDJECOML.BulletOneShot).value; i++)
		{
			OLDDPPFABDO(PBCPLAOCKAP: true);
			Bullet bullet = BulletManager.LGFCGMDCJPN();
			bullet.transform.position = firePoint.position;
			bullet.transform.rotation = MAIPLFHLPOF();
			bullet.FEFCMDCNIAL(IJNNMEGECHA.get_Item(KPNIDJECOML.BulletSpeed).value, _bulletLifeTime);
		}
		if (IJNNMEGECHA.get_Item(KPNIDJECOML.Fusillade).value == 0)
		{
			_fireCooldown = true;
		}
	}

	private Quaternion MAIPLFHLPOF()
	{
		Vector3 euler = new Vector3(_currentVerticalPercent * (float)KHMJNBDLJNL / 20f, _currentHorizontalPercent * (float)_currentHorizontalSpreadRange / 20f, 0f);
		return firePoint.rotation * Quaternion.Euler(euler);
	}

	private void Update()
	{
		if (Input.GetMouseButtonDown(0))
		{
			_isFire = true;
		}
		else if (Input.GetMouseButtonUp(0))
		{
			if (IJNNMEGECHA.get_Item(KPNIDJECOML.Fusillade).value == 0)
			{
				_fireCooldown = false;
			}
			_isFire = false;
		}
		if (Input.GetMouseButtonDown(1))
		{
			_isAim = true;
			if (_aimTime == 0f)
			{
				_aimTime = (float)IJNNMEGECHA.get_Item(KPNIDJECOML.AimSpeed).value / 1000f;
			}
			else
			{
				_aimTime = (float)IJNNMEGECHA.get_Item(KPNIDJECOML.AimSpeed).value / 1000f - _aimTime;
			}
		}
		else if (Input.GetMouseButtonUp(1))
		{
			_isAim = false;
			if (_aimTime == 0f)
			{
				_aimTime = (float)IJNNMEGECHA.get_Item(KPNIDJECOML.AimSpeed).value / 1000f;
			}
			else
			{
				_aimTime = (float)IJNNMEGECHA.get_Item(KPNIDJECOML.AimSpeed).value / 1000f - _aimTime;
			}
		}
		if (_fireCountDown > 0f)
		{
			_fireCountDown -= Time.deltaTime;
			_fireCooldown = _fireCountDown > 0f;
		}
		if (_aimTime > 0f)
		{
			_aimTime -= Time.deltaTime;
			if (_aimTime < 0f)
			{
				_aimTime = 0f;
			}
			float t = _aimTime * 1000f / (float)IJNNMEGECHA.get_Item(KPNIDJECOML.AimSpeed).value;
			if (_isAim)
			{
				_spreadMin = (uint)Mathf.Lerp(IJNNMEGECHA.get_Item(KPNIDJECOML.AdsFireSpreadIni).value, IJNNMEGECHA.get_Item(KPNIDJECOML.HipFireSpreadIni).value, t);
				_spreadMax = (uint)Mathf.Lerp(IJNNMEGECHA.get_Item(KPNIDJECOML.AdsFireSpreadMax).value, IJNNMEGECHA.get_Item(KPNIDJECOML.HipFireSpreadMax).value, t);
			}
			else
			{
				_spreadMin = (uint)Mathf.Lerp(IJNNMEGECHA.get_Item(KPNIDJECOML.HipFireSpreadIni).value, IJNNMEGECHA.get_Item(KPNIDJECOML.AdsFireSpreadIni).value, t);
				_spreadMax = (uint)Mathf.Lerp(IJNNMEGECHA.get_Item(KPNIDJECOML.HipFireSpreadMax).value, IJNNMEGECHA.get_Item(KPNIDJECOML.AdsFireSpreadMax).value, t);
			}
		}
		if (_isFire && !_fireCooldown)
		{
			MGKGKLHBNBM();
		}
		else
		{
			OLDDPPFABDO(PBCPLAOCKAP: false);
		}
	}
}
