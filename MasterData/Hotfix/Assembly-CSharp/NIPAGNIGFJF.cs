using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Lenna.MiniGame;
using GF2.Message;
using Google.Protobuf.Collections;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NIPAGNIGFJF : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF, LGKMBNOLPKP
{
	[CompilerGenerated]
	private sealed class NNMOBLEDCNF
	{
		public int min;

		public int sec;

		public NIPAGNIGFJF _003C_003E4__this;

		internal void BMEEBGHHFLP(object o)
		{
			Singleton<LLDABKLNGOM>.Instance.BEFFDLDLLHA = Singleton<LLDABKLNGOM>.Instance.BEFFDLDLLHA + 1;
			min = Singleton<LLDABKLNGOM>.Instance.BEFFDLDLLHA / 60;
			sec = Singleton<LLDABKLNGOM>.Instance.BEFFDLDLLHA % 60;
			if (Singleton<LLDABKLNGOM>.Instance.BEFFDLDLLHA >= Singleton<LLDABKLNGOM>.Instance.GALDBAJOGLN - LKPKEOCIFAI.FMPFNFEDJJM.PHGPIAOJIEN)
			{
				_003C_003E4__this.IOFDJDLEEPK.GMBACJEEACH<Text>("mText_Num").text = "<color=#ff5e41>" + min.ToString("00") + ":" + sec.ToString("00") + "</color>";
				_003C_003E4__this.IOFDJDLEEPK.GMBACJEEACH<Text>("mText_Num").color = OGHFECDKBND.JPDCCPKBBJJ("ff5e41");
			}
			else
			{
				_003C_003E4__this.IOFDJDLEEPK.GMBACJEEACH<Text>("mText_Num").text = min.ToString("00") + ":" + sec.ToString("00");
				_003C_003E4__this.IOFDJDLEEPK.GMBACJEEACH<Text>("mText_Num").color = Color.white;
			}
			if (Singleton<LLDABKLNGOM>.Instance.BEFFDLDLLHA == Singleton<LLDABKLNGOM>.Instance.GALDBAJOGLN)
			{
				Singleton<LLDABKLNGOM>.Instance.FLAHPFAKOPO(IKALDPNAOPP.AMOHAPGEAIM);
			}
		}

		public NNMOBLEDCNF()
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

	private MAILIGGMICF IOMJJOIODFH;

	private List<Transform> BHOPNJHJGIG = new List<Transform>();

	private List<Transform> KBBOBEOIFFA = new List<Transform>();

	private AJKNCHEJGEA LLLMAEJGGMD;

	private AJKNCHEJGEA GPPOCDOEIOO;

	private LuaBindingNew FIBJDCNKMFN;

	private NGBBALCMAON HNGHPAICMIA;

	private LuaBindingNew IOFDJDLEEPK;

	private LuaBindingNew INLFPEAIENB;

	private LuaBindingNew JKJPKJEPFMD;

	private uint JNBGDIEACLI = 1u;

	private uint KKGOAHLJLKN = 1u;

	private uint AEPEJBPFABH = 1u;

	private List<CBJMGNGACHF> NGLAMFNPEHC = new List<CBJMGNGACHF>();

	private List<LJPIDECHBCG> KNHKCIKNFBP = new List<LJPIDECHBCG>();

	private GameObject CFPHPBBHNIH;

	private PIEGPGMPLMB GEMDGMLOLHC;

	private AJKNCHEJGEA FIPHCMMAGEP;

	private int BMFCAGHBFBA;

	private KNOFINHNLHO ELKEGMCFACJ;

	private List<LJPIDECHBCG> ADMALLOLNHO = new List<LJPIDECHBCG>();

	private Queue<int> IMLPIGDFEBP = new Queue<int>();

	private CKEBLIPNAAF KENALIKMFFN;

	private List<OLALILHEADK> NOKGEIJLHAN = new List<OLALILHEADK>();

	private Queue<uint> LACAEPKHALJ = new Queue<uint>();

	private LuaBindingNew EBPOFLJGDIC;

	private Text MDPHBEDHNFI;

	private Text ALECGJNLLNK;

	private GFButton KEPGBCAEIPP;

	private GFButton DIDKPAFLLDN;

	private GFButton FGDIPMEJGHN;

	private ScrollListChild GODDGJANIGF;

	private RectTransform PNKIHHONPDC;

	private RectTransform JMNKPIDIBEA;

	private RectTransform DDKJEHBNIIB;

	private Image HBIICEPNCLH;

	private MiniShootJoystick JJHJPCAACPJ;

	private MiniShootJoystick KFFANPKJLOM;

	private LuaBindingNew OCAPOFNILNN;

	private LuaBindingNew FCGAKKFIPDE;

	private RectTransform PGOOGNAGKON;

	private RectTransform AICBLMBNLGD;

	private Text GAPBBEOBNKF;

	private ScrollListChild OKBCHOCOCOO;

	private ScrollListChild MOKBFNFJKLE;

	private RectTransform BGDCCOIBLNE;

	[CompilerGenerated]
	private void NNHDIPCFJPP(object BPHHALPPCME)
	{
		Singleton<LLDABKLNGOM>.Instance.ABHPKLOCFDF++;
		List<int> list = new List<int>();
		List<uint> jFLFFFDNPMI = new List<uint>();
		Dictionary<NKONCBCFKGA, List<int>> dLLEBNEJIMN = new Dictionary<NKONCBCFKGA, List<int>>();
		JDOOJIOFLMO.PDLONJBLECA(list, dLLEBNEJIMN, jFLFFFDNPMI);
		if (list.Count > 0)
		{
			Singleton<LLDABKLNGOM>.Instance.CLEIDEGHNLA().FKDCICCNLKE();
			Singleton<LLDABKLNGOM>.Instance.CGOHGBMEDLN(KKGNCKOGBJP.Pause, IMBDBDFDNLH: true);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIStspShootBuffSelDialog);
		}
		FIPHCMMAGEP.OFCHJEBIIKP();
		FIPHCMMAGEP = null;
	}

	private void IMPGIKHDKAN()
	{
		if (ELKEGMCFACJ == null)
		{
			return;
		}
		RepeatedField<uint> repeatedField = ELKEGMCFACJ.BJHIGAPDGBP;
		LAECBNELJDE();
		if (repeatedField.Count <= BMFCAGHBFBA)
		{
			return;
		}
		MDJHLEGLEKI dataById = LKPKEOCIFAI.CNOHMJJILFK.GetDataById(repeatedField[BMFCAGHBFBA]);
		if (dataById != null)
		{
			long num = dataById.POLIDOEFEMO - Singleton<LLDABKLNGOM>.Instance.BEFFDLDLLHA;
			if (num <= 0)
			{
				LoggerHelper.Error("StartWarning倒计时出现负数或者开始和结束时间一致了");
			}
			else
			{
				GPPOCDOEIOO = Singleton<KDKFCFONNNI>.Instance.IGEEDENCGJL(num, PJGHFLFLMCE);
			}
		}
	}

	public void JOOJEAENBOE(List<Vector2> GDEJJHPFNBE)
	{
		if (NOKGEIJLHAN.Count > GDEJJHPFNBE.Count)
		{
			for (int i = GDEJJHPFNBE.Count; i < NOKGEIJLHAN.Count; i++)
			{
				NOKGEIJLHAN.get_Item(i).AGHHMENBCAK(IDJOLHPECMD: false);
			}
		}
		for (int j = 0; j < GDEJJHPFNBE.Count; j++)
		{
			if (NOKGEIJLHAN.Count <= j)
			{
				OLALILHEADK item = new OLALILHEADK(MOKBFNFJKLE.GHHMGPGKEBD());
				NOKGEIJLHAN.Add(item);
			}
			OLALILHEADK oLALILHEADK = NOKGEIJLHAN.get_Item(j);
			oLALILHEADK.PKBKGFGNFBL(GDEJJHPFNBE.get_Item(j));
			oLALILHEADK.AGHHMENBCAK(IDJOLHPECMD: true);
		}
	}

	public void AFKGFHLHAOA(float DFEOLOMNKLF, float CFKGIFJJKNC)
	{
		EOOPGPMHCMD((int)DFEOLOMNKLF, (int)CFKGIFJJKNC);
		if (DFEOLOMNKLF <= 0f)
		{
			Singleton<LLDABKLNGOM>.Instance.FLAHPFAKOPO(IKALDPNAOPP.AGCOJKGJIID);
		}
	}

	private void NAGPPPPAFDF(List<Transform> HGIIMIFPMCB, int DFEOLOMNKLF, Transform AGFCGOMDLIB, Transform NMMILDIJDLE)
	{
		/*Error: Unknown opcode: 0x24*/;
	}

	private void IEGCBHJKPBC(DNJBEJGCEKM DKMPBDOFJNA)
	{
		JNBGDIEACLI = 1u;
		KKGOAHLJLKN = CDLNHBMDPCC();
		AEPEJBPFABH = LKPKEOCIFAI.DLIDMMHFCHN.GetDataById(JNBGDIEACLI).MLFBMALCFLC;
		if (FIPHCMMAGEP != null)
		{
			FIPHCMMAGEP.OFCHJEBIIKP();
			FIPHCMMAGEP = null;
		}
		DAGHJCPNICG();
		JJFIFMGOJLK(0, 0);
		DBIEOIPJEMN(0);
		EKBDOEHHIKL(0);
		JKJPKJEPFMD.GMBACJEEACH<Text>("mText_Num").text = OMMJIBKJKGE.ICMPJIKMONF;
		EAEFPKIHLJD();
		EOOPGPMHCMD((int)IOMJJOIODFH.FNLEFMLEHNK, 0);
		for (int i = 0; i < NGLAMFNPEHC.Count; i++)
		{
			NGLAMFNPEHC.get_Item(i).MHEEICBDOEE();
		}
		NGLAMFNPEHC.Clear();
		BNLOBILLBHO();
	}

	private void FPACMHCIAJP(GameObject PJIBLJBPEAO)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void EAEFPKIHLJD()
	{
		GAPBBEOBNKF.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(400078), JNBGDIEACLI);
	}

	private void NHCDENKNILC(GameObject PJIBLJBPEAO)
	{
		if (!Singleton<LLDABKLNGOM>.Instance.ANCCLNOCFGF)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIStspShootPauseDialog);
		}
	}

	public void HAPAKLGKGIA(int JDIOPLGDMBD, int INBEPFFJIJG)
	{
		for (int i = 0; i < NGLAMFNPEHC.Count; i++)
		{
			if (NGLAMFNPEHC.get_Item(i).AGLAPIMNKBO.MDKNKKPMLJG == 6 && NGLAMFNPEHC.get_Item(i).AGLAPIMNKBO.GPMBFPDHJKH[2] == JDIOPLGDMBD)
			{
				NGLAMFNPEHC.get_Item(i).EGJCMDKMMJB(INBEPFFJIJG);
			}
		}
	}

	private void JJFIFMGOJLK(int GOLBJICPKEE, int MPIPLOOAEOJ)
	{
		while (MPIPLOOAEOJ >= AEPEJBPFABH)
		{
			JNBGDIEACLI++;
			EAEFPKIHLJD();
			Singleton<LLDABKLNGOM>.Instance.MKPNBMJNFIL++;
			KEEKIBHJKDH dataById = LKPKEOCIFAI.DLIDMMHFCHN.GetDataById(JNBGDIEACLI);
			if (dataById != null)
			{
				AEPEJBPFABH = dataById.MLFBMALCFLC;
			}
			else
			{
				AEPEJBPFABH = uint.MaxValue;
			}
			KKGOAHLJLKN = CDLNHBMDPCC();
		}
		uint num = KKGOAHLJLKN - (uint)((int)AEPEJBPFABH - MPIPLOOAEOJ);
		uint num2 = KKGOAHLJLKN;
		if (num2 == 0)
		{
			num2 = 1u;
		}
		HBIICEPNCLH.fillAmount = (float)num / (float)num2;
		bool flag = Singleton<KOOODOBOGBA>.Instance.IPKNLKNMNGD(LODPNJFOIBN.UIStspShootBuffSelDialog);
		if (Singleton<LLDABKLNGOM>.Instance.MKPNBMJNFIL <= 0 || flag || FIPHCMMAGEP != null)
		{
			return;
		}
		FIPHCMMAGEP = Singleton<KDKFCFONNNI>.Instance.IGEEDENCGJL(0.5f, (object BPHHALPPCME) =>
		{
			Singleton<LLDABKLNGOM>.Instance.ABHPKLOCFDF++;
			List<int> list = new List<int>();
			List<uint> jFLFFFDNPMI = new List<uint>();
			Dictionary<NKONCBCFKGA, List<int>> dLLEBNEJIMN = new Dictionary<NKONCBCFKGA, List<int>>();
			JDOOJIOFLMO.PDLONJBLECA(list, dLLEBNEJIMN, jFLFFFDNPMI);
			if (list.Count > 0)
			{
				Singleton<LLDABKLNGOM>.Instance.CLEIDEGHNLA().FKDCICCNLKE();
				Singleton<LLDABKLNGOM>.Instance.CGOHGBMEDLN(KKGNCKOGBJP.Pause, IMBDBDFDNLH: true);
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIStspShootBuffSelDialog);
			}
			FIPHCMMAGEP.OFCHJEBIIKP();
			FIPHCMMAGEP = null;
		});
	}

	public void CCIIHBPNODO(bool MPPODPFAKAE)
	{
		KENALIKMFFN?.GGEDAFGGFOG(MPPODPFAKAE);
	}

	private uint CDLNHBMDPCC()
	{
		return (uint)(((int?)LKPKEOCIFAI.DLIDMMHFCHN.GetDataById(JNBGDIEACLI)?.GOLBJICPKEE) ?? (-1));
	}

	public void FDKEDBNANJA(int GOLBJICPKEE, int MPIPLOOAEOJ)
	{
		JJFIFMGOJLK(GOLBJICPKEE, MPIPLOOAEOJ);
	}

	public void OFADMHEICCI(int NGNBKGPOOIK)
	{
		for (int i = 0; i < NGLAMFNPEHC.Count; i++)
		{
			if (NGLAMFNPEHC.get_Item(i).AGLAPIMNKBO.MDKNKKPMLJG == 4)
			{
				NGLAMFNPEHC.get_Item(i).PPPDNLEEKPE(NGNBKGPOOIK);
			}
		}
	}

	private void PJGHFLFLMCE(object BPNAMLNEDMJ = null)
	{
		FIBJDCNKMFN.KJKHOEOBEPE(JLDANEKNAAH: true);
		FIBJDCNKMFN.GMBACJEEACH<Text>("mText_Info").text = HOMJKCMHFCE.OEFJKLGKDEC(460019);
		if (GPPOCDOEIOO != null)
		{
			GPPOCDOEIOO.OFCHJEBIIKP();
			GPPOCDOEIOO = null;
		}
		JFFNFMBICHP();
	}

	private void NAEHOKCDHHC()
	{
		CFPHPBBHNIH = new GameObject();
		CFPHPBBHNIH.name = "TextFloatParent";
		CFPHPBBHNIH.transform.SetParent(DDKJEHBNIIB);
		CFPHPBBHNIH.transform.localScale = Vector3.one;
		CFPHPBBHNIH.transform.localPosition = Vector3.zero;
		GEMDGMLOLHC = new PIEGPGMPLMB(null);
		GEMDGMLOLHC.PKBKGFGNFBL(Singleton<KOOODOBOGBA>.Instance.MGMHNNGBGMA, DDKJEHBNIIB, CFPHPBBHNIH.transform);
	}

	private void JFFNFMBICHP()
	{
		if (ELKEGMCFACJ == null)
		{
			return;
		}
		RepeatedField<uint> repeatedField = ELKEGMCFACJ.BJHIGAPDGBP;
		LAECBNELJDE();
		if (repeatedField.Count <= BMFCAGHBFBA)
		{
			return;
		}
		MDJHLEGLEKI dataById = LKPKEOCIFAI.CNOHMJJILFK.GetDataById(repeatedField[BMFCAGHBFBA]);
		if (dataById != null)
		{
			long num = dataById.DHKMMIGNLGM - Singleton<LLDABKLNGOM>.Instance.BEFFDLDLLHA;
			if (num <= 0)
			{
				LoggerHelper.Error("EndWarning倒计时出现负数或者开始和结束时间一致了");
			}
			else
			{
				GPPOCDOEIOO = Singleton<KDKFCFONNNI>.Instance.IGEEDENCGJL(num, LGKGFEEBNJB);
			}
		}
	}

	public void IHFGDHGIMHD(OBPIFHLLOOA JFAFDFMNDAA)
	{
		PJGHFLFLMCE();
	}

	private void EOOPGPMHCMD(int DFEOLOMNKLF, int CDKKKJCIMCJ)
	{
		PNKIHHONPDC.KJKHOEOBEPE(JLDANEKNAAH: false);
		BGDCCOIBLNE.KJKHOEOBEPE(JLDANEKNAAH: false);
		NAGPPPPAFDF(BHOPNJHJGIG, DFEOLOMNKLF, PNKIHHONPDC, JMNKPIDIBEA);
		NAGPPPPAFDF(KBBOBEOIFFA, CDKKKJCIMCJ, BGDCCOIBLNE, AICBLMBNLGD);
	}

	public void BDMJNEDNEBM(int IFPDFDCEJPI)
	{
		IMLPIGDFEBP.Enqueue(IFPDFDCEJPI);
	}

	private void DAGHJCPNICG()
	{
		LGKGFEEBNJB(null);
		BMFCAGHBFBA = 0;
		LAECBNELJDE();
		IMPGIKHDKAN();
	}

	private void MGEPCCMJOFM(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (LLLMAEJGGMD != null)
		{
			LLLMAEJGGMD.OFCHJEBIIKP();
			LLLMAEJGGMD = null;
		}
	}

	public virtual void CFLNOIIGIGM(int HMIHMPPKAEK)
	{
	}

	private void CIBHKKGJLFC()
	{
		MDPHBEDHNFI.text = HOMJKCMHFCE.OEFJKLGKDEC(320000);
		DIDKPAFLLDN.gameObject.SetActive(GameRoot.Instance.AdapterPlatform == JNPNBDMGFKB.JEJPLLIPMBJ.Mobile);
		FGDIPMEJGHN.gameObject.SetActive(GameRoot.Instance.AdapterPlatform == JNPNBDMGFKB.JEJPLLIPMBJ.Mobile);
		IOFDJDLEEPK = Object.Instantiate(OCAPOFNILNN, OCAPOFNILNN.transform.parent);
		IOFDJDLEEPK.GMBACJEEACH<Text>("mText_Title").text = HOMJKCMHFCE.OEFJKLGKDEC(460016);
		INLFPEAIENB = Object.Instantiate(OCAPOFNILNN, OCAPOFNILNN.transform.parent);
		INLFPEAIENB.GMBACJEEACH<Text>("mText_Title").text = HOMJKCMHFCE.OEFJKLGKDEC(460017);
		INLFPEAIENB.GMBACJEEACH<Text>("mText_Num").text = "0";
		JKJPKJEPFMD = Object.Instantiate(OCAPOFNILNN, OCAPOFNILNN.transform.parent);
		JKJPKJEPFMD.GMBACJEEACH<Text>("mText_Title").text = HOMJKCMHFCE.OEFJKLGKDEC(460018);
		EAEFPKIHLJD();
		OCAPOFNILNN.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	public void JEECHHBMPHO(LJPIDECHBCG HCPOADIFHII)
	{
		if (!LKPKEOCIFAI.GFCOCIHAIKB.GetDataById(HCPOADIFHII.MCECGOJNAPA).GJJNKLPFNPA)
		{
			return;
		}
		bool flag = false;
		int index = 0;
		for (int i = 0; i < NGLAMFNPEHC.Count; i++)
		{
			if (NGLAMFNPEHC.get_Item(i).HCPOADIFHII.MCECGOJNAPA == HCPOADIFHII.MCECGOJNAPA)
			{
				flag = true;
				index = i;
			}
		}
		if (!flag && HCPOADIFHII.AOJLKMGGJCD)
		{
			bool flag2 = false;
			for (int j = 0; j < NGLAMFNPEHC.Count; j++)
			{
				if (NGLAMFNPEHC.get_Item(j).CEDIIINDDMP)
				{
					CBJMGNGACHF cBJMGNGACHF = NGLAMFNPEHC.get_Item(j);
					cBJMGNGACHF.IIOABMACGMK.SetAsLastSibling();
					flag2 = true;
					cBJMGNGACHF.PKBKGFGNFBL(HCPOADIFHII);
					break;
				}
			}
			if (!flag2)
			{
				CBJMGNGACHF cBJMGNGACHF2 = new CBJMGNGACHF(Object.Instantiate(FCGAKKFIPDE, PGOOGNAGKON).transform);
				NGLAMFNPEHC.Add(cBJMGNGACHF2);
				cBJMGNGACHF2.PKBKGFGNFBL(HCPOADIFHII);
				cBJMGNGACHF2.AGHHMENBCAK(IDJOLHPECMD: true);
			}
		}
		else if (flag)
		{
			CBJMGNGACHF cBJMGNGACHF3 = NGLAMFNPEHC.get_Item(index);
			if (HCPOADIFHII.AOJLKMGGJCD)
			{
				cBJMGNGACHF3.PKBKGFGNFBL(HCPOADIFHII);
				return;
			}
			cBJMGNGACHF3.CEDIIINDDMP = true;
			cBJMGNGACHF3.AGHHMENBCAK(IDJOLHPECMD: false);
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		LAECBNELJDE();
		Singleton<MessageSystemEx>.Instance.RemoveListener(FICLBMKLCJH.RestartMiniShootGame, IEGCBHJKPBC);
		if (GPPOCDOEIOO != null)
		{
			GPPOCDOEIOO.OFCHJEBIIKP();
			GPPOCDOEIOO = null;
		}
		if (LLLMAEJGGMD != null)
		{
			LLLMAEJGGMD.OFCHJEBIIKP();
			LLLMAEJGGMD = null;
		}
		for (int i = 0; i < BHOPNJHJGIG.Count; i++)
		{
			HNPDKPBBNJF.BGEOHDGJPOC(BHOPNJHJGIG.get_Item(i));
		}
		BHOPNJHJGIG.Clear();
		for (int j = 0; j < KBBOBEOIFFA.Count; j++)
		{
			HNPDKPBBNJF.BGEOHDGJPOC(KBBOBEOIFFA.get_Item(j));
		}
		KBBOBEOIFFA.Clear();
		for (int k = 0; k < NGLAMFNPEHC.Count; k++)
		{
			NGLAMFNPEHC.get_Item(k).MHEEICBDOEE();
		}
		NGLAMFNPEHC.Clear();
		HNGHPAICMIA.NIJCKENBIHJ();
	}

	public void LEEPJONMOHH(int DFDGINAKJLM, int MIKJOIALAGJ)
	{
		for (int i = 0; i < NGLAMFNPEHC.Count; i++)
		{
			OBMCHEEFBLL aGLAPIMNKBO = NGLAMFNPEHC.get_Item(i).AGLAPIMNKBO;
			if (aGLAPIMNKBO.MDKNKKPMLJG == 5 && aGLAPIMNKBO.GPMBFPDHJKH[0] == DFDGINAKJLM)
			{
				NGLAMFNPEHC.get_Item(i).GACCFODAHDN(MIKJOIALAGJ);
			}
		}
	}

	private void JOPOBCPDHCB()
	{
		MHCKECCEIAH.DCCGIKDBLPO(KEPGBCAEIPP).onClick = NHCDENKNILC;
		JJHJPCAACPJ.GDCEDEJPNLN(IBDMHNIPKOL.Move);
		KFFANPKJLOM.GDCEDEJPNLN(IBDMHNIPKOL.Shoot);
	}

	public void KABFGAGGGIN()
	{
	}

	public List<LJPIDECHBCG> FHFDDPKAPMB()
	{
		ADMALLOLNHO.Clear();
		for (int i = 0; i < NGLAMFNPEHC.Count; i++)
		{
			if (!NGLAMFNPEHC.get_Item(i).CEDIIINDDMP)
			{
				LJPIDECHBCG lJPIDECHBCG = new LJPIDECHBCG();
				lJPIDECHBCG.MCECGOJNAPA = NGLAMFNPEHC.get_Item(i).HCPOADIFHII.MCECGOJNAPA;
				lJPIDECHBCG.FMEKEKDLEIB = NGLAMFNPEHC.get_Item(i).HCPOADIFHII.FMEKEKDLEIB;
				lJPIDECHBCG.DHBFPKEJNMG = NGLAMFNPEHC.get_Item(i).LNOMBLCDEHF;
				lJPIDECHBCG.NOLFPLKOHNM = NGLAMFNPEHC.get_Item(i).NMFPAOODNBG;
				lJPIDECHBCG.CHCNGNJPJKN = NGLAMFNPEHC.get_Item(i).GDEFGNNKCAO;
				ADMALLOLNHO.Add(lJPIDECHBCG);
			}
		}
		return ADMALLOLNHO;
	}

	public NIPAGNIGFJF(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		NGHOELNANMG = true;
		EIJFLKEIEOB = false;
	}

	private void LAECBNELJDE()
	{
		if (GPPOCDOEIOO != null)
		{
			GPPOCDOEIOO.OFCHJEBIIKP();
			GPPOCDOEIOO = null;
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		JOPOBCPDHCB();
		IOMJJOIODFH = LKPKEOCIFAI.AOPHEMDDPPC.GetDataById(1034L);
		FIBJDCNKMFN = GODDGJANIGF.GHHMGPGKEBD().GetComponent<LuaBindingNew>();
		ELKEGMCFACJ = LKPKEOCIFAI.POAHFBJMMMN.GetDataById(Singleton<LLDABKLNGOM>.Instance.DBAOJAMOMGC);
		DAGHJCPNICG();
		KKGOAHLJLKN = CDLNHBMDPCC();
		Singleton<MessageSystemEx>.Instance.AddListener(FICLBMKLCJH.RestartMiniShootGame, IEGCBHJKPBC);
		CIBHKKGJLFC();
		AEPEJBPFABH = LKPKEOCIFAI.DLIDMMHFCHN.GetDataById(JNBGDIEACLI).MLFBMALCFLC;
		EOOPGPMHCMD((int)IOMJJOIODFH.FNLEFMLEHNK, 0);
		JJFIFMGOJLK(0, 0);
		DBIEOIPJEMN(0);
		EKBDOEHHIKL(0);
		FIBJDCNKMFN.KJKHOEOBEPE(JLDANEKNAAH: false);
		FCGAKKFIPDE.KJKHOEOBEPE(JLDANEKNAAH: false);
		Singleton<LLDABKLNGOM>.Instance.BEFFDLDLLHA = 0;
		BNLOBILLBHO();
		NAEHOKCDHHC();
		HNGHPAICMIA = new NGBBALCMAON();
		HNGHPAICMIA.LPGHBBNLIFA(this, GEMDGMLOLHC);
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		GLBNEOMEJAC();
		if (!Singleton<LLDABKLNGOM>.Instance.BJOCDONIKOC())
		{
			for (int i = 0; i < NGLAMFNPEHC.Count; i++)
			{
				NGLAMFNPEHC.get_Item(i).NKBKHDOBFOM(Time.deltaTime);
			}
		}
	}

	private void GLBNEOMEJAC()
	{
		if (!CriWareAudioController.JGFCMPIDEGA() && KENALIKMFFN != null)
		{
			KENALIKMFFN.NAKBPBBOBFM();
		}
		if (IMLPIGDFEBP.Count > 0 && !CriWareAudioController.JGFCMPIDEGA())
		{
			int iFPDFDCEJPI = IMLPIGDFEBP.Dequeue();
			if (KENALIKMFFN == null)
			{
				KENALIKMFFN = new CKEBLIPNAAF(OKBCHOCOCOO.GHHMGPGKEBD());
			}
			KENALIKMFFN.PKBKGFGNFBL(iFPDFDCEJPI);
		}
	}

	public void DBIEOIPJEMN(int HMJMLANKEED)
	{
		INLFPEAIENB.GMBACJEEACH<Text>("mText_Num").text = HMJMLANKEED.ToString();
		Singleton<LLDABKLNGOM>.Instance.FNKJCGMFGLF = HMJMLANKEED;
	}

	private void BNLOBILLBHO()
	{
		NNMOBLEDCNF CS_0024_003C_003E8__locals15 = new NNMOBLEDCNF();
		CS_0024_003C_003E8__locals15._003C_003E4__this = this;
		MGEPCCMJOFM(null);
		CS_0024_003C_003E8__locals15.min = Singleton<LLDABKLNGOM>.Instance.BEFFDLDLLHA / 60;
		CS_0024_003C_003E8__locals15.sec = Singleton<LLDABKLNGOM>.Instance.BEFFDLDLLHA % 60;
		IOFDJDLEEPK.GMBACJEEACH<Text>("mText_Num").text = CS_0024_003C_003E8__locals15.min.ToString("00") + ":" + CS_0024_003C_003E8__locals15.sec.ToString("00");
		LLLMAEJGGMD = Singleton<KDKFCFONNNI>.Instance.IGEEDENCGJL(1f, (object o) =>
		{
			Singleton<LLDABKLNGOM>.Instance.BEFFDLDLLHA = Singleton<LLDABKLNGOM>.Instance.BEFFDLDLLHA + 1;
			CS_0024_003C_003E8__locals15.min = Singleton<LLDABKLNGOM>.Instance.BEFFDLDLLHA / 60;
			CS_0024_003C_003E8__locals15.sec = Singleton<LLDABKLNGOM>.Instance.BEFFDLDLLHA % 60;
			if (Singleton<LLDABKLNGOM>.Instance.BEFFDLDLLHA >= Singleton<LLDABKLNGOM>.Instance.GALDBAJOGLN - LKPKEOCIFAI.FMPFNFEDJJM.PHGPIAOJIEN)
			{
				CS_0024_003C_003E8__locals15._003C_003E4__this.IOFDJDLEEPK.GMBACJEEACH<Text>("mText_Num").text = "<color=#ff5e41>" + CS_0024_003C_003E8__locals15.min.ToString("00") + ":" + CS_0024_003C_003E8__locals15.sec.ToString("00") + "</color>";
				CS_0024_003C_003E8__locals15._003C_003E4__this.IOFDJDLEEPK.GMBACJEEACH<Text>("mText_Num").color = OGHFECDKBND.JPDCCPKBBJJ("ff5e41");
			}
			else
			{
				CS_0024_003C_003E8__locals15._003C_003E4__this.IOFDJDLEEPK.GMBACJEEACH<Text>("mText_Num").text = CS_0024_003C_003E8__locals15.min.ToString("00") + ":" + CS_0024_003C_003E8__locals15.sec.ToString("00");
				CS_0024_003C_003E8__locals15._003C_003E4__this.IOFDJDLEEPK.GMBACJEEACH<Text>("mText_Num").color = Color.white;
			}
			if (Singleton<LLDABKLNGOM>.Instance.BEFFDLDLLHA == Singleton<LLDABKLNGOM>.Instance.GALDBAJOGLN)
			{
				Singleton<LLDABKLNGOM>.Instance.FLAHPFAKOPO(IKALDPNAOPP.AMOHAPGEAIM);
			}
		}, null, Singleton<LLDABKLNGOM>.Instance.GALDBAJOGLN);
	}

	protected override void JGJOPCJFIDH()
	{
		base.JGJOPCJFIDH();
		if (!Singleton<LLDABKLNGOM>.Instance.ANCCLNOCFGF)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIStspShootPauseDialog);
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		KEPGBCAEIPP = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Setting");
		DIDKPAFLLDN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_MoveArea");
		FGDIPMEJGHN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_MoveArea_1");
		GODDGJANIGF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpTips");
		PNKIHHONPDC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_HP");
		JMNKPIDIBEA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_HpList");
		DDKJEHBNIIB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Root");
		HBIICEPNCLH = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Bar");
		JJHJPCAACPJ = EBPOFLJGDIC.GMBACJEEACH<MiniShootJoystick>("Joy_MoveArea");
		KFFANPKJLOM = EBPOFLJGDIC.GMBACJEEACH<MiniShootJoystick>("Joy_ShootArea");
		OCAPOFNILNN = EBPOFLJGDIC.GMBACJEEACH<LuaBindingNew>("mLua_GrpInfo");
		FCGAKKFIPDE = EBPOFLJGDIC.GMBACJEEACH<LuaBindingNew>("mLua_BuffItem");
		PGOOGNAGKON = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BuffList");
		AICBLMBNLGD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_LimitHp");
		GAPBBEOBNKF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv");
		OKBCHOCOCOO = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSCL_ChrTalk");
		MOKBFNFJKLE = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSLC_Dir");
		BGDCCOIBLNE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mLimitHp");
	}

	private void LGKGFEEBNJB(object BPNAMLNEDMJ)
	{
		FIBJDCNKMFN.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (GPPOCDOEIOO != null)
		{
			GPPOCDOEIOO.OFCHJEBIIKP();
			GPPOCDOEIOO = null;
		}
		BMFCAGHBFBA++;
		IMPGIKHDKAN();
	}

	public void EKBDOEHHIKL(int OAHCNFKCEAL)
	{
		OCGAJBLMNAC oCGAJBLMNAC = Singleton<LLDABKLNGOM>.Instance.CLEIDEGHNLA();
		if (oCGAJBLMNAC != null && !oCGAJBLMNAC.LADOMFNPHAO())
		{
			JKJPKJEPFMD.GMBACJEEACH<Text>("mText_Num").text = OAHCNFKCEAL.ToString();
			Singleton<LLDABKLNGOM>.Instance.NNLCPNPGPOO = OAHCNFKCEAL;
		}
	}
}
