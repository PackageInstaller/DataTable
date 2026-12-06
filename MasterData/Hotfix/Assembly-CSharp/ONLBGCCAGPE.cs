using System.Collections.Generic;
using CommonFrameWork;
using Google.Protobuf.Collections;
using Sirenix.Utilities;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class ONLBGCCAGPE : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private uint AJAMHOKGIOH;

	private uint DNFIFPEJNHB;

	private PENIFHEOPPG HEFMPABJFFI;

	private List<OIHFKIBAEJA> LIFHJALGOGC = new List<OIHFKIBAEJA>();

	private List<KMIMHFJFCFF> BDHEFCMHDLL = new List<KMIMHFJFCFF>();

	private RepeatedField<uint> NFHJDAHODLD;

	private float JENKKOJCKNJ;

	private bool AMMIEGMODMO;

	private LuaBindingNew EBPOFLJGDIC;

	private ScrollListChild PPOCIDJDMMH;

	private Button OMBLGEKENFA;

	private RectTransform ENOCCJNCOLM;

	public ONLBGCCAGPE(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
		KPBALDCGKDF kPBALDCGKDF = BLBAOLKJKLI.CEGOMBCLFEM as KPBALDCGKDF;
		AJAMHOKGIOH = kPBALDCGKDF.OJNOJFPFELD;
		DNFIFPEJNHB = kPBALDCGKDF.KDABBICNPDJ;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		RectTransform component = PPOCIDJDMMH.GetComponent<RectTransform>();
		JENKKOJCKNJ = component.localPosition.x;
		HEFMPABJFFI = LKPKEOCIFAI.OEMLKFPICMB.GetDataById(AJAMHOKGIOH);
		NFHJDAHODLD = LKPKEOCIFAI.NOEOIGADHKJ.GetDataById(HEFMPABJFFI.MBGCGHNLCCB)?.GICFPAGICGE;
		NFHJDAHODLD?.Sort();
		MHCKECCEIAH.DCCGIKDBLPO(OMBLGEKENFA).onClick = FNPEFJKOMKG;
		MLMKNPCIAIB(41203u, DBGPGIHLMIC);
	}

	private void DBGPGIHLMIC(DNJBEJGCEKM DKMPBDOFJNA)
	{
		LANGPACDPED();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		PPOCIDJDMMH = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSLC_Content");
		OMBLGEKENFA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Back");
		ENOCCJNCOLM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Dot");
	}

	private void LANGPACDPED()
	{
		int num = 0;
		int num2 = 0;
		uint num3 = uint.MaxValue;
		ENOCCJNCOLM.gameObject.SetActive(value: false);
		for (int i = 0; i < NFHJDAHODLD.Count; i++)
		{
			Singleton<CKBFIFNGCJJ>.Instance.MFCENFDGFOI.HPOFMLPILJM.TryGetValue(NFHJDAHODLD[i], out var value);
			if (value != null)
			{
				if (LIFHJALGOGC.Count <= i)
				{
					LIFHJALGOGC.Add(new OIHFKIBAEJA(PPOCIDJDMMH.GHHMGPGKEBD()));
					BDHEFCMHDLL.Add(new KMIMHFJFCFF(Object.Instantiate(ENOCCJNCOLM, ENOCCJNCOLM.transform.parent).transform));
				}
				OIHFKIBAEJA oIHFKIBAEJA = LIFHJALGOGC.get_Item(i);
				KMIMHFJFCFF kMIMHFJFCFF = BDHEFCMHDLL.get_Item(i);
				if (value.IDHNKHMOEHN)
				{
					num = i;
				}
				if (num3 > value.BMEIDPOBFAE)
				{
					num3 = value.BMEIDPOBFAE;
					num2 = i;
				}
				oIHFKIBAEJA.PKBKGFGNFBL(i, DNFIFPEJNHB, NFHJDAHODLD[i], value, OJEECEJIDFF);
				kMIMHFJFCFF.AGHHMENBCAK(IDJOLHPECMD: true);
				kMIMHFJFCFF.CFHCDPHLFGL(CPCHHGOFGPK.FBGELFLGFDI(value.BMEIDPOBFAE, 0));
			}
		}
		if (num >= NFHJDAHODLD.Count - 1 && num2 < num)
		{
			num = num2;
		}
		if (num >= 2)
		{
			RectTransform component = PPOCIDJDMMH.GetComponent<RectTransform>();
			LayoutRebuilder.ForceRebuildLayoutImmediate(component);
			float width = PPOCIDJDMMH.childItem.GetComponent<RectTransform>().rect.width;
			HorizontalLayoutGroup component2 = PPOCIDJDMMH.GetComponent<HorizontalLayoutGroup>();
			int num4 = num - 1;
			float num5 = ((float)component2.padding.left + width) * (float)num4 + component2.spacing * (float)(num4 - 1);
			float num6 = JENKKOJCKNJ - num5;
			float num7 = JENKKOJCKNJ - (component.rect.width - component.parent.GetComponent<RectTransform>().rect.width);
			if (num6 < num7)
			{
				num6 = num7;
			}
			component.localPosition = new Vector3(num6, component.localPosition.y, component.localPosition.z);
		}
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		if (!AMMIEGMODMO)
		{
			LANGPACDPED();
			AMMIEGMODMO = true;
		}
	}

	private void FNPEFJKOMKG(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIAuditionMainPanel);
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
		AMMIEGMODMO = false;
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		if (AMMIEGMODMO && Singleton<JAIIJHEMOBD>.Instance.CCJCDDDMHML(DNFIFPEJNHB))
		{
			AMMIEGMODMO = false;
			Singleton<JAIIJHEMOBD>.Instance.MNAAGFGOLPM();
		}
	}

	private void OJEECEJIDFF(bool MLAEJJNBIAI, int JFDBEBMJNEE, uint IHCHOJFOAAJ, ENEJONPGABA.DAIPJJAJCCM.LBAHKDHADOM FGEBKAFGKOB)
	{
		if (!MLAEJJNBIAI)
		{
			DNAENOMKKCH dataById = LKPKEOCIFAI.DANCCDPBNBH.GetDataById(IHCHOJFOAAJ);
			if (dataById.ONHBCDADION != 0)
			{
				Singleton<CKBFIFNGCJJ>.Instance.MFCENFDGFOI.HPOFMLPILJM.TryGetValue(dataById.ONHBCDADION, out FGEBKAFGKOB);
				if (FGEBKAFGKOB.IDHNKHMOEHN)
				{
					if (FGEBKAFGKOB.BMEIDPOBFAE == 0)
					{
						PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(276002));
						return;
					}
					int num = Mathf.CeilToInt((float)Singleton<JAIIJHEMOBD>.Instance.IMPGHCAPJFD(DNFIFPEJNHB, IHCHOJFOAAJ) * 1f / 86400f);
					PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(353005), num));
				}
				else
				{
					PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(276002));
				}
			}
			else
			{
				PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(353005), 1));
			}
		}
		else
		{
			PlayerPrefs.SetInt(string.Format(OIHFKIBAEJA.OFMMNCIMDCJ, Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK, DNFIFPEJNHB, IHCHOJFOAAJ), 1);
			LIFHJALGOGC.get_Item(JFDBEBMJNEE).LIECKMJFODD(NECKPKCEBJM: false);
			BPNNODHMNNN lCHDHKPOFMB = new BPNNODHMNNN
			{
				JGHOMMNALCB = JFDBEBMJNEE,
				GICFPAGICGE = IHCHOJFOAAJ,
				MDDPFPKKMIK = FGEBKAFGKOB,
				DFEOIGMPEBP = DNFIFPEJNHB,
				OJNOJFPFELD = AJAMHOKGIOH
			};
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIAuditionEnterDialog, lCHDHKPOFMB);
		}
	}
}
