using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using Lobby.World;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MPDLFPGFOAD : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class DIJLNFPIGJF
	{
		public bool AKPFCNPJKGC;

		public uint DHEJJEENMJE;

		public string PMFEDLOOJMK;

		public string OCLJNEHJJDN;

		public bool KDABNBHDDPG;

		public List<uint> PNOFHCOEBPP = new List<uint>();

		public JPHJIMGGMGB BFNMHCFDELN;
	}

	private enum FDDINDGNJCF
	{
		lobby_buff_scale = 1,
		lobby_buff_setpos,
		lobby_buff_pawn
	}

	[CompilerGenerated]
	private sealed class OIHDPMIPPGH
	{
		public uint triggerCookBookClientBuff;

		public JPHJIMGGMGB state;

		public Action applyBuff;

		public OIHDPMIPPGH()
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

		internal void LFBFNMKELEC()
		{
			EEEBBFDJBNA(triggerCookBookClientBuff, state);
		}

		internal void PAOLJGOBFON(GameObject _)
		{
			applyBuff();
		}
	}

	private DIJLNFPIGJF PMPAIBDPJIO;

	private static readonly int OFCHBADIANN = Animator.StringToHash("Switch");

	private bool CEKAFPAFLKP;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Image GCLAMIDCKEG;

	private Text JLANDIPLNBF;

	private Button GDAFPBPJKPG;

	private Button AHPKDCHMMLK;

	private Button GLPJIOOPPGJ;

	private Animator KNLOEPNJDIK;

	private RectTransform HLBFMOLGPPI;

	private RectTransform CDDDFKOOMGE;

	private RectTransform FBOPOBDDDHJ;

	private RectTransform KICLGNJCMOB;

	private Text BDHBGDDCHKH;

	private Text LCBGIMMHNLP;

	private RectTransform OKDDFIBONLK;

	private RectTransform JBDCCGEPBKD;

	private RectTransform DMJCCIDEPAN;

	private Text PNDCIAEAIHM;

	private Text MDPHBEDHNFI;

	private Button LJGMIJIELDI;

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		BLNADMDHGNK();
		Singleton<MessageSystemEx>.Instance.SendMessage(41309u, null);
	}

	private void PONLJIFKDGP()
	{
		if (CEKAFPAFLKP)
		{
			return;
		}
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(40038, OJMOIPJBCCA: false, CIMKLHIOGBO: true);
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.2f, (object delay) =>
		{
			Singleton<ELCLECKEIGP>.Instance.EIIHFHAJMCL((int o) =>
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(40038);
			});
		});
	}

	private void CCDCIHJABAO()
	{
		NLDOADIGHNG();
		AGHCPJJAOJM dataById = LKPKEOCIFAI.CCIAMLCDBAA.GetDataById(417L);
		if (dataById != null)
		{
			IOKLAPKIICI.PJGMCHGLMAD(dataById);
		}
	}

	public MPDLFPGFOAD(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
	{
		//IL_000e: Invalid comparison between I4 and F8
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (3.0 > -4.181862972870792E-162)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0012: Stack underflow*/ != /*Error near IL_0012: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		switch ((int)/*Error near IL_0018: Stack underflow*/)
		{
		default:
			/*Error: End of method reached without returning.*/;
		}
	}

	[CompilerGenerated]
	private void IGOEOLIKMOG(object BPHHALPPCME)
	{
		CEKAFPAFLKP = false;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		JLANDIPLNBF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Info");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		AHPKDCHMMLK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnConfirm");
		GLPJIOOPPGJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnGoto");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		HLBFMOLGPPI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TextStatus1");
		CDDDFKOOMGE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TextStatus2");
		FBOPOBDDDHJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TextStatus3");
		KICLGNJCMOB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpSide");
		BDHBGDDCHKH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NameGarnish");
		LCBGIMMHNLP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_InfoSide");
		OKDDFIBONLK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpNew");
		JBDCCGEPBKD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TextExpUp");
		DMJCCIDEPAN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTip");
		PNDCIAEAIHM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Tip");
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		LJGMIJIELDI = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnGo");
	}

	private static void EEEBBFDJBNA(uint IBNOJEFNPJJ, JPHJIMGGMGB DCNCKLOKFJM)
	{
		GHBJPMNBCGM dataById = LKPKEOCIFAI.KCEKNANFPAO.GetDataById(IBNOJEFNPJJ, ignoreEmpty: true);
		if (dataById == null)
		{
			return;
		}
		int num = int.Parse(dataById.LCNPMFILNFG);
		int key = ((DCNCKLOKFJM == JPHJIMGGMGB.Good) ? 5 : 4);
		switch (num)
		{
		case 1:
		{
			if (dataById.FLEGGKIPABO.TryGetValue((uint)key, out var value3))
			{
				string[] array3 = value3.Split('|');
				if (array3.Length == 3)
				{
					MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.HIDHKDILFKE(uint.Parse(array3[0]), uint.Parse(array3[1]), uint.Parse(array3[2]));
				}
			}
			break;
		}
		case 2:
		{
			if (dataById.FLEGGKIPABO.TryGetValue((uint)key, out var value2))
			{
				string[] array2 = value2.Split('|');
				if (array2.Length == 1)
				{
					MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.CBAJALFPDOL(uint.Parse(array2[0]), 0u);
				}
			}
			break;
		}
		case 3:
		{
			if (dataById.FLEGGKIPABO.TryGetValue((uint)key, out var value))
			{
				string[] array = value.Split('|');
				if (array.Length == 2)
				{
					MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.LJOPMMPDHCO(uint.Parse(array[0]), uint.Parse(array[1]));
				}
			}
			break;
		}
		}
	}

	private void EBFFBAHHIDO(uint JDIOPLGDMBD)
	{
		if (PMPAIBDPJIO.AKPFCNPJKGC)
		{
			BDHBGDDCHKH.text = HOMJKCMHFCE.OEFJKLGKDEC(803258);
		}
		else
		{
			int num = (int)NJLJGIPKOMP.EFLDOLLGCDG();
			int num2 = ((num == 0) ? 7 : num);
			AINEJLDIPDC dataById = LKPKEOCIFAI.GIMIEPCGHED.GetDataById(num2);
			string text = dataById.GEKCIAINONG.EFBNCCHMFCE;
			if (PMPAIBDPJIO.BFNMHCFDELN == JPHJIMGGMGB.Good)
			{
				text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(800779), dataById.GEKCIAINONG.EFBNCCHMFCE);
			}
			BDHBGDDCHKH.text = text;
		}
		AMOLJFDNBBA dataById2 = LKPKEOCIFAI.NFIPDEKIKMN.GetDataById(JDIOPLGDMBD);
		if (dataById2 != null)
		{
			LCBGIMMHNLP.text = dataById2.JNKJGPLPKNN.EFBNCCHMFCE;
		}
	}

	[CompilerGenerated]
	private void NNKEEHOPKHC(object BPHHALPPCME)
	{
		KNLOEPNJDIK.Rebind();
		KNLOEPNJDIK.SetInteger(OFCHBADIANN, (int)PMPAIBDPJIO.BFNMHCFDELN);
	}

	private void BLNADMDHGNK()
	{
		CEKAFPAFLKP = true;
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f, (object BPHHALPPCME) =>
		{
			CEKAFPAFLKP = false;
		});
		PMPAIBDPJIO = (DIJLNFPIGJF)MMCIMBBDCPD.CEGOMBCLFEM;
		AHPKDCHMMLK.ABKMCKCGHPF(NLDOADIGHNG);
		GLPJIOOPPGJ.ABKMCKCGHPF(NDDLOGLJINA);
		LJGMIJIELDI.ABKMCKCGHPF(CCDCIHJABAO);
		if (PMPAIBDPJIO.PNOFHCOEBPP.Count > 0)
		{
			MHBBMCKFMBP(PMPAIBDPJIO.PNOFHCOEBPP.get_Item(0));
		}
		if (PMPAIBDPJIO.PNOFHCOEBPP.Count > 1)
		{
			EBFFBAHHIDO(PMPAIBDPJIO.PNOFHCOEBPP.get_Item(1));
		}
		OKDDFIBONLK.KJKHOEOBEPE(PMPAIBDPJIO.KDABNBHDDPG);
		JBDCCGEPBKD.KJKHOEOBEPE(PMPAIBDPJIO.AKPFCNPJKGC);
		HLBFMOLGPPI.KJKHOEOBEPE(PMPAIBDPJIO.BFNMHCFDELN == JPHJIMGGMGB.Good);
		CDDDFKOOMGE.KJKHOEOBEPE(PMPAIBDPJIO.BFNMHCFDELN == JPHJIMGGMGB.Normal);
		FBOPOBDDDHJ.KJKHOEOBEPE(PMPAIBDPJIO.BFNMHCFDELN == JPHJIMGGMGB.Bad);
		MDPHBEDHNFI.text = HOMJKCMHFCE.OEFJKLGKDEC(803221);
		if (PMPAIBDPJIO.AKPFCNPJKGC)
		{
			GPLIILIHENO dataById = LKPKEOCIFAI.JLIIKACHLGF.GetDataById(PMPAIBDPJIO.DHEJJEENMJE);
			if (dataById != null)
			{
				PNDCIAEAIHM.transform.parent.KJKHOEOBEPE(PMPAIBDPJIO.AKPFCNPJKGC && dataById.CGPBKDAGEHO > 2);
				if (PMPAIBDPJIO.AKPFCNPJKGC && dataById.CGPBKDAGEHO > 2)
				{
					MDPHBEDHNFI.text = HOMJKCMHFCE.OEFJKLGKDEC(803222);
				}
				float num = Mathf.Ceil((float)(NJLJGIPKOMP.MLKPLLMDONJ() + 18000 - DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD()) / 3600f) % 24f;
				PNDCIAEAIHM.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(803227, (num == 0f) ? 24f : num));
			}
			JLANDIPLNBF.KJKHOEOBEPE(PMPAIBDPJIO.BFNMHCFDELN != JPHJIMGGMGB.Bad);
			GLPJIOOPPGJ.GetComponent<LuaBindingNew>().GMBACJEEACH<Text>("mText_Name").IADCEMBKBHK(HOMJKCMHFCE.OEFJKLGKDEC((PMPAIBDPJIO.BFNMHCFDELN == JPHJIMGGMGB.Bad) ? 803226 : 800719));
			if (PMPAIBDPJIO.BFNMHCFDELN == JPHJIMGGMGB.Bad)
			{
				GLPJIOOPPGJ.ABKMCKCGHPF(PONLJIFKDGP);
			}
			else
			{
				GLPJIOOPPGJ.ABKMCKCGHPF(NDDLOGLJINA);
			}
			GCLAMIDCKEG.NOKAKOLECDM(APCFNMEIDEM.NKNPPPJIJLH(PMPAIBDPJIO.DHEJJEENMJE));
		}
		else
		{
			PNDCIAEAIHM.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
			GCLAMIDCKEG.NOKAKOLECDM(APCFNMEIDEM.FMDKIMCMDMB(string.Format(MMINMKOMMIA.LLNEIHGAKDG, PMPAIBDPJIO.OCLJNEHJJDN)));
		}
		KICLGNJCMOB.KJKHOEOBEPE(PMPAIBDPJIO.PNOFHCOEBPP.Count > 1);
	}

	private void MHBBMCKFMBP(uint JDIOPLGDMBD)
	{
		DCLHIBHKHKB.text = PMPAIBDPJIO.PMFEDLOOJMK;
		if (PMPAIBDPJIO.AKPFCNPJKGC)
		{
			bool flag = PMPAIBDPJIO.BFNMHCFDELN == JPHJIMGGMGB.Bad;
			if (!flag)
			{
				int jJDBINEHHEK = ((PMPAIBDPJIO.BFNMHCFDELN == JPHJIMGGMGB.Good) ? 5 : 4);
				JLANDIPLNBF.text = BDPBNDNFJPO.PNFPMEIBKDM(PMPAIBDPJIO.DHEJJEENMJE, (uint)jJDBINEHHEK);
			}
			JLANDIPLNBF.KJKHOEOBEPE(!flag);
		}
		else
		{
			JLANDIPLNBF.KJKHOEOBEPE(JLDANEKNAAH: true);
			AMOLJFDNBBA dataById = LKPKEOCIFAI.NFIPDEKIKMN.GetDataById(JDIOPLGDMBD);
			if (dataById != null)
			{
				JLANDIPLNBF.text = dataById.JNKJGPLPKNN.EFBNCCHMFCE;
			}
		}
	}

	private void NDDLOGLJINA()
	{
		if (CEKAFPAFLKP)
		{
			return;
		}
		if (LKPKEOCIFAI.CCIAMLCDBAA.GetDataById(604L).CEOKEPGOGPE)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CEIHKPENCBM(() =>
			{
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.BKEIGEDHOGF(() =>
				{
					_ = 5;
					/*Error near IL_0001: Unknown opcode: 0xED*/;
				});
				Singleton<FBMILMFLJFI>.Instance.CPJMIPAOJBJ();
			}, NLDOADIGHNG);
		}
		else
		{
			NLDOADIGHNG();
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIBattleIndexPanel);
		}
	}

	private void NLDOADIGHNG()
	{
		if (!CEKAFPAFLKP)
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(40038, OJMOIPJBCCA: false, CIMKLHIOGBO: true);
		}
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(2, (object BPHHALPPCME) =>
		{
			KNLOEPNJDIK.Rebind();
			KNLOEPNJDIK.SetInteger(OFCHBADIANN, (int)PMPAIBDPJIO.BFNMHCFDELN);
		});
	}

	protected override void FALCDMCOLAO()
	{
		OIHDPMIPPGH CS_0024_003C_003E8__locals8 = new OIHDPMIPPGH();
		base.FALCDMCOLAO();
		CS_0024_003C_003E8__locals8.triggerCookBookClientBuff = Singleton<ELCLECKEIGP>.Instance.CEMLKAOOPJK();
		if (CS_0024_003C_003E8__locals8.triggerCookBookClientBuff == 0)
		{
			return;
		}
		CS_0024_003C_003E8__locals8.state = PMPAIBDPJIO.BFNMHCFDELN;
		CS_0024_003C_003E8__locals8.applyBuff = () =>
		{
			EEEBBFDJBNA(CS_0024_003C_003E8__locals8.triggerCookBookClientBuff, CS_0024_003C_003E8__locals8.state);
		};
		MMINMKOMMIA mMINMKOMMIA = Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<MMINMKOMMIA>(LODPNJFOIBN.UILobbyCookBuffPanel);
		if (mMINMKOMMIA != null)
		{
			mMINMKOMMIA.FDMNNAFDCPI(CS_0024_003C_003E8__locals8.applyBuff);
			return;
		}
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.MMPMNJPNLMI(PBGNLEHEPMN: false, (GameObject _) =>
		{
			CS_0024_003C_003E8__locals8.applyBuff();
		});
	}
}
