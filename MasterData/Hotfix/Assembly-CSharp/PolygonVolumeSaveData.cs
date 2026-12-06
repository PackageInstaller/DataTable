using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "PolygonVolumeData", menuName = "Data/PolygonVolumeData")]
public class PolygonVolumeSaveData : ScriptableObject
{
	[Serializable]
	public class VolumeData
	{
		public string volumeName;

		public Vector3 position;

		public Quaternion rotation;

		public Vector3 scale;

		public List<Vector3> vertices = new List<Vector3>();

		public float height;

		public Color displayColor;

		public int layer;

		public string tag;
	}

	public List<VolumeData> volumes = new List<VolumeData>();

	public string saveTime;

	public string sceneName;
}
