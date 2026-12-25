using UnityEngine;

namespace BlackJack.ProjectU.UI;

[DisallowMultipleComponent]
public class ULRCollectBoxDisplaySetting : MonoBehaviour
{
	[Header("旋转速度")]
	[SerializeField]
	[Range(1f, 50f)]
	public float m_rotateSpeed = 15f;

	[Header("最大旋转速度")]
	[SerializeField]
	[Range(1f, 500f)]
	public float m_maxRotateSpeed = 50f;

	[Header("减速加速度")]
	[SerializeField]
	[Range(1f, 10f)]
	public float m_slowDownAcceleration = 3.5f;

	[Header("减速最低速")]
	[SerializeField]
	[Range(0.1f, 10f)]
	public float m_slowDownSpeed = 1f;

	[Header("吸附速度")]
	[SerializeField]
	[Range(1f, 5f)]
	public float m_pinningSpeed = 3f;

	[Header("缓慢旋转速度")]
	[SerializeField]
	[Range(1f, 100f)]
	public float m_idleRotateSpeed = 10f;

	[Header("静止时长")]
	[SerializeField]
	[Range(1f, 100f)]
	public float m_idleTimeInterval = 5f;

	[Header("典藏盒放大倍率")]
	[SerializeField]
	[Range(1f, 2f)]
	public float m_boxScaleUpProp = 1.2f;

	[Header("典藏盒放大持续时间")]
	[SerializeField]
	[Range(0.1f, 5f)]
	public float m_boxScaleUpTimeInterval = 0.2f;

	[Header("典藏盒打开特效持续时间倍率")]
	[SerializeField]
	[Range(0.1f, 1f)]
	public float m_boxOpenIntervalProp = 0.5f;
}
