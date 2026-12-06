using System;
using UnityEngine;

[Serializable]
public class CharacterSceneSettingData : ScriptableObject
{
	public Vector3 Camera_position;

	public Quaternion Camera_rotation;

	public float Camera_fov;

	public bool Camera_orthographic;

	public float Camera_orthographicSize;

	public CameraClearFlags Camera_clearFlag;

	public Color Camera_backgroundColor;

	public Quaternion Light_rotation;

	public Color Light_color;

	public float Light_intensity;
}
