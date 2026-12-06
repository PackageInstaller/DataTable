using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace IWanna;

public class IWannaConveyorBeltBlackboard : IWannaBlackboardBase
{
	[JDIMOFDFJIA]
	public string style;

	[Tooltip("传送带每秒推动角色的单位距离")]
	public float moveSpeed = 2f;

	public SpriteRenderer renderer;

	public BoxCollider2D collider;

	public ConveyorBeltMover conveyorBeltMover;

	public Transform effectRoot;

	[JDIMOFDFJIA]
	public GameObject bindEffect;

	private IWannaConveyorBeltActor FGHIOHCPJCF => PJOPLFMLOPC<IWannaConveyorBeltActor>();

	public override void OHKDJFJFJNC(IDictionary<string, string> DMLAAAJAFLL, bool KAKPGKPKHFL = false)
	{
		base.OHKDJFJFJNC(DMLAAAJAFLL, KAKPGKPKHFL);
		string value = string.Empty;
		if (DMLAAAJAFLL.TryGetValue("style", out value))
		{
			style = value;
		}
		if (DMLAAAJAFLL.TryGetValue("moveSpeed", out value))
		{
			moveSpeed = Convert.ToSingle(value);
		}
		if (conveyorBeltMover == null)
		{
			Rigidbody2D rigidbody2D = gameObject.AddComponent<Rigidbody2D>();
			rigidbody2D.isKinematic = true;
			rigidbody2D.constraints = RigidbodyConstraints2D.FreezeRotation;
			rigidbody2D.interpolation = RigidbodyInterpolation2D.Interpolate;
			rigidbody2D.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
			conveyorBeltMover = gameObject.AddComponent<ConveyorBeltMover>();
		}
		conveyorBeltMover.moveSpeed = moveSpeed;
		bindEffect = FNOAEGPOJKD.GHHMGPGKEBD(FGHIOHCPJCF.BindEffect.get_Item(style).Key, effectRoot);
	}

	public override void HOGNPFPLAKF(StringBuilder MKBCPAMGEJG)
	{
		base.HOGNPFPLAKF(MKBCPAMGEJG);
		MKBCPAMGEJG.Append("style:" + style + ",");
		MKBCPAMGEJG.Append($"moveSpeed:{moveSpeed},");
	}

	protected override void DOOCCEOCFCO()
	{
		base.DOOCCEOCFCO();
	}
}
