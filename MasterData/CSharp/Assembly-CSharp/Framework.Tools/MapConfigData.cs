using System;
using UnityEngine;

namespace Framework.Tools;

[Serializable]
public class MapConfigData
{
	public int mapId;

	public string mapPath;

	public string mapName;

	public Vector2 size = new Vector2(100f, 100f);

	public Vector3 origin = Vector3.zero;

	public Vector3 startPoint = Vector3.zero;

	public Vector3 endPoint = new Vector3(100f, 0f, 100f);

	public float CustomHeight;
}
