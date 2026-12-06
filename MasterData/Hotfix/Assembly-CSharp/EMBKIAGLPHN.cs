using System.Collections.Generic;
using UnityEngine;

public class EMBKIAGLPHN
{
	protected OCGAJBLMNAC HMGPPAMNGCA;

	protected List<GFSpine> ICJPJCKAPAE;

	protected readonly Camera IGDNDKGPKKB;

	protected readonly Transform LOECHPPJFDH;

	protected string OIFKFPCKGKE;

	protected readonly Transform DGADINIGKFA;

	protected bool HNGJBPNGDPF;

	protected CapsuleCollider JKPKEKEAMIF;

	private float OHCLPPIHFBE = 1f;

	public float OCIPEFDNGOB
	{
		get
		{
			return OHCLPPIHFBE;
		}
		set
		{
			OHCLPPIHFBE = value;
			OLKOIPCKCPA();
			if ((bool)JKPKEKEAMIF)
			{
				JKPKEKEAMIF.radius = OHCLPPIHFBE;
			}
			float num = 1f / OHCLPPIHFBE;
			DGADINIGKFA.localScale = new Vector3(num, num, num);
		}
	}

	public virtual void LOBBNBLGNHI(Vector2 EOGCNOJFPJA)
	{
		bool flag = EOGCNOJFPJA.x >= 0f;
		if (HNGJBPNGDPF != flag)
		{
			HNGJBPNGDPF = flag;
			OLKOIPCKCPA();
		}
		if (HNGJBPNGDPF)
		{
			DGADINIGKFA.right = EOGCNOJFPJA;
		}
		else
		{
			DGADINIGKFA.right = -EOGCNOJFPJA;
		}
	}

	private void OLKOIPCKCPA()
	{
		LOECHPPJFDH.localScale = new Vector3(HNGJBPNGDPF ? OHCLPPIHFBE : (0f - OHCLPPIHFBE), OHCLPPIHFBE, OHCLPPIHFBE);
	}

	public virtual float FOELBFEJIBO(Vector2 EOGCNOJFPJA, Vector2 BOLBKIPIDGM)
	{
		float num = Vector2.Angle(EOGCNOJFPJA, BOLBKIPIDGM);
		return Mathf.Abs(1f - num / 90f);
	}

	public virtual void BBBIONCOGJJ(Vector2 EOGCNOJFPJA, Vector2 NFCIPBMPPDE, int KLBABPAJKHI)
	{
	}

	public EMBKIAGLPHN(OCGAJBLMNAC HLENOEFFOKD, List<GFSpine> BCDMOBAMDKK, Camera NBKOHMKKJII, Transform ODFJOMAILPE, Transform NOAOOAEGFGF)
	{
		HMGPPAMNGCA = HLENOEFFOKD;
		ICJPJCKAPAE = BCDMOBAMDKK;
		IGDNDKGPKKB = NBKOHMKKJII;
		LOECHPPJFDH = ODFJOMAILPE;
		DGADINIGKFA = NOAOOAEGFGF;
		HNGJBPNGDPF = true;
		JKPKEKEAMIF = LOECHPPJFDH.GetComponent<CapsuleCollider>();
	}
}
