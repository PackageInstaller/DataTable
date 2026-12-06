using System.Collections.Generic;
using UnityEngine;

public class JLOBJJHKJEK : ECGDKMJNLOP, KHGLMFEDMKD
{
	private float EGJKMLGHHJB = 400f;

	private float FLCEDBHLCAP = 0.3f;

	private float LIMPCDLELCF = 0.6f;

	private float OMNLPJBFBHE = 30f;

	private Dictionary<uint, LCCMNPBEFNE> DJECHGEBFFH = new Dictionary<uint, LCCMNPBEFNE>();

	private HashSet<uint> OEEDFGFIKAB = new HashSet<uint>();

	public global::CPFGEBAMIBM<uint, LCCMNPBEFNE> COHPIKBDKCK = new global::CPFGEBAMIBM<uint, LCCMNPBEFNE>();

	public global::CPFGEBAMIBM<uint, LCCMNPBEFNE> AIHEEEHKPIF = new global::CPFGEBAMIBM<uint, LCCMNPBEFNE>();

	public JLOBJJHKJEK(PMNDGJJMIOH NMMILDIJDLE)
		: base(NMMILDIJDLE)
	{
		string[] array = LKPKEOCIFAI.PBKDJDIEMAG.AAHCGFGPKBL.Split(',');
		if (array.Length != 0 && int.TryParse(array[0], out var result))
		{
			FLCEDBHLCAP = (float)result * 0.0001f;
		}
		if (array.Length > 1 && int.TryParse(array[1], out var result2))
		{
			LIMPCDLELCF = (float)result2 * 0.0001f;
		}
	}

	private void CIFICAPLELP(NOIBENINIII DKCCIKDMMLJ)
	{
		LCCMNPBEFNE lCCMNPBEFNE = NPENMKLJBKB(DKCCIKDMMLJ);
		uint num = DKCCIKDMMLJ.DECAHODEMEC;
		OEEDFGFIKAB.Remove(num);
		DJECHGEBFFH.TryGetValue(num, out var value);
		if (lCCMNPBEFNE.GMPECKGJPBL != value.GMPECKGJPBL)
		{
			if (lCCMNPBEFNE.GMPECKGJPBL)
			{
				NFDKOGNAPOF(DKCCIKDMMLJ, lCCMNPBEFNE);
			}
			else
			{
				JODMOEKPGPL(DKCCIKDMMLJ, lCCMNPBEFNE);
			}
		}
		else if (lCCMNPBEFNE.GMPECKGJPBL)
		{
			AIHEEEHKPIF?.KPOBJBNKLJP(num, lCCMNPBEFNE);
		}
		DJECHGEBFFH.set_Item(num, lCCMNPBEFNE);
	}

	public void FGEMEAAKNNJ(float PHLIBECGKMO)
	{
		OEEDFGFIKAB.Clear();
		foreach (KeyValuePair<uint, LCCMNPBEFNE> item in DJECHGEBFFH)
		{
			OEEDFGFIKAB.Add(item.Key);
		}
		DMAIBPDOCDD.FFKGBEPHKJP.EGNJDIPIEGK(CIFICAPLELP);
		foreach (uint item2 in OEEDFGFIKAB)
		{
			LCCMNPBEFNE lCCMNPBEFNE = DJECHGEBFFH.get_Item(item2);
			DJECHGEBFFH.Remove(item2);
			if (lCCMNPBEFNE.GMPECKGJPBL)
			{
				COHPIKBDKCK.KPOBJBNKLJP(item2, new LCCMNPBEFNE(PLDJMBDDFBO: false));
			}
		}
	}

	protected override void DNPIGGOHBAF()
	{
		float num = KFPGBENBMNM.EMNDFIBKDBE(KPNIDJECOML.HearRange) * 0.01f;
		EGJKMLGHHJB = num * num;
	}

	private void JODMOEKPGPL(NOIBENINIII DKCCIKDMMLJ, LCCMNPBEFNE PLDNADKNAIA)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0004: Invalid branch target*/;
	}

	private LCCMNPBEFNE NPENMKLJBKB(NOIBENINIII NPAMJMLNCBB)
	{
		MECPMNFJJNA mECPMNFJJNA = NPAMJMLNCBB.EFNIKCHMADF.DAOHDLJJHAB;
		if (mECPMNFJJNA == MECPMNFJJNA.Dead || mECPMNFJJNA == MECPMNFJJNA.Dying)
		{
			return new LCCMNPBEFNE(PLDJMBDDFBO: false);
		}
		if (NPAMJMLNCBB.DIMLPEDMIBI.KIAONMANDFJ.MDIEFLOMDFB != MDIEFLOMDFB.FullTransparent)
		{
			return new LCCMNPBEFNE(PLDJMBDDFBO: false);
		}
		if (!NPAMJMLNCBB.IFOMOCJCIDD.LFBMGFPIFJO())
		{
			return new LCCMNPBEFNE(PLDJMBDDFBO: false);
		}
		Vector3 vector = KFPGBENBMNM.COAJIAIFHLN.NNIKPDKALCI;
		Vector3 vector2 = NPAMJMLNCBB.COAJIAIFHLN.NNIKPDKALCI;
		float num = Vector3.SqrMagnitude(vector - vector2);
		if (num > EGJKMLGHHJB)
		{
			return new LCCMNPBEFNE(PLDJMBDDFBO: false);
		}
		Vector3 vector3 = NPAMJMLNCBB.DIMLPEDMIBI.FMFKPIGFEJD.position - vector;
		vector3.y = 0f;
		float y = DMAIBPDOCDD.GOCAFCKIFMO.BABHLDFLEFC.transform.eulerAngles.y;
		vector3 = Quaternion.Euler(0f, y, 0f) * vector3;
		float dHGMFPJDFNG = Vector3.SignedAngle(Vector3.right, vector3, Vector3.down);
		EGDKAMDOIPF eDCMICNBLIA = EGDKAMDOIPF.White;
		if (num <= EGJKMLGHHJB * FLCEDBHLCAP)
		{
			return new LCCMNPBEFNE(PLDJMBDDFBO: true, NPAMJMLNCBB.IFOMOCJCIDD, EGDKAMDOIPF.Orange, dHGMFPJDFNG);
		}
		if (num <= EGJKMLGHHJB * LIMPCDLELCF)
		{
			return new LCCMNPBEFNE(PLDJMBDDFBO: true, NPAMJMLNCBB.IFOMOCJCIDD, EGDKAMDOIPF.Yellow, dHGMFPJDFNG);
		}
		return new LCCMNPBEFNE(PLDJMBDDFBO: true, NPAMJMLNCBB.IFOMOCJCIDD, eDCMICNBLIA, dHGMFPJDFNG);
	}

	protected override void OONPKLNIDAK()
	{
		DJECHGEBFFH.Clear();
		OEEDFGFIKAB.Clear();
	}

	private void NFDKOGNAPOF(NOIBENINIII DKCCIKDMMLJ, LCCMNPBEFNE PLDNADKNAIA)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0004: Invalid branch target*/;
	}
}
