using UnityEngine;

namespace BlackJack.ProjectU.Scene;

public class OrbitCameraSettings : MonoBehaviour
{
	[Header("上下移动根节点")]
	public Transform m_upDownRoot;

	[Header("上下移动Path")]
	public Transform m_upDownPathTran;

	[Header("上下移动速度")]
	public float m_upDownSpeed;

	[Header("左右旋转根节点")]
	public Transform m_oribtRoot;

	[Header("左右旋转围绕节点，不配置就是虚拟相机的lookat")]
	public Transform m_oribtAimTrans;

	[Header("左右旋转速度")]
	public float m_oribtSpeed;
}
