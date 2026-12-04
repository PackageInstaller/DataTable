using System;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

[CreateAssetMenu(fileName = "SceneLightmapConfig", menuName = "Create Scriptable Config/SceneLightmapConfig")]
public class SceneLightmapConfig : ScriptableObject
{
	[Serializable]
	public class LightmapData
	{
		public Texture2D lightmapColor;

		public Texture2D lightmapDir;

		public Texture2D shadowMask;
	}

	[Serializable]
	public class SceneObjectModify
	{
		public string gameObjectPath;

		public bool isActive;
	}

	public Material skyBoxMateial;

	public LightmapData[] lightmapDatas;

	public SceneObjectModify[] sceneObjectModifies;
}
