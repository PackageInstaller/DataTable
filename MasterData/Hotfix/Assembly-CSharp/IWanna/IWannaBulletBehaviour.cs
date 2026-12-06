using UnityEngine;

namespace IWanna;

public class IWannaBulletBehaviour : IWannaCommonBehaviour
{
	private IWannaBulletBlackboard ICIFKLCECDC => LIDAOPJEMCN<IWannaBulletBlackboard>();

	public override void PGONHEDEIGL()
	{
		if (!ICIFKLCECDC.PLMDNFIBIJF(HAFEAFKOIAH.DIE))
		{
			base.PGONHEDEIGL();
			float fixedDeltaTime = Time.fixedDeltaTime;
			ICIFKLCECDC.StartTime += fixedDeltaTime;
			if (ICIFKLCECDC.StartTime > ICIFKLCECDC.MaxAliveTime)
			{
				LODCEMCIFDE();
				return;
			}
			float num = GONFFBPLNAK.PJJMNKGBKFB<float>("INT_BULLET_SPEED");
			Vector3 vector = GONFFBPLNAK.PJJMNKGBKFB<Vector3>("VECTOR3_BULLET_DIRECTION");
			transform.position += vector * num * fixedDeltaTime;
			float z = Mathf.Atan2(vector.y, vector.x) * 57.29578f;
			Quaternion rotation = Quaternion.Euler(0f, 0f, z);
			ICIFKLCECDC.BulletRoot.rotation = rotation;
		}
	}

	protected override void LODCEMCIFDE()
	{
		base.LODCEMCIFDE();
	}

	protected void MIMFJJEDHCK(OKOKBDODDNM FJIJPJEHALB)
	{
		if (!ICIFKLCECDC.PLMDNFIBIJF(HAFEAFKOIAH.DIE))
		{
			Vector3 iHLJCDKGMGC = FJIJPJEHALB.IHLJCDKGMGC;
			Vector3 inDirection = GONFFBPLNAK.PJJMNKGBKFB<Vector3>("VECTOR3_BULLET_DIRECTION");
			inDirection = -Vector3.Reflect(inDirection, iHLJCDKGMGC);
			PJOPLFMLOPC().transform.position = FJIJPJEHALB.ICIOIHFIECB.position;
			float z = Mathf.Atan2(inDirection.y, inDirection.x) * 57.29578f;
			Quaternion rotation = Quaternion.Euler(0f, 0f, z);
			ICIFKLCECDC.BulletRoot.rotation = rotation;
			Debug.Log($"[Bullet] Receive command: {FJIJPJEHALB.GetType()}, reflectNormal = {FJIJPJEHALB.IHLJCDKGMGC}");
			GONFFBPLNAK.GADGCNEMIBJ("VECTOR3_BULLET_DIRECTION", inDirection);
		}
	}

	protected override void BJJMOOCJNKE(FHDHJEDOCJP FJIJPJEHALB)
	{
		base.BJJMOOCJNKE(FJIJPJEHALB);
		if (ICIFKLCECDC.PLMDNFIBIJF(HAFEAFKOIAH.DIE) || FJIJPJEHALB.IEELGIJIDAL == null)
		{
			return;
		}
		if (GONFFBPLNAK.FFIDBACBGBP<IWannaActorBase>("ACTOR_BULLET_SHOOTER").AFGJDJJPBKG())
		{
			if (FJIJPJEHALB.IEELGIJIDAL.DNHJLDIDFHK() != JCBJLMJPPFG.IWannaBulletBounce && !FJIJPJEHALB.IEELGIJIDAL.AFGJDJJPBKG() && FJIJPJEHALB.IEELGIJIDAL.CCJOJNIGGBE.PEIAMLDAMBO(HEHCLOLJJPI.FromPlayer))
			{
				if (FJIJPJEHALB.IEELGIJIDAL.CCJOJNIGGBE.damageable)
				{
					HDCKEOJNJHH hDCKEOJNJHH = KPDPAEHDFBD.IMEHFOJFKKB.CPHAJOBJLKL<HDCKEOJNJHH>();
					hDCKEOJNJHH.LOKMLJIFKIO = -1 * GONFFBPLNAK.PJJMNKGBKFB<int>("INT_BULLET_DAMAGE");
					hDCKEOJNJHH.PGLIFEADPLM = PJOPLFMLOPC<IWannaActorBase>();
					FJIJPJEHALB.IEELGIJIDAL.MLPLHOKHBLE(hDCKEOJNJHH);
				}
				LODCEMCIFDE();
			}
		}
		else if (FJIJPJEHALB.IEELGIJIDAL.AFGJDJJPBKG())
		{
			HDCKEOJNJHH hDCKEOJNJHH2 = KPDPAEHDFBD.IMEHFOJFKKB.CPHAJOBJLKL<HDCKEOJNJHH>();
			hDCKEOJNJHH2.LOKMLJIFKIO = -1 * GONFFBPLNAK.PJJMNKGBKFB<int>("INT_BULLET_DAMAGE");
			hDCKEOJNJHH2.PGLIFEADPLM = PJOPLFMLOPC<IWannaActorBase>();
			FJIJPJEHALB.IEELGIJIDAL.MLPLHOKHBLE(hDCKEOJNJHH2);
			LODCEMCIFDE();
		}
	}

	public IWannaBulletBehaviour()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Metadata token must be either a methoddef, memberref or methodspec*/;
	}

	public override void HBLIGMPPIDN(MENFPKLIBDM IPGDKGJKDNO)
	{
		base.HBLIGMPPIDN(IPGDKGJKDNO);
		PNPHMCOCELJ nLCEOGLCJCH = IPGDKGJKDNO.NLCEOGLCJCH;
		if (nLCEOGLCJCH == PNPHMCOCELJ.ChangeBulletDir)
		{
			MIMFJJEDHCK(IPGDKGJKDNO as OKOKBDODDNM);
		}
	}
}
