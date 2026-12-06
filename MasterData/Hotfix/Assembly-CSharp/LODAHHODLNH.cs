using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Lobby.World;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LODAHHODLNH : LJHCHBPDCDA
{
	private bool PHGIIFJJFJM;

	private Animator JIMFNPGLHAG;

	private List<FCGBDLCMLLA> BMJDBLLOBBH = new List<FCGBDLCMLLA>();

	private OAPCJLJDEDA DJHKKGJEIEF;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform ABDALNLHEPI;

	private RectTransform HFGHFMJGDEH;

	private Text BALPIFAECBK;

	private Text LJEBMNKIGFO;

	private Image MDGFKGOBLJN;

	private Text DCLHIBHKHKB;

	private SmoothMask FDFENBKFLKN;

	private Text PGNJGOFEKHH;

	private Text CACFOENHGOB;

	private Text GELHFCNDIFB;

	private Text EJFCPAKPBOJ;

	private Text GKPDFPNGGBO;

	private Text OCPFKPEGGAB;

	private Text PIOFNPFNDPN;

	private Text BJCLPGBEALG;

	private Image JFMLFPMPHJA;

	private GFButton PJFAAMDLFDF;

	private RectTransform NKHCJBHJJLJ;

	private RectTransform HHICFCCOPOF;

	private RectTransform MDJMMBLOMJP;

	private RectTransform AOMNPCEGHNM;

	private Button MPKOHBAKKFK;

	private Button EJKDLIMANHO;

	private ScrollListChild APDELJLGFOP;

	private RectTransform ODDJIOCKPGJ;

	private Button AOGEFGNKFOH;

	private GFButton HLCBIIONAIA;

	private void PIMIFLKFIKJ()
	{
		EJKDLIMANHO.KJKHOEOBEPE(PHGIIFJJFJM);
		JIMFNPGLHAG.ResetTrigger("FadeIn");
		JIMFNPGLHAG.ResetTrigger("FadeOut");
		if (PHGIIFJJFJM)
		{
			NKHCJBHJJLJ.KJKHOEOBEPE(JLDANEKNAAH: true);
			BJDIAEPAPMC bJDIAEPAPMC = Singleton<ELCLECKEIGP>.Instance.MDKMJFGKKPK;
			List<HHLEDEFBCLL> list = LKPKEOCIFAI.MMJDJILAKCO.GetList();
			for (int i = 0; i < list.Count; i++)
			{
				FCGBDLCMLLA fCGBDLCMLLA;
				if (i < BMJDBLLOBBH.Count)
				{
					fCGBDLCMLLA = BMJDBLLOBBH.get_Item(i);
				}
				else
				{
					fCGBDLCMLLA = new FCGBDLCMLLA(APDELJLGFOP.GHHMGPGKEBD());
					BMJDBLLOBBH.Add(fCGBDLCMLLA);
				}
				fCGBDLCMLLA.PKBKGFGNFBL(list.get_Item(i), bJDIAEPAPMC.JENMMJFKBCO);
			}
		}
		JIMFNPGLHAG.SetTrigger(PHGIIFJJFJM ? "FadeIn" : "FadeOut");
	}

	public LODAHHODLNH(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(MPKOHBAKKFK).onClick = EPPDILBOIKJ;
		MHCKECCEIAH.DCCGIKDBLPO(AOGEFGNKFOH).onClick = MCDKFAMMIPA;
		MHCKECCEIAH.DCCGIKDBLPO(PJFAAMDLFDF).onClick = JGGIOIKJCMA;
		MHCKECCEIAH.DCCGIKDBLPO(EJKDLIMANHO).onClick = KNIFKILHPGA;
		MHCKECCEIAH.DCCGIKDBLPO(HLCBIIONAIA).onClick = JCKCKKJFFMO;
		JIMFNPGLHAG = NKHCJBHJJLJ.GetComponent<Animator>();
		PIMIFLKFIKJ();
	}

	public bool LHPABCIBBJJ()
	{
		return true;
	}

	public void IPPHGLHMOEI()
	{
		DJHKKGJEIEF = Singleton<ELCLECKEIGP>.Instance.KBIMHCOBFIF();
		if (DJHKKGJEIEF == OAPCJLJDEDA.None)
		{
			ABDALNLHEPI.KJKHOEOBEPE(JLDANEKNAAH: true);
			HFGHFMJGDEH.KJKHOEOBEPE(JLDANEKNAAH: false);
			return;
		}
		ABDALNLHEPI.KJKHOEOBEPE(JLDANEKNAAH: false);
		HFGHFMJGDEH.KJKHOEOBEPE(JLDANEKNAAH: true);
		BJDIAEPAPMC bJDIAEPAPMC = Singleton<ELCLECKEIGP>.Instance.MDKMJFGKKPK;
		HKJDEHHCHOI dataById = LKPKEOCIFAI.CHGHFLBEGFC.GetDataById(bJDIAEPAPMC.KDLGOFFHGDH);
		if (dataById == null)
		{
			return;
		}
		LJEBMNKIGFO.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(803165), LKPKEOCIFAI.AJNEACNDGFF.HOMMKGDJJHJ);
		MDGFKGOBLJN.sprite = APCFNMEIDEM.NKNPPPJIJLH(dataById.HJANMMINPGN);
		DCLHIBHKHKB.text = dataById.LMDPEIHKDEB.EFBNCCHMFCE;
		List<uint> list = new List<uint>();
		foreach (GMABEGALFID item in LKPKEOCIFAI.CJIHFKBNOPN.GetList())
		{
			list.Add(item.LPPGMCFOACF[1]);
		}
		PGNJGOFEKHH.text = list.get_Item(0).ToString();
		CACFOENHGOB.text = list.get_Item(1).ToString();
		GELHFCNDIFB.text = list.get_Item(2).ToString();
		EJFCPAKPBOJ.text = list.get_Item(3).ToString();
		GKPDFPNGGBO.text = list.get_Item(4).ToString();
		OCPFKPEGGAB.text = list.get_Item(5).ToString();
		float num = (float)bJDIAEPAPMC.LDGIGHCJCIM / (float)LKPKEOCIFAI.AJNEACNDGFF.HOMMKGDJJHJ;
		num = num * 0.944f + 0.028f;
		if (num >= 0.972f)
		{
			num = 1f;
		}
		FDFENBKFLKN.FillAmount = num;
		BALPIFAECBK.text = $"<color=#a9d54f>{bJDIAEPAPMC.LDGIGHCJCIM}</color>/{LKPKEOCIFAI.AJNEACNDGFF.HOMMKGDJJHJ}";
		PIOFNPFNDPN.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(803158), bJDIAEPAPMC.JIPCCPADALL);
		if (DJHKKGJEIEF == OAPCJLJDEDA.Growing || DJHKKGJEIEF == OAPCJLJDEDA.Withered)
		{
			GMABEGALFID gMABEGALFID = Singleton<ELCLECKEIGP>.Instance.CKOBNMAMLOK();
			BJCLPGBEALG.text = gMABEGALFID.LOFOELMBDBM.EFBNCCHMFCE;
		}
		else if (DJHKKGJEIEF == OAPCJLJDEDA.Mature)
		{
			BJCLPGBEALG.text = HOMJKCMHFCE.OEFJKLGKDEC(803159);
		}
		else if (DJHKKGJEIEF == OAPCJLJDEDA.Dead)
		{
			BJCLPGBEALG.text = HOMJKCMHFCE.OEFJKLGKDEC(803160);
		}
		HHICFCCOPOF.KJKHOEOBEPE(DJHKKGJEIEF == OAPCJLJDEDA.Dead);
		MDJMMBLOMJP.KJKHOEOBEPE(DJHKKGJEIEF == OAPCJLJDEDA.Mature);
		AOMNPCEGHNM.KJKHOEOBEPE(DJHKKGJEIEF == OAPCJLJDEDA.Growing && !bJDIAEPAPMC.PKCIPKKJBOH);
		ODDJIOCKPGJ.KJKHOEOBEPE(DJHKKGJEIEF == OAPCJLJDEDA.Growing || DJHKKGJEIEF == OAPCJLJDEDA.Withered);
		JFMLFPMPHJA.sprite = BNBIEELLEML.LDKCPAPPAEM(bJDIAEPAPMC.JENMMJFKBCO);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private unsafe void JCKCKKJFFMO(GameObject PJIBLJBPEAO)
	{
		//IL_0002: Invalid comparison between Unknown and Obj
		//IL_0033: Invalid comparison between Unknown and I4
		object obj = Unsafe.Read<object>((void*)3);
		if (Unsafe.As<_003F, UIntPtr>(ref /*Error near IL_0004: Stack underflow*/) > Unsafe.As<object, UIntPtr>(ref obj))
		{
			if ((int)/*Error near IL_0009: Stack underflow*/ == 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000e: Stack underflow*/ < /*Error near IL_000e: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0010: Stack underflow*/ < /*Error near IL_0010: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0012: Stack underflow*/ < /*Error near IL_0012: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0014: Stack underflow*/ >= /*Error near IL_0014: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0016: Stack underflow*/ != /*Error near IL_0016: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			*(_003F*)(nint)/*Error near IL_0017: Stack underflow*/ = /*Error near IL_0017: Stack underflow*/;
			if (/*Error near IL_0019: Stack underflow*/ >= /*Error near IL_0019: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_001b: Stack underflow*/ >= /*Error near IL_001b: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_001d: Stack underflow*/ < /*Error near IL_001d: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0022: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0027: Stack underflow*/ == /*Error near IL_0027: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0029: Stack underflow*/ <= /*Error near IL_0029: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0035: Stack underflow*/ >= 808567646)
			{
				/*Error: Invalid branch target*/;
			}
		}
		/*Error near IL_0035: Invalid branch target*/;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		ABDALNLHEPI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Empty");
		HFGHFMJGDEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Content");
		BALPIFAECBK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Des");
		LJEBMNKIGFO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Value");
		MDGFKGOBLJN = EBPOFLJGDIC.GMBACJEEACH<Image>("mImage_Reward");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		FDFENBKFLKN = EBPOFLJGDIC.GMBACJEEACH<SmoothMask>("mSlider_Bar");
		PGNJGOFEKHH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num1");
		CACFOENHGOB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num2");
		GELHFCNDIFB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num3");
		EJFCPAKPBOJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num4");
		GKPDFPNGGBO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num5");
		OCPFKPEGGAB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num6");
		PIOFNPFNDPN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Days");
		BJCLPGBEALG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_State");
		JFMLFPMPHJA = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Emoji");
		PJFAAMDLFDF = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Speed");
		NKHCJBHJJLJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PopupSpeed");
		HHICFCCOPOF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Dead");
		MDJMMBLOMJP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Receive");
		AOMNPCEGHNM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Unwatered");
		MPKOHBAKKFK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Go");
		EJKDLIMANHO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_ClosePopup");
		APDELJLGFOP = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_List");
		ODDJIOCKPGJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpSpeed");
		AOGEFGNKFOH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GoPlanting");
		HLCBIIONAIA = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_RewardPreview");
	}

	private void EPPDILBOIKJ(GameObject PJIBLJBPEAO)
	{
		if (CPCHHGOFGPK.NADKMOPHAHO())
		{
			return;
		}
		CPCHHGOFGPK.HLOBHDPCLOL();
		uint curSelFlowerRoomId = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curSelFlowerRoomId;
		uint num = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH;
		if (curSelFlowerRoomId == num)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyFlowerPlantingManagePanel);
			return;
		}
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.NGNMKJHNLLJ(curSelFlowerRoomId, FHLHNHNONFG: true, () =>
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyFlowerPlantingManagePanel);
		});
	}

	public void MHEEICBDOEE()
	{
	}

	private void JGGIOIKJCMA(GameObject PJIBLJBPEAO)
	{
		PHGIIFJJFJM = true;
		PIMIFLKFIKJ();
	}

	private void MCDKFAMMIPA(GameObject PJIBLJBPEAO)
	{
		if (CPCHHGOFGPK.NADKMOPHAHO())
		{
			return;
		}
		CPCHHGOFGPK.HLOBHDPCLOL();
		uint curSelFlowerRoomId = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curSelFlowerRoomId;
		uint num = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH;
		if (curSelFlowerRoomId == num)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyFlowerPlantingPanel);
			return;
		}
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.NGNMKJHNLLJ(curSelFlowerRoomId, FHLHNHNONFG: true, () =>
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyFlowerPlantingPanel);
		});
	}

	private void KNIFKILHPGA(GameObject PJIBLJBPEAO)
	{
		PHGIIFJJFJM = false;
		PIMIFLKFIKJ();
	}
}
