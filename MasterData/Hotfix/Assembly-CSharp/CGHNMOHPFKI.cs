using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using AVG3DSystem;
using CriWare;
using LogEngine;
using UnityEngine;

public class CGHNMOHPFKI
{
	private class CDOAHGCKEJP
	{
		public string PPBCIDEJFFH;

		public string EMGFEMFJGCG;

		public GameObject AINOEFONBAP;

		public CriLipsDeformerForAtomSourceEx GBAOBCEOCPH;

		public CDOAHGCKEJP()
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

	private Dictionary<string, AVG3DSoundGroup> LDEACELEEFB = new Dictionary<string, AVG3DSoundGroup>();

	private Dictionary<string, CDOAHGCKEJP> OMGNHAGCIBI = new Dictionary<string, CDOAHGCKEJP>();

	private bool CHOPLBLPGEI;

	private List<GameObject> NNPJDJKJEOL = new List<GameObject>();

	[CompilerGenerated]
	private AVG3DSoundManager ADIKOOIEBMG__BackingField;

	[CompilerGenerated]
	private AVG3DEngine HHOOHHPFHIL__BackingField;

	internal AVG3DSoundManager LNGKHKIHCPH
	{
		[CompilerGenerated]
		get
		{
			return ADIKOOIEBMG__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			ADIKOOIEBMG__BackingField = value;
		}
	}

	internal AVG3DEngine AFCNKFAELJK
	{
		[CompilerGenerated]
		get
		{
			return HHOOHHPFHIL__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HHOOHHPFHIL__BackingField = value;
		}
	}

	public float FMJJOHHFOOK(string MHCLLDKNEPE)
	{
		return BBFJJBPENIH(MHCLLDKNEPE).CLIBLLMFLJM;
	}

	public void OFCHJEBIIKP(string MHCLLDKNEPE, string NKBLLIDEIHL, float CCKHCDELPPB, float LDFDKFBCNIF)
	{
		BBFJJBPENIH(MHCLLDKNEPE).OFCHJEBIIKP(NKBLLIDEIHL, CCKHCDELPPB, LDFDKFBCNIF);
	}

	public void KIANKENPLNH(string MHCLLDKNEPE, float CCKHCDELPPB, float LDFDKFBCNIF)
	{
		BBFJJBPENIH(MHCLLDKNEPE).MBPIIOJFANE(CCKHCDELPPB, LDFDKFBCNIF);
	}

	public void EEPKLDJGCIO(string MHCLLDKNEPE)
	{
		BBFJJBPENIH(MHCLLDKNEPE).HNCPBCJFBKI();
	}

	private void IOOEPFPMGJP()
	{
	}

	public bool GCKEKIHDCJN(string MHCLLDKNEPE, string NKBLLIDEIHL)
	{
		if (!CriWareInitializer.IsInitialized())
		{
			return false;
		}
		return BBFJJBPENIH(MHCLLDKNEPE).GCKEKIHDCJN(NKBLLIDEIHL);
	}

	public void FLJKKDKPDPB(string MHCLLDKNEPE, float NGIIIJKBPKB, float CCKHCDELPPB = 0f, float LDFDKFBCNIF = 0f)
	{
		AVG3DSoundGroup aVG3DSoundGroup = BBFJJBPENIH(MHCLLDKNEPE);
		aVG3DSoundGroup.CLIBLLMFLJM = NGIIIJKBPKB;
		aVG3DSoundGroup.JINLCONFANH = CCKHCDELPPB;
		aVG3DSoundGroup.DALMFBNCJNJ = LDFDKFBCNIF;
	}

	public void DKINKHBIMJB(string MHCLLDKNEPE, float NGIIIJKBPKB)
	{
		BBFJJBPENIH(MHCLLDKNEPE).BDIPMLLOPCN = NGIIIJKBPKB;
	}

	private AVG3DSoundGroup BBFJJBPENIH(string MHCLLDKNEPE)
	{
		AVG3DSoundGroup value = null;
		if (!LDEACELEEFB.TryGetValue(MHCLLDKNEPE, out value))
		{
			value = JGEJNDODHIP.DOGLFBDIPAA<AVG3DSoundGroup>(LNGKHKIHCPH.transform, MHCLLDKNEPE);
			value.LPGHBBNLIFA(this);
			LDEACELEEFB.Add(MHCLLDKNEPE, value);
			switch (MHCLLDKNEPE)
			{
			case "BGM":
				value.BJJPADIPFIL = false;
				break;
			case "Ambience":
				value.BJJPADIPFIL = true;
				break;
			case "Se":
				value.BJJPADIPFIL = true;
				break;
			}
		}
		return value;
	}

	public void NIJCKENBIHJ()
	{
		KFLEFBPLAMI();
		KGMHJINBNED();
	}

	public void FANBMNGPLKC()
	{
		IPMKBOFCFAK();
		EEPKLDJGCIO("BGM");
		EEPKLDJGCIO("Ambience");
		EEPKLDJGCIO("Voice");
		EEPKLDJGCIO("Se");
	}

	public void CDCMPFFIDFL(string MHCLLDKNEPE)
	{
		BBFJJBPENIH(MHCLLDKNEPE).PFKIDBMGDED();
	}

	public bool HPHLHELIIKB()
	{
		foreach (KeyValuePair<string, CDOAHGCKEJP> item in OMGNHAGCIBI)
		{
			if (item.Value.AINOEFONBAP != null && CriWareAudioController.JGFCMPIDEGA(item.Value.AINOEFONBAP))
			{
				return true;
			}
		}
		return false;
	}

	public void CHBOHNLGCLH(string MHCLLDKNEPE, bool NEAFPBPFDMG)
	{
		BBFJJBPENIH(MHCLLDKNEPE).BJJPADIPFIL = NEAFPBPFDMG;
	}

	private void CNJAMNHKCGL()
	{
		foreach (GameObject item in NNPJDJKJEOL)
		{
			if (!(item == null))
			{
				CriLipsDeformerForAtomSourceEx componentInChildren = item.GetComponentInChildren<CriLipsDeformerForAtomSourceEx>();
				if (!(componentInChildren == null))
				{
					componentInChildren.blendAmountMul = 1f;
					componentInChildren.FPPCFDJLJFN = false;
					componentInChildren.sourceObj = null;
				}
			}
		}
	}

	public void HHBIKEHCDKD(float CCKHCDELPPB, float LDFDKFBCNIF)
	{
		foreach (KeyValuePair<string, AVG3DSoundGroup> item in LDEACELEEFB)
		{
			item.Value.HHBIKEHCDKD(CCKHCDELPPB, LDFDKFBCNIF);
		}
	}

	public void JPBLGBOBBFJ(string MHCLLDKNEPE, float CCKHCDELPPB, float LDFDKFBCNIF)
	{
		BBFJJBPENIH(MHCLLDKNEPE).HHBIKEHCDKD(CCKHCDELPPB, LDFDKFBCNIF);
	}

	public float LNNPDPEIKBE(string MHCLLDKNEPE)
	{
		return BBFJJBPENIH(MHCLLDKNEPE).BDIPMLLOPCN;
	}

	public void JNOHMIOKFFE()
	{
		CNJAMNHKCGL();
		if (CHOPLBLPGEI)
		{
			CriWareAudioController.NIFKNICFMKK();
		}
		foreach (KeyValuePair<string, CDOAHGCKEJP> item in OMGNHAGCIBI)
		{
			if (item.Value.AINOEFONBAP != null)
			{
				CriWareAudioController.NIFKNICFMKK(item.Value.AINOEFONBAP);
			}
		}
		OMGNHAGCIBI.Clear();
		CHOPLBLPGEI = false;
		NNPJDJKJEOL.Clear();
	}

	public void DMMOAJKCDHA(string MHCLLDKNEPE, string NKBLLIDEIHL)
	{
		BBFJJBPENIH(MHCLLDKNEPE).DMMOAJKCDHA(NKBLLIDEIHL);
	}

	public bool AGLPLKEPPKO(string MHCLLDKNEPE, string NKBLLIDEIHL)
	{
		if (!CriWareInitializer.IsInitialized())
		{
			return false;
		}
		return BBFJJBPENIH(MHCLLDKNEPE).AGLPLKEPPKO(NKBLLIDEIHL);
	}

	public void IKBOJEHNEGJ()
	{
		foreach (KeyValuePair<string, CDOAHGCKEJP> item in OMGNHAGCIBI)
		{
			if (item.Value.GBAOBCEOCPH != null)
			{
				item.Value.GBAOBCEOCPH.blendAmountMul = 1f;
				item.Value.GBAOBCEOCPH.FPPCFDJLJFN = false;
				item.Value.GBAOBCEOCPH.sourceObj = null;
			}
			if (item.Value.AINOEFONBAP != null)
			{
				CriWareAudioController.NIFKNICFMKK(item.Value.AINOEFONBAP);
			}
		}
		OMGNHAGCIBI.Clear();
		NNPJDJKJEOL.Clear();
	}

	public void BDMJNEDNEBM(IEHHEHJBPHN DMLAAAJAFLL, Action NBMEINEPCOJ)
	{
		if (string.IsNullOrEmpty(DMLAAAJAFLL.PPBCIDEJFFH))
		{
			GameObject gameObject = AFCNKFAELJK.IEMJPCPOJKP.JIPOHBMMHEL("Commander");
			if (gameObject == null)
			{
				gameObject = AFCNKFAELJK.IEMJPCPOJKP.JIPOHBMMHEL("CommanderNeutral");
			}
			if (gameObject != null)
			{
				FEOEIKAAOPJ("Commander", DMLAAAJAFLL.EMGFEMFJGCG, gameObject);
			}
			else if (AFCNKFAELJK.IBLHFEPPAHI.MetaData.CFEAFMCKEJN)
			{
				CHOPLBLPGEI = true;
				CGBMGEDJEOK.NKKGDLBIJJL(DMLAAAJAFLL.EMGFEMFJGCG.BGEHJPHGIKO());
			}
			else
			{
				LoggerHelper.Info("AVG3DSoundSystem PlayVoice characterLabel is empty and no Commander found");
			}
			return;
		}
		if (OMGNHAGCIBI.ContainsKey(DMLAAAJAFLL.PPBCIDEJFFH))
		{
			CDOAHGCKEJP dCNCKLOKFJM = OMGNHAGCIBI.get_Item(DMLAAAJAFLL.PPBCIDEJFFH);
			CDFKMHMCNLE(dCNCKLOKFJM, AAIMDOOANFH: true);
			OMGNHAGCIBI.Remove(DMLAAAJAFLL.PPBCIDEJFFH);
		}
		GameObject gameObject2 = AFCNKFAELJK.IEMJPCPOJKP.JIPOHBMMHEL(DMLAAAJAFLL.PPBCIDEJFFH);
		if (gameObject2 != null)
		{
			LNGKHKIHCPH.KOPFMFNGIPO.Invoke(LNGKHKIHCPH, gameObject2);
		}
		if (gameObject2 == null)
		{
			if (AFCNKFAELJK.IBLHFEPPAHI.MetaData.CFEAFMCKEJN)
			{
				CHOPLBLPGEI = true;
				CGBMGEDJEOK.NKKGDLBIJJL(DMLAAAJAFLL.EMGFEMFJGCG.BGEHJPHGIKO());
			}
			else
			{
				LoggerHelper.Info("AVG3DSoundSystem Play " + DMLAAAJAFLL.PPBCIDEJFFH + " gameobject is null");
			}
		}
		else if (JGEJNDODHIP.FNGCCMMKDEK(DMLAAAJAFLL.EMGFEMFJGCG))
		{
			LoggerHelper.Info("AVG3DSoundSystem Play data.VoiceId.IsNullOrEmpty()");
		}
		else
		{
			FEOEIKAAOPJ(DMLAAAJAFLL.PPBCIDEJFFH, DMLAAAJAFLL.EMGFEMFJGCG, gameObject2);
		}
	}

	public void EOMDBBLAHCI()
	{
		foreach (KeyValuePair<string, CDOAHGCKEJP> item in OMGNHAGCIBI)
		{
			if (item.Value.AINOEFONBAP != null && !JGEJNDODHIP.FNGCCMMKDEK(item.Value.EMGFEMFJGCG))
			{
				CriWareAudioController.IPMKBOFCFAK(PLMIMIKOJCG: false, item.Value.AINOEFONBAP);
			}
		}
	}

	public void NIFKNICFMKK(string DCILFHENEEI)
	{
		if (!OMGNHAGCIBI.TryGetValue(DCILFHENEEI, out var value))
		{
			LoggerHelper.Info("AVG3D AVG3DSoundSystem Stop characterLabel: " + DCILFHENEEI + " not found in active voices");
			return;
		}
		CDFKMHMCNLE(value, AAIMDOOANFH: true);
		OMGNHAGCIBI.Remove(DCILFHENEEI);
	}

	public void KGMHJINBNED()
	{
		foreach (KeyValuePair<string, AVG3DSoundGroup> item in LDEACELEEFB)
		{
			item.Value.NIJCKENBIHJ();
		}
		LDEACELEEFB.Clear();
	}

	public void IPMKBOFCFAK()
	{
		foreach (KeyValuePair<string, CDOAHGCKEJP> item in OMGNHAGCIBI)
		{
			if (item.Value.AINOEFONBAP != null && !JGEJNDODHIP.FNGCCMMKDEK(item.Value.EMGFEMFJGCG))
			{
				CriWareAudioController.IPMKBOFCFAK(PLMIMIKOJCG: true, item.Value.AINOEFONBAP);
			}
		}
	}

	public void LGMOBLADNLB(string MHCLLDKNEPE, string HEBLKCKHGKI, float NGIIIJKBPKB, float CCKHCDELPPB = 0f, float LDFDKFBCNIF = 0f)
	{
		BBFJJBPENIH(MHCLLDKNEPE).LGMOBLADNLB(HEBLKCKHGKI, NGIIIJKBPKB, CCKHCDELPPB, LDFDKFBCNIF);
	}

	public bool AFBBIMHJJCF(string MHCLLDKNEPE)
	{
		return BBFJJBPENIH(MHCLLDKNEPE).BJJPADIPFIL;
	}

	public void PADJHECFOCO(string MHCLLDKNEPE, string NKBLLIDEIHL, JLBBEPHMIJN NLGDJMBOBMP, float GHPNFLGBKDD, float MKNABCFNJPM, Action NBMEINEPCOJ)
	{
		HKGGAKPKCEK.PJNEACDBKPO(this, MHCLLDKNEPE, NKBLLIDEIHL, NLGDJMBOBMP, GHPNFLGBKDD, MKNABCFNJPM, NBMEINEPCOJ);
	}

	public void EKELMLFAEFL()
	{
		EOMDBBLAHCI();
		CDCMPFFIDFL("BGM");
		CDCMPFFIDFL("Ambience");
		CDCMPFFIDFL("Voice");
		CDCMPFFIDFL("Se");
	}

	public void HHBIKEHCDKD()
	{
		JNOHMIOKFFE();
		HHBIKEHCDKD(0.2f, 0f);
	}

	public void OCNJLECMIPN(string JLJHBKBMGJD, Action NBMEINEPCOJ)
	{
		CGBMGEDJEOK.BGDBJAEOCMN(JLJHBKBMGJD.BGEHJPHGIKO());
	}

	public bool HFPDBGLJOMM(string MHCLLDKNEPE, string NKBLLIDEIHL)
	{
		return BBFJJBPENIH(MHCLLDKNEPE).DCPOFKMFLNL(NKBLLIDEIHL);
	}

	public bool AKNCNKBEOHM(string DCILFHENEEI)
	{
		if (!OMGNHAGCIBI.TryGetValue(DCILFHENEEI, out var value))
		{
			return false;
		}
		return CriWareAudioController.JGFCMPIDEGA(value.AINOEFONBAP);
	}

	private void CDFKMHMCNLE(CDOAHGCKEJP DCNCKLOKFJM, bool AAIMDOOANFH)
	{
		if (AAIMDOOANFH && DCNCKLOKFJM.GBAOBCEOCPH != null)
		{
			DCNCKLOKFJM.GBAOBCEOCPH.blendAmountMul = 1f;
			DCNCKLOKFJM.GBAOBCEOCPH.FPPCFDJLJFN = false;
			DCNCKLOKFJM.GBAOBCEOCPH.sourceObj = null;
		}
		if (DCNCKLOKFJM.AINOEFONBAP != null)
		{
			CriWareAudioController.NIFKNICFMKK(DCNCKLOKFJM.AINOEFONBAP);
			if (AAIMDOOANFH)
			{
				NNPJDJKJEOL.Remove(DCNCKLOKFJM.AINOEFONBAP);
			}
		}
	}

	public void KFLEFBPLAMI()
	{
		OMGNHAGCIBI.Clear();
		NNPJDJKJEOL.Clear();
		CHOPLBLPGEI = false;
	}

	public void LMDKMHLOAPB(string JLJHBKBMGJD, Action NBMEINEPCOJ)
	{
		CGBMGEDJEOK.GIHGGCIHBLK(JLJHBKBMGJD.BGEHJPHGIKO());
	}

	private void GJKIPPJHHOE()
	{
	}

	private void FEOEIKAAOPJ(string DCILFHENEEI, string JLJHBKBMGJD, GameObject LDCGCADONNF)
	{
		CriLipsDeformerForAtomSourceEx componentInChildren = LDCGCADONNF.GetComponentInChildren<CriLipsDeformerForAtomSourceEx>();
		if (componentInChildren != null && !NNPJDJKJEOL.Contains(LDCGCADONNF))
		{
			componentInChildren.blendAmountMul = AFCNKFAELJK.AKFBPHIKGDJ.NOJAFMGEBMM;
			componentInChildren.sourceObj = LDCGCADONNF;
			componentInChildren.FPPCFDJLJFN = true;
			NNPJDJKJEOL.Add(LDCGCADONNF);
			if (!LDCGCADONNF.activeSelf)
			{
				LDCGCADONNF.SetActive(value: true);
				LDCGCADONNF.SetActive(value: false);
			}
		}
		CGBMGEDJEOK.NKKGDLBIJJL(JLJHBKBMGJD.BGEHJPHGIKO(), LDCGCADONNF);
		OMGNHAGCIBI.set_Item(DCILFHENEEI, new CDOAHGCKEJP
		{
			PPBCIDEJFFH = DCILFHENEEI,
			EMGFEMFJGCG = JLJHBKBMGJD,
			AINOEFONBAP = LDCGCADONNF,
			GBAOBCEOCPH = componentInChildren
		});
	}

	internal void CHELDPIGFEK(string MHCLLDKNEPE, string NKBLLIDEIHL, JLBBEPHMIJN NLGDJMBOBMP, float GHPNFLGBKDD, float MKNABCFNJPM, Action NBMEINEPCOJ)
	{
		BBFJJBPENIH(MHCLLDKNEPE).PADJHECFOCO(NKBLLIDEIHL, NLGDJMBOBMP, GHPNFLGBKDD, MKNABCFNJPM, NBMEINEPCOJ);
	}

	public void LPGHBBNLIFA(AVG3DSoundManager JKGJEPINPPH, AVG3DEngine KABEFJGNOMD)
	{
		LNGKHKIHCPH = JKGJEPINPPH;
		AFCNKFAELJK = KABEFJGNOMD;
	}

	public void DMLEOFBFDDO(float CCKHCDELPPB, float LDFDKFBCNIF)
	{
		foreach (KeyValuePair<string, AVG3DSoundGroup> item in LDEACELEEFB)
		{
			item.Value.DMLEOFBFDDO(CCKHCDELPPB, LDFDKFBCNIF);
		}
	}
}
