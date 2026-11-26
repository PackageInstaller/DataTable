using UnityEngine;
using UnityEngine.Rendering.Azur;

namespace Lens.Gameplay.Tools;

[ExecuteAlways]
public class CameraLocker : MonoBehaviour
{
	public Camera from;

	public Camera to;

	public UniversalAdditionalCameraData fromCamData;

	public UniversalAdditionalCameraData toCamData;

	private const string camName = "CharacterOnly";

	public void Update()
	{
		if (!(from == null) && !(to == null))
		{
			if (fromCamData == null)
			{
				fromCamData = from.GetComponent<UniversalAdditionalCameraData>();
			}
			if (toCamData == null)
			{
				toCamData = to.GetComponent<UniversalAdditionalCameraData>();
			}
			to.transform.position = from.transform.position;
			to.transform.rotation = from.transform.rotation;
			to.clearFlags = from.clearFlags;
			to.fieldOfView = from.fieldOfView;
			to.farClipPlane = from.farClipPlane;
			to.nearClipPlane = from.nearClipPlane;
			to.orthographic = from.orthographic;
			to.orthographicSize = from.orthographicSize;
			to.usePhysicalProperties = from.usePhysicalProperties;
			to.focalLength = from.focalLength;
			to.sensorSize = from.sensorSize;
			to.depth = -100f;
			to.allowHDR = from.allowHDR;
			toCamData.renderShadows = false;
			toCamData.renderType = fromCamData.renderType;
			toCamData.CameraSourceType = fromCamData.CameraSourceType;
			toCamData.volumeLayerMask = 0;
			toCamData.volumeTrigger = fromCamData.volumeTrigger;
			toCamData.renderPostProcessing = false;
			to.cullingMask = 1 << LayerMask.NameToLayer("Character");
			to.clearFlags = CameraClearFlags.Color;
			to.backgroundColor = Color.black;
			to.tag = "CharacterOnly";
		}
	}
}
