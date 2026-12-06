using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class ANONDCGFFJO : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private uint FIHOBPAGBAF = 1u;

	private bool FMJIPDFCBPF;

	private List<BDPBNDNFJPO> BBCDGMDFDPI = new List<BDPBNDNFJPO>();

	private uint GJJAJOADEGG;

	private uint DLEJIKOHFBO;

	private uint HDPPKDECIMM;

	private int LPDHBAPDFOL;

	private Dictionary<uint, int> AEAHECODDMK = new Dictionary<uint, int>();

	private bool NMDJNKFHGIF;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Text PDBODOOLDOD;

	private RectTransform KCNKFOPPCKO;

	private RectTransform ONJJNCHAKPB;

	private Text AFEPPIHOHLD;

	private Image JDECEFHHCJM;

	private ScrollListChild FAALMOIFKAC;

	private SuperGridScrollerController CMKMNMPAKDE;

	private Button LLOIFGBLEKF;

	private Button MDOKDHOMPNJ;

	private RectTransform BPANIINPJPH;

	private RectTransform GMJGMENDLDL;

	private Button GHINPAFHJAJ;

	public ANONDCGFFJO(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
	}

	[CompilerGenerated]
	private void KACHEJMJMBJ(int BPHHALPPCME)
	{
		FMJIPDFCBPF = true;
		Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
	}

	private void BJLAHEPHPHD()
	{
		for (int i = 0; i < 3; i++)
		{
			if (KCNKFOPPCKO.childCount < i + 1)
			{
				UnityEngine.Object.Instantiate(ONJJNCHAKPB, KCNKFOPPCKO);
			}
		}
	}

	private void BBEMGBHFJIJ(NEAKMLHBILK OIAPNLFMIFI)
	{
		if (!OIAPNLFMIFI.BDPBNDNFJPO.AKDLELACIFF)
		{
			Singleton<ELCLECKEIGP>.Instance.EHAIEGEJKJN(OIAPNLFMIFI.BDPBNDNFJPO.BJHIGAPDGBP, (int BPHHALPPCME) =>
			{
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
				NMDJNKFHGIF = true;
			});
		}
	}

	private void GKBFEECGCKB(bool JODCFMGCAGO = false)
	{
		List<PJGPOJDKCLG> list = LKPKEOCIFAI.IGIKPPKKBLG.GetList();
		list.Sort((PJGPOJDKCLG x, PJGPOJDKCLG y) => x.CBLHHMLLKCE.CompareTo(y.CBLHHMLLKCE));
		int num = list.Count - 1;
		while (num >= 0 && list.get_Item(num).GJJAJOADEGG > LPDHBAPDFOL)
		{
			list.Remove(list.get_Item(num));
			num--;
		}
		list.Sort((PJGPOJDKCLG x, PJGPOJDKCLG y) => x.IHCHOJFOAAJ.CompareTo(y.IHCHOJFOAAJ));
		PJGPOJDKCLG pJGPOJDKCLG = list.First();
		bool flag = false;
		for (int num2 = 0; num2 < list.Count; num2++)
		{
			if (GJJAJOADEGG >= list.get_Item(num2).GJJAJOADEGG)
			{
				if (num2 == list.Count - 1)
				{
					pJGPOJDKCLG = list.get_Item(num2);
					flag = true;
				}
				continue;
			}
			pJGPOJDKCLG = list.get_Item(num2);
			break;
		}
		PDBODOOLDOD.text = JPKBLHJDOAI.MEKONCAOKFG(pJGPOJDKCLG.CLEPCENDDDA);
		JDECEFHHCJM.fillAmount = (float)GJJAJOADEGG / (float)pJGPOJDKCLG.GJJAJOADEGG;
		AFEPPIHOHLD.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(803229), GJJAJOADEGG, pJGPOJDKCLG.GJJAJOADEGG);
		uint num3 = Singleton<ELCLECKEIGP>.Instance.DNFFADJKAIF(pJGPOJDKCLG.OONMDNMDHJK);
		FAALMOIFKAC.PNIJEOPHBEE();
		HDPPKDECIMM = pJGPOJDKCLG.CBLHHMLLKCE;
		if (GJJAJOADEGG < pJGPOJDKCLG.GJJAJOADEGG)
		{
			HDPPKDECIMM = pJGPOJDKCLG.CBLHHMLLKCE - 1;
		}
		BPANIINPJPH.KJKHOEOBEPE(!flag && HDPPKDECIMM <= num3);
		GHINPAFHJAJ.KJKHOEOBEPE(HDPPKDECIMM > num3);
		BPANIINPJPH.GetComponent<Text>().IADCEMBKBHK(HOMJKCMHFCE.OEFJKLGKDEC(flag ? 270112 : 803231));
		GMJGMENDLDL.KJKHOEOBEPE(flag && HDPPKDECIMM <= num3);
		if (HDPPKDECIMM != 0)
		{
			if (num3 == HDPPKDECIMM)
			{
				BDJOMMGIGCD(num3, flag);
			}
			else
			{
				MCNOBENGLFK(num3);
			}
		}
		if (JODCFMGCAGO)
		{
			JDECEFHHCJM.GetComponentInParent<Animator>().enabled = true;
			JDECEFHHCJM.GetComponentInParent<Animator>().NPLHKJDDACM("New Trigger");
		}
		int num4 = (JODCFMGCAGO ? 1 : 2);
		for (int num5 = 0; num5 < 3; num5++)
		{
			Transform child = KCNKFOPPCKO.GetChild(num5);
			child.GetComponent<Animator>().Rebind();
			uint num6 = (flag ? pJGPOJDKCLG.CJMOHNKPPKA : (pJGPOJDKCLG.CJMOHNKPPKA - 1));
			child.GetComponent<Animator>().SetInteger("Level", (num5 < num6) ? num4 : 0);
		}
	}

	private void MCNOBENGLFK(uint EBFCNGLDNFM)
	{
		AEAHECODDMK.Clear();
		List<PJGPOJDKCLG> list = LKPKEOCIFAI.IGIKPPKKBLG.GetList();
		list.Sort((PJGPOJDKCLG x, PJGPOJDKCLG y) => x.IHCHOJFOAAJ.CompareTo(y.IHCHOJFOAAJ));
		for (int num = (int)EBFCNGLDNFM; num < HDPPKDECIMM; num++)
		{
			string[] array = list.get_Item(num).KGLGPCKECDN.Split(',');
			for (int num2 = 0; num2 < array.Length; num2++)
			{
				string[] array2 = array[num2].Split(':');
				if (array2.Length == 2)
				{
					uint key = uint.Parse(array2[0]);
					int num3 = int.Parse(array2[1]);
					if (!AEAHECODDMK.ContainsKey(key))
					{
						AEAHECODDMK.Add(key, num3);
					}
					else
					{
						AEAHECODDMK.get_Item(key) += num3;
					}
				}
			}
		}
		foreach (uint key2 in AEAHECODDMK.Keys)
		{
			int iNBEPFFJIJG = AEAHECODDMK.get_Item(key2);
			MJHJCPICCOD mJHJCPICCOD = new MJHJCPICCOD(FAALMOIFKAC.JBJILGPFMHJ());
			OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(key2);
			mJHJCPICCOD.AGBIEHDPONB(dataById, iNBEPFFJIJG, 0L, NNDHIEINDCA: false, DFCNLEAMKFG: false, null, null, LOJFBLFMMMJ: false, GLHLJCMAEEH: false, EKLEMOKFHNL: true, 0L);
		}
	}

	private void NCBGIALCGEK()
	{
		if (Singleton<ELCLECKEIGP>.Instance.DNFFADJKAIF(FIHOBPAGBAF) < HDPPKDECIMM)
		{
			Singleton<ELCLECKEIGP>.Instance.NAJMJPMOIDK((int BPHHALPPCME) =>
			{
				FMJIPDFCBPF = true;
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
			});
		}
	}

	private void BDJOMMGIGCD(uint EBFCNGLDNFM, bool FCAKGGPFHDM)
	{
		AEAHECODDMK.Clear();
		string[] array = LKPKEOCIFAI.IGIKPPKKBLG.GetDataById(EBFCNGLDNFM).KGLGPCKECDN.Split(',');
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split(':');
			if (array2.Length == 2)
			{
				uint key = uint.Parse(array2[0]);
				int num = int.Parse(array2[1]);
				if (!AEAHECODDMK.ContainsKey(key))
				{
					AEAHECODDMK.Add(key, num);
				}
				else
				{
					AEAHECODDMK.get_Item(key) += num;
				}
			}
		}
		foreach (uint key2 in AEAHECODDMK.Keys)
		{
			int iNBEPFFJIJG = AEAHECODDMK.get_Item(key2);
			MJHJCPICCOD mJHJCPICCOD = new MJHJCPICCOD(FAALMOIFKAC.JBJILGPFMHJ());
			OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(key2);
			mJHJCPICCOD.FJMNGEOGJKF(FCAKGGPFHDM);
			mJHJCPICCOD.AGBIEHDPONB(dataById, iNBEPFFJIJG, 0L, NNDHIEINDCA: false, DFCNLEAMKFG: false, null, null, LOJFBLFMMMJ: false, GLHLJCMAEEH: false, EKLEMOKFHNL: true, 0L);
		}
	}

	private void JJANICGPNDD()
	{
		List<uint> list = new List<uint>();
		foreach (BDPBNDNFJPO item in Singleton<ELCLECKEIGP>.Instance.MJIMHLBBDLK())
		{
			if (item != null && item.IGEOKNILOCF && !item.AKDLELACIFF)
			{
				list.Add(item.BJHIGAPDGBP);
			}
		}
		Singleton<ELCLECKEIGP>.Instance.IHNEADICOHA(list, (int BPHHALPPCME) =>
		{
			NMDJNKFHGIF = true;
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
		});
	}

	private void KFPHNKPNIPP(LoopGridViewItem BPNAMLNEDMJ)
	{
		NEAKMLHBILK iMBDBDFDNLH = new NEAKMLHBILK(BPNAMLNEDMJ.HEBBAPGFALO);
		BPNAMLNEDMJ.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	private void PLPAJEHLGFB(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		if (JFDBEBMJNEE >= 0 && JFDBEBMJNEE < BBCDGMDFDPI.Count && OIAPNLFMIFI.DMLAAAJAFLL is NEAKMLHBILK nEAKMLHBILK)
		{
			BDPBNDNFJPO bDPBNDNFJPO = BBCDGMDFDPI.get_Item(JFDBEBMJNEE);
			if (bDPBNDNFJPO != null)
			{
				nEAKMLHBILK.JFMDOEFBFGM(bDPBNDNFJPO, BBEMGBHFJIJ);
			}
		}
	}

	private void OMFLBACCBKL()
	{
		CMKMNMPAKDE.FNDPOPNPFMI = KFPHNKPNIPP;
		CMKMNMPAKDE.PLPAJEHLGFB = PLPAJEHLGFB;
		CMKMNMPAKDE.FHFAPLPACHG(BBCDGMDFDPI.Count);
		CMKMNMPAKDE.OOBMAFNFHCM();
	}

	private void CEEBPHEDLCH()
	{
		BBCDGMDFDPI.Clear();
		GJJAJOADEGG = 0u;
		List<GPLIILIHENO> list = Singleton<ELCLECKEIGP>.Instance.PBINNNDAOBG();
		foreach (GPLIILIHENO item2 in list)
		{
			BDPBNDNFJPO item = Singleton<ELCLECKEIGP>.Instance.EAHHNGOFJMB(item2.HFECNFHCGGM);
			BBCDGMDFDPI.Add(item);
		}
		LPDHBAPDFOL = list.Count;
		BBCDGMDFDPI = ((IEnumerable<BDPBNDNFJPO>)BBCDGMDFDPI).OrderByDescending((Func<BDPBNDNFJPO, bool>)((BDPBNDNFJPO x) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xF5*/;
		})).ThenBy((BDPBNDNFJPO x) => x.AKDLELACIFF).ToList();
		DLEJIKOHFBO = 0u;
		foreach (BDPBNDNFJPO item3 in BBCDGMDFDPI)
		{
			BDPBNDNFJPO bDPBNDNFJPO = Singleton<ELCLECKEIGP>.Instance.EAHHNGOFJMB(item3.BJHIGAPDGBP);
			if (bDPBNDNFJPO != null && bDPBNDNFJPO.IGEOKNILOCF)
			{
				GJJAJOADEGG++;
				if (!bDPBNDNFJPO.AKDLELACIFF)
				{
					DLEJIKOHFBO++;
				}
			}
		}
		LLOIFGBLEKF.transform.parent.KJKHOEOBEPE(DLEJIKOHFBO != 0);
	}

	[CompilerGenerated]
	private void EEMHBFABFII(int BPHHALPPCME)
	{
		NMDJNKFHGIF = true;
		Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		BJLAHEPHPHD();
		CEEBPHEDLCH();
		OMFLBACCBKL();
		GKBFEECGCKB();
		DOJGOOKIHJL();
	}

	private void DOJGOOKIHJL()
	{
		GHINPAFHJAJ.ABKMCKCGHPF(NCBGIALCGEK);
		LLOIFGBLEKF.ABKMCKCGHPF(JJANICGPNDD);
		GDAFPBPJKPG.ABKMCKCGHPF(OBBAHOMKLNP);
		MDOKDHOMPNJ.ABKMCKCGHPF(OBBAHOMKLNP);
		KOLLBCBJPCF.FIEKLPCOAKP(KeyCode.Escape, GDAFPBPJKPG);
	}

	protected override void FALCDMCOLAO()
	{
		//IL_0004: Invalid comparison between Unknown and Obj
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((object)/*Error near IL_0009: Stack underflow*/ == ((object[])/*Error near IL_0004: Stack underflow*/)[(short)/*Error near IL_0003: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0009: Unknown opcode: 0x77*/;
	}

	protected override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		if (NMDJNKFHGIF)
		{
			CEEBPHEDLCH();
			OMFLBACCBKL();
		}
		if (FMJIPDFCBPF)
		{
			GKBFEECGCKB(JODCFMGCAGO: true);
		}
		FMJIPDFCBPF = false;
		NMDJNKFHGIF = false;
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		if (NMDJNKFHGIF)
		{
			CEEBPHEDLCH();
			OMFLBACCBKL();
		}
		if (FMJIPDFCBPF)
		{
			GKBFEECGCKB(JODCFMGCAGO: true);
		}
		FMJIPDFCBPF = false;
		NMDJNKFHGIF = false;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		PDBODOOLDOD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextName");
		KCNKFOPPCKO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpLvList");
		ONJJNCHAKPB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ComLv");
		AFEPPIHOHLD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ProgressNum");
		JDECEFHHCJM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_RoundBar");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		CMKMNMPAKDE = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpList");
		LLOIFGBLEKF = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_OneKeyReward");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		BPANIINPJPH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Unfinish");
		GMJGMENDLDL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Finished");
		GHINPAFHJAJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnReward");
	}

	[CompilerGenerated]
	private void KJJMGCNMHPP(int BPHHALPPCME)
	{
		Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
		NMDJNKFHGIF = true;
	}
}
