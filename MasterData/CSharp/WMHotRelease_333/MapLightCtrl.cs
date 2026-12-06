using System;
using System.Runtime.CompilerServices;
using UnityEngine;

public class MapLightCtrl : ILitIntensity
{
	private MapCtrl _mapCtrl;

	private Transform _mapTransform;

	private Transform _groundLightTs;

	private Transform _rolePointLightTs;

	private Light _rolePointLight;

	private Light _groundPointLight;

	private Light directionalLight;

	private const float MAX_GROUND_LIGHT_RANGE = 3f;

	private float _originGroundLightRange;

	private const float GROUND_RANGE_BIG = 2f;

	public static MapLightCtrl inst
	{
		[CompilerGenerated]
		get
		{
			return MapCtrl.inst.mapLightCtrl;
		}
	}

	public MapLightCtrl(MapCtrl mapCtrl)
	{
		_mapCtrl = mapCtrl;
		_mapTransform = mapCtrl.transform;
	}

	public void Destroy()
	{
	}

	public void LoadMapLight(string artId, bool useMapVillage)
	{
		_groundLightTs = Common.AddChild(_mapTransform, "UIPrefabsInMap/InMap/PointLightForGround.prefab");
		_groundLightTs.position = Define.HIDE_POS;
		_groundPointLight = _groundLightTs.GetComponentInChildren<Light>();
		_originGroundLightRange = _groundPointLight.range;
		_rolePointLightTs = Common.AddChild(_mapTransform, "UIPrefabsInMap/InMap/PointLightForRole.prefab");
		_rolePointLightTs.position = Define.HIDE_POS;
		_rolePointLight = _rolePointLightTs.GetComponentInChildren<Light>();
		try
		{
			if (useMapVillage)
			{
				Common.AddChild(_mapTransform, "Scenes/BattleMapData/BakeLight/LightBake_" + artId);
			}
			GameObject gameObject = GameObject.Find("Directional Light");
			directionalLight = gameObject.GetComponent<Light>();
			if (directionalLight != null)
			{
				BattleLitIntensity.ORIGIN_LIGHT_INTENSITY = directionalLight.intensity;
			}
		}
		catch
		{
		}
	}

	public void LightOnForRole(BaseUnitCtrl target)
	{
		if (target.model.isBlock)
		{
			return;
		}
		try
		{
			LightOnForRoleInternalV2(target);
		}
		catch (Exception ex)
		{
			Debug.LogError("灯光逻辑错误1：" + ex.ToString());
		}
	}

	private void LightOnForRoleInternalV2(BaseUnitCtrl target)
	{
		Transform headAnchor = target.view.headAnchor;
		_rolePointLightTs.SetParent(headAnchor);
		_rolePointLightTs.localPosition = Vector3.zero;
		_groundLightTs.SetParent(target.transform);
		if (target.model.isBigUnit)
		{
			_groundPointLight.range = 2f;
			_groundLightTs.localPosition = new Vector3(1f, 0f, -1f);
		}
		else
		{
			_groundPointLight.range = _originGroundLightRange;
			_groundLightTs.localPosition = Vector3.zero;
		}
	}

	public void LightOnForRole(Vector3 position)
	{
		try
		{
			_rolePointLightTs.position = position;
			_groundLightTs.position = position;
		}
		catch (Exception ex)
		{
			Debug.LogError("灯光逻辑错误2：" + ex.ToString());
		}
	}

	public void EnhanceGroundLight()
	{
		_groundPointLight.range = 3f;
	}

	public void RevertGroundLight()
	{
		_groundPointLight.range = _originGroundLightRange;
	}

	public void LightOffForRole(bool quickly = false)
	{
		try
		{
			HidePointLight(_rolePointLightTs);
			HidePointLight(_groundLightTs);
		}
		catch (Exception ex)
		{
			Debug.LogError("灯光逻辑错误3：" + ex.ToString());
		}
	}

	private void HidePointLight(Transform lightTs)
	{
		lightTs.SetParent(_mapTransform);
		lightTs.position = Define.HIDE_POS;
	}

	public void LitIntensity(float percent)
	{
		if (directionalLight != null)
		{
			directionalLight.intensity = BattleLitIntensity.inst.LightIntensityByPercent(percent);
		}
	}

	public void Revert()
	{
		if (directionalLight != null)
		{
			directionalLight.intensity = BattleLitIntensity.ORIGIN_LIGHT_INTENSITY;
		}
	}
}
