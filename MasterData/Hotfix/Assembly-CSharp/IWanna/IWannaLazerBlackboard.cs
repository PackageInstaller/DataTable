using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace IWanna;

public class IWannaLazerBlackboard : IWannaBlackboardBase
{
	public Vector3 initialScale = new Vector3(0.06f, 0.3f, 1f);

	[Tooltip("激光。所有缩放/旋转操作都在该节点上进行。")]
	public Transform lazerRoot;

	[Tooltip("激光长度倍数，实际缩放 = initialScale * length")]
	public float length = 1f;

	[Tooltip("绕Z轴匀速旋转的速度(度/秒)")]
	public float rotateSpeed;

	[Tooltip("true为正向(正弦速度方向)，false为反向")]
	public bool isForward;

	[Tooltip("激光出生/重置时的初始角度，仅定位一次，之后由匀速旋转接管")]
	public float initialRotate;

	public override void HOGNPFPLAKF(StringBuilder MKBCPAMGEJG)
	{
		base.HOGNPFPLAKF(MKBCPAMGEJG);
		MKBCPAMGEJG.Append($"length:{length},");
		MKBCPAMGEJG.Append($"rotateSpeed:{rotateSpeed},");
		MKBCPAMGEJG.Append($"isForward:{(isForward ? 1 : 0)},");
		MKBCPAMGEJG.Append($"initialRotate:{initialRotate},");
	}

	private void AONDDJHFOCF()
	{
		CDGLFPHBABM();
	}

	public void MABGEKIMNOG()
	{
		if (!(lazerRoot == null))
		{
			lazerRoot.localScale = new Vector3(initialScale.x * length, initialScale.y, 1f);
		}
	}

	public override void OHKDJFJFJNC(IDictionary<string, string> DMLAAAJAFLL, bool KAKPGKPKHFL = false)
	{
		base.OHKDJFJFJNC(DMLAAAJAFLL, KAKPGKPKHFL);
		string value = string.Empty;
		if (DMLAAAJAFLL.TryGetValue("length", out value))
		{
			length = JEMGOGIHDIO(value);
		}
		if (DMLAAAJAFLL.TryGetValue("rotateSpeed", out value))
		{
			rotateSpeed = JEMGOGIHDIO(value);
		}
		if (DMLAAAJAFLL.TryGetValue("isForward", out value))
		{
			isForward = CKIFJINKFBM(value);
		}
		if (DMLAAAJAFLL.TryGetValue("initialRotate", out value))
		{
			initialRotate = JEMGOGIHDIO(value);
		}
		MABGEKIMNOG();
		CDGLFPHBABM();
	}

	private void GENLNKBMGPE()
	{
		MABGEKIMNOG();
	}

	public void CDGLFPHBABM()
	{
		if (!(lazerRoot == null))
		{
			lazerRoot.localRotation = Quaternion.Euler(0f, 0f, initialRotate);
		}
	}
}
