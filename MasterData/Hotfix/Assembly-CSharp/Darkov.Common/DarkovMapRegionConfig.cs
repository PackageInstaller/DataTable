using System;
using UnityEngine;

namespace Darkov.Common;

[Serializable]
public class DarkovMapRegionConfig
{
	public uint regionId;

	public string displayName;

	public Vector2 sceneMin;

	public Vector2 sceneSize = new Vector2(100f, 100f);

	public string mapSpritePath;

	public float zoomMin = 0.6f;

	public float zoomDefault = 1f;

	public float zoomMax = 2.5f;

	public float minimapScale = 1f;

	public HAKPNEIAJMI displayType;

	public int renderWidth = 1024;

	public bool IFJABGMAMOB(Vector3 NMKNAJPAIIM)
	{
		if (sceneSize.x > 0f && sceneSize.y > 0f && NMKNAJPAIIM.x >= sceneMin.x && NMKNAJPAIIM.x <= sceneMin.x + sceneSize.x && NMKNAJPAIIM.z >= sceneMin.y)
		{
			return NMKNAJPAIIM.z <= sceneMin.y + sceneSize.y;
		}
		return false;
	}
}
