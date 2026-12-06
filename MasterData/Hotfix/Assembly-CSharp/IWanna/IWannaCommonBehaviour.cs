using System;
using UnityEngine;

namespace IWanna;

public class IWannaCommonBehaviour : ActorBehaviour
{
	private class FGLNHEECPKH
	{
		public LCLILMAKECI GLOMABFJPLO;

		public bool JFODNGGCAIP;

		public float DHGMFPJDFNG;

		public float GMLNMKJCLGK;

		public GIJIJFJHFEM ELFIPGCHNAJ;

		public Vector3 IELCECJECBE;

		public Vector3 AFEANGCIHIP;

		public float LMPKNNDBFFF;

		public float DEFOAMHMDLH;

		public Vector3 HCIMEMEBJCO;

		public Vector3 GBFGMIBDJAF
		{
			get
			{
				float f = DHGMFPJDFNG * ((float)Math.PI / 180f);
				return new Vector3(Mathf.Cos(f), Mathf.Sin(f), 0f).normalized;
			}
		}

		public FGLNHEECPKH()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	private FGLNHEECPKH LCEDIDLMHJJ;

	private Vector3 FDDMBJDAGEH;

	private Vector3 AFEANGCIHIP;

	private bool BJLMHLMBNJC;

	private IWannaBlackboardBase ICIFKLCECDC => LIDAOPJEMCN<IWannaBlackboardBase>();

	protected virtual PlatformMover CADGPEGMOAN
	{
		get
		{
			/*Error: Read out of bounds.*/;
		}
	}

	protected bool IFAEGHIGJOI
	{
		get
		{
			if (LCEDIDLMHJJ != null)
			{
				return LCEDIDLMHJJ.JFODNGGCAIP;
			}
			return false;
		}
	}

	protected virtual void LODCEMCIFDE()
	{
		if (!ICIFKLCECDC.HGBHMBPHKEE(HAFEAFKOIAH.DisableControlTag))
		{
			ICIFKLCECDC.LLFJKHKAHOJ(BMPBEDMIFDM.OnDied);
			ICIFKLCECDC.PKBJDDMKOOD(HAFEAFKOIAH.DIE);
			if (ICIFKLCECDC.destroyOnDie)
			{
				PJOPLFMLOPC().GCCMABMJBBD();
			}
			if (ICIFKLCECDC is LocomotionBlackboard locomotionBlackboard)
			{
				locomotionBlackboard.velocity = Vector2.zero;
				locomotionBlackboard.targetVelocity = Vector2.zero;
			}
			BCBOEILLANC();
		}
	}

	private void LIMCBHDFGHK()
	{
		if (CADGPEGMOAN != null)
		{
			CADGPEGMOAN.BHHCDDGFLFL(LCEDIDLMHJJ.HCIMEMEBJCO);
		}
		else
		{
			FDDMBJDAGEH += LCEDIDLMHJJ.HCIMEMEBJCO;
		}
		LCEDIDLMHJJ.JFODNGGCAIP = false;
	}

	protected virtual void EKPKCNFAEFF(GGCJKBNEGDI FJIJPJEHALB)
	{
	}

	protected virtual void MOIBNFIJDJD(DNCCJACMEED FJIJPJEHALB)
	{
		if (LCEDIDLMHJJ != null)
		{
			LCEDIDLMHJJ.JFODNGGCAIP = false;
		}
	}

	protected virtual void BJKDDIPJGKE(NJIOPAGMGMA FJIJPJEHALB)
	{
		transform.Rotate(new Vector3(0f, 0f, 1f), FJIJPJEHALB.DHGMFPJDFNG);
	}

	protected virtual void KJAKKBGABAL(NHPILNPDFGK FJIJPJEHALB)
	{
		PJOPLFMLOPC<IWannaActorBase>().PCBBDGAIFOF(FJIJPJEHALB.AOJLKMGGJCD);
	}

	private void FMBMBOLBLNI()
	{
		float num = Vector3.Distance(LCEDIDLMHJJ.IELCECJECBE, LCEDIDLMHJJ.AFEANGCIHIP);
		if (num < 0.0001f)
		{
			LCEDIDLMHJJ.JFODNGGCAIP = false;
			if (CADGPEGMOAN != null)
			{
				CADGPEGMOAN.JGPKILCIBIG(LCEDIDLMHJJ.AFEANGCIHIP);
				return;
			}
			AFEANGCIHIP = LCEDIDLMHJJ.AFEANGCIHIP;
			BJLMHLMBNJC = true;
			return;
		}
		float num2 = num / LCEDIDLMHJJ.LMPKNNDBFFF;
		Vector3 vector = LCEDIDLMHJJ.AFEANGCIHIP - transform.position;
		float magnitude = vector.magnitude;
		float num3 = num2 * Time.fixedDeltaTime;
		if (magnitude <= num3)
		{
			Vector3 vector2 = vector;
			if (CADGPEGMOAN != null)
			{
				CADGPEGMOAN.BHHCDDGFLFL(vector2);
			}
			else
			{
				FDDMBJDAGEH += vector2;
			}
			LCEDIDLMHJJ.JFODNGGCAIP = false;
			if (CADGPEGMOAN != null)
			{
				CADGPEGMOAN.JGPKILCIBIG(LCEDIDLMHJJ.AFEANGCIHIP);
				return;
			}
			AFEANGCIHIP = LCEDIDLMHJJ.AFEANGCIHIP;
			BJLMHLMBNJC = true;
		}
		else
		{
			Vector3 vector3 = vector.normalized * num3;
			if (CADGPEGMOAN != null)
			{
				CADGPEGMOAN.BHHCDDGFLFL(vector3);
			}
			else
			{
				FDDMBJDAGEH += vector3;
			}
		}
	}

	protected virtual void OJPMBBOLEKO()
	{
		if (LCEDIDLMHJJ == null)
		{
			return;
		}
		if (LCEDIDLMHJJ.JFODNGGCAIP)
		{
			switch (LCEDIDLMHJJ.GLOMABFJPLO)
			{
			case LCLILMAKECI.Direct:
				LIMCBHDFGHK();
				break;
			case LCLILMAKECI.StartMove:
				HHAKKGMGDKD();
				break;
			case LCLILMAKECI.TransformTarget:
				FMBMBOLBLNI();
				break;
			}
		}
		if (CADGPEGMOAN == null)
		{
			if (BJLMHLMBNJC)
			{
				transform.position = AFEANGCIHIP;
			}
			else if (!IEDIOGNEBPA.MFFMIEOCOIA(FDDMBJDAGEH))
			{
				transform.position += FDDMBJDAGEH;
			}
		}
		FDDMBJDAGEH = Vector3.zero;
	}

	protected virtual void KFNHPMKNGDA(JBPNAKOOIDC FJIJPJEHALB)
	{
		transform.localScale = FJIJPJEHALB.NLEPJEHDPIN;
	}

	protected virtual void BJJMOOCJNKE(FHDHJEDOCJP FJIJPJEHALB)
	{
		ICIFKLCECDC.HGBHMBPHKEE(HAFEAFKOIAH.DisableControlTag);
	}

	private void HHAKKGMGDKD()
	{
		float fixedDeltaTime = Time.fixedDeltaTime;
		Vector3 vector = LCEDIDLMHJJ.GBFGMIBDJAF * LCEDIDLMHJJ.GMLNMKJCLGK * fixedDeltaTime;
		if (CADGPEGMOAN != null)
		{
			CADGPEGMOAN.BHHCDDGFLFL(vector);
		}
		else
		{
			FDDMBJDAGEH += vector;
		}
	}

	protected virtual void JJCDDOMEOGA(IAFACANIDKF FJIJPJEHALB)
	{
		if (LCEDIDLMHJJ == null)
		{
			LCEDIDLMHJJ = new FGLNHEECPKH();
		}
		BJLMHLMBNJC = false;
		LCEDIDLMHJJ.GLOMABFJPLO = FJIJPJEHALB.GLOMABFJPLO;
		if (FJIJPJEHALB.GLOMABFJPLO == LCLILMAKECI.TransformTarget)
		{
			LCEDIDLMHJJ.IELCECJECBE = transform.position;
			LCEDIDLMHJJ.AFEANGCIHIP = FJIJPJEHALB.IEELGIJIDAL.position;
			LCEDIDLMHJJ.LMPKNNDBFFF = Mathf.Max(FJIJPJEHALB.LMPKNNDBFFF, 0.0001f);
			LCEDIDLMHJJ.DEFOAMHMDLH = 0f;
		}
		else if (FJIJPJEHALB.GLOMABFJPLO == LCLILMAKECI.Direct)
		{
			LCEDIDLMHJJ.HCIMEMEBJCO = FJIJPJEHALB.HCIMEMEBJCO;
		}
		else if (FJIJPJEHALB.GLOMABFJPLO == LCLILMAKECI.StartMove)
		{
			LCEDIDLMHJJ.DHGMFPJDFNG = FJIJPJEHALB.OPIMPIENAIF;
			LCEDIDLMHJJ.GMLNMKJCLGK = FJIJPJEHALB.GMLNMKJCLGK;
			LCEDIDLMHJJ.ELFIPGCHNAJ = FJIJPJEHALB.ELFIPGCHNAJ;
		}
		LCEDIDLMHJJ.JFODNGGCAIP = true;
	}

	public override void OJNLJMOFNAK()
	{
		if (LCEDIDLMHJJ != null)
		{
			LCEDIDLMHJJ.JFODNGGCAIP = false;
		}
		base.OJNLJMOFNAK();
	}

	private void MAIAJAJAMEF(FHDHJEDOCJP FJIJPJEHALB)
	{
		if (!ICIFKLCECDC.HGBHMBPHKEE(HAFEAFKOIAH.DisableControlTag))
		{
			BJJMOOCJNKE(FJIJPJEHALB);
			if (FJIJPJEHALB.IEELGIJIDAL != null && FJIJPJEHALB.IEELGIJIDAL.AFGJDJJPBKG())
			{
				ICIFKLCECDC.LLFJKHKAHOJ(BMPBEDMIFDM.OnCollisionWithPlayer);
			}
		}
	}

	protected virtual void BCBOEILLANC()
	{
	}

	protected virtual void ONCDGDEMEKA(HDCKEOJNJHH FJIJPJEHALB)
	{
		if (!ICIFKLCECDC.damageable)
		{
			return;
		}
		ICIFKLCECDC.curHP = Math.Max(ICIFKLCECDC.curHP + FJIJPJEHALB.LOKMLJIFKIO, 0);
		if (FJIJPJEHALB.PGLIFEADPLM != null)
		{
			if (FJIJPJEHALB.PGLIFEADPLM.DNHJLDIDFHK() == JCBJLMJPPFG.IWannaBomb)
			{
				ICIFKLCECDC.LLFJKHKAHOJ(BMPBEDMIFDM.OnAttackedByBomb);
			}
			else
			{
				ICIFKLCECDC.LLFJKHKAHOJ(BMPBEDMIFDM.OnAttacked);
			}
		}
		if (ICIFKLCECDC.curHP == 0)
		{
			LODCEMCIFDE();
		}
	}

	private void HENFCMJAHAN(EDMAAGFDAJF FJIJPJEHALB)
	{
		if (!ICIFKLCECDC.HGBHMBPHKEE(HAFEAFKOIAH.DisableControlTag))
		{
			CBBANGHFMKA(FJIJPJEHALB);
		}
	}

	public override void HBLIGMPPIDN(MENFPKLIBDM IPGDKGJKDNO)
	{
		switch (IPGDKGJKDNO.NLCEOGLCJCH)
		{
		case PNPHMCOCELJ.ActorRotate:
			BJKDDIPJGKE(IPGDKGJKDNO as NJIOPAGMGMA);
			break;
		case PNPHMCOCELJ.ActorScale:
			KFNHPMKNGDA(IPGDKGJKDNO as JBPNAKOOIDC);
			break;
		case PNPHMCOCELJ.ActorFadeInOut:
			EKPKCNFAEFF(IPGDKGJKDNO as GGCJKBNEGDI);
			break;
		case PNPHMCOCELJ.TakeDamage:
			ONCDGDEMEKA(IPGDKGJKDNO as HDCKEOJNJHH);
			break;
		case PNPHMCOCELJ.ActorCollisionStart:
			MAIAJAJAMEF(IPGDKGJKDNO as FHDHJEDOCJP);
			break;
		case PNPHMCOCELJ.ActorCollisionStay:
			HENFCMJAHAN(IPGDKGJKDNO as EDMAAGFDAJF);
			break;
		case PNPHMCOCELJ.DoDie:
			LODCEMCIFDE();
			break;
		case PNPHMCOCELJ.ActorShow:
			KJAKKBGABAL(IPGDKGJKDNO as NHPILNPDFGK);
			break;
		case PNPHMCOCELJ.ActorTranslation:
			JJCDDOMEOGA(IPGDKGJKDNO as IAFACANIDKF);
			break;
		case PNPHMCOCELJ.ActorStopMove:
			MOIBNFIJDJD(IPGDKGJKDNO as DNCCJACMEED);
			break;
		case PNPHMCOCELJ.ActorCollisionEnd:
		case PNPHMCOCELJ.ActorAddForce:
		case PNPHMCOCELJ.OnTriggerEvent:
			break;
		}
	}

	protected virtual void CBBANGHFMKA(EDMAAGFDAJF FJIJPJEHALB)
	{
	}

	public override void PGONHEDEIGL()
	{
		base.PGONHEDEIGL();
		OJPMBBOLEKO();
	}
}
