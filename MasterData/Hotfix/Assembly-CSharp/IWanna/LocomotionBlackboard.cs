using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using UnityEngine;

namespace IWanna;

public abstract class LocomotionBlackboard : IWannaBlackboardBase
{
	[Tooltip("玩家最大水平速度。")]
	public float maxSpeed = 5f;

	[Tooltip("初始跳跃速度。")]
	public float jumpTakeOffSpeed = 15f;

	[Tooltip("最大跳跃时间。")]
	public float canJumpTime = 0.36f;

	[JDIMOFDFJIA]
	[Tooltip("当前跳跃时间。")]
	public float JumpTimer;

	[Tooltip("最大跳跃次数。")]
	public int jumpMaxTimes = 2;

	[Tooltip("当前跳跃次数。")]
	[JDIMOFDFJIA]
	public int jumpTimes = 2;

	[JDIMOFDFJIA]
	public bool jumpHeldPrev;

	[JDIMOFDFJIA]
	public bool jumpReleased;

	[Tooltip("接触弹簧期间按跳无效，离开后经过该时长恢复跳跃。")]
	public float springOwnTime = 0.2f;

	[JDIMOFDFJIA]
	public float springOwnTimer;

	[Tooltip("射出子弹的类型。")]
	public ABAIPMLADKI bullet = ABAIPMLADKI.Normal;

	private Vector2 PDJBOBHOFDO = new Vector2(20f, 0f);

	[JDIMOFDFJIA]
	public JGHAPJMOHCO jumpState = JGHAPJMOHCO.InFlight;

	[JDIMOFDFJIA]
	public bool stopJump;

	public Collider2D collider2d;

	public bool controlEnabled = true;

	[JDIMOFDFJIA]
	public Vector2 move;

	[JDIMOFDFJIA]
	public Animator animator;

	[JDIMOFDFJIA]
	public GFSpine spine;

	public float minGroundNormalY = 0.65f;

	public float gravityModifier = 10f;

	[JDIMOFDFJIA]
	public Vector2 velocity;

	[CompilerGenerated]
	private bool FKJDBEJMHFL__BackingField;

	[CompilerGenerated]
	private Collider2D GIFNLDMOAMJ__BackingField;

	[CompilerGenerated]
	private float KDAPDCEEAHC__BackingField;

	[JDIMOFDFJIA]
	public Vector2 targetVelocity;

	[JDIMOFDFJIA]
	public Vector2 groundNormal;

	[Tooltip("应用于所有初始跳跃速度的全局跳跃修改器，推荐值为0.47。")]
	public float jumpModifier = 0.47f;

	[Tooltip("松开跳跃键时的跳跃减缓系数，推荐值为0.2。")]
	public float jumpDeceleration = 0.2f;

	[JDIMOFDFJIA]
	public bool jump;

	[JDIMOFDFJIA]
	public Rigidbody2D body;

	[JDIMOFDFJIA]
	public ContactFilter2D contactFilter;

	[JDIMOFDFJIA]
	public RaycastHit2D[] hitBuffer = new RaycastHit2D[16];

	public float minMoveDistance = 0.001f;

	public float minMoveDeadZone = 1E-05f;

	public float shellRadius = 0.01f;

	public bool isVineJump;

	[JDIMOFDFJIA]
	public bool isShooting;

	[JDIMOFDFJIA]
	public float shootStartTime;

	[JDIMOFDFJIA]
	public bool shotLatch;

	public float shootAnimMinDuration = 0.5f;

	public bool inWater;

	[JDIMOFDFJIA]
	public PlatformMover attachedMotor;

	public float speedBufferDuration = 25f;

	[JDIMOFDFJIA]
	public ConveyorBeltMover attachedConveyor;

	[JDIMOFDFJIA]
	public float conveyorVelocity;

	[Tooltip("离开传送带衰减速度")]
	public float conveyorDeceleration = 6f;

	[Tooltip("矮墙自动抬升")]
	public float maxStepHeight = 0.3f;

	public bool IGHDMILPJAK
	{
		[CompilerGenerated]
		get
		{
			return FKJDBEJMHFL__BackingField;
		}
		[CompilerGenerated]
		set
		{
			FKJDBEJMHFL__BackingField = value;
		}
	}

	public Collider2D JKDDCNJCOEN
	{
		[CompilerGenerated]
		get
		{
			return GIFNLDMOAMJ__BackingField;
		}
		[CompilerGenerated]
		set
		{
			GIFNLDMOAMJ__BackingField = value;
		}
	}

	public float EKMCOBOANJO
	{
		[CompilerGenerated]
		get
		{
			return KDAPDCEEAHC__BackingField;
		}
		[CompilerGenerated]
		set
		{
			KDAPDCEEAHC__BackingField = value;
		}
	}

	public virtual float CLBHAINPIOK => 1f;

	public override void OHKDJFJFJNC(IDictionary<string, string> DMLAAAJAFLL, bool KAKPGKPKHFL = false)
	{
		base.OHKDJFJFJNC(DMLAAAJAFLL, KAKPGKPKHFL);
		string value = string.Empty;
		if (DMLAAAJAFLL.TryGetValue("maxSpeed", out value))
		{
			maxSpeed = Convert.ToSingle(value);
		}
		if (DMLAAAJAFLL.TryGetValue("jumpTakeOffSpeed", out value))
		{
			jumpTakeOffSpeed = Convert.ToSingle(value);
		}
		if (DMLAAAJAFLL.TryGetValue("canJumpTime", out value))
		{
			canJumpTime = Convert.ToSingle(value);
		}
		if (DMLAAAJAFLL.TryGetValue("jumpMaxTimes", out value))
		{
			jumpMaxTimes = Convert.ToInt32(value);
		}
		if (DMLAAAJAFLL.TryGetValue("bulletSpeed", out value))
		{
			string[] array = value.Split('?');
			PDJBOBHOFDO = new Vector2(Convert.ToSingle(array[0]), Convert.ToSingle(array[1]));
		}
		if (DMLAAAJAFLL.TryGetValue("minGroundNormalY", out value))
		{
			minGroundNormalY = Convert.ToSingle(value);
		}
		if (DMLAAAJAFLL.TryGetValue("gravityModifier", out value))
		{
			gravityModifier = Convert.ToSingle(value);
		}
		if (DMLAAAJAFLL.TryGetValue("jumpModifier", out value))
		{
			jumpModifier = Convert.ToSingle(value);
		}
		if (DMLAAAJAFLL.TryGetValue("jumpDeceleration", out value))
		{
			jumpDeceleration = Convert.ToSingle(value);
		}
		if (DMLAAAJAFLL.TryGetValue("minMoveDistance", out value))
		{
			minMoveDistance = Convert.ToSingle(value);
		}
		if (DMLAAAJAFLL.TryGetValue("shellRadius", out value))
		{
			shellRadius = Convert.ToSingle(value);
		}
		if (DMLAAAJAFLL.TryGetValue("controlEnabled", out value))
		{
			controlEnabled = Convert.ToInt32(value) == 1;
		}
	}

	protected override void DOOCCEOCFCO()
	{
		base.DOOCCEOCFCO();
		contactFilter.useTriggers = false;
		int layerCollisionMask = Physics2D.GetLayerCollisionMask(gameObject.layer);
		layerCollisionMask &= -5;
		contactFilter.SetLayerMask(layerCollisionMask);
		contactFilter.useLayerMask = true;
	}

	public override void Reset()
	{
		base.Reset();
		isVineJump = false;
		inWater = false;
		isShooting = false;
		shootStartTime = 0f;
		shotLatch = false;
		targetVelocity = Vector2.zero;
		EKMCOBOANJO = 0f;
		velocity = Vector2.zero;
		move = Vector2.zero;
		jumpState = JGHAPJMOHCO.Grounded;
		JumpTimer = 0f;
		conveyorVelocity = 0f;
		jump = false;
		attachedMotor = null;
		attachedConveyor = null;
	}

	public override void HOGNPFPLAKF(StringBuilder MKBCPAMGEJG)
	{
		base.HOGNPFPLAKF(MKBCPAMGEJG);
		MKBCPAMGEJG.Append($"maxSpeed:{maxSpeed},");
		MKBCPAMGEJG.Append($"jumpTakeOffSpeed:{jumpTakeOffSpeed},");
		MKBCPAMGEJG.Append($"canJumpTime:{canJumpTime},");
		MKBCPAMGEJG.Append($"jumpMaxTimes:{jumpMaxTimes},");
		MKBCPAMGEJG.Append($"bulletSpeed:{PDJBOBHOFDO.x}?{PDJBOBHOFDO.y},");
		MKBCPAMGEJG.Append($"minGroundNormalY:{minGroundNormalY},");
		MKBCPAMGEJG.Append($"gravityModifier:{gravityModifier},");
		MKBCPAMGEJG.Append($"jumpModifier:{jumpModifier},");
		MKBCPAMGEJG.Append($"jumpDeceleration:{jumpDeceleration},");
		MKBCPAMGEJG.Append($"minMoveDistance:{minMoveDistance},");
		MKBCPAMGEJG.Append($"shellRadius:{shellRadius},");
		MKBCPAMGEJG.Append("controlEnabled:" + (controlEnabled ? "1" : "0") + ",");
	}
}
