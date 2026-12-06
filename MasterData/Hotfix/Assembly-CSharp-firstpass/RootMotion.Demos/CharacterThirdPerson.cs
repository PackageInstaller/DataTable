using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace RootMotion.Demos;

public class CharacterThirdPerson : CharacterBase
{
	[Serializable]
	public enum MoveMode
	{
		Directional,
		Strafe
	}

	public struct HKBJMONAHGF
	{
		public Vector3 PALNGIABCAP;

		public bool HJKPCMBFLKK;

		public bool EFMPIBOCGGO;

		public bool ALMLMODJEIC;

		public bool DHJCAEBIPNJ;

		public float EFJNLHMCNIG;

		public bool DGEKIHOJIAC;
	}

	[CompilerGenerated]
	private sealed class HFGBAIIPABA : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public CharacterThirdPerson _003C_003E4__this;

		public Vector3 jumpVelocity;

		private int _003Csteps_003E5__2;

		private int _003CstepsToTake_003E5__3;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				return (object)/*Error near IL_0003: Stack underflow*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				return (object)/*Error near IL_0003: Stack underflow*/;
			}
		}

		[DebuggerHidden]
		public HFGBAIIPABA(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			CharacterThirdPerson characterThirdPerson = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003Csteps_003E5__2 = 0;
				_003CstepsToTake_003E5__3 = 3;
				break;
			case 1:
				_003C_003E1__state = -1;
				break;
			}
			if (_003Csteps_003E5__2 < _003CstepsToTake_003E5__3)
			{
				characterThirdPerson.JEOBKKJDPFE.AddForce(jumpVelocity / _003CstepsToTake_003E5__3, ForceMode.VelocityChange);
				_003Csteps_003E5__2++;
				_003C_003E2__current = new WaitForFixedUpdate();
				_003C_003E1__state = 1;
				return true;
			}
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			if (/*Error near IL_0005: Stack underflow*/ > /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	[Header("References")]
	public CharacterAnimationBase characterAnimation;

	public UserControlThirdPerson userControl;

	public CameraController cam;

	[Header("Movement")]
	public MoveMode moveMode;

	public bool smoothPhysics = true;

	public float smoothAccelerationTime = 0.2f;

	public float linearAccelerationSpeed = 3f;

	public float platformFriction = 7f;

	public float groundStickyEffect = 4f;

	public float maxVerticalVelocityOnGround = 3f;

	public float velocityToGroundTangentWeight;

	[Header("Rotation")]
	public bool lookInCameraDirection;

	public float turnSpeed = 5f;

	public float stationaryTurnSpeedMlp = 1f;

	[Header("Jumping and Falling")]
	public bool smoothJump = true;

	public float airSpeed = 6f;

	public float airControl = 2f;

	public float jumpPower = 12f;

	public float jumpRepeatDelayTime;

	public bool doubleJumpEnabled;

	public float doubleJumpPowerMlp = 1f;

	[Header("Wall Running")]
	public LayerMask wallRunLayers;

	public float wallRunMaxLength = 1f;

	public float wallRunMinMoveMag = 0.6f;

	public float wallRunMinVelocityY = -1f;

	public float wallRunRotationSpeed = 1.5f;

	public float wallRunMaxRotationAngle = 70f;

	public float wallRunWeightSpeed = 5f;

	[Header("Crouching")]
	public float crouchCapsuleScaleMlp = 0.6f;

	[CompilerGenerated]
	private bool PFFECLEMCMM__BackingField;

	public HKBJMONAHGF animState;

	protected Vector3 PALNGIABCAP;

	private Animator JODIKCJCEIP;

	private Vector3 EDMLKCMJGCP;

	private Vector3 CAJELOGGMIJ;

	private Vector3 NAACLBAJMHE;

	private RaycastHit HCAMKFEPJJI;

	private float FCFCIEMONPC;

	private float GADBCNEHLEK;

	private float KPGJJAFGIFH;

	private float NPIAHHFJNFF;

	private float BILDCIMGNIE;

	private float ALPEHNKBIOI;

	private Vector3 BDPIJOJCBGP = Vector3.up;

	private Vector3 INKEBHJPNKN;

	private float CFBAEMHJECM;

	private float DOAENCFDFLA;

	private float HFIPKJJMGEG;

	private Vector3 HMDOOGNBCJC;

	private Quaternion DAPABEENIIE = Quaternion.identity;

	private bool NGKOODNEALI;

	private float EJCMOOKLAGL;

	private Vector3 GKLIAEHJENM;

	private Vector3 AKAPPCONNKL;

	private float AFPDDMENGGA;

	private bool OBFAFLKIGOF;

	private bool LJHAPHEHDEC;

	public bool ALMLMODJEIC
	{
		[CompilerGenerated]
		get
		{
			return PFFECLEMCMM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PFFECLEMCMM__BackingField = value;
		}
	}

	private Vector3 IHNFFIGAHIM()
	{
		switch (moveMode)
		{
		case MoveMode.Directional:
			PALNGIABCAP = Vector3.SmoothDamp(PALNGIABCAP, new Vector3(0f, 0f, userControl.state.ONJABLODIBF.magnitude), ref INKEBHJPNKN, smoothAccelerationTime);
			PALNGIABCAP = Vector3.MoveTowards(PALNGIABCAP, new Vector3(0f, 0f, userControl.state.ONJABLODIBF.magnitude), Time.deltaTime * linearAccelerationSpeed);
			return PALNGIABCAP * KPGJJAFGIFH;
		case MoveMode.Strafe:
			PALNGIABCAP = Vector3.SmoothDamp(PALNGIABCAP, userControl.state.ONJABLODIBF, ref INKEBHJPNKN, smoothAccelerationTime);
			PALNGIABCAP = Vector3.MoveTowards(PALNGIABCAP, userControl.state.ONJABLODIBF, Time.deltaTime * linearAccelerationSpeed);
			return transform.InverseTransformDirection(PALNGIABCAP);
		default:
			return Vector3.zero;
		}
	}

	private void FixedUpdate()
	{
		GKLIAEHJENM = CBNHKGDPKCL();
		AKAPPCONNKL = GABLKEBLHNF.KGPBPOKPDNF(JEOBKKJDPFE.velocity, GKLIAEHJENM, 1f);
		AFPDDMENGGA = AKAPPCONNKL.magnitude;
		if (Vector3.Dot(AKAPPCONNKL, GKLIAEHJENM) > 0f)
		{
			AFPDDMENGGA = 0f - AFPDDMENGGA;
		}
		JEOBKKJDPFE.interpolation = (smoothPhysics ? RigidbodyInterpolation.Interpolate : RigidbodyInterpolation.None);
		characterAnimation.smoothFollow = smoothPhysics;
		EPFADPOPLLK(HMDOOGNBCJC);
		HFIPKJJMGEG = 0f;
		HMDOOGNBCJC = Vector3.zero;
		JEOBKKJDPFE.MoveRotation(transform.rotation * DAPABEENIIE);
		DAPABEENIIE = Quaternion.identity;
		DCLAJKEOCMC();
		NLOIBKICMEB();
		if (userControl.state.ONJABLODIBF == Vector3.zero && NPIAHHFJNFF < airborneThreshold * 0.5f)
		{
			OKLJIJMPDBP();
		}
		else
		{
			KGPABNNFPPF();
		}
		bool flag = ALMLMODJEIC && userControl.state.ONJABLODIBF == Vector3.zero && JEOBKKJDPFE.velocity.magnitude < 0.5f && NPIAHHFJNFF < airborneThreshold * 0.5f;
		if (gravityTarget != null)
		{
			JEOBKKJDPFE.useGravity = false;
			if (!flag)
			{
				JEOBKKJDPFE.AddForce(GKLIAEHJENM);
			}
		}
		if (flag)
		{
			JEOBKKJDPFE.useGravity = false;
			JEOBKKJDPFE.velocity = Vector3.zero;
		}
		else if (gravityTarget == null)
		{
			JEOBKKJDPFE.useGravity = true;
		}
		if (ALMLMODJEIC)
		{
			animState.HJKPCMBFLKK = KKGLEBGLMLO();
			LJHAPHEHDEC = false;
			OBFAFLKIGOF = false;
		}
		else
		{
			if (!userControl.state.HJKPCMBFLKK)
			{
				LJHAPHEHDEC = true;
			}
			if (LJHAPHEHDEC && userControl.state.HJKPCMBFLKK && !OBFAFLKIGOF && doubleJumpEnabled)
			{
				GADBCNEHLEK = Time.time + 0.1f;
				animState.DGEKIHOJIAC = true;
				Vector3 velocity = userControl.state.ONJABLODIBF * airSpeed;
				JEOBKKJDPFE.velocity = velocity;
				JEOBKKJDPFE.velocity += transform.up * jumpPower * doubleJumpPowerMlp;
				OBFAFLKIGOF = true;
			}
		}
		AHINLOOMFBK(userControl.state.EFMPIBOCGGO ? crouchCapsuleScaleMlp : 1f);
		NGKOODNEALI = true;
	}

	private void MDOAHLNNNOO()
	{
		bool flag = AMCJKIOECIG();
		if (CFBAEMHJECM > 0f && !flag)
		{
			EJCMOOKLAGL = Time.time;
		}
		if (Time.time < EJCMOOKLAGL + 0.5f)
		{
			flag = false;
		}
		CFBAEMHJECM = Mathf.MoveTowards(CFBAEMHJECM, flag ? 1f : 0f, Time.deltaTime * wallRunWeightSpeed);
		if (CFBAEMHJECM <= 0f && DOAENCFDFLA > 0f)
		{
			Vector3 forward = GABLKEBLHNF.LJFPOOKIIOM(transform.forward, GKLIAEHJENM, 1f);
			transform.rotation = Quaternion.LookRotation(forward, -GKLIAEHJENM);
			BDPIJOJCBGP = -GKLIAEHJENM.normalized;
		}
		DOAENCFDFLA = CFBAEMHJECM;
		if (!(CFBAEMHJECM <= 0f))
		{
			if (ALMLMODJEIC && AFPDDMENGGA < 0f)
			{
				JEOBKKJDPFE.velocity = GABLKEBLHNF.LJFPOOKIIOM(JEOBKKJDPFE.velocity, GKLIAEHJENM, 1f);
			}
			Vector3 vector = GABLKEBLHNF.LJFPOOKIIOM(transform.forward, GKLIAEHJENM, 1f);
			RaycastHit hitInfo = new RaycastHit
			{
				normal = -GKLIAEHJENM.normalized
			};
			Physics.Raycast(ALMLMODJEIC ? transform.position : FGHGAABMICG.bounds.center, vector, out hitInfo, 3f, wallRunLayers);
			BDPIJOJCBGP = Vector3.Lerp(BDPIJOJCBGP, hitInfo.normal, Time.deltaTime * wallRunRotationSpeed);
			BDPIJOJCBGP = Vector3.RotateTowards(-GKLIAEHJENM.normalized, BDPIJOJCBGP, wallRunMaxRotationAngle * ((float)Math.PI / 180f), 0f);
			Vector3 tangent = transform.forward;
			Vector3 normal = BDPIJOJCBGP;
			Vector3.OrthoNormalize(ref normal, ref tangent);
			transform.rotation = Quaternion.Slerp(Quaternion.LookRotation(vector, -GKLIAEHJENM), Quaternion.LookRotation(tangent, BDPIJOJCBGP), CFBAEMHJECM);
		}
	}

	private Vector3 CNFJDLHAJKJ()
	{
		bool flag = userControl.state.ONJABLODIBF != Vector3.zero;
		switch (moveMode)
		{
		case MoveMode.Directional:
			if (flag)
			{
				return userControl.state.ONJABLODIBF;
			}
			if (!lookInCameraDirection)
			{
				return transform.forward;
			}
			return userControl.state.GOPFBEDLKJI - JEOBKKJDPFE.position;
		case MoveMode.Strafe:
			if (flag)
			{
				return userControl.state.GOPFBEDLKJI - JEOBKKJDPFE.position;
			}
			if (!lookInCameraDirection)
			{
				return transform.forward;
			}
			return userControl.state.GOPFBEDLKJI - JEOBKKJDPFE.position;
		default:
			return Vector3.zero;
		}
	}

	private void OnAnimatorMove()
	{
		FEEJPOONKEC(JODIKCJCEIP.deltaPosition, JODIKCJCEIP.deltaRotation);
	}

	protected virtual void LateUpdate()
	{
		if (!(cam == null))
		{
			cam.OCPJLFBLCPN();
			if (NGKOODNEALI || JEOBKKJDPFE.interpolation != RigidbodyInterpolation.None)
			{
				cam.BGICJNKDNEK((JEOBKKJDPFE.interpolation == RigidbodyInterpolation.None) ? Time.fixedDeltaTime : Time.deltaTime);
				NGKOODNEALI = false;
			}
		}
	}

	protected virtual void Update()
	{
		animState.ALMLMODJEIC = ALMLMODJEIC;
		animState.PALNGIABCAP = IHNFFIGAHIM();
		animState.EFJNLHMCNIG = Mathf.Lerp(animState.EFJNLHMCNIG, AFPDDMENGGA, Time.deltaTime * 10f);
		animState.EFMPIBOCGGO = userControl.state.EFMPIBOCGGO;
		animState.DHJCAEBIPNJ = moveMode == MoveMode.Strafe;
	}

	private bool AMCJKIOECIG()
	{
		if (Time.time < GADBCNEHLEK - 0.1f)
		{
			return false;
		}
		if (Time.time > GADBCNEHLEK - 0.1f + wallRunMaxLength)
		{
			return false;
		}
		if (AFPDDMENGGA < wallRunMinVelocityY)
		{
			return false;
		}
		if (userControl.state.ONJABLODIBF.magnitude < wallRunMinMoveMag)
		{
			return false;
		}
		return true;
	}

	protected virtual void DCLAJKEOCMC()
	{
		if (gravityTarget != null)
		{
			JEOBKKJDPFE.MoveRotation(Quaternion.FromToRotation(transform.up, transform.position - gravityTarget.position) * transform.rotation);
		}
		if (NAACLBAJMHE != Vector3.zero)
		{
			JEOBKKJDPFE.MoveRotation(Quaternion.Euler(NAACLBAJMHE) * transform.rotation);
		}
		float num = KJPLDFOPIAE(CNFJDLHAJKJ());
		if (userControl.state.ONJABLODIBF == Vector3.zero)
		{
			num *= (1.01f - Mathf.Abs(num) / 180f) * stationaryTurnSpeedMlp;
		}
		JEOBKKJDPFE.MoveRotation(Quaternion.AngleAxis(num * Time.deltaTime * turnSpeed, transform.up) * JEOBKKJDPFE.rotation);
	}

	private void NLOIBKICMEB()
	{
		Vector3 b = Vector3.zero;
		NAACLBAJMHE = Vector3.zero;
		float aLPEHNKBIOI = 0f;
		HCAMKFEPJJI = NOMDFMKEOCG();
		EDMLKCMJGCP = transform.up;
		NPIAHHFJNFF = Vector3.Project(JEOBKKJDPFE.position - HCAMKFEPJJI.point, transform.up).magnitude;
		if (Time.time > GADBCNEHLEK && AFPDDMENGGA < jumpPower * 0.5f)
		{
			bool flag = ALMLMODJEIC;
			ALMLMODJEIC = false;
			float num = ((!flag) ? (airborneThreshold * 0.5f) : airborneThreshold);
			float magnitude = GABLKEBLHNF.LJFPOOKIIOM(JEOBKKJDPFE.velocity, GKLIAEHJENM, 1f).magnitude;
			if (NPIAHHFJNFF < num)
			{
				aLPEHNKBIOI = groundStickyEffect * magnitude * num;
				if (HCAMKFEPJJI.rigidbody != null)
				{
					b = HCAMKFEPJJI.rigidbody.GetPointVelocity(HCAMKFEPJJI.point);
					NAACLBAJMHE = Vector3.Project(HCAMKFEPJJI.rigidbody.angularVelocity, transform.up);
				}
				ALMLMODJEIC = true;
			}
		}
		CAJELOGGMIJ = Vector3.Lerp(CAJELOGGMIJ, b, Time.deltaTime * platformFriction);
		ALPEHNKBIOI = aLPEHNKBIOI;
		if (!ALMLMODJEIC)
		{
			BILDCIMGNIE = Time.time;
		}
	}

	private void EPFADPOPLLK(Vector3 APFNHKFLFMG)
	{
		MDOAHLNNNOO();
		Vector3 vector = ((HFIPKJJMGEG > 0f) ? (APFNHKFLFMG / HFIPKJJMGEG) : Vector3.zero);
		vector += GABLKEBLHNF.LJFPOOKIIOM(CAJELOGGMIJ, GKLIAEHJENM, 1f);
		if (ALMLMODJEIC)
		{
			if (velocityToGroundTangentWeight > 0f)
			{
				Quaternion b = Quaternion.FromToRotation(transform.up, EDMLKCMJGCP);
				vector = Quaternion.Lerp(Quaternion.identity, b, velocityToGroundTangentWeight) * vector;
			}
		}
		else
		{
			Vector3 b2 = GABLKEBLHNF.LJFPOOKIIOM(userControl.state.ONJABLODIBF * airSpeed, GKLIAEHJENM, 1f);
			vector = Vector3.Lerp(JEOBKKJDPFE.velocity, b2, Time.deltaTime * airControl);
		}
		if (ALMLMODJEIC && Time.time > GADBCNEHLEK)
		{
			JEOBKKJDPFE.velocity -= transform.up * ALPEHNKBIOI * Time.deltaTime;
		}
		Vector3 vector2 = GABLKEBLHNF.KGPBPOKPDNF(JEOBKKJDPFE.velocity, GKLIAEHJENM, 1f);
		Vector3 vector3 = GABLKEBLHNF.LJFPOOKIIOM(vector, GKLIAEHJENM, 1f);
		if (ALMLMODJEIC && Vector3.Dot(vector2, GKLIAEHJENM) < 0f)
		{
			vector2 = Vector3.ClampMagnitude(vector2, maxVerticalVelocityOnGround);
		}
		JEOBKKJDPFE.velocity = vector3 + vector2;
		KPGJJAFGIFH = 1f;
	}

	protected virtual bool KKGLEBGLMLO()
	{
		if (!userControl.state.HJKPCMBFLKK)
		{
			return false;
		}
		if (userControl.state.EFMPIBOCGGO)
		{
			return false;
		}
		if (!characterAnimation.OJOGOFDLFAD)
		{
			return false;
		}
		if (Time.time < BILDCIMGNIE + jumpRepeatDelayTime)
		{
			return false;
		}
		ALMLMODJEIC = false;
		GADBCNEHLEK = Time.time + 0.1f;
		Vector3 vector = userControl.state.ONJABLODIBF * airSpeed;
		vector += transform.up * jumpPower;
		if (smoothJump)
		{
			StopAllCoroutines();
			StartCoroutine(ENMBMPEENOI(vector - JEOBKKJDPFE.velocity));
		}
		else
		{
			JEOBKKJDPFE.velocity = vector;
		}
		return true;
	}

	public override void FEEJPOONKEC(Vector3 APFNHKFLFMG, Quaternion KNAPLIAGEJJ)
	{
		HFIPKJJMGEG += Time.deltaTime;
		HMDOOGNBCJC += APFNHKFLFMG;
		DAPABEENIIE *= KNAPLIAGEJJ;
	}

	[IteratorStateMachine(typeof(HFGBAIIPABA))]
	private IEnumerator ENMBMPEENOI(Vector3 KKFILIOEGCF)
	{
		//yield-return decompiler failed: Could not find currentField
		return new HFGBAIIPABA(0)
		{
			_003C_003E4__this = this,
			jumpVelocity = KKFILIOEGCF
		};
	}

	protected override void Start()
	{
		base.Start();
		JODIKCJCEIP = GetComponent<Animator>();
		if (JODIKCJCEIP == null)
		{
			JODIKCJCEIP = characterAnimation.GetComponent<Animator>();
		}
		BDPIJOJCBGP = -GKLIAEHJENM.normalized;
		ALMLMODJEIC = true;
		animState.ALMLMODJEIC = true;
		if (cam != null)
		{
			cam.enabled = false;
		}
	}
}
