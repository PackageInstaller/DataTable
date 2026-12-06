using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GFGIMJECEHA : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class AJNPEOJDOHM
	{
		public CLHFHGJABNF JJPPPIOLJIN;

		public AJNPEOJDOHM()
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

	[CompilerGenerated]
	private sealed class EHAEAMFPMCE
	{
		public uint controlRoomLevel;

		public GFGIMJECEHA _003C_003E4__this;

		public EHAEAMFPMCE()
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

		internal void IHGLEKFHGIE(int no)
		{
			if (no == -1000001)
			{
				_003C_003E4__this.DLODMMBEMDK(NGADOECMJMP: true);
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIControlRoomLvInfoDialog);
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIControlRoomLvSettlementPanel, controlRoomLevel);
			}
			else
			{
				_003C_003E4__this.DLODMMBEMDK(NGADOECMJMP: true);
			}
		}
	}

	private int JDFKIAJKFMN;

	private List<AGOFPLGPKPD> FPMAMMPFBMA;

	private AGOFPLGPKPD AFCKJJDCLMN;

	private int AKIAOKHAPHL;

	private LBBAOMDHLJA JCMOKLHBGEH;

	private List<DOJMNCEFIOO> OCGAEIILJKI;

	private List<LBBAOMDHLJA> DGIMIHCPIMP;

	private List<JKOHMKFLPDG> NLPJLCIDNHF;

	private List<LBBAOMDHLJA> IFFOJAOJKKD;

	private KIFDANJGOBA AOODNNHBBEH;

	private OIJFLKHENML JGPHHHLKGFI;

	private bool IHPAJNMOLDD;

	private LuaBindingNew EBPOFLJGDIC;

	private Text BOJBMFKGDHI;

	private Text GLLBONAPAIB;

	private Text OILDEEEJKKC;

	private Text ALECGJNLLNK;

	private Button GDAFPBPJKPG;

	private Button GNPDMNBEOFB;

	private Button MDOKDHOMPNJ;

	private Button NMLEDDFACCG;

	private ScrollListChild ACFMFOBCFFI;

	private ScrollListChild FAALMOIFKAC;

	private Image FDDLDACIDGD;

	private RectTransform BNMPJJOHGOG;

	private Image PFLMIFILLCD;

	private AutoScrollFade DGCBHFJCAIB;

	private TextImgColorList OEHEGHPAJDI;

	private RectTransform ABDALNLHEPI;

	[CompilerGenerated]
	private void MKHODDFOIDN(GameObject PJIBLJBPEAO)
	{
		EHAEAMFPMCE CS_0024_003C_003E8__locals5 = new EHAEAMFPMCE();
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		CS_0024_003C_003E8__locals5.controlRoomLevel = Singleton<MAIACLPCDLN>.Instance.JFGFLKDIIEG.CBLHHMLLKCE;
		if (IHPAJNMOLDD)
		{
			DLODMMBEMDK(NGADOECMJMP: false);
			Singleton<MAIACLPCDLN>.Instance.NPCNLJLACPI((int no) =>
			{
				if (no == -1000001)
				{
					CS_0024_003C_003E8__locals5._003C_003E4__this.DLODMMBEMDK(NGADOECMJMP: true);
					Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIControlRoomLvInfoDialog);
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIControlRoomLvSettlementPanel, CS_0024_003C_003E8__locals5.controlRoomLevel);
				}
				else
				{
					CS_0024_003C_003E8__locals5._003C_003E4__this.DLODMMBEMDK(NGADOECMJMP: true);
				}
			});
		}
		else
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(400073));
		}
	}

	private void GICLCAGJPHP()
	{
		NLPJLCIDNHF = new List<JKOHMKFLPDG>();
		for (int i = 0; i < LKPKEOCIFAI.DPGDEIKJCLB.Count; i++)
		{
			JKOHMKFLPDG item = LKPKEOCIFAI.DPGDEIKJCLB[i];
			NLPJLCIDNHF.Add(item);
		}
		NLPJLCIDNHF = NLPJLCIDNHF.OrderBy((JKOHMKFLPDG o) => o.CJNEODFGAGP).ToList();
		PGHKDDFPCPB();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		BOJBMFKGDHI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_LvBefore");
		GLLBONAPAIB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_LvAfter");
		OILDEEEJKKC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Add");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		GNPDMNBEOFB = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpLevelUpConsume");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		NMLEDDFACCG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnReceive");
		ACFMFOBCFFI = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpTopTab");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		FDDLDACIDGD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Item");
		BNMPJJOHGOG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_AttributeList");
		PFLMIFILLCD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ProgressBarAfter");
		DGCBHFJCAIB = EBPOFLJGDIC.GMBACJEEACH<AutoScrollFade>("mAutoScrollFade_Content");
		OEHEGHPAJDI = EBPOFLJGDIC.GMBACJEEACH<TextImgColorList>("mTextImgColorList_ProgressBarAfter");
		ABDALNLHEPI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Empty");
	}

	public GFGIMJECEHA(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
	{
		//IL_000a: Invalid comparison between I4 and F4
		//IL_000e: Invalid comparison between Unknown and I8
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (7f == 4.1026937E-08f)
		{
			/*Error: Invalid branch target*/;
		}
		if ((long)/*Error near IL_0010: Stack underflow*/ > ((long[])/*Error near IL_000e: Stack underflow*/)[(short)/*Error near IL_000d: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0010: Read out of bounds.*/;
	}

	private void PKBKGFGNFBL()
	{
		if (Singleton<MAIACLPCDLN>.Instance.IDGJGFOCDPD)
		{
			LoggerHelper.Error("mylog:已经满级了");
			return;
		}
		JDFKIAJKFMN = (int)Singleton<MAIACLPCDLN>.Instance.JFGFLKDIIEG.CBLHHMLLKCE;
		BOJBMFKGDHI.text = HOMJKCMHFCE.OEFJKLGKDEC(400055, Singleton<MAIACLPCDLN>.Instance.JFGFLKDIIEG.CBLHHMLLKCE);
		GLLBONAPAIB.text = HOMJKCMHFCE.OEFJKLGKDEC(400055, Singleton<MAIACLPCDLN>.Instance.JFGFLKDIIEG.CBLHHMLLKCE + 1);
		OILDEEEJKKC.text = Singleton<MAIACLPCDLN>.Instance.CIIELBKFMHE;
		PFLMIFILLCD.fillAmount = Singleton<MAIACLPCDLN>.Instance.NLHNOMGDCDH;
		PFLMIFILLCD.color = ((Math.Abs(PFLMIFILLCD.fillAmount - 1f) < 1E-06f) ? OEHEGHPAJDI.ImageColor.get_Item(1) : OEHEGHPAJDI.ImageColor.get_Item(0));
		AOODNNHBBEH = LKPKEOCIFAI.MLHEFHLGCJD.GetDataById(Singleton<MAIACLPCDLN>.Instance.JFGFLKDIIEG.CBLHHMLLKCE + 1);
		uint num = AOODNNHBBEH.OPALIHJECHF.OMLJOLDNBOE[0];
		uint num2 = AOODNNHBBEH.OPALIHJECHF.DNKINNAGKKE[0];
		JGPHHHLKGFI = HOMJKCMHFCE.OMFPOKKFHHO(num);
		FDDLDACIDGD.sprite = APCFNMEIDEM.NKNPPPJIJLH(JGPHHHLKGFI.HJANMMINPGN);
		int num3 = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(num, 0L);
		string text = MHCKECCEIAH.DCGHMCOFJIE(num3);
		string text2 = MHCKECCEIAH.DCGHMCOFJIE((int)num2);
		bool flag = num3 >= num2;
		IHPAJNMOLDD = flag && Singleton<MAIACLPCDLN>.Instance.EMPJOMGHPDH >= Singleton<MAIACLPCDLN>.Instance.JGIEOIGBKGA.GOLBJICPKEE;
		if (!flag)
		{
			ALECGJNLLNK.text = "<color=#FF5E41>" + text + "</color>/" + text2;
		}
		else
		{
			ALECGJNLLNK.text = text + "/" + text2;
		}
	}

	private void KHMPPFEKFOG(uint JJDBINEHHEK)
	{
		JCMOKLHBGEH?.FALCDMCOLAO();
		KIFDANJGOBA dataById = LKPKEOCIFAI.MLHEFHLGCJD.GetDataById(JJDBINEHHEK);
		KIFDANJGOBA dataById2 = LKPKEOCIFAI.MLHEFHLGCJD.GetDataById(JJDBINEHHEK + 1);
		ABDALNLHEPI.KJKHOEOBEPE(DGIMIHCPIMP.Count == 0);
		HNPDKPBBNJF.ABABFFDGNDJ(FAALMOIFKAC.transform, ECACABAAFDJ: false);
		for (int i = 0; i < DGIMIHCPIMP.Count; i++)
		{
			LBBAOMDHLJA lBBAOMDHLJA = DGIMIHCPIMP.get_Item(i);
			int hPIJOGCMPPH = DHCBOKOAOOE.ILBMMLIJCGI(dataById.EFKLPICPEEE, OCGAEIILJKI.get_Item(i).MGAHHAMNLIM);
			int kONABJEOPHJ = DHCBOKOAOOE.ILBMMLIJCGI(dataById2.EFKLPICPEEE, OCGAEIILJKI.get_Item(i).MGAHHAMNLIM);
			lBBAOMDHLJA.AGHHMENBCAK(IDJOLHPECMD: true);
			lBBAOMDHLJA.GPMBLAPNMHN(OCGAEIILJKI.get_Item(i), hPIJOGCMPPH, kONABJEOPHJ);
		}
	}

	private void PGHKDDFPCPB()
	{
		IFFOJAOJKKD = new List<LBBAOMDHLJA>();
		for (int i = 0; i < NLPJLCIDNHF.Count; i++)
		{
			Transform iIHMKDNGOAA = ((i < FAALMOIFKAC.transform.childCount) ? FAALMOIFKAC.transform.GetChild(i) : FAALMOIFKAC.GHHMGPGKEBD());
			LBBAOMDHLJA lBBAOMDHLJA = new LBBAOMDHLJA(iIHMKDNGOAA, BNMPJJOHGOG.gameObject);
			lBBAOMDHLJA.BENMEDLNAMJ(LMPIGMDDNJA);
			IFFOJAOJKKD.Add(lBBAOMDHLJA);
		}
	}

	private void LMPIGMDDNJA(LBBAOMDHLJA OIAPNLFMIFI)
	{
		if (JCMOKLHBGEH != OIAPNLFMIFI)
		{
			JCMOKLHBGEH?.FALCDMCOLAO();
			JCMOKLHBGEH = OIAPNLFMIFI;
		}
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		PKBKGFGNFBL();
		JANJCJEIHJC(0);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		PCPANOLKFGF();
		DFCLAJHAKPH();
		PCPPIAALODP();
		GICLCAGJPHP();
	}

	private void JANJCJEIHJC(int OFIODIIEEBC)
	{
		AKIAOKHAPHL = OFIODIIEEBC;
		AFCKJJDCLMN?.LIFGEAPPCNK(NGADOECMJMP: true);
		AFCKJJDCLMN = FPMAMMPFBMA.get_Item(OFIODIIEEBC);
		AFCKJJDCLMN?.LIFGEAPPCNK(NGADOECMJMP: false);
		switch (OFIODIIEEBC)
		{
		case 0:
			KHMPPFEKFOG((uint)JDFKIAJKFMN);
			break;
		case 1:
			HJINOBKFOBN((uint)JDFKIAJKFMN);
			break;
		}
		EMIDGKKCKEG();
	}

	protected override void FALCDMCOLAO()
	{
		JCMOKLHBGEH?.FALCDMCOLAO();
		AFCKJJDCLMN?.LIFGEAPPCNK(NGADOECMJMP: true);
		base.FALCDMCOLAO();
	}

	protected override void ALOHINJCNFG()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*OpCode not supported: DebugBreak*/;
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)/*Error near IL_0004: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void PCPANOLKFGF()
	{
		ButtonEventTriggerListener.GMBACJEEACH(GDAFPBPJKPG.gameObject).onClick = (GameObject go) =>
		{
			_ = 5;
			/*Error near IL_0001: Unknown opcode: 0xE6*/;
		};
		ButtonEventTriggerListener.GMBACJEEACH(MDOKDHOMPNJ.gameObject).onClick = (GameObject go) =>
		{
			_ = 5;
			/*Error near IL_0001: Unknown opcode: 0xE6*/;
		};
		ButtonEventTriggerListener.GMBACJEEACH(NMLEDDFACCG.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			EHAEAMFPMCE CS_0024_003C_003E8__locals5 = new EHAEAMFPMCE();
			CS_0024_003C_003E8__locals5._003C_003E4__this = this;
			CS_0024_003C_003E8__locals5.controlRoomLevel = Singleton<MAIACLPCDLN>.Instance.JFGFLKDIIEG.CBLHHMLLKCE;
			if (IHPAJNMOLDD)
			{
				DLODMMBEMDK(NGADOECMJMP: false);
				Singleton<MAIACLPCDLN>.Instance.NPCNLJLACPI((int no) =>
				{
					if (no == -1000001)
					{
						CS_0024_003C_003E8__locals5._003C_003E4__this.DLODMMBEMDK(NGADOECMJMP: true);
						Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIControlRoomLvInfoDialog);
						Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIControlRoomLvSettlementPanel, CS_0024_003C_003E8__locals5.controlRoomLevel);
					}
					else
					{
						CS_0024_003C_003E8__locals5._003C_003E4__this.DLODMMBEMDK(NGADOECMJMP: true);
					}
				});
			}
			else
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(400073));
			}
		};
		ButtonEventTriggerListener.GMBACJEEACH(GNPDMNBEOFB.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			NLMJDPDDGON.JLKLAKGIIAK(JGPHHHLKGFI, (int)AOODNNHBBEH.OPALIHJECHF.DNKINNAGKKE[0], BIOLIGKLMKG: true, NHFOLONOJIO: false, 0uL);
		};
	}

	private void PCPPIAALODP()
	{
		OCGAEIILJKI = new List<DOJMNCEFIOO>();
		for (int i = 0; i < LKPKEOCIFAI.GFJAIFMDLKN.Count; i++)
		{
			DOJMNCEFIOO dOJMNCEFIOO = LKPKEOCIFAI.GFJAIFMDLKN[i];
			if (dOJMNCEFIOO.HCNDCOHGKAL != 0)
			{
				OCGAEIILJKI.Add(dOJMNCEFIOO);
			}
		}
		OCGAEIILJKI = OCGAEIILJKI.OrderBy((DOJMNCEFIOO o) => o.HCNDCOHGKAL).ToList();
		LIFLJIOIMNM();
	}

	private void HJINOBKFOBN(uint JJDBINEHHEK)
	{
		JCMOKLHBGEH?.FALCDMCOLAO();
		KIFDANJGOBA dataById = LKPKEOCIFAI.MLHEFHLGCJD.GetDataById(JJDBINEHHEK);
		KIFDANJGOBA dataById2 = LKPKEOCIFAI.MLHEFHLGCJD.GetDataById(JJDBINEHHEK + 1);
		bool flag = false;
		HNPDKPBBNJF.ABABFFDGNDJ(FAALMOIFKAC.transform, ECACABAAFDJ: false);
		for (int i = 0; i < NLPJLCIDNHF.Count; i++)
		{
			LBBAOMDHLJA lBBAOMDHLJA = DGIMIHCPIMP.get_Item(i);
			JKOHMKFLPDG jKOHMKFLPDG = NLPJLCIDNHF.get_Item(i);
			lBBAOMDHLJA.AGHHMENBCAK(IDJOLHPECMD: true);
			string hPIJOGCMPPH = "";
			string kONABJEOPHJ = "";
			bool flag2 = false;
			switch (jKOHMKFLPDG.PAPJDGEPNMB)
			{
			case 1u:
			{
				double num9 = dataById.MCPDEKIHDHG * 100.0;
				double num10 = dataById2.MCPDEKIHDHG * 100.0;
				hPIJOGCMPPH = "+" + num9.ToString("F2") + "%";
				kONABJEOPHJ = "+" + num10.ToString("F2") + "%";
				flag2 = Math.Abs(num9 - num10) < 1.0000000116860974E-07;
				break;
			}
			case 2u:
				hPIJOGCMPPH = "+" + dataById.BJBKKCKJEGE;
				kONABJEOPHJ = "+" + dataById2.BJBKKCKJEGE;
				flag2 = dataById.BJBKKCKJEGE == dataById2.BJBKKCKJEGE;
				break;
			case 3u:
			{
				JJMJDLIJMJC dataById3 = LKPKEOCIFAI.MIAEMMHHKIA.GetDataById(jKOHMKFLPDG.FJOHFBDLKDH);
				uint num5 = Singleton<MAIACLPCDLN>.Instance.EDNKFJONEOC(dataById3, JJDBINEHHEK);
				uint num6 = Singleton<MAIACLPCDLN>.Instance.EDNKFJONEOC(dataById3, JJDBINEHHEK + 1);
				hPIJOGCMPPH = "+" + num5;
				kONABJEOPHJ = "+" + num6;
				flag2 = num5 == num6;
				break;
			}
			case 4u:
			{
				JJMJDLIJMJC dataById3 = LKPKEOCIFAI.MIAEMMHHKIA.GetDataById(jKOHMKFLPDG.FJOHFBDLKDH);
				uint num7 = Singleton<MAIACLPCDLN>.Instance.HNFCGNMKFNL(dataById3, JJDBINEHHEK);
				uint num8 = Singleton<MAIACLPCDLN>.Instance.HNFCGNMKFNL(dataById3, JJDBINEHHEK + 1);
				hPIJOGCMPPH = "+" + num7;
				kONABJEOPHJ = "+" + num8;
				flag2 = num7 == num8;
				break;
			}
			case 5u:
			{
				uint num3 = ((dataById.BPGLKMJMMJL.Count > 0) ? dataById.BPGLKMJMMJL.Values.First() : 0u);
				uint num4 = ((dataById2.BPGLKMJMMJL.Count > 0) ? dataById2.BPGLKMJMMJL.Values.First() : 0u);
				hPIJOGCMPPH = "+" + num3;
				kONABJEOPHJ = "+" + num4;
				flag2 = num3 == num4;
				break;
			}
			case 6u:
			{
				uint num = ((dataById.KOGMLIGIJCJ.Count > 0) ? dataById.KOGMLIGIJCJ.Values.First() : 0u);
				uint num2 = ((dataById2.KOGMLIGIJCJ.Count > 0) ? dataById2.KOGMLIGIJCJ.Values.First() : 0u);
				hPIJOGCMPPH = "+" + num;
				kONABJEOPHJ = "+" + num2;
				flag2 = num == num2;
				break;
			}
			}
			Sprite iFECOKPIPNB = APCFNMEIDEM.LJKFCBPIPDA(jKOHMKFLPDG.HJANMMINPGN);
			lBBAOMDHLJA.KMAJBCADAHD(iFECOKPIPNB, jKOHMKFLPDG.LOFOELMBDBM.EFBNCCHMFCE, hPIJOGCMPPH, kONABJEOPHJ, jKOHMKFLPDG.HGJEHAGCKCE.EFBNCCHMFCE, !flag2);
			flag |= !flag2;
		}
		ABDALNLHEPI.KJKHOEOBEPE(NLPJLCIDNHF.Count == 0 || !flag);
	}

	private void EMIDGKKCKEG()
	{
		if (DGCBHFJCAIB.gameObject.activeInHierarchy)
		{
			DGCBHFJCAIB.KJKHOEOBEPE(JLDANEKNAAH: false);
			DGCBHFJCAIB.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
	}

	public void DFCLAJHAKPH()
	{
		List<uint> list = new List<uint> { 400064u, 400065u };
		FPMAMMPFBMA = new List<AGOFPLGPKPD>();
		for (int i = 0; i < 2; i++)
		{
			uint iPHIGCPAMGO = list.get_Item(i);
			Transform transform = ACFMFOBCFFI.transform;
			Transform iIHMKDNGOAA = ((transform.childCount <= i) ? ACFMFOBCFFI.GHHMGPGKEBD() : transform.GetChild(i));
			FADFLBJMJCN fADFLBJMJCN = new FADFLBJMJCN();
			fADFLBJMJCN.MOLMKCBPIAH = HOMJKCMHFCE.OEFJKLGKDEC((int)iPHIGCPAMGO);
			fADFLBJMJCN.BPNKIHNBAED = JANJCJEIHJC;
			fADFLBJMJCN.JGHOMMNALCB = i;
			AGOFPLGPKPD item = new AGOFPLGPKPD(iIHMKDNGOAA, fADFLBJMJCN);
			FPMAMMPFBMA.Add(item);
		}
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	[CompilerGenerated]
	private void DECDPMHDPOA(GameObject PJIBLJBPEAO)
	{
		NLMJDPDDGON.JLKLAKGIIAK(JGPHHHLKGFI, (int)AOODNNHBBEH.OPALIHJECHF.DNKINNAGKKE[0], BIOLIGKLMKG: true, NHFOLONOJIO: false, 0uL);
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void LIFLJIOIMNM()
	{
		DGIMIHCPIMP = new List<LBBAOMDHLJA>();
		HNPDKPBBNJF.ABABFFDGNDJ(FAALMOIFKAC.transform, ECACABAAFDJ: false);
		for (int i = 0; i < OCGAEIILJKI.Count; i++)
		{
			Transform iIHMKDNGOAA = ((i < FAALMOIFKAC.transform.childCount) ? FAALMOIFKAC.transform.GetChild(i) : FAALMOIFKAC.GHHMGPGKEBD());
			LBBAOMDHLJA lBBAOMDHLJA = new LBBAOMDHLJA(iIHMKDNGOAA, BNMPJJOHGOG.gameObject);
			lBBAOMDHLJA.BENMEDLNAMJ(LMPIGMDDNJA);
			DGIMIHCPIMP.Add(lBBAOMDHLJA);
		}
	}
}
