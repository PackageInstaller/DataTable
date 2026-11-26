using Azur.Gameplay.Core.Asset;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public struct CameraStateConfig
{
	public int index;

	public int priority;

	public EWorldCameraType type;

	public string path;

	public AssetOperation assetHandle;

	public float fov;

	public float dis;

	public float followDistanceMin;

	public float followDistanceMax;

	public float rotateAngleX;

	public float rotateAngleY;

	public GameObject obj;

	public Vector3 offset;
}
