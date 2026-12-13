using BlackJack.BJFramework.Runtime.Resource;
using UnityEngine;

public class WorldMapCameraSettingData : ScriptableObject
{
	[Header("相机的的初始旋转")]
	public float m_defaultRotation;

	[Header("相机的的fieldOfView")]
	public float m_defaultFieldView = 45f;

	[Header("世界地图的宽")]
	public float m_mapWidth = 160f;

	[Header("世界地图x的位移")]
	public float m_mapOffSetX = 70f;

	[Header("世界地图的高")]
	public float m_mapHeight = 160f;

	[Header("世界地图Y的位移")]
	public float m_mapOffSetY = 50f;

	private static WorldMapCameraSettingData m_instance;

	public static WorldMapCameraSettingData Instance
	{
		get
		{
			if (m_instance == null)
			{
				string text = "Assets/GameProject/RuntimeAssets/UI/Worldmap/Config/WorldMapCameraSettingData.asset";
				WorldMapCameraSettingData worldMapCameraSettingData = ResourceManager.Instance.LoadAssetSync<WorldMapCameraSettingData>(text);
				if (worldMapCameraSettingData != null)
				{
					m_instance = worldMapCameraSettingData;
				}
			}
			return m_instance;
		}
	}
}
