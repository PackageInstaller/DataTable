using System;
using System.Collections.Generic;
using System.Text;
using DG.Tweening;
using UnityEngine;

namespace IWanna;

public class IWannaMapTileBlackboard : IWannaBlackboardBase
{
	public BoxCollider2D collider;

	public SpriteRenderer renderer;

	public bool enableCollider = true;

	[JDIMOFDFJIA]
	public string style;

	public Sequence FadeSeq;

	[NonSerialized]
	public BOPGCPBIKLA FadeStatus = BOPGCPBIKLA.Show;

	public float fadeTime = 0.5f;

	public bool isMovingPlatform;

	[JDIMOFDFJIA]
	public PlatformMover platformMover;

	public float NFDIABMJDEI => renderer.color.r;

	public bool OCABAOEMBLL => !enableCollider;

	public override void OHKDJFJFJNC(IDictionary<string, string> DMLAAAJAFLL, bool KAKPGKPKHFL = false)
	{
		base.OHKDJFJFJNC(DMLAAAJAFLL, KAKPGKPKHFL);
		string value = string.Empty;
		if (DMLAAAJAFLL.TryGetValue("enableCollider", out value))
		{
			enableCollider = Convert.ToInt32(value) == 1;
		}
		if (DMLAAAJAFLL.TryGetValue("style", out value))
		{
			style = value;
		}
		if (DMLAAAJAFLL.TryGetValue("isMovingPlatform", out value))
		{
			isMovingPlatform = Convert.ToInt32(value) == 1;
		}
		if (!KAKPGKPKHFL && isMovingPlatform)
		{
			Rigidbody2D rigidbody2D = gameObject.AddComponent<Rigidbody2D>();
			rigidbody2D.isKinematic = true;
			rigidbody2D.constraints = RigidbodyConstraints2D.FreezeRotation;
			rigidbody2D.interpolation = RigidbodyInterpolation2D.Interpolate;
			rigidbody2D.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
			platformMover = gameObject.AddComponent<PlatformMover>();
		}
	}

	protected override void DOOCCEOCFCO()
	{
		base.DOOCCEOCFCO();
		FadeStatus = BOPGCPBIKLA.Show;
		if (collider != null)
		{
			collider.enabled = enableCollider;
		}
	}

	public override void HOGNPFPLAKF(StringBuilder MKBCPAMGEJG)
	{
		base.HOGNPFPLAKF(MKBCPAMGEJG);
		MKBCPAMGEJG.Append($"enableCollider:{(enableCollider ? 1 : 0)},");
		MKBCPAMGEJG.Append("style:" + style + ",");
		MKBCPAMGEJG.Append($"isMovingPlatform:{(isMovingPlatform ? 1 : 0)},");
	}
}
