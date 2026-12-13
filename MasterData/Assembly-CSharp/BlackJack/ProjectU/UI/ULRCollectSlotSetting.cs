using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using Cinemachine;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

[DisallowMultipleComponent]
public class ULRCollectSlotSetting : MonoBehaviour
{
	[Header("位置得类型")]
	public ULRBoxPosIndex m_type;

	[Header("旋转角度")]
	public Vector3 m_rotation;

	[Header("点击时的动画")]
	public string m_clickAnimationName = "Click";

	[Header("相关联的GameObject,当槽位没有角色时，也隐藏")]
	public GameObject m_relationObj;

	[Header("插槽参数, 如果是英灵，就是英灵id")]
	private int m_p1;

	private GameObject m_hud;

	public int P1 => m_p1;

	public void SetParam(int _1)
	{
		m_p1 = _1;
	}

	private void Awake()
	{
		CinemachineVirtualCamera componentInChildren = gameObject.GetComponentInChildren<CinemachineVirtualCamera>();
		if (componentInChildren != null)
		{
			componentInChildren.enabled = false;
		}
		m_hud = null;
		HudRoot();
		m_relationObj.SetActiveSafely(_1: false);
	}

	public GameObject HudRoot()
	{
		if (m_hud != null)
		{
			return m_hud;
		}
		GameObject gameObject = GameObjectUtility.FindChildGameObject_R(base.gameObject, "HudRoot");
		if (gameObject != null)
		{
			m_hud = gameObject.gameObject;
			return m_hud;
		}
		return base.gameObject;
	}

	private void OnDrawGizmos()
	{
		Gizmos.DrawCube(gameObject.transform.position, Vector3.one * 0.5f);
	}
}
