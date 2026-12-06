using UnityEngine;

namespace IWanna;

public abstract class LocomotionBehaviour : ActorBehaviour
{
	[SerializeField]
	private Vector2 additivePosition;

	private RaycastHit2D[] FDNOOOFLMBC = new RaycastHit2D[10];

	private RaycastHit2D[] LFGIEPJGKDJ = new RaycastHit2D[4];

	private int EOGDJKJPEKN;

	private JEDLKIMBIJL CCGFMEOEOKJ;

	private LLANCDDAKGA FCLJJBBIDIB;

	private string MCEONGKKLMH;

	private LocomotionBlackboard ICIFKLCECDC => LIDAOPJEMCN<LocomotionBlackboard>();

	public override void HDNOFAGNPLN()
	{
		base.HDNOFAGNPLN();
		if (PJOPLFMLOPC().AFGJDJJPBKG())
		{
			DACIDENFEHF();
		}
	}

	protected abstract bool ODPKECBBKLG();

	public virtual void CANCIJEFKFB()
	{
		if (ICIFKLCECDC.HGBHMBPHKEE(HAFEAFKOIAH.DisableControlTag))
		{
			return;
		}
		if (ICIFKLCECDC.move.x > 0.01f)
		{
			ACGGPJLJKCA(KJHBGFCCFCE: true);
		}
		else if (ICIFKLCECDC.move.x < -0.01f)
		{
			ACGGPJLJKCA(KJHBGFCCFCE: false);
		}
		if (ICIFKLCECDC.animator != null)
		{
			ICIFKLCECDC.animator.SetBool("grounded", ICIFKLCECDC.IGHDMILPJAK);
			ICIFKLCECDC.animator.SetFloat("velocityX", Mathf.Abs(ICIFKLCECDC.velocity.x) / ICIFKLCECDC.maxSpeed);
		}
		if (ICIFKLCECDC.jumpState == JGHAPJMOHCO.Grounded)
		{
			if (ICIFKLCECDC.IGHDMILPJAK)
			{
				if (ICIFKLCECDC.move.x == 0f)
				{
					BFIOPAOHAGE();
				}
				else
				{
					MONCHPKLHJB();
				}
			}
			else if (ICIFKLCECDC.velocity.y > 0f)
			{
				FJJCEDKJBMI();
			}
			else
			{
				MHINNBENFAJ();
			}
		}
		else if (ICIFKLCECDC.jumpState == JGHAPJMOHCO.PrepareToJump)
		{
			OLJPKBALBEF();
		}
		else if (ICIFKLCECDC.jumpState == JGHAPJMOHCO.Landed)
		{
			KGGJPFDDEGE();
		}
		else if (ICIFKLCECDC.velocity.y > 0f)
		{
			FJJCEDKJBMI();
		}
		else
		{
			MHINNBENFAJ();
		}
	}

	protected virtual bool JNEDMNALAGB(Collider2D IJJOKMHFOKD)
	{
		return true;
	}

	protected abstract bool AEKALABLLLK();

	protected virtual bool EEOOGDJGAJE(Vector2 HIBJHKBGELE, float MEEPBPJJGMN, out Vector2 CDDENBGIPKG)
	{
		ContactFilter2D contactFilter = new ContactFilter2D
		{
			useTriggers = false
		};
		CDDENBGIPKG = default;
		int num = Physics2D.Raycast(HIBJHKBGELE, EBEFCAFCHKO(), contactFilter, FDNOOOFLMBC, MEEPBPJJGMN);
		for (int i = 0; i < num; i++)
		{
			if (FDNOOOFLMBC[i].collider != null && JNEDMNALAGB(FDNOOOFLMBC[i].collider))
			{
				CDDENBGIPKG = FDNOOOFLMBC[i].point;
				return true;
			}
		}
		return false;
	}

	private void LBPDAPEBFFF(Vector2 IDNAGNLBKHM)
	{
		float x = 0f;
		if (Mathf.Abs(IDNAGNLBKHM.x) > ICIFKLCECDC.minMoveDeadZone)
		{
			Vector2 direction = new Vector2(Mathf.Sign(IDNAGNLBKHM.x), 0f);
			float num = Mathf.Abs(IDNAGNLBKHM.x);
			int num2 = ICIFKLCECDC.body.Cast(direction, ICIFKLCECDC.contactFilter, ICIFKLCECDC.hitBuffer, num + ICIFKLCECDC.shellRadius);
			for (int i = 0; i < num2; i++)
			{
				if (!(ICIFKLCECDC.hitBuffer[i].collider == ICIFKLCECDC.JKDDCNJCOEN))
				{
					float num3 = ICIFKLCECDC.hitBuffer[i].distance - ICIFKLCECDC.shellRadius;
					if (num3 < num)
					{
						num = Mathf.Max(0f, num3);
					}
				}
			}
			x = Mathf.Sign(IDNAGNLBKHM.x) * num;
		}
		float y = 0f;
		if (Mathf.Abs(IDNAGNLBKHM.y) > ICIFKLCECDC.minMoveDeadZone)
		{
			Vector2 direction2 = new Vector2(0f, Mathf.Sign(IDNAGNLBKHM.y));
			float num4 = Mathf.Abs(IDNAGNLBKHM.y);
			int num5 = ICIFKLCECDC.body.Cast(direction2, ICIFKLCECDC.contactFilter, ICIFKLCECDC.hitBuffer, num4 + ICIFKLCECDC.shellRadius);
			for (int j = 0; j < num5; j++)
			{
				if (!(ICIFKLCECDC.hitBuffer[j].collider == ICIFKLCECDC.JKDDCNJCOEN))
				{
					float num6 = ICIFKLCECDC.hitBuffer[j].distance - ICIFKLCECDC.shellRadius;
					if (num6 < num4)
					{
						num4 = Mathf.Max(0f, num6);
					}
				}
			}
			y = Mathf.Sign(IDNAGNLBKHM.y) * num4;
		}
		additivePosition += new Vector2(x, y);
		PJOPLFMLOPC().AFGJDJJPBKG();
	}

	private void MEDPFPENEON()
	{
		if (!PJOPLFMLOPC().AFGJDJJPBKG())
		{
			ICIFKLCECDC.attachedMotor = null;
			return;
		}
		if (ICIFKLCECDC.JKDDCNJCOEN == null)
		{
			ICIFKLCECDC.attachedMotor = null;
			return;
		}
		Rigidbody2D attachedRigidbody = ICIFKLCECDC.JKDDCNJCOEN.attachedRigidbody;
		ICIFKLCECDC.attachedMotor = (attachedRigidbody ? attachedRigidbody.gameObject.GetComponent<PlatformMover>() : null);
	}

	private void NHEABKKBPGJ()
	{
		ICIFKLCECDC.targetVelocity = Vector2.zero;
		HKBEKCNJEAK();
	}

	protected virtual JEDLKIMBIJL CLFMPLOKLFN()
	{
		return EMFLNJIBMAO.LCDPGLOIAGK();
	}

	protected virtual void MHINNBENFAJ()
	{
		if (ICIFKLCECDC.animator != null)
		{
			ICIFKLCECDC.animator?.SetBool("falling", value: true);
		}
	}

	protected virtual void EJLJCOCPMDJ(EBKLCCCIFJI FJIJPJEHALB)
	{
		ICIFKLCECDC.velocity = -FJIJPJEHALB.ACCPPFCJFKG * FJIJPJEHALB.KOIOGLNOFPH;
		ICIFKLCECDC.jumpTimes = 0;
		ICIFKLCECDC.JumpTimer = 0f;
		ICIFKLCECDC.stopJump = false;
		if (FJIJPJEHALB.IMJEPJKHLDA == EBKLCCCIFJI.PFNDCKMBDCM.Spring)
		{
			ICIFKLCECDC.springOwnTimer = ICIFKLCECDC.springOwnTime;
		}
	}

	private void MPAIGJNINLC()
	{
		ICIFKLCECDC.JKDDCNJCOEN = null;
	}

	public void LIDGOACODOI()
	{
		if (!ICIFKLCECDC.HGBHMBPHKEE(HAFEAFKOIAH.DisableControlTag))
		{
			FMCMKNOCGBK();
			OCPJLFBLCPN();
		}
	}

	protected void HKBEKCNJEAK()
	{
		if (ICIFKLCECDC.jump)
		{
			if (ICIFKLCECDC.isVineJump)
			{
				ICIFKLCECDC.isVineJump = false;
				ICIFKLCECDC.velocity.y = (ICIFKLCECDC.jumpTakeOffSpeed + 5f) * ICIFKLCECDC.jumpModifier;
				ICIFKLCECDC.jump = false;
			}
			else
			{
				ICIFKLCECDC.velocity.y = ICIFKLCECDC.jumpTakeOffSpeed * ICIFKLCECDC.jumpModifier;
				ICIFKLCECDC.jump = false;
			}
		}
		else if (ICIFKLCECDC.stopJump)
		{
			ICIFKLCECDC.stopJump = false;
			if (ICIFKLCECDC.velocity.y > 0f)
			{
				ICIFKLCECDC.velocity.y *= ICIFKLCECDC.jumpDeceleration;
			}
		}
		if (ICIFKLCECDC.jumpTimes >= 0)
		{
			ICIFKLCECDC.targetVelocity = ICIFKLCECDC.move * ICIFKLCECDC.maxSpeed;
		}
	}

	protected virtual Vector2 IFALDIPLMCM(Vector2 ACEDCBDGEDK, Vector2 AFEANGCIHIP)
	{
		return AFEANGCIHIP;
	}

	protected virtual Vector2 EBEFCAFCHKO()
	{
		return Vector2.right;
	}

	protected abstract bool KKAIGJFMGFI();

	public void HGCADPBMBFB()
	{
		if (!ICIFKLCECDC.HGBHMBPHKEE(HAFEAFKOIAH.DisableControlTag))
		{
			MEDPFPENEON();
			NKKGPILCLFF();
		}
	}

	protected virtual void ACGGPJLJKCA(bool KJHBGFCCFCE)
	{
		Vector3 localScale = PJOPLFMLOPC().transform.localScale;
		PJOPLFMLOPC().transform.localScale = new Vector3((float)(KJHBGFCCFCE ? 1 : (-1)) * Mathf.Abs(localScale.x), localScale.y, localScale.z);
	}

	private void DACIDENFEHF()
	{
		if (IEDIOGNEBPA.KFNAOCIEPHL(ICIFKLCECDC.actorRigidbody, (ICIFKLCECDC.collider2d as BoxCollider2D).size, ICIFKLCECDC.shellRadius, ICIFKLCECDC.contactFilter, out var OIAODKAJCGJ))
		{
			PJOPLFMLOPC().AFGJDJJPBKG();
			ICIFKLCECDC.body.position += OIAODKAJCGJ;
		}
	}

	public override void OJNLJMOFNAK()
	{
		base.OJNLJMOFNAK();
		if (FCLJJBBIDIB != null)
		{
			FCLJJBBIDIB.MGBABOEPEIH();
			FCLJJBBIDIB = null;
		}
		if (CCGFMEOEOKJ != null)
		{
			CCGFMEOEOKJ.MGBABOEPEIH();
			CCGFMEOEOKJ = null;
		}
	}

	protected virtual void KGGJPFDDEGE()
	{
	}

	private void OnEnable()
	{
		if (Application.isPlaying && JALNGJCIDDI.IMEHFOJFKKB != null)
		{
			JALNGJCIDDI.IMEHFOJFKKB.KJPBHKCIJIE(this);
		}
	}

	protected virtual void OLJPKBALBEF()
	{
	}

	public override void NPDMGKJOMDO()
	{
		base.NPDMGKJOMDO();
		EOGDJKJPEKN = LayerMask.NameToLayer("Camera") | LayerMask.NameToLayer("Ignore Raycast");
		CCGFMEOEOKJ = CLFMPLOKLFN();
		if (CCGFMEOEOKJ != null)
		{
			FCLJJBBIDIB = BFBOFABHFJK.KIOMHMGBHLJ<LLANCDDAKGA>();
			MCEONGKKLMH = null;
		}
	}

	protected virtual void AIILEPPLLFB()
	{
	}

	private void NKKGPILCLFF()
	{
		if (!PJOPLFMLOPC().AFGJDJJPBKG())
		{
			ICIFKLCECDC.attachedConveyor = null;
			return;
		}
		Collider2D collider2d = ICIFKLCECDC.collider2d;
		if (collider2d == null)
		{
			ICIFKLCECDC.attachedConveyor = null;
			return;
		}
		Bounds bounds = collider2d.bounds;
		float num = Mathf.Max(bounds.extents.x * 0.5f, 0.02f);
		float distance = ICIFKLCECDC.shellRadius + 0.08f;
		for (int i = -1; i <= 1; i++)
		{
			int num2 = Physics2D.Raycast(new Vector2(bounds.center.x + (float)i * num, bounds.min.y - 0.001f), Vector2.down, ICIFKLCECDC.contactFilter, LFGIEPJGKDJ, distance);
			for (int j = 0; j < num2; j++)
			{
				RaycastHit2D raycastHit2D = LFGIEPJGKDJ[j];
				if (!(raycastHit2D.collider == null) && !(raycastHit2D.collider == collider2d))
				{
					Rigidbody2D attachedRigidbody = raycastHit2D.collider.attachedRigidbody;
					if (attachedRigidbody == null)
					{
						break;
					}
					ConveyorBeltMover component = attachedRigidbody.GetComponent<ConveyorBeltMover>();
					if (!(component != null))
					{
						break;
					}
					ICIFKLCECDC.attachedConveyor = component;
					return;
				}
			}
		}
		ICIFKLCECDC.attachedConveyor = null;
	}

	protected virtual bool MLIJDNEGMOK(Vector2 HIBJHKBGELE, float MEEPBPJJGMN, LayerMask LLNNPGCDBKG)
	{
		if (Physics2D.Raycast(HIBJHKBGELE, Vector2.down, MEEPBPJJGMN, LLNNPGCDBKG).collider != null)
		{
			return false;
		}
		return true;
	}

	private bool PFGCENMGAJM(Vector2 PALNGIABCAP, float ILELGOOFCFG, RaycastHit2D EJCKPEIJDMO, out float ICAJCABJMNC)
	{
		ICAJCABJMNC = 0f;
		float maxStepHeight = ICIFKLCECDC.maxStepHeight;
		if (maxStepHeight <= 0f || EJCKPEIJDMO.collider == null)
		{
			return false;
		}
		Bounds bounds = ICIFKLCECDC.collider2d.bounds;
		float y = bounds.min.y;
		float y2 = EJCKPEIJDMO.collider.bounds.max.y;
		ICAJCABJMNC = y2 - y + ICIFKLCECDC.shellRadius;
		if (ICAJCABJMNC <= 0f || ICAJCABJMNC > maxStepHeight)
		{
			ICAJCABJMNC = 0f;
			return false;
		}
		int num = Physics2D.Raycast(new Vector2(ICIFKLCECDC.body.position.x + PALNGIABCAP.x * (bounds.extents.x + ICIFKLCECDC.shellRadius), y + ICAJCABJMNC + ICIFKLCECDC.shellRadius), PALNGIABCAP, ICIFKLCECDC.contactFilter, FDNOOOFLMBC, ILELGOOFCFG + ICIFKLCECDC.shellRadius);
		for (int i = 0; i < num; i++)
		{
			RaycastHit2D raycastHit2D = FDNOOOFLMBC[i];
			if (!(raycastHit2D.collider == null) && !(raycastHit2D.collider == ICIFKLCECDC.collider2d) && raycastHit2D.normal.y <= ICIFKLCECDC.minGroundNormalY)
			{
				ICAJCABJMNC = 0f;
				return false;
			}
		}
		return true;
	}

	private void KOIEMHFOBEL()
	{
		DEOIBHBBLMJ dEOIBHBBLMJ = CCGFMEOEOKJ.GONFFBPLNAK;
		dEOIBHBBLMJ.GADGCNEMIBJ("jumpDown", ODPKECBBKLG());
		bool flag = ODPKECBBKLG();
		dEOIBHBBLMJ.GADGCNEMIBJ("jumpHeld", flag);
		if (ICIFKLCECDC.jumpHeldPrev && !flag)
		{
			ICIFKLCECDC.jumpReleased = true;
		}
		ICIFKLCECDC.jumpHeldPrev = flag;
		dEOIBHBBLMJ.GADGCNEMIBJ("jumpUp", AEKALABLLLK());
		bool shotLatch = ICIFKLCECDC.shotLatch;
		ICIFKLCECDC.shotLatch = false;
		dEOIBHBBLMJ.GADGCNEMIBJ("shot", shotLatch);
	}

	protected virtual void BFIOPAOHAGE()
	{
	}

	protected abstract float MJEPGLKAHDM();

	private void OCPJLFBLCPN()
	{
		if (ICIFKLCECDC.controlEnabled)
		{
			ICIFKLCECDC.move.x = MJEPGLKAHDM();
			MKFGHKKGPDF();
		}
		else
		{
			ICIFKLCECDC.move.x = 0f;
		}
		NHEABKKBPGJ();
		if ((double)ICIFKLCECDC.JumpTimer < (double)ICIFKLCECDC.canJumpTime + 0.1)
		{
			ICIFKLCECDC.JumpTimer += Time.fixedDeltaTime;
		}
		if (ICIFKLCECDC.springOwnTimer > 0f)
		{
			ICIFKLCECDC.springOwnTimer = Mathf.Max(0f, ICIFKLCECDC.springOwnTimer - Time.fixedDeltaTime);
		}
		if (ICIFKLCECDC.move.x > 0.01f)
		{
			if (PJOPLFMLOPC().AFGJDJJPBKG())
			{
				LLFGBDBOFJL.IMEHFOJFKKB.KPOBJBNKLJP("ON_PLAYER_INPUT", BBIJOFNPKHE.RightMove);
			}
		}
		else if (ICIFKLCECDC.move.x < -0.01f && PJOPLFMLOPC().AFGJDJJPBKG())
		{
			LLFGBDBOFJL.IMEHFOJFKKB.KPOBJBNKLJP("ON_PLAYER_INPUT", BBIJOFNPKHE.LeftMove);
		}
	}

	public override void HBLIGMPPIDN(MENFPKLIBDM IPGDKGJKDNO)
	{
		base.HBLIGMPPIDN(IPGDKGJKDNO);
		switch (IPGDKGJKDNO.NLCEOGLCJCH)
		{
		case PNPHMCOCELJ.ActorAddForce:
			EJLJCOCPMDJ(IPGDKGJKDNO as EBKLCCCIFJI);
			break;
		case PNPHMCOCELJ.ActorEnableMoveController:
			CBBDFDCMFPP(IPGDKGJKDNO as GGPJACEHHPG);
			break;
		}
	}

	private void MKFGHKKGPDF()
	{
		KOIEMHFOBEL();
		FCLJJBBIDIB.FGHIOHCPJCF = PJOPLFMLOPC();
		CCGFMEOEOKJ.OKLKJLAPMGP(FCLJJBBIDIB, PJOPLFMLOPC());
		ICIFKLCECDC.jumpState = FEENDHNMFAL(CCGFMEOEOKJ.LNIBOOHEIAD, MCEONGKKLMH);
		MCEONGKKLMH = CCGFMEOEOKJ.LNIBOOHEIAD;
	}

	protected virtual void CBBDFDCMFPP(GGPJACEHHPG FJIJPJEHALB)
	{
		ICIFKLCECDC.controlEnabled = FJIJPJEHALB.LHAKAMMMCHM;
	}

	protected virtual void FJJCEDKJBMI()
	{
		if (ICIFKLCECDC.animator != null)
		{
			ICIFKLCECDC.animator?.SetBool("falling", value: false);
		}
	}

	private Vector2 LMFNCELHNMK(Vector2 ONJABLODIBF, bool LJPDHNPOOFL, bool OMGIMAPPGMC = false)
	{
		float num = ONJABLODIBF.magnitude;
		float num2 = 0f;
		if (num > ICIFKLCECDC.minMoveDistance)
		{
			int num3 = ICIFKLCECDC.body.Cast(ONJABLODIBF, ICIFKLCECDC.contactFilter, ICIFKLCECDC.hitBuffer, num + ICIFKLCECDC.shellRadius);
			for (int i = 0; i < num3; i++)
			{
				Vector2 normal = ICIFKLCECDC.hitBuffer[i].normal;
				bool flag = false;
				float ICAJCABJMNC;
				if (normal.y > ICIFKLCECDC.minGroundNormalY)
				{
					ICIFKLCECDC.IGHDMILPJAK = true;
					ICIFKLCECDC.JKDDCNJCOEN = ICIFKLCECDC.hitBuffer[i].collider;
					if (LJPDHNPOOFL)
					{
						ICIFKLCECDC.groundNormal = normal;
						normal.x = 0f;
					}
					float num4 = Vector2.Dot(ICIFKLCECDC.velocity, normal);
					if (num4 < 0f)
					{
						ICIFKLCECDC.velocity -= num4 * normal;
					}
				}
				else if (LJPDHNPOOFL)
				{
					ICIFKLCECDC.velocity.y = Mathf.Min(ICIFKLCECDC.velocity.y, 0f);
				}
				else if (OMGIMAPPGMC && PFGCENMGAJM(ONJABLODIBF.normalized, ONJABLODIBF.magnitude, ICIFKLCECDC.hitBuffer[i], out ICAJCABJMNC))
				{
					num2 = ICAJCABJMNC;
					flag = true;
				}
				else
				{
					ICIFKLCECDC.velocity.x *= 0f;
				}
				if (!flag)
				{
					float num5 = ICIFKLCECDC.hitBuffer[i].distance - ICIFKLCECDC.shellRadius;
					num = ((num5 < num) ? num5 : num);
				}
			}
		}
		PJOPLFMLOPC().AFGJDJJPBKG();
		Vector2 result = ONJABLODIBF.normalized * num;
		if (num2 > 0f)
		{
			result += Vector2.up * num2;
		}
		return result;
	}

	private JGHAPJMOHCO FEENDHNMFAL(string DCNCKLOKFJM, string ONGAGNODLBK)
	{
		switch (DCNCKLOKFJM)
		{
		case "Jumping":
			if (!(ONGAGNODLBK != "Jumping"))
			{
				return JGHAPJMOHCO.Jumping;
			}
			return JGHAPJMOHCO.PrepareToJump;
		case "InFlight":
			return JGHAPJMOHCO.InFlight;
		case "Landed":
			return JGHAPJMOHCO.Landed;
		default:
			return JGHAPJMOHCO.Grounded;
		}
	}

	protected virtual void MONCHPKLHJB()
	{
	}

	private void OnDisable()
	{
		if (Application.isPlaying && JALNGJCIDDI.IMEHFOJFKKB != null)
		{
			JALNGJCIDDI.IMEHFOJFKKB.DCLALOAHJFC(this);
		}
	}

	protected void FMCMKNOCGBK()
	{
		additivePosition = Vector3.zero;
		AIILEPPLLFB();
	}

	public void JHDJKMEAENM()
	{
		if (ICIFKLCECDC.HGBHMBPHKEE(HAFEAFKOIAH.DisableControlTag))
		{
			return;
		}
		if (ICIFKLCECDC.velocity.y < 0f)
		{
			if (ICIFKLCECDC.inWater)
			{
				ICIFKLCECDC.velocity.y = -3f;
			}
			else
			{
				ICIFKLCECDC.velocity += ICIFKLCECDC.gravityModifier * Physics2D.gravity * Time.fixedDeltaTime;
			}
		}
		else
		{
			ICIFKLCECDC.velocity += ICIFKLCECDC.gravityModifier * Physics2D.gravity * Time.fixedDeltaTime;
		}
		Vector2 vector = new Vector2(ICIFKLCECDC.groundNormal.y, 0f - ICIFKLCECDC.groundNormal.x);
		float num = 0f;
		if (ICIFKLCECDC.attachedConveyor != null)
		{
			num = Vector2.Dot(ICIFKLCECDC.attachedConveyor.MHJMHNOOMLF, vector) * ICIFKLCECDC.attachedConveyor.moveSpeed;
			ICIFKLCECDC.conveyorVelocity = num;
		}
		else
		{
			ICIFKLCECDC.conveyorVelocity = Mathf.MoveTowards(ICIFKLCECDC.conveyorVelocity, 0f, ICIFKLCECDC.conveyorDeceleration * Time.fixedDeltaTime);
		}
		ICIFKLCECDC.velocity.x = Mathf.MoveTowards(ICIFKLCECDC.velocity.x, ICIFKLCECDC.targetVelocity.x + ICIFKLCECDC.conveyorVelocity, ICIFKLCECDC.speedBufferDuration * Time.fixedDeltaTime);
		bool oMGIMAPPGMC = ICIFKLCECDC.IGHDMILPJAK && (ICIFKLCECDC.jumpState == JGHAPJMOHCO.Grounded || ICIFKLCECDC.jumpState == JGHAPJMOHCO.Landed);
		ICIFKLCECDC.IGHDMILPJAK = false;
		if (ICIFKLCECDC.attachedMotor != null)
		{
			Vector3 vector2 = ICIFKLCECDC.attachedMotor.EOBFBCMLJCC;
			LBPDAPEBFFF(vector2);
		}
		Vector2 vector3 = ICIFKLCECDC.velocity * Time.fixedDeltaTime;
		Vector2 oNJABLODIBF = vector * vector3.x;
		MPAIGJNINLC();
		Vector2 vector4 = LMFNCELHNMK(oNJABLODIBF, LJPDHNPOOFL: false, oMGIMAPPGMC);
		oNJABLODIBF = Vector2.up * vector3.y;
		Vector2 vector5 = LMFNCELHNMK(oNJABLODIBF, LJPDHNPOOFL: true);
		if (vector4.sqrMagnitude > ICIFKLCECDC.minMoveDeadZone)
		{
			additivePosition += vector4;
		}
		if (vector5.sqrMagnitude > ICIFKLCECDC.minMoveDeadZone)
		{
			additivePosition += vector5;
		}
		Vector2 position = ICIFKLCECDC.body.position;
		Vector2 vector6 = position + additivePosition;
		if (PJOPLFMLOPC().AFGJDJJPBKG())
		{
			ICIFKLCECDC.body.MovePosition(vector6);
		}
		else
		{
			ICIFKLCECDC.body.position = IFALDIPLMCM(position, vector6);
		}
		if (ICIFKLCECDC.jumpState == JGHAPJMOHCO.PrepareToJump)
		{
			ICIFKLCECDC.IGHDMILPJAK = false;
		}
	}
}
