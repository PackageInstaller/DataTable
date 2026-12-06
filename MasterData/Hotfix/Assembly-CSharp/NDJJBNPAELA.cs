using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using FireLineOut.Logic;
using Google.Protobuf.Collections;
using UnityEngine;

public class NDJJBNPAELA : OCGAJBLMNAC, JGJBDCBPIIK
{
	private const float HAJDHCMHIHK = 0.6f;

	private const float IMGNLIIGALH = 12f;

	[CompilerGenerated]
	private int EEHILFMHHOH__BackingField;

	[CompilerGenerated]
	private string IOLLOOFEGPJ__BackingField;

	[CompilerGenerated]
	private bool MLHJKFDIPDN__BackingField;

	private float DNFPLPJENID;

	private float KIAHAJOPBGL;

	private float LELBMGEMAPA;

	private bool LLHGHPHIJMH;

	private GBKHJPLILON BLAIFJBIIAP;

	private Vector2 DJLAONHNFKA = Vector2.right;

	private PGGPCMNGCNA OPNMFNJGDBN = new PGGPCMNGCNA();

	private SphereCollider PJLKDEFCHCM;

	private Transform KLGHCDJBJKF;

	private GameObject JLHADCFPBAG;

	public override JNJPLOALDLK AFBJKPILLPH
	{
		get
		{
			if ((int)/*Error near IL_0002: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	public int BJHIGAPDGBP
	{
		[CompilerGenerated]
		get
		{
			return EEHILFMHHOH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			EEHILFMHHOH__BackingField = value;
		}
	}

	public string EIALGLKFPMJ
	{
		[CompilerGenerated]
		get
		{
			return IOLLOOFEGPJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			IOLLOOFEGPJ__BackingField = value;
		}
	}

	public bool FKHKELNJCKC
	{
		[CompilerGenerated]
		get
		{
			return MLHJKFDIPDN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MLHJKFDIPDN__BackingField = value;
		}
	}

	public float HIEHCHHOEMI => 0.6f;

	public void HCPOKIBBPJM(Transform HIPOPCPFJPB)
	{
		KLGHCDJBJKF = HIPOPCPFJPB;
	}

	public override void GGMBBFPLMHH()
	{
		TickManager.IMEHFOJFKKB.BJNEOJNPEPI(this);
		base.GGMBBFPLMHH();
		BJHIGAPDGBP = 0;
		EIALGLKFPMJ = null;
		DNFPLPJENID = 0f;
		KIAHAJOPBGL = 0f;
		LELBMGEMAPA = 0f;
		BLAIFJBIIAP = null;
		DJLAONHNFKA = Vector2.right;
		FKHKELNJCKC = false;
		LLHGHPHIJMH = false;
		KLGHCDJBJKF = null;
		LCMJOBLNKKN(0);
		if (PJLKDEFCHCM != null)
		{
			UnityEngine.Object.Destroy(PJLKDEFCHCM.gameObject);
			PJLKDEFCHCM = null;
		}
		if (JLHADCFPBAG != null)
		{
			UnityEngine.Object.Destroy(JLHADCFPBAG);
			JLHADCFPBAG = null;
		}
	}

	public float MJDKAKKJFIJ()
	{
		return KIAHAJOPBGL;
	}

	public float MLHKADFJLFG()
	{
		return DNFPLPJENID;
	}

	public void LCKBLJKANJF()
	{
		CHFHICGOMJD dataById = LKPKEOCIFAI.LBEIMDHOCAH.GetDataById((uint)BJHIGAPDGBP);
		if (dataById == null)
		{
			return;
		}
		RepeatedField<int> repeatedField = dataById.JNMAHIKGJLN;
		for (int i = 0; i < repeatedField.Count; i++)
		{
			if (repeatedField[i] > 0)
			{
				Singleton<OPBJLPKHLLO>.Instance.GEJCCALCACH((uint)repeatedField[i], this);
			}
		}
	}

	private void JFDNGNLAPGA()
	{
		if (BLAIFJBIIAP != null && !BLAIFJBIIAP.LNNLPNAHFGH && BLAIFJBIIAP.NPOBPNMFFBB != null && BLAIFJBIIAP.GKDAGPBODOB() > 0f)
		{
			return;
		}
		BLAIFJBIIAP = null;
		List<GBKHJPLILON> list = Singleton<LLDABKLNGOM>.Instance.PPBOFMPEBEC().JJMDLNPKPOJ();
		float num = float.MaxValue;
		for (int i = 0; i < list.Count; i++)
		{
			GBKHJPLILON gBKHJPLILON = list.get_Item(i);
			if (!gBKHJPLILON.LNNLPNAHFGH && !(gBKHJPLILON.NPOBPNMFFBB == null) && !(gBKHJPLILON.GKDAGPBODOB() <= 0f))
			{
				float sqrMagnitude = (gBKHJPLILON.NPOBPNMFFBB.position - NPOBPNMFFBB.position).sqrMagnitude;
				if (sqrMagnitude < num)
				{
					num = sqrMagnitude;
					BLAIFJBIIAP = gBKHJPLILON;
				}
			}
		}
	}

	public override void BMLDEGDCGMI(float CJEEBPIAIHK)
	{
	}

	public override void IEPOHNAOPPK(float CJEEBPIAIHK)
	{
	}

	public void DHGHDJJEIDB(GameObject BOMBCBPLNOC)
	{
		JLHADCFPBAG = BOMBCBPLNOC;
		PMMAOGAAIMH(BOMBCBPLNOC);
	}

	private void FGNIFJAFHCJ()
	{
		if (!(JLHADCFPBAG == null))
		{
			Vector3 right = ((DJLAONHNFKA.x >= 0f) ? ((Vector3)DJLAONHNFKA) : (-(Vector3)DJLAONHNFKA));
			JLHADCFPBAG.transform.right = right;
		}
	}

	public void FDFBEIAOAAE(OCGAJBLMNAC BFLIELGMLGI)
	{
		List<uint> list = BFLIELGMLGI.OECJHHOLDLL();
		for (int i = 0; i < list.Count; i++)
		{
			FMAJOMGLFGL dataById = LKPKEOCIFAI.HNNIHDEPNOJ.GetDataById(list.get_Item(i));
			if (dataById != null && dataById.LBGNFPCOIHM)
			{
				Singleton<OPBJLPKHLLO>.Instance.CDJJFMAHDBO(list.get_Item(i), this);
			}
		}
	}

	private static Vector2 FJIDOFOCJGG(Vector2 DIKCJFEKKDB, Vector2 HJLOLBKCMOJ, float ECFPKABKGHB)
	{
		float num = Mathf.Atan2(DIKCJFEKKDB.y, DIKCJFEKKDB.x) * 57.29578f;
		float target = Mathf.Atan2(HJLOLBKCMOJ.y, HJLOLBKCMOJ.x) * 57.29578f;
		float value = Mathf.DeltaAngle(num, target);
		float num2 = ECFPKABKGHB * 57.29578f;
		float f = (num + Mathf.Clamp(value, 0f - num2, num2)) * ((float)Math.PI / 180f);
		return new Vector2(Mathf.Cos(f), Mathf.Sin(f));
	}

	public void NKIOOCMMAEB(int IHCHOJFOAAJ, OCGAJBLMNAC BFLIELGMLGI, float CBGBNDMDBBL, float LECHOOBAHMN, bool NFEICOOMPDP, bool GNPEIJIEMJM, string KABMNOLANPI, string OAJMKJOAHPO)
	{
		GDJOFPBCPPH();
		BJHIGAPDGBP = IHCHOJFOAAJ;
		EIALGLKFPMJ = "Copy-" + KABMNOLANPI + "-" + OAJMKJOAHPO;
		DNFPLPJENID = LECHOOBAHMN;
		FKHKELNJCKC = NFEICOOMPDP;
		LLHGHPHIJMH = GNPEIJIEMJM;
		MapField<uint, int> mapField = LKPKEOCIFAI.LBEIMDHOCAH.GetDataById((uint)BJHIGAPDGBP)?.DDLONPIGEID;
		HashSet<LKLMENKHLFH> hashSet = new HashSet<LKLMENKHLFH>();
		for (LKLMENKHLFH lKLMENKHLFH = LKLMENKHLFH.HpMax; lKLMENKHLFH < LKLMENKHLFH.Max; lKLMENKHLFH++)
		{
			if (mapField != null && mapField.ContainsKey((uint)lKLMENKHLFH))
			{
				CDODILIPJKH(lKLMENKHLFH, mapField[(uint)lKLMENKHLFH]);
				hashSet.Add(lKLMENKHLFH);
			}
			else
			{
				NGBPFILOOHC(lKLMENKHLFH, BFLIELGMLGI.PLLHGJFHFHO(lKLMENKHLFH) * CBGBNDMDBBL);
			}
		}
		RepeatedField<uint> repeatedField = Singleton<OMJKCNPMLBH>.Instance.DNDNKIGPCDN;
		Dictionary<LKLMENKHLFH, float> dictionary = new Dictionary<LKLMENKHLFH, float>();
		for (int i = 0; i < repeatedField.Count; i++)
		{
			GDDMMOAOICO dataById = LKPKEOCIFAI.IOFOIHGGGKN.GetDataById(repeatedField[i]);
			if (dataById != null && hashSet.Contains((LKLMENKHLFH)dataById.NJAPFKJDJBP))
			{
				LKLMENKHLFH lKLMENKHLFH2 = (LKLMENKHLFH)dataById.NJAPFKJDJBP;
				float num = OPODKNHGLMD(lKLMENKHLFH2);
				KHBADIGPEIO dataById2 = LKPKEOCIFAI.MKBDJHHJPPC.GetDataById(dataById.NJAPFKJDJBP);
				if (dataById2 != null && dataById2.DAMAFFHJCHG)
				{
					num = HLOFELBABKB.AHGKEBEIDGH(num);
				}
				float num2 = 0f;
				num2 = ((dataById.GCPGNOGBHHP == 0) ? ((float)dataById.PAPHDENDAHC) : ((num + (float)dataById.PAPHDENDAHC) * HLOFELBABKB.HCLHNOJNOJK(dataById.GCPGNOGBHHP)));
				if (dictionary.TryGetValue(lKLMENKHLFH2, out var value))
				{
					dictionary.set_Item(lKLMENKHLFH2, value + num2);
				}
				else
				{
					dictionary.Add(lKLMENKHLFH2, num2);
				}
			}
		}
		foreach (KeyValuePair<LKLMENKHLFH, float> item in dictionary)
		{
			PEFGBFCCCDI(item.Key, item.Value);
		}
		HPGFOIMBOID(OPODKNHGLMD(LKLMENKHLFH.HpMax));
		OBMPCABEPHF = BFLIELGMLGI.OBMPCABEPHF;
		if (BFLIELGMLGI.DMEHFDOCICP != null)
		{
			CAGGMFGJFLJ = BFLIELGMLGI.DMEHFDOCICP.CAGGMFGJFLJ;
			FHCFNGLAHCK = BFLIELGMLGI.DMEHFDOCICP.FHCFNGLAHCK;
			LCMJOBLNKKN(BFLIELGMLGI.DMEHFDOCICP.IFBIBGFEIEG);
		}
		else
		{
			CAGGMFGJFLJ = BFLIELGMLGI.CAGGMFGJFLJ;
			FHCFNGLAHCK = BFLIELGMLGI.FHCFNGLAHCK;
		}
		OPNMFNJGDBN.KLBABPAJKHI = 1;
		LNNLPNAHFGH = false;
	}

	public override void AHPPCKAIMPI(Transform PPJGFEAOAKE)
	{
		NPOBPNMFFBB = PPJGFEAOAKE;
		if (LLHGHPHIJMH)
		{
			GameObject gameObject = new GameObject("Block_Collider");
			gameObject.layer = PPJGFEAOAKE.gameObject.layer;
			gameObject.transform.SetParent(PPJGFEAOAKE, worldPositionStays: false);
			PJLKDEFCHCM = gameObject.AddComponent<SphereCollider>();
			PJLKDEFCHCM.radius = 0.6f;
		}
		GameObject gameObject2 = new GameObject("Copy_FireLine");
		gameObject2.transform.SetParent(PPJGFEAOAKE, worldPositionStays: false);
		EIHOIEHCLJF(MLKAKGIKFBM, Singleton<LLDABKLNGOM>.Instance.PPBOFMPEBEC().INFLLHBPEHE(), PPJGFEAOAKE, gameObject2.transform);
		OPNMFNJGDBN.HJPJCHFCFBJ = DJLAONHNFKA;
		EFEMCFBCEFD(OPNMFNJGDBN);
		TickManager.IMEHFOJFKKB.DKPIJOFJJNI(this);
	}

	public Transform PNHLAFBKDFL()
	{
		return KLGHCDJBJKF;
	}

	private void NGBPFILOOHC(LKLMENKHLFH PAPJDGEPNMB, float IMBDBDFDNLH)
	{
		KHBADIGPEIO dataById = LKPKEOCIFAI.MKBDJHHJPPC.GetDataById((uint)PAPJDGEPNMB);
		if (dataById != null && dataById.DAMAFFHJCHG)
		{
			IMBDBDFDNLH = HLOFELBABKB.AHGKEBEIDGH(IMBDBDFDNLH);
		}
		CDODILIPJKH(PAPJDGEPNMB, IMBDBDFDNLH);
	}

	public new void OKLKJLAPMGP(float PBJNMIALFIJ, float AOBPMBEANDC)
	{
		KIAHAJOPBGL += PBJNMIALFIJ;
		if (KIAHAJOPBGL >= DNFPLPJENID)
		{
			Singleton<LLDABKLNGOM>.Instance.PPBOFMPEBEC().BGOOCKMBEHL(this);
			return;
		}
		JFDNGNLAPGA();
		if (BLAIFJBIIAP != null)
		{
			Vector3 vector = ((KLGHCDJBJKF != null) ? KLGHCDJBJKF.position : NPOBPNMFFBB.position);
			Vector3 vector2 = BLAIFJBIIAP.LNBFEFKHIBI() - vector;
			if (vector2.sqrMagnitude > 0.0001f)
			{
				DJLAONHNFKA = FJIDOFOCJGG(DJLAONHNFKA, ((Vector2)vector2).normalized, 12f * PBJNMIALFIJ);
			}
		}
		OPNMFNJGDBN.HJPJCHFCFBJ = DJLAONHNFKA;
		EFEMCFBCEFD(OPNMFNJGDBN);
		LELBMGEMAPA += PBJNMIALFIJ;
		if (LELBMGEMAPA >= DHKILABMCKI())
		{
			Singleton<LLDABKLNGOM>.Instance.PPBOFMPEBEC().EBPMHBJMAOB(this, DJLAONHNFKA);
			GFFLHCKBFDE();
			BJCLEJHAHDB();
			FGNIFJAFHCJ();
			FNIBIGFMLEK();
			HLOFELBABKB.MOCIFMCAHLK(NBCKPKBLDHA.AfterFire, this, this);
			LELBMGEMAPA = 0f;
		}
	}
}
