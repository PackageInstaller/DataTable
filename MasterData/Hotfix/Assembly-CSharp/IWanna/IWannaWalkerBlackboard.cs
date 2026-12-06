using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace IWanna;

public class IWannaWalkerBlackboard : LocomotionBlackboard
{
	[JDIMOFDFJIA]
	public float speed = 1f;

	[JDIMOFDFJIA]
	public bool flipX;

	public LayerMask groundMask;

	public float groundDistance;

	public float frontWallDistance = 0.5f;

	[JDIMOFDFJIA]
	[Tooltip("动画代理")]
	public WalkerAnimationProxy AnimationProxy;

	[Tooltip("控制根节点")]
	public Transform VisRoot;

	public override void OHKDJFJFJNC(IDictionary<string, string> DMLAAAJAFLL, bool KAKPGKPKHFL = false)
	{
		base.OHKDJFJFJNC(DMLAAAJAFLL, KAKPGKPKHFL);
		string value = string.Empty;
		if (DMLAAAJAFLL.TryGetValue("groundMask", out value))
		{
			groundMask = Convert.ToInt32(value);
		}
		if (DMLAAAJAFLL.TryGetValue("groundDistance", out value))
		{
			groundDistance = Convert.ToSingle(value);
		}
		if (DMLAAAJAFLL.TryGetValue("frontWallDistance", out value))
		{
			frontWallDistance = Convert.ToSingle(value);
		}
	}

	public override void HOGNPFPLAKF(StringBuilder MKBCPAMGEJG)
	{
		base.HOGNPFPLAKF(MKBCPAMGEJG);
		MKBCPAMGEJG.Append($"groundMask:{(int)groundMask},");
		MKBCPAMGEJG.Append($"groundDistance:{groundDistance},");
		MKBCPAMGEJG.Append($"frontWallDistance:{frontWallDistance},");
	}
}
