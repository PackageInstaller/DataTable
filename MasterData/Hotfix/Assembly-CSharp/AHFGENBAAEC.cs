using UnityEngine;

public abstract class AHFGENBAAEC : KCKFAOPPOGK.LLCMFDFIEAD
{
	protected enum MKALIHHEECO
	{
		None,
		Drag,
		Scale,
		Rotate
	}

	protected LAMDHKACOKG PAGOHPJDHHE;

	private int PPHPBLJOJPD;

	private int DEKOEBGODAK;

	protected bool OGMLIHDGKGH;

	public override void FAGHHFMMNLH(global::HNKLHDJFJJL<KCKFAOPPOGK> FFFGAJGEOLP)
	{
		base.FAGHHFMMNLH(FFFGAJGEOLP);
		POKNMPLHGLK(0u, KFFJBMDBNGF);
	}

	protected MKALIHHEECO GEINJMNMNKP(LAMDHKACOKG KJHBFKIDCFM, MKALIHHEECO JOCLPKEJGPM)
	{
		if (PPHPBLJOJPD != Time.frameCount)
		{
			PPHPBLJOJPD = Time.frameCount;
			MKALIHHEECO mKALIHHEECO = PEIMJNEMAMA(PAGOHPJDHHE.AAOPHNMCDBF, KJHBFKIDCFM.AAOPHNMCDBF, PAGOHPJDHHE.MLBGGGPCBLM, KJHBFKIDCFM.MLBGGGPCBLM, JOCLPKEJGPM);
			if (JOCLPKEJGPM != mKALIHHEECO)
			{
				DEKOEBGODAK++;
				if (DEKOEBGODAK > 3)
				{
					DEKOEBGODAK = 0;
					return mKALIHHEECO;
				}
			}
			else
			{
				DEKOEBGODAK = 0;
			}
		}
		return JOCLPKEJGPM;
	}

	public override void GDFIIIIBNKO(global::HNKLHDJFJJL<KCKFAOPPOGK> FFFGAJGEOLP, object LCHDHKPOFMB = null)
	{
		base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
		OGMLIHDGKGH = false;
		DEKOEBGODAK = 0;
	}

	private bool KFFJBMDBNGF(global::HNKLHDJFJJL<KCKFAOPPOGK> FFFGAJGEOLP, object KLEKEKBHFIK, object KADMGCKFHND)
	{
		FFFGAJGEOLP.OBOONDNMPED<MJPAFHPKOOO>();
		return true;
	}

	public override void LKOLLIOIEBI(global::HNKLHDJFJJL<KCKFAOPPOGK> FFFGAJGEOLP, float LPEDLCHNPJK, float AANEOANGHGB)
	{
		base.LKOLLIOIEBI(FFFGAJGEOLP, LPEDLCHNPJK, AANEOANGHGB);
		if (GFInput.touchCount == 1)
		{
			OGMLIHDGKGH = true;
		}
	}

	protected MKALIHHEECO PEIMJNEMAMA(Vector2 EICCNACDKII, Vector2 EPPKMOAHIFO, Vector2 OFCOKFGLKDP, Vector2 ENDGNFNMCIO, MKALIHHEECO AHJLGGHFJPG)
	{
		Vector2 vector = EPPKMOAHIFO - EICCNACDKII;
		Vector2 vector2 = ENDGNFNMCIO - OFCOKFGLKDP;
		bool flag = vector == Vector2.zero || vector.magnitude < 1.5f;
		bool flag2 = vector2 == Vector2.zero || vector2.magnitude < 1.5f;
		if (flag & flag2)
		{
			return AHJLGGHFJPG;
		}
		Vector2 vector3 = OFCOKFGLKDP - EICCNACDKII;
		if (!flag && !flag2)
		{
			float num = Vector2.Angle(vector, vector2);
			if (num > 145f)
			{
				float num2 = Vector2.Angle(vector3, vector);
				float num3 = Vector2.Angle(vector3, vector2);
				if ((num2 < 20f || num2 > 160f) && (num3 < 20f || num3 > 160f))
				{
					return MKALIHHEECO.Scale;
				}
				return MKALIHHEECO.Rotate;
			}
			if (num < 90f)
			{
				return MKALIHHEECO.Drag;
			}
			return MKALIHHEECO.Scale;
		}
		if (flag)
		{
			float num4 = Vector2.Angle(vector3, vector2);
			if (!(num4 < 20f) && !(num4 > 160f))
			{
				return MKALIHHEECO.Rotate;
			}
			return MKALIHHEECO.Scale;
		}
		float num5 = Vector2.Angle(vector3, vector);
		if (!(num5 < 20f) && !(num5 > 160f))
		{
			return MKALIHHEECO.Rotate;
		}
		return MKALIHHEECO.Scale;
	}
}
