using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UI.UIGizmos.uHyperTextExtensions;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class ACOFFKBMENI
{
	private uint HEHKKJEEAGM;

	private uint HPAEAGNABFH;

	private List<LuaBindingNew> FKMNBBEHOCE = new List<LuaBindingNew>();

	private List<CBCGPNPIKAL> LMONCBPPNJA = new List<CBCGPNPIKAL>();

	private List<LuaBindingNew> HICCNIPJIHM = new List<LuaBindingNew>();

	private List<IKNFNEGFDEI> GCMFNPLJGNO = new List<IKNFNEGFDEI>();

	private bool GPFLHBLDICO;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Animator KNLOEPNJDIK;

	private GFButton CJJGDDPMCII;

	private RectTransform MDLCLCJIFBF;

	private Text GAPBBEOBNKF;

	private Text DCLHIBHKHKB;

	private GFButton HILCJOFGADC;

	private Text POLLHGLNHMB;

	private RectTransform HCLKAEMHKOC;

	private ScrollListChild LBHBPKDALPJ;

	private UIRichText BALPIFAECBK;

	private RectTransform NPPMBHAFBPG;

	private RectTransform HJACHMMDFAL;

	private ScrollListChild BALPBKHILMJ;

	private GFButton GJCICOCKCLF;

	private RectTransform KBMPIGIPGBA;

	private RectTransform NOOJLMDFFKH;

	private RectTransform MLCOKICKPBK;

	private Image JLDCHBMKHJN;

	private Image NMEIBIDDPDJ;

	private Text PFONBNKFHOE;

	private RectTransform IOKPIMOBLKN;

	private Text HDMLBMGELMM;

	private Text HLAJMDCPIAL;

	private CriManaMoviePlayerForUI OKDFCCKKCJE;

	private RectTransform DKEOPOEDIAI;

	private RectTransform KJBFNPKADEM;

	private ScrollListChild PGIEKOIBIDP;

	private UIRichText NCJBNINGJJE;

	private Text FJJMFCBMDMJ;

	private GFButton NMCEBMCHHAM;

	private GFButton HLLNEGHDFBM;

	private RectTransform BNMPJJOHGOG;

	private ScrollListChild HKMAGMMECNL;

	private RectTransform NHFBDEOJBAL;

	private Text BKIGOBIOBFN;

	private GFButton GKOADFPBDKI;

	public RectTransform DCEBGJMPKNA => IIOABMACGMK.Find("Root/GrpDialog") as RectTransform;

	private LuaBindingNew HJPNELDDPFH(int JFDBEBMJNEE)
	{
		if (HICCNIPJIHM.Count <= JFDBEBMJNEE)
		{
			HICCNIPJIHM.Add(PGIEKOIBIDP.GHHMGPGKEBD().GetComponent<LuaBindingNew>());
		}
		return HICCNIPJIHM.get_Item(JFDBEBMJNEE);
	}

	private void LCNENJLFFGE()
	{
		MHJIIPMGNOD mHJIIPMGNOD = Singleton<MHJIIPMGNOD>.Instance;
		uint num = mHJIIPMGNOD.MBEJHPOHMJI(HEHKKJEEAGM);
		if (HPAEAGNABFH > num)
		{
			HPAEAGNABFH = num;
		}
		if (HPAEAGNABFH == 0)
		{
			HPAEAGNABFH = 1u;
		}
		GGKCKLIDHPP gGKCKLIDHPP = mHJIIPMGNOD.HIDCCMBLHGM(HEHKKJEEAGM, HPAEAGNABFH);
		if (gGKCKLIDHPP == null)
		{
			return;
		}
		uint num2 = (mHJIIPMGNOD.IBGHGNDLIEE.TryGetValue(HEHKKJEEAGM, out var value) ? value : 0u);
		GGKCKLIDHPP gGKCKLIDHPP2 = ((num2 != 0) ? mHJIIPMGNOD.HIDCCMBLHGM(HEHKKJEEAGM, num2) : null);
		FJJMFCBMDMJ.text = "Lv." + HPAEAGNABFH;
		NCJBNINGJJE.IPFGMDLKIFA(gGKCKLIDHPP.GHBEIHIBKEA.EFBNCCHMFCE);
		foreach (LuaBindingNew item in HICCNIPJIHM)
		{
			item.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		if (gGKCKLIDHPP.PKDHLBAIBFK != 0 && (gGKCKLIDHPP.HFBGFMCKKFO == 1 || gGKCKLIDHPP.HFBGFMCKKFO == 3))
		{
			if (MFOJJCADFLK.FNGCCMMKDEK(gGKCKLIDHPP.IBHBPMOFIBF.EFBNCCHMFCE))
			{
				string[] array = gGKCKLIDHPP.ICMBLMOGINJ.Split(',');
				for (int i = 0; i < array.Length; i++)
				{
					string[] array2 = array[i].Split(':');
					uint iHCHOJFOAAJ = uint.Parse(array2[0]);
					int num3 = int.Parse(array2[1]);
					LuaBindingNew luaBindingNew = HJPNELDDPFH(i);
					luaBindingNew.KJKHOEOBEPE(JLDANEKNAAH: true);
					bool oKBHCLMCJLO = gGKCKLIDHPP.HFBGFMCKKFO == 3;
					int num4 = ((gGKCKLIDHPP2 != null) ? DEOGODIICFE(gGKCKLIDHPP2.ICMBLMOGINJ, iHCHOJFOAAJ) : 0);
					int nAJKGLAIDCJ = num3 - num4;
					FEEEAIGACBB(luaBindingNew, iHCHOJFOAAJ, num3, oKBHCLMCJLO, nAJKGLAIDCJ, HPAEAGNABFH > num2);
				}
			}
			else
			{
				string[] array3 = gGKCKLIDHPP.IBHBPMOFIBF.EFBNCCHMFCE.Split('|');
				string[] array4 = gGKCKLIDHPP.ELPJJKIHGKB.EFBNCCHMFCE.Split('|');
				for (int j = 0; j < array3.Length; j++)
				{
					LuaBindingNew luaBindingNew2 = HJPNELDDPFH(j);
					luaBindingNew2.KJKHOEOBEPE(JLDANEKNAAH: true);
					luaBindingNew2.GMBACJEEACH<Text>("mText_Name").text = array3[j];
					luaBindingNew2.GMBACJEEACH<Text>("mText_Num").text = ((HPAEAGNABFH > num2) ? $"<color=#ca280d>{array4[j]}</color>" : array4[j]);
					luaBindingNew2.GMBACJEEACH<Transform>("mTrans_ImgArrow").KJKHOEOBEPE(JLDANEKNAAH: false);
					luaBindingNew2.GMBACJEEACH<Text>("mText_Num2").KJKHOEOBEPE(JLDANEKNAAH: false);
				}
			}
		}
		NMCEBMCHHAM.interactable = HPAEAGNABFH > 1;
		HLLNEGHDFBM.interactable = HPAEAGNABFH < num;
	}

	[CompilerGenerated]
	private void HCPKADLJNCH(GameObject PJIBLJBPEAO)
	{
		KPNOJPOHIGL();
	}

	public void BFGDLCJNHGK()
	{
		PKBKGFGNFBL(HEHKKJEEAGM);
	}

	private IKNFNEGFDEI FLNLNBNKJIO(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE >= GCMFNPLJGNO.Count)
		{
			GCMFNPLJGNO.Add(new IKNFNEGFDEI(HKMAGMMECNL.GHHMGPGKEBD()));
		}
		return GCMFNPLJGNO.get_Item(JFDBEBMJNEE);
	}

	private bool NMGAEJKLILL(uint IHCHOJFOAAJ)
	{
		return !LKPKEOCIFAI.JOADBBHMNJO.GetDataById(IHCHOJFOAAJ).ICMBLMOGINJ;
	}

	public void PKBKGFGNFBL(uint EGKGCKCLHHJ)
	{
		KNLOEPNJDIK.ResetTrigger("FadeIn");
		KNLOEPNJDIK.ResetTrigger("FadeOut");
		if (HEHKKJEEAGM == 0 && EGKGCKCLHHJ != 0)
		{
			KNLOEPNJDIK.SetTrigger("FadeIn");
		}
		if (HEHKKJEEAGM != 0 && EGKGCKCLHHJ == 0)
		{
			KNLOEPNJDIK.SetTrigger("FadeOut");
		}
		if (HEHKKJEEAGM != 0 && EGKGCKCLHHJ != 0)
		{
			KNLOEPNJDIK.SetTrigger("Switch");
		}
		HEHKKJEEAGM = EGKGCKCLHHJ;
		if (EGKGCKCLHHJ == 0)
		{
			GPFLHBLDICO = false;
			return;
		}
		MHJIIPMGNOD mHJIIPMGNOD = Singleton<MHJIIPMGNOD>.Instance;
		uint num = (mHJIIPMGNOD.IBGHGNDLIEE.TryGetValue(EGKGCKCLHHJ, out var value) ? value : 0u);
		uint num2 = ((num == 0) ? 1u : num);
		GGKCKLIDHPP gGKCKLIDHPP = mHJIIPMGNOD.HIDCCMBLHGM(EGKGCKCLHHJ, num2);
		if (gGKCKLIDHPP == null)
		{
			return;
		}
		IHCDJNCOPJI iHCDJNCOPJI = mHJIIPMGNOD.ELJEGNEHKJD(EGKGCKCLHHJ);
		OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(MHJIIPMGNOD.EFLHGEEMCOH());
		uint jJDBINEHHEK = num + 1;
		GGKCKLIDHPP gGKCKLIDHPP2 = mHJIIPMGNOD.HIDCCMBLHGM(EGKGCKCLHHJ, jJDBINEHHEK);
		GAPBBEOBNKF.text = "Lv." + num2;
		DCLHIBHKHKB.text = JPKBLHJDOAI.MEKONCAOKFG(gGKCKLIDHPP.HMBHHBPCHIP);
		HILCJOFGADC.KJKHOEOBEPE(num != 0);
		POLLHGLNHMB.text = ((gGKCKLIDHPP.PKDHLBAIBFK == 1) ? HOMJKCMHFCE.OEFJKLGKDEC(2008006) : HOMJKCMHFCE.OEFJKLGKDEC(2008007));
		foreach (LuaBindingNew item in FKMNBBEHOCE)
		{
			item.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		if (gGKCKLIDHPP.PKDHLBAIBFK != 0 && (gGKCKLIDHPP.HFBGFMCKKFO == 1 || gGKCKLIDHPP.HFBGFMCKKFO == 3))
		{
			BNMPJJOHGOG.KJKHOEOBEPE(JLDANEKNAAH: true);
			if (MFOJJCADFLK.FNGCCMMKDEK(gGKCKLIDHPP.IBHBPMOFIBF.EFBNCCHMFCE))
			{
				string[] array = gGKCKLIDHPP.ICMBLMOGINJ.Split(',');
				for (int i = 0; i < array.Length; i++)
				{
					string[] array2 = array[i].Split(':');
					uint iHCHOJFOAAJ = uint.Parse(array2[0]);
					int num3 = int.Parse(array2[1]);
					LuaBindingNew luaBindingNew = DBDMJBKNGNL(i);
					luaBindingNew.KJKHOEOBEPE(JLDANEKNAAH: true);
					bool oKBHCLMCJLO = gGKCKLIDHPP.HFBGFMCKKFO == 3;
					int num4 = ((num != 0) ? num3 : 0);
					int nAJKGLAIDCJ = ((gGKCKLIDHPP2 != null) ? DEOGODIICFE(gGKCKLIDHPP2.ICMBLMOGINJ, iHCHOJFOAAJ) : num3) - num4;
					FEEEAIGACBB(luaBindingNew, iHCHOJFOAAJ, num3, oKBHCLMCJLO, nAJKGLAIDCJ, gGKCKLIDHPP2 != null);
				}
			}
			else
			{
				string[] array3 = gGKCKLIDHPP.IBHBPMOFIBF.EFBNCCHMFCE.Split('|');
				string[] array4 = gGKCKLIDHPP.ELPJJKIHGKB.EFBNCCHMFCE.Split('|');
				for (int j = 0; j < array3.Length; j++)
				{
					LuaBindingNew luaBindingNew2 = DBDMJBKNGNL(j);
					luaBindingNew2.KJKHOEOBEPE(JLDANEKNAAH: true);
					luaBindingNew2.GMBACJEEACH<Text>("mText_Num").text = ((gGKCKLIDHPP2 != null) ? $"<color=#ca280d>{array4[j]}</color>" : array4[j]);
					luaBindingNew2.GMBACJEEACH<Text>("mText_Name").text = array3[j];
					luaBindingNew2.GMBACJEEACH<Transform>("mTrans_ImgArrow").KJKHOEOBEPE(JLDANEKNAAH: false);
					luaBindingNew2.GMBACJEEACH<Text>("mText_Num2").KJKHOEOBEPE(JLDANEKNAAH: false);
				}
			}
		}
		else
		{
			BNMPJJOHGOG.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		NPPMBHAFBPG.KJKHOEOBEPE(!string.IsNullOrEmpty(JPKBLHJDOAI.MEKONCAOKFG(gGKCKLIDHPP.GHBEIHIBKEA)));
		BALPIFAECBK.IPFGMDLKIFA(gGKCKLIDHPP.GHBEIHIBKEA.EFBNCCHMFCE);
		foreach (CBCGPNPIKAL item2 in LMONCBPPNJA)
		{
			item2.AGHHMENBCAK(IDJOLHPECMD: false);
		}
		int num5 = 0;
		List<uint> list = new List<uint>(gGKCKLIDHPP.IMEAODHGMCO.Keys);
		list.Sort();
		foreach (uint item3 in list)
		{
			uint num6 = gGKCKLIDHPP.IMEAODHGMCO[item3];
			OIJFLKHENML oIJFLKHENML2 = HOMJKCMHFCE.OMFPOKKFHHO(item3);
			int num7 = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(item3, 0L);
			string text = num7.ToString();
			if (num7 < num6)
			{
				text = "<color=#ca280d>" + num7 + "</color>";
			}
			text = text + "/" + num6;
			CBCGPNPIKAL cBCGPNPIKAL = IOOGILGKKKO(num5);
			cBCGPNPIKAL.AGHHMENBCAK(IDJOLHPECMD: true);
			cBCGPNPIKAL.PKBKGFGNFBL(oIJFLKHENML2.IHCHOJFOAAJ, text);
			num5++;
		}
		HJACHMMDFAL.KJKHOEOBEPE(num5 > 0 && gGKCKLIDHPP2 != null);
		if (gGKCKLIDHPP2 != null && gGKCKLIDHPP2.BPIMMMILAEC != 0)
		{
			int num8 = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(MHJIIPMGNOD.EFLHGEEMCOH(), 0L);
			uint num9 = gGKCKLIDHPP2.BPIMMMILAEC;
			string text2 = num8.ToString();
			if (num8 < num9)
			{
				text2 = "<color=#ca280d>" + num8 + "</color>";
			}
			text2 = text2 + "/" + num9;
			PFONBNKFHOE.text = text2;
			HLAJMDCPIAL.text = text2;
			JLDCHBMKHJN.sprite = APCFNMEIDEM.NKNPPPJIJLH(oIJFLKHENML.IHCHOJFOAAJ);
			NMEIBIDDPDJ.sprite = JLDCHBMKHJN.sprite;
			IOKPIMOBLKN.KJKHOEOBEPE(JLDANEKNAAH: true);
			MLCOKICKPBK.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		else
		{
			IOKPIMOBLKN.KJKHOEOBEPE(JLDANEKNAAH: false);
			MLCOKICKPBK.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		bool flag = gGKCKLIDHPP2 == null;
		KBMPIGIPGBA.KJKHOEOBEPE(flag);
		NOOJLMDFFKH.KJKHOEOBEPE(iHCDJNCOPJI == IHCDJNCOPJI.Locked);
		GJCICOCKCLF.KJKHOEOBEPE(iHCDJNCOPJI != IHCDJNCOPJI.Locked && !flag);
		BKIGOBIOBFN.text = HOMJKCMHFCE.OEFJKLGKDEC((num != 0) ? 2008028 : 2008027);
		uint num10 = mHJIIPMGNOD.DBGMOCLLBFF(gGKCKLIDHPP.AGJDIIGPEPE, gGKCKLIDHPP.KKOLAKHIGDP - 1);
		HDMLBMGELMM.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(2008026));
		int num11 = 0;
		DKMPKMOLOMC dataById = LKPKEOCIFAI.OEHMFIDAAKN.GetDataById(gGKCKLIDHPP.KKOLAKHIGDP, ignoreEmpty: true);
		DKMPKMOLOMC dataById2 = LKPKEOCIFAI.OEHMFIDAAKN.GetDataById(gGKCKLIDHPP.KKOLAKHIGDP - 1, ignoreEmpty: true);
		if (dataById != null && dataById.KOLJLNPNGCI.Count > 0)
		{
			KLOPPJPPCHB kLOPPJPPCHB = mHJIIPMGNOD.KDKHHCLDEGE();
			int index = 0;
			if (gGKCKLIDHPP.AGJDIIGPEPE == kLOPPJPPCHB.MKHDEPGKBNM)
			{
				index = 1;
			}
			else if (gGKCKLIDHPP.AGJDIIGPEPE == kLOPPJPPCHB.FLCEOPPHIDF)
			{
				index = 2;
			}
			uint num12 = dataById.KOLJLNPNGCI[index];
			if (num12 > Singleton<MHJIIPMGNOD>.Instance.GFBACICECDP)
			{
				IKNFNEGFDEI iKNFNEGFDEI = FLNLNBNKJIO(num11);
				iKNFNEGFDEI.AGHHMENBCAK(IDJOLHPECMD: true);
				iKNFNEGFDEI.PKBKGFGNFBL(HOMJKCMHFCE.OEFJKLGKDEC(2026016, num12), $"{Singleton<MHJIIPMGNOD>.Instance.GFBACICECDP}/{num12}");
				num11++;
			}
		}
		if (gGKCKLIDHPP.KKOLAKHIGDP > 1 && dataById2 != null && gGKCKLIDHPP.ELHGIHEDDJJ - num10 != 0)
		{
			IKNFNEGFDEI iKNFNEGFDEI2 = FLNLNBNKJIO(num11);
			iKNFNEGFDEI2.AGHHMENBCAK(IDJOLHPECMD: true);
			iKNFNEGFDEI2.PKBKGFGNFBL(HOMJKCMHFCE.OEFJKLGKDEC(2008025, dataById2.AOHANCMDPHK.EFBNCCHMFCE, gGKCKLIDHPP.ELHGIHEDDJJ), $"{num10}/{gGKCKLIDHPP.ELHGIHEDDJJ}");
			num11++;
		}
		for (int k = num11; k < GCMFNPLJGNO.Count; k++)
		{
			GCMFNPLJGNO.get_Item(k).AGHHMENBCAK(IDJOLHPECMD: false);
		}
		NHFBDEOJBAL.KJKHOEOBEPE(num11 > 0 && !flag);
		DKEOPOEDIAI.KJKHOEOBEPE(!string.IsNullOrEmpty(gGKCKLIDHPP.IIINOMNLMOI));
		if (!string.IsNullOrEmpty(gGKCKLIDHPP.IIINOMNLMOI))
		{
			OKDFCCKKCJE.PDHKMCGAFGI(gGKCKLIDHPP.IIINOMNLMOI);
		}
		bool flag2 = mHJIIPMGNOD.MBEJHPOHMJI(EGKGCKCLHHJ) > 1;
		CJJGDDPMCII.KJKHOEOBEPE(flag2);
		MDLCLCJIFBF.KJKHOEOBEPE(flag2);
		if (!flag2 && GPFLHBLDICO)
		{
			GPFLHBLDICO = false;
			KNLOEPNJDIK.ResetTrigger("Info_In");
			KNLOEPNJDIK.ResetTrigger("Info_Out");
			KNLOEPNJDIK.SetTrigger("Info_Out");
		}
		if (GPFLHBLDICO && CJJGDDPMCII.gameObject.activeInHierarchy)
		{
			HPAEAGNABFH = num + 1;
			LCNENJLFFGE();
		}
	}

	private CBCGPNPIKAL IOOGILGKKKO(int JFDBEBMJNEE)
	{
		if (LMONCBPPNJA.Count <= JFDBEBMJNEE)
		{
			LMONCBPPNJA.Add(new CBCGPNPIKAL(BALPBKHILMJ.GHHMGPGKEBD()));
		}
		return LMONCBPPNJA.get_Item(JFDBEBMJNEE);
	}

	public void MHEEICBDOEE()
	{
	}

	[CompilerGenerated]
	private void IGEPMIGOOMI(GameObject PJIBLJBPEAO)
	{
		PMLBCJPLHCL();
	}

	private void GAEDOLCOOKD(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESOutsideTalentResetDialog, HEHKKJEEAGM);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void DNFOJIFHLEE()
	{
		if (GCMBFNJBAPD.LPGHFMPMJME)
		{
			return;
		}
		MHJIIPMGNOD mHJIIPMGNOD = Singleton<MHJIIPMGNOD>.Instance;
		uint num = (mHJIIPMGNOD.IBGHGNDLIEE.TryGetValue(HEHKKJEEAGM, out var value) ? value : 0u);
		GGKCKLIDHPP gGKCKLIDHPP = mHJIIPMGNOD.HIDCCMBLHGM(HEHKKJEEAGM, num + 1);
		if (gGKCKLIDHPP == null)
		{
			return;
		}
		mHJIIPMGNOD.KDKHHCLDEGE();
		if (Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(MHJIIPMGNOD.EFLHGEEMCOH(), 0L) < gGKCKLIDHPP.BPIMMMILAEC)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(2008013));
			return;
		}
		foreach (KeyValuePair<uint, uint> item in gGKCKLIDHPP.IMEAODHGMCO)
		{
			if (Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(item.Key, 0L) < item.Value)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(2008013));
				return;
			}
		}
		GCMBFNJBAPD.LPGHFMPMJME = true;
		Singleton<MHJIIPMGNOD>.Instance.ALKKJNFADCG(HEHKKJEEAGM, num + 1, (int ret) =>
		{
			GCMBFNJBAPD.LPGHFMPMJME = false;
		});
	}

	[CompilerGenerated]
	private void BLKIANLODLH(GameObject PJIBLJBPEAO)
	{
		OCLCODNLHHG();
	}

	private void OCLCODNLHHG()
	{
		MHJIIPMGNOD mHJIIPMGNOD = Singleton<MHJIIPMGNOD>.Instance;
		uint num = (mHJIIPMGNOD.IBGHGNDLIEE.TryGetValue(HEHKKJEEAGM, out var value) ? value : 0u);
		uint jJDBINEHHEK = ((num == 0) ? 1u : num);
		GGKCKLIDHPP gGKCKLIDHPP = mHJIIPMGNOD.HIDCCMBLHGM(HEHKKJEEAGM, jJDBINEHHEK);
		if (gGKCKLIDHPP == null)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(2008012));
			return;
		}
		uint num2 = mHJIIPMGNOD.DBGMOCLLBFF(gGKCKLIDHPP.AGJDIIGPEPE, gGKCKLIDHPP.KKOLAKHIGDP - 1);
		DKMPKMOLOMC dataById = LKPKEOCIFAI.OEHMFIDAAKN.GetDataById(gGKCKLIDHPP.KKOLAKHIGDP - 1, ignoreEmpty: true);
		if (gGKCKLIDHPP.KKOLAKHIGDP > 1 && dataById != null && gGKCKLIDHPP.ELHGIHEDDJJ - num2 != 0)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(2008012));
			return;
		}
		DKMPKMOLOMC dataById2 = LKPKEOCIFAI.OEHMFIDAAKN.GetDataById(gGKCKLIDHPP.KKOLAKHIGDP, ignoreEmpty: true);
		if (dataById2 != null && dataById2.KOLJLNPNGCI.Count > 0)
		{
			KLOPPJPPCHB kLOPPJPPCHB = mHJIIPMGNOD.KDKHHCLDEGE();
			int index = 0;
			if (gGKCKLIDHPP.AGJDIIGPEPE == kLOPPJPPCHB.MKHDEPGKBNM)
			{
				index = 1;
			}
			else if (gGKCKLIDHPP.AGJDIIGPEPE == kLOPPJPPCHB.FLCEOPPHIDF)
			{
				index = 2;
			}
			if (dataById2.KOLJLNPNGCI[index] > Singleton<MHJIIPMGNOD>.Instance.GFBACICECDP)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(2008043));
				return;
			}
		}
		PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(2008012));
	}

	private void FEEEAIGACBB(LuaBindingNew PEGKPGKABMP, uint IHCHOJFOAAJ, int NPIHFJJDOOJ, bool OKBHCLMCJLO, int NAJKGLAIDCJ, bool EAKFAIPHBHC)
	{
		Transform aAKDAINNPBB = PEGKPGKABMP.GMBACJEEACH<Transform>("mTrans_ImgArrow");
		Text text = PEGKPGKABMP.GMBACJEEACH<Text>("mText_Num2");
		if (!OKBHCLMCJLO && NMGAEJKLILL(IHCHOJFOAAJ))
		{
			aAKDAINNPBB.KJKHOEOBEPE(JLDANEKNAAH: false);
			text.KJKHOEOBEPE(JLDANEKNAAH: false);
			HEOKCNMKBJH dataById = LKPKEOCIFAI.JOADBBHMNJO.GetDataById(IHCHOJFOAAJ);
			string text2 = MHJIIPMGNOD.CBLFCCPEIII((KPNIDJECOML)IHCHOJFOAAJ, NPIHFJJDOOJ);
			string text3 = ((NPIHFJJDOOJ > 0) ? ("+" + text2) : text2);
			PEGKPGKABMP.GMBACJEEACH<Text>("mText_Num").text = (EAKFAIPHBHC ? $"<color=#F26C1C>{text3}</color>" : text3);
			PEGKPGKABMP.GMBACJEEACH<Text>("mText_Name").text = JPKBLHJDOAI.MEKONCAOKFG(dataById.NALBOGJHKLA);
			return;
		}
		aAKDAINNPBB.KJKHOEOBEPE(JLDANEKNAAH: true);
		text.KJKHOEOBEPE(JLDANEKNAAH: true);
		string text4;
		string text5;
		if (OKBHCLMCJLO)
		{
			ALJEEHMLBKB dataById2 = LKPKEOCIFAI.OGGODCNPFGP.GetDataById(IHCHOJFOAAJ);
			PEGKPGKABMP.GMBACJEEACH<Text>("mText_Name").text = JPKBLHJDOAI.MEKONCAOKFG(dataById2.NALBOGJHKLA);
			int num = Singleton<MHJIIPMGNOD>.Instance.NNDOEBGABDM((OBPBFIJDEHI)IHCHOJFOAAJ);
			text4 = MHJIIPMGNOD.NDPFIJAONAH((OBPBFIJDEHI)IHCHOJFOAAJ, num);
			text5 = MHJIIPMGNOD.NDPFIJAONAH((OBPBFIJDEHI)IHCHOJFOAAJ, num + NAJKGLAIDCJ);
		}
		else
		{
			HEOKCNMKBJH dataById3 = LKPKEOCIFAI.JOADBBHMNJO.GetDataById(IHCHOJFOAAJ);
			PEGKPGKABMP.GMBACJEEACH<Text>("mText_Name").text = JPKBLHJDOAI.MEKONCAOKFG(dataById3.NALBOGJHKLA);
			int num = Singleton<MHJIIPMGNOD>.Instance.BABDDJBLGDI((KPNIDJECOML)IHCHOJFOAAJ);
			text4 = MHJIIPMGNOD.CBLFCCPEIII((KPNIDJECOML)IHCHOJFOAAJ, num);
			text5 = MHJIIPMGNOD.CBLFCCPEIII((KPNIDJECOML)IHCHOJFOAAJ, num + NAJKGLAIDCJ);
		}
		PEGKPGKABMP.GMBACJEEACH<Text>("mText_Num").text = text4;
		text.text = (EAKFAIPHBHC ? $"<color=#F26C1C>{text5}</color>" : text5);
	}

	private void PMLBCJPLHCL()
	{
		uint num = Singleton<MHJIIPMGNOD>.Instance.MBEJHPOHMJI(HEHKKJEEAGM);
		if (HPAEAGNABFH < num)
		{
			HPAEAGNABFH++;
			LCNENJLFFGE();
		}
	}

	private int DEOGODIICFE(string FDIJLIGCAHP, uint IHCHOJFOAAJ)
	{
		if (string.IsNullOrEmpty(FDIJLIGCAHP))
		{
			return 0;
		}
		string[] array = FDIJLIGCAHP.Split(',');
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split(':');
			if (uint.Parse(array2[0]) == IHCHOJFOAAJ)
			{
				return int.Parse(array2[1]);
			}
		}
		return 0;
	}

	public ACOFFKBMENI(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		HCLKAEMHKOC.KJKHOEOBEPE(JLDANEKNAAH: false);
		KJBFNPKADEM.KJKHOEOBEPE(JLDANEKNAAH: false);
		MHCKECCEIAH.DCCGIKDBLPO(GJCICOCKCLF).onClick = (GameObject PJIBLJBPEAO) =>
		{
			DNFOJIFHLEE();
		};
		MHCKECCEIAH.DCCGIKDBLPO(HILCJOFGADC).onClick = GAEDOLCOOKD;
		MHCKECCEIAH.DCCGIKDBLPO(CJJGDDPMCII).onClick = FIHBBOFHFAC;
		MHCKECCEIAH.DCCGIKDBLPO(NMCEBMCHHAM).onClick = (GameObject PJIBLJBPEAO) =>
		{
			KPNOJPOHIGL();
		};
		MHCKECCEIAH.DCCGIKDBLPO(HLLNEGHDFBM).onClick = (GameObject PJIBLJBPEAO) =>
		{
			PMLBCJPLHCL();
		};
		MHCKECCEIAH.DCCGIKDBLPO(GKOADFPBDKI).onClick = (GameObject PJIBLJBPEAO) =>
		{
			OCLCODNLHHG();
		};
	}

	private void KPNOJPOHIGL()
	{
		if (HPAEAGNABFH > 1)
		{
			HPAEAGNABFH--;
			LCNENJLFFGE();
		}
	}

	private void FIHBBOFHFAC(GameObject PJIBLJBPEAO = null)
	{
		KJBFNPKADEM.KJKHOEOBEPE(JLDANEKNAAH: true);
		KNLOEPNJDIK.ResetTrigger("Info_In");
		KNLOEPNJDIK.ResetTrigger("Info_Out");
		KNLOEPNJDIK.SetTrigger(GPFLHBLDICO ? "Info_Out" : "Info_In");
		GPFLHBLDICO = !GPFLHBLDICO;
		if (GPFLHBLDICO)
		{
			HPAEAGNABFH = (Singleton<MHJIIPMGNOD>.Instance.IBGHGNDLIEE.TryGetValue(HEHKKJEEAGM, out var value) ? value : 0) + 1;
			LCNENJLFFGE();
		}
	}

	private LuaBindingNew DBDMJBKNGNL(int JFDBEBMJNEE)
	{
		if (FKMNBBEHOCE.Count <= JFDBEBMJNEE)
		{
			FKMNBBEHOCE.Add(LBHBPKDALPJ.GHHMGPGKEBD().GetComponent<LuaBindingNew>());
		}
		return FKMNBBEHOCE.get_Item(JFDBEBMJNEE);
	}

	[CompilerGenerated]
	private void OJNDBEMDGIB(GameObject PJIBLJBPEAO)
	{
		DNFOJIFHLEE();
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		CJJGDDPMCII = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Open");
		MDLCLCJIFBF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpLv");
		GAPBBEOBNKF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		HILCJOFGADC = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Reset");
		POLLHGLNHMB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Type");
		HCLKAEMHKOC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpHint");
		LBHBPKDALPJ = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_ContentAttribute");
		BALPIFAECBK = EBPOFLJGDIC.GMBACJEEACH<UIRichText>("mText_Des");
		NPPMBHAFBPG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpDes");
		HJACHMMDFAL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Item");
		BALPBKHILMJ = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_ContentItem");
		GJCICOCKCLF = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Activate");
		KBMPIGIPGBA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpActivated");
		NOOJLMDFFKH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Unactivated");
		MLCOKICKPBK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpItemUnactivated");
		JLDCHBMKHJN = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_IconCoin");
		NMEIBIDDPDJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_IconCoinUnactivated");
		PFONBNKFHOE = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NumCoin");
		IOKPIMOBLKN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpItemCoin");
		HDMLBMGELMM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_UnlockLevel");
		HLAJMDCPIAL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NumCoinUnactivated");
		OKDFCCKKCJE = EBPOFLJGDIC.GMBACJEEACH<CriManaMoviePlayerForUI>("mVideo");
		DKEOPOEDIAI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Video");
		KJBFNPKADEM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_LvUpInfo");
		PGIEKOIBIDP = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_LvUpInfoAttr");
		NCJBNINGJJE = EBPOFLJGDIC.GMBACJEEACH<UIRichText>("mText_LvUpInfoDesc");
		FJJMFCBMDMJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_LvUpInfoLv");
		NMCEBMCHHAM = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_LeftLvUpInfo");
		HLLNEGHDFBM = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_RightLvUpInfo");
		BNMPJJOHGOG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_AttributeList");
		HKMAGMMECNL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_UnlockCondition");
		NHFBDEOJBAL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_UnlockConditionList");
		BKIGOBIOBFN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name_Active");
		GKOADFPBDKI = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Unactivated");
	}
}
