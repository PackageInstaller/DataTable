using System;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CILHCFLAFHC
{
	private Transform KMJIHGABOMM;

	private Transform DKPIOBCPPBG;

	private Transform BIFJDHKGPLC;

	private Text IJGJPBLCCFL;

	private Animator OKFLJFIDGIM;

	private RectTransform JKGFPEAMHJH;

	private RectTransform HHGBFEICLKA;

	private AJKNCHEJGEA DEPDHNIBCJB;

	private LuaBindingNew CHGDHFKLIFB;

	public void LPGHBBNLIFA(uint IHCHOJFOAAJ, PCOILLAMMGA JOFKDJEAKKC, int IMLEGOMBKPB)
	{
		bool value = (JOFKDJEAKKC.AONPJCJAGLE & (uint)Math.Pow(2.0, IMLEGOMBKPB)) != 0 || (JOFKDJEAKKC.GMNPLHOACOL & (uint)Math.Pow(2.0, IMLEGOMBKPB)) != 0;
		bool flag = (JOFKDJEAKKC.AONPJCJAGLE & (uint)Math.Pow(2.0, IMLEGOMBKPB)) == 0 && (JOFKDJEAKKC.GMNPLHOACOL & (uint)Math.Pow(2.0, IMLEGOMBKPB)) != 0;
		if (DEPDHNIBCJB != null && !DEPDHNIBCJB.LLLONELJNAG)
		{
			DEPDHNIBCJB.OFCHJEBIIKP();
		}
		if (KMJIHGABOMM != null)
		{
			KMJIHGABOMM.gameObject.SetActive(value: true);
		}
		if (OKFLJFIDGIM != null)
		{
			OKFLJFIDGIM.SetBool("Switch", value);
			if (flag)
			{
				OKFLJFIDGIM.SetTrigger("SweepLight");
			}
		}
		if (HOMJKCMHFCE.DMGLMKFNMCJ(IHCHOJFOAAJ) != null)
		{
			IJGJPBLCCFL.text = JPKBLHJDOAI.MEKONCAOKFG(HOMJKCMHFCE.DMGLMKFNMCJ(IHCHOJFOAAJ).JNKJGPLPKNN);
		}
		JKGFPEAMHJH.KJKHOEOBEPE(JLDANEKNAAH: true);
		HHGBFEICLKA.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	public CILHCFLAFHC(Transform NMMILDIJDLE)
	{
		KMJIHGABOMM = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN("Combat/Settlement/ComBatSettlementTargetItemV2.prefab").transform;
		KMJIHGABOMM.SetParent(NMMILDIJDLE, worldPositionStays: false);
		CHGDHFKLIFB = KMJIHGABOMM.GetComponent<LuaBindingNew>();
		IJGJPBLCCFL = CHGDHFKLIFB.JOKJKBCBJAG("mText_Description") as Text;
		OKFLJFIDGIM = CHGDHFKLIFB.JOKJKBCBJAG("mAni_ComBatSettlementTargetItemV2") as Animator;
		JKGFPEAMHJH = CHGDHFKLIFB.JOKJKBCBJAG("mTrans_ImgIcon") as RectTransform;
		HHGBFEICLKA = CHGDHFKLIFB.JOKJKBCBJAG("mTrans_ImgHero") as RectTransform;
	}

	public void PEDNANNDHCB()
	{
		JKGFPEAMHJH.KJKHOEOBEPE(JLDANEKNAAH: false);
		HHGBFEICLKA.KJKHOEOBEPE(JLDANEKNAAH: true);
	}

	public void MHEEICBDOEE()
	{
		if (KMJIHGABOMM != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(KMJIHGABOMM.gameObject);
		}
	}
}
