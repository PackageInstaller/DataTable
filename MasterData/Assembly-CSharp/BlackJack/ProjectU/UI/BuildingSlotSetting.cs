using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class BuildingSlotSetting : MonoBehaviour
{
	[Tooltip("建筑类型")]
	public HomeBuildingType BuildType;

	[Tooltip("朝向")]
	public float FaceYDir;

	private Transform m_hudRoot;

	private void OnDrawGizmos()
	{
		Gizmos.DrawCube(gameObject.transform.position, Vector3.one * 0.5f);
	}

	public Transform HudRoot()
	{
		if (m_hudRoot == null)
		{
			m_hudRoot = base.gameObject.transform.Find("HudRoot");
			if (m_hudRoot == null)
			{
				GameObject gameObject = GameObjectUtility.FindChildGameObject_R(base.gameObject.gameObject, "HudRoot");
				if (gameObject != null)
				{
					m_hudRoot = gameObject.transform;
				}
			}
		}
		if (m_hudRoot == null)
		{
			m_hudRoot = base.gameObject.transform;
		}
		return m_hudRoot;
	}
}
