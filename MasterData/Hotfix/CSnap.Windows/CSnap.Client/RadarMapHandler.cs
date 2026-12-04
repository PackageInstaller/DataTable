using System.Collections.Generic;
using UnityEngine;

namespace CSnap.Client;

public class RadarMapHandler : AbstractMapHandler
{
	private GameObject Light;

	protected override eMapControllerId GetMapId()
	{
		return eMapControllerId.Minimap;
	}

	public RadarMapHandler(MapStyle style, float blipScale)
		: base(style)
	{
		if (style == MapStyle.MapMinimap)
		{
			CurScaleFactor = 0.3f;
			CurBlipScaleFactor = 2.5f;
		}
		else
		{
			CurScaleFactor = 1f;
			CurBlipScaleFactor = blipScale;
		}
	}

	public void ChangeMapstyle(MapStyle style, float blipScale)
	{
		mInitMapStyle = style;
		if (style == MapStyle.MapMinimap)
		{
			CurScaleFactor = 0.3f;
			CurBlipScaleFactor = 2.2f;
		}
		else
		{
			CurScaleFactor = 1f;
			CurBlipScaleFactor = blipScale;
		}
		mMapPostion = Vector2.zero;
		mMapScale = Vector2.zero;
		transelementContainer.localScale = Vector3.one * CurScaleFactor;
		SetMapScale(CurScaleFactor);
		transcontainer.GetComponent<RectTransform>().anchoredPosition = Vector3.zero;
		transcontainer.localEulerAngles = Vector3.zero;
		foreach (BlipObject value2 in mBlipObjectDic.Values)
		{
			value2.transform.localScale = Vector3.one * CurBlipScaleFactor;
		}
		foreach (EnemyBlipObject value3 in mEnemyBlipObjectDic.Values)
		{
			value3.transform.localScale = Vector3.one * CurBlipScaleFactor;
		}
		foreach (TurretBlipObject value4 in mTurretBlipObjectDic.Values)
		{
			value4.transform.localScale = Vector3.one * CurBlipScaleFactor;
		}
		foreach (KeyValuePair<uint, InteractBlipObject> item in mInteractBlipObjectDic)
		{
			navigationController.InteractDic.TryGetValue(item.Key, out var value);
			Vector3 localScale;
			if (mInitMapStyle != MapStyle.MapMinimap)
			{
				localScale = Vector3.one * CurBlipScaleFactor;
			}
			else
			{
				localScale = ((value.InteractSubType != 5) ? (Vector3.one * CurBlipScaleFactor) : (new Vector3(1.2f, 1.2f, 1.2f) * CurBlipScaleFactor));
			}
			item.Value.transform.localScale = localScale;
		}
		if (mMissionBlipObject != null)
		{
			mMissionBlipObject.transform.localScale = Vector3.one * CurBlipScaleFactor;
		}
		lastUpdateFrame = 0u;
	}

	public void SetMiniMapToPortal(GameObject light)
	{
		Light = light;
	}

	public override void CreateInteract(uint dataID)
	{
		base.CreateInteract(dataID);
		Light.gameObject.SetActive(value: true);
	}

	public override void RemoveInteract(uint dataID)
	{
		base.RemoveInteract(dataID);
		if (Light != null)
		{
			UIUtils.SetActive(Light.gameObject, flag: false);
		}
	}

	protected override void SwitchRadarToRound(MapStyle mapStyle)
	{
		if (_mapModifier == null || mapStyle != mMapStyle)
		{
			mMapStyle = mapStyle;
			switch (mapStyle)
			{
			case MapStyle.RadarCircle:
				_mapModifier = new RadarCircleMapModifier();
				_mapModifier.Init(transmask);
				break;
			case MapStyle.RadarSquare:
				_mapModifier = new RadarSquareMapModifier();
				_mapModifier.Init(transmask);
				break;
			case MapStyle.MapMinimap:
				_mapModifier = new MapMinimapModifier();
				_mapModifier.Init(transmask);
				break;
			}
			_mapModifier.ModifierMapState(ref LockRotation, ref KeepCenter);
			ResetMap();
		}
	}

	public override bool CheckInBounds(Vector2 hudPosition, float radius = 0f)
	{
		if (mMapStyle == MapStyle.MapMinimap)
		{
			return true;
		}
		return base.CheckInBounds(hudPosition, radius);
	}
}
