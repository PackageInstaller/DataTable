using System;
using Cinemachine;
using UnityEngine;

public class CameraShootHelper : MonoBehaviour
{
	[Serializable]
	public class ShootArgs
	{
		[Tooltip("普攻镜头下，x轴的偏移范围 最小值")]
		public float x_offset_range_min = 0.65f;

		[Tooltip("普攻镜头下，x轴的偏移范围 最大值")]
		public float x_offset_range_max = 0.65f;

		[Tooltip("普攻镜头下，夹角大小调整范围 最小值")]
		public float plain_adjust_range_min = 1.8f;

		[Tooltip("普攻镜头下，夹角大小调整范围 最大值")]
		public float plain_adjust_range_max = 9f;

		[Tooltip("普攻镜头下，y轴的偏移范围 最小值")]
		public float y_offset_range_min = -0.4f;

		[Tooltip("普攻镜头下，y轴的偏移范围 最大值")]
		public float y_offset_range_max = 0.95f;

		[Tooltip("普攻镜头下，夹角大小调整范围 最小值")]
		public float high_land_adjust_range_min = -45f;

		[Tooltip("普攻镜头下，夹角大小调整范围 最大值")]
		public float high_land_adjust_range_max = 45f;

		[Tooltip("普攻镜头下，无高低差情况下z轴的偏移范围 最小值")]
		public float z_plain_offset_range_min = -1.3f;

		[Tooltip("普攻镜头下，无高低差情况下z轴的偏移范围 最大值")]
		public float z_plain_offset_range_max = -1.2f;

		[Tooltip("普攻镜头下，有高低差情况下z轴的偏移范围 最小值")]
		public float z_highland_offset_range_min = -1.3f;

		[Tooltip("普攻镜头下，有高低差情况下z轴的偏移范围 最大值")]
		public float z_highland_offset_range_max = -1.2f;
	}

	public CinemachineVirtualCamera virtualCamera;

	public CinemachineTargetGroup targetGroup;

	public bool isSameHeight = true;

	public BCAIJOKJOAN outCoverState;

	private Vector3 DIINLJAIGAI = Vector3.zero;

	private CinemachineTransposer MOBPOGFDAFE;

	public float DefaultY;

	public ShootArgs LeftArgs;

	public ShootArgs CenterArgs;

	public ShootArgs RightArgs;

	private float EPBFCBNKDPA;

	private float KMBEFNNPAGO;

	private float ACEJAFALJDE;

	private float GCMAIPBGLLG;

	private float IFIKOELBENK;

	private float ANBLGDLPHAK;

	private float HJJLEHEMBNF;

	private float KMMLHINEFKE;

	private float HEBGFAKDHOK;

	private ShootArgs PENPPFHAHML;

	private void Start()
	{
		MPCNKJNKGOL();
	}

	public void MPCNKJNKGOL()
	{
		switch (outCoverState)
		{
		case BCAIJOKJOAN.kStand:
			PENPPFHAHML = CenterArgs;
			break;
		case BCAIJOKJOAN.kOutLeft:
		case BCAIJOKJOAN.kStandLeft:
			PENPPFHAHML = LeftArgs;
			break;
		case BCAIJOKJOAN.kOutRight:
		case BCAIJOKJOAN.kStandRight:
			PENPPFHAHML = RightArgs;
			break;
		}
		MOBPOGFDAFE = virtualCamera.GetCinemachineComponent<CinemachineTransposer>();
		ACEJAFALJDE = DefaultY;
		EPBFCBNKDPA = (PENPPFHAHML.x_offset_range_min - PENPPFHAHML.x_offset_range_max) / (PENPPFHAHML.plain_adjust_range_max - PENPPFHAHML.plain_adjust_range_min);
		KMBEFNNPAGO = PENPPFHAHML.x_offset_range_min - EPBFCBNKDPA * PENPPFHAHML.plain_adjust_range_max;
		GCMAIPBGLLG = (PENPPFHAHML.y_offset_range_min - PENPPFHAHML.y_offset_range_max) / (PENPPFHAHML.high_land_adjust_range_max - PENPPFHAHML.high_land_adjust_range_min);
		IFIKOELBENK = PENPPFHAHML.y_offset_range_min - GCMAIPBGLLG * PENPPFHAHML.high_land_adjust_range_max;
		ANBLGDLPHAK = (PENPPFHAHML.z_plain_offset_range_max - PENPPFHAHML.z_plain_offset_range_min) / (PENPPFHAHML.plain_adjust_range_min - PENPPFHAHML.plain_adjust_range_max);
		HJJLEHEMBNF = PENPPFHAHML.z_plain_offset_range_max - ANBLGDLPHAK * PENPPFHAHML.plain_adjust_range_min;
		KMMLHINEFKE = (PENPPFHAHML.z_highland_offset_range_min - PENPPFHAHML.z_highland_offset_range_max) / (PENPPFHAHML.high_land_adjust_range_max - PENPPFHAHML.high_land_adjust_range_min);
		HEBGFAKDHOK = PENPPFHAHML.z_highland_offset_range_min - KMMLHINEFKE * PENPPFHAHML.high_land_adjust_range_max;
	}

	private void LateUpdate()
	{
		Transform target = targetGroup.m_Targets[0].target;
		Transform target2 = targetGroup.m_Targets[1].target;
		if (target != null && target2 != null)
		{
			Vector3 vector = target.position - target2.position;
			float y = vector.y;
			vector.y = 0f;
			float num = Mathf.Clamp(vector.magnitude, PENPPFHAHML.plain_adjust_range_min, PENPPFHAHML.plain_adjust_range_max);
			DIINLJAIGAI.x = num * EPBFCBNKDPA + KMBEFNNPAGO;
			if (isSameHeight)
			{
				DIINLJAIGAI.y = ACEJAFALJDE;
				DIINLJAIGAI.z = num * ANBLGDLPHAK + HJJLEHEMBNF;
			}
			else
			{
				float num2 = Mathf.Atan(y / num);
				num2 = Mathf.Clamp(num2 * 57.29578f, PENPPFHAHML.high_land_adjust_range_min, PENPPFHAHML.high_land_adjust_range_max);
				DIINLJAIGAI.y = num2 * GCMAIPBGLLG + IFIKOELBENK;
				DIINLJAIGAI.z = num2 * KMMLHINEFKE + HEBGFAKDHOK;
			}
			MOBPOGFDAFE.m_FollowOffset = DIINLJAIGAI;
		}
	}
}
