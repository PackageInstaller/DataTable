using System;
using System.Collections.Generic;
using System.Linq;
using CommonFrameWork;
using Google.Protobuf.Collections;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LNEGCDEMMDF : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class KAFFJOBMBMA
	{
		public DHIAMOMOGMN CEENLGOJAHC;

		public uint DPAPDKALMMH;

		public KAFFJOBMBMA(DHIAMOMOGMN AOJIPLLBHDO, uint AECMMFJIPBN)
		{
			CEENLGOJAHC = AOJIPLLBHDO;
			DPAPDKALMMH = AECMMFJIPBN;
		}
	}

	private uint DPAPDKALMMH;

	private uint OAHOJBKOGII;

	private uint FGPLKPDODEB;

	private NODFEJPDEFA NEELHNFMFLN;

	private int MJMOLJDKLPI;

	private DHIAMOMOGMN MFINIIMPCCO;

	private RepeatedField<uint> DBHMKBEKPIL = new RepeatedField<uint>();

	private OLDEEANKNNL KAPPPNFJGGM;

	private StcTableDataMap<PMOGLJBMKBB> EGDJOCBCDMH;

	private PKOEILPGBFO GENPBPLLLIP;

	private List<uint> OCIIFODMDKE = new List<uint>();

	private List<AGDADOJOLNC> GNAFAPNBPMF = new List<AGDADOJOLNC>();

	private List<Transform> MPAGAGJLMDI = new List<Transform>();

	private LuaBindingNew EBPOFLJGDIC;

	private Text MHDKGANODIO;

	private Text KHGHOLHKKCM;

	private Text PLIBHDGHPMI;

	private Text OMACIPEHAEO;

	private Text BEMCMMAAPLI;

	private Text BALPIFAECBK;

	private Text MKBMKNHFAKH;

	private Text HDFIGEBDNAF;

	private Text LCPMGDFEEAD;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private Button KHDEKMDOJFG;

	private Button HNDNKGCPNLJ;

	private ScrollListChild NPOKMAKLLFI;

	private Text DIBGMBONOKE;

	private Text BHIDNBHDEBC;

	private Text GIGKABPDIDB;

	private Text PNJIMBMHJAJ;

	private Text BNIEMHOFCJN;

	private Text PEAAMNDKGJL;

	private ScrollListChild MJCALNKDJMK;

	private ScrollListChild KNINHOBGIII;

	private void ACMGMJDGJHH(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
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

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		if (MMCIMBBDCPD.CEGOMBCLFEM is KAFFJOBMBMA kAFFJOBMBMA)
		{
			MFINIIMPCCO = kAFFJOBMBMA.CEENLGOJAHC;
			DPAPDKALMMH = kAFFJOBMBMA.DPAPDKALMMH;
		}
	}

	private void IGNCKNPEFAG()
	{
		DIBGMBONOKE.text = HOMJKCMHFCE.OEFJKLGKDEC(920001);
		BHIDNBHDEBC.text = HOMJKCMHFCE.OEFJKLGKDEC(920002);
		GIGKABPDIDB.text = HOMJKCMHFCE.OEFJKLGKDEC(920003);
		DateTime dateTime = DKPKAKAEJLO.ODOGCFLNIEM(DPAPDKALMMH);
		PLIBHDGHPMI.text = dateTime.Year.ToString("d2") + "/" + dateTime.Month.ToString("d2") + "/" + dateTime.Day.ToString("d2") + " " + dateTime.Hour.ToString("d2") + ":" + dateTime.Minute.ToString("d2") + ":" + dateTime.Second.ToString("d2");
		OMACIPEHAEO.text = DMAIBPDOCDD.CNEGNMJOJDI.BOCKDOMGLFO();
		BEMCMMAAPLI.text = "0";
		if (MFINIIMPCCO.KDAHNEKPLHG.ContainsKey(1))
		{
			BEMCMMAAPLI.text = MFINIIMPCCO.KDAHNEKPLHG[1].ToString();
		}
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void LJNDCBIFDAL(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIDarkzoneAchievementInfoDialog, new object[3] { EGDJOCBCDMH, OCIIFODMDKE, DBHMKBEKPIL });
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		MHDKGANODIO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TopName");
		KHGHOLHKKCM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_PlayerName");
		PLIBHDGHPMI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Info_1");
		OMACIPEHAEO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Info_2");
		BEMCMMAAPLI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Info_3");
		BALPIFAECBK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Des");
		MKBMKNHFAKH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_RewardNum_1");
		HDFIGEBDNAF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_RewardNum_2");
		LCPMGDFEEAD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_RewardNum_3");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		KHDEKMDOJFG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BattleDetail");
		HNDNKGCPNLJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_RecordDetail");
		NPOKMAKLLFI = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpPlayerAvatar");
		DIBGMBONOKE = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextTitle_1");
		BHIDNBHDEBC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextTitle_2");
		GIGKABPDIDB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextTitle_3");
		PNJIMBMHJAJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_AchievementTitle");
		BNIEMHOFCJN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_RewardTitle");
		PEAAMNDKGJL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_RecordTitle");
		MJCALNKDJMK = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_TextContent");
		KNINHOBGIII = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_IconContent");
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		foreach (AGDADOJOLNC item in GNAFAPNBPMF)
		{
			item.AGHHMENBCAK(IDJOLHPECMD: false);
		}
		GNAFAPNBPMF.Clear();
		foreach (Transform item2 in MPAGAGJLMDI)
		{
			item2.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		MPAGAGJLMDI.Clear();
		MJMOLJDKLPI = 0;
		KAPPPNFJGGM = null;
		MFINIIMPCCO = null;
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(KHDEKMDOJFG).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(HNDNKGCPNLJ).onClick = null;
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		if (MFINIIMPCCO == null)
		{
			LoggerHelper.Error("UIDarkzonePlayerInfoDialog _darkZoneFinishedNetData is null !!!! ");
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
			return;
		}
		OAHOJBKOGII = MFINIIMPCCO.BJJDGJBHGNC;
		if (OAHOJBKOGII == 0)
		{
			OAHOJBKOGII = 10101u;
			LoggerHelper.Error("UIDarkzonePlayerInfoDialog darkZoneFinishedData.QuestId == 0");
		}
		FGPLKPDODEB = MFINIIMPCCO.NIGNAOPNOIE;
		NEELHNFMFLN = MFINIIMPCCO.OJAABOLCFIE;
		DBHMKBEKPIL = MFINIIMPCCO.OEPENBAPFAH;
		GENPBPLLLIP = LKPKEOCIFAI.HCAJCEKLMPL.GetDataById(OAHOJBKOGII);
		EGDJOCBCDMH = LKPKEOCIFAI.OEDKMPPMHNO;
		if (GENPBPLLLIP != null)
		{
			OCIIFODMDKE = GENPBPLLLIP.JCPMNFFCOOC.ToList();
		}
		MHDKGANODIO.text = JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.HCAJCEKLMPL.GetDataById(OAHOJBKOGII).PNFAMLODCCC);
		DLKNKELEIDM();
		IGNCKNPEFAG();
		HKECDMLBHGB();
		BEHFCIOLBKP();
		LENOMEPPAIN();
		EAIELJDFLDI();
	}

	private void BEHFCIOLBKP()
	{
		PNJIMBMHJAJ.text = HOMJKCMHFCE.OEFJKLGKDEC(920004);
		List<PMOGLJBMKBB> list = new List<PMOGLJBMKBB>();
		for (int i = 0; i < OCIIFODMDKE.Count; i++)
		{
			uint num = OCIIFODMDKE.get_Item(i);
			PMOGLJBMKBB dataById = EGDJOCBCDMH.GetDataById(num);
			if (dataById != null && dataById.NLCEOGLCJCH == 0 && DBHMKBEKPIL.Contains(num))
			{
				list.Add(dataById);
			}
		}
		list.Sort(IIGLAMFGCPF);
		for (int j = 0; j < list.Count; j++)
		{
			PMOGLJBMKBB pMOGLJBMKBB = list.get_Item(j);
			Transform iIHMKDNGOAA = ((MJCALNKDJMK.transform.childCount <= j) ? MJCALNKDJMK.GHHMGPGKEBD() : MJCALNKDJMK.transform.GetChild(j));
			AGDADOJOLNC aGDADOJOLNC = new AGDADOJOLNC(iIHMKDNGOAA);
			aGDADOJOLNC.PKBKGFGNFBL(JPKBLHJDOAI.MEKONCAOKFG(pMOGLJBMKBB.OCFGMBHFMNC));
			aGDADOJOLNC.AGHHMENBCAK(IDJOLHPECMD: true);
			GNAFAPNBPMF.Add(aGDADOJOLNC);
		}
	}

	private int IIGLAMFGCPF(PMOGLJBMKBB ACCGGGPIHAM, PMOGLJBMKBB FMDHHEJLPML)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((double[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (double)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xBC*/;
	}

	protected override void MHEEICBDOEE()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected I4, but got Unknown
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)(/*Error near IL_0003: Stack underflow*/ ^ /*Error near IL_0003: Stack underflow*/);
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void FEKPNOAFEDJ(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIDarkzoneRecordInfoDialog, new object[3] { EGDJOCBCDMH, OCIIFODMDKE, DBHMKBEKPIL });
	}

	private void CDHEPNLOCCP(List<PMOGLJBMKBB> GLPJGCPFFBH, bool PMHDNNHADGG)
	{
		for (int i = 0; i < GLPJGCPFFBH.Count; i++)
		{
			PMOGLJBMKBB pMOGLJBMKBB = GLPJGCPFFBH.get_Item(i);
			Transform transform = ((KNINHOBGIII.transform.childCount <= MJMOLJDKLPI + 1) ? KNINHOBGIII.GHHMGPGKEBD() : KNINHOBGIII.transform.GetChild(MJMOLJDKLPI + 1));
			MJMOLJDKLPI++;
			transform.KJKHOEOBEPE(JLDANEKNAAH: true);
			Image component = transform.GetComponent<Image>();
			if (JPKBLHJDOAI.MEKONCAOKFG(pMOGLJBMKBB.ANJCEOMLNNJ) != "")
			{
				component.sprite = APCFNMEIDEM.BFKKBFKLAOE(JPKBLHJDOAI.MEKONCAOKFG(pMOGLJBMKBB.ANJCEOMLNNJ));
				if (PMHDNNHADGG)
				{
					component.material = null;
				}
			}
			MPAGAGJLMDI.Add(transform);
		}
	}

	private void DLKNKELEIDM()
	{
		KHGHOLHKKCM.text = Singleton<AccountNetCmdHandler>.Instance.GetName();
		KAPPPNFJGGM = new OLDEEANKNNL(NPOKMAKLLFI.GHHMGPGKEBD());
		KAPPPNFJGGM.EADFNGFCKAM(Singleton<AccountNetCmdHandler>.Instance.OKBCKNCIIEB());
		KAPPPNFJGGM.HGLGGKOKINM(DOPNDNCHIAB: false);
		if (Singleton<AccountNetCmdHandler>.Instance.HBKAIPKJONM() != 0)
		{
			ILEOMOLBNLL dataById = LKPKEOCIFAI.IGOODPMMKDI.GetDataById(Singleton<AccountNetCmdHandler>.Instance.HBKAIPKJONM(), ignoreEmpty: true);
			if (dataById != null && dataById.HJANMMINPGN != "")
			{
				KAPPPNFJGGM.BMOFKIGOFKA(dataById.HJANMMINPGN);
			}
		}
	}

	private void LENOMEPPAIN()
	{
		Transform transform = KNINHOBGIII.transform;
		for (int i = 0; i < transform.childCount; i++)
		{
			transform.GetChild(i).KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		PEAAMNDKGJL.text = HOMJKCMHFCE.OEFJKLGKDEC(920006);
		List<PMOGLJBMKBB> list = new List<PMOGLJBMKBB>();
		List<PMOGLJBMKBB> list2 = new List<PMOGLJBMKBB>();
		for (int j = 0; j < OCIIFODMDKE.Count; j++)
		{
			uint num = OCIIFODMDKE.get_Item(j);
			PMOGLJBMKBB dataById = EGDJOCBCDMH.GetDataById(num);
			if (dataById != null && dataById.NLCEOGLCJCH == 1)
			{
				if (!DBHMKBEKPIL.Contains(num))
				{
					list2.Add(dataById);
				}
				else
				{
					list.Add(dataById);
				}
			}
		}
		list.Sort(IIGLAMFGCPF);
		list2.Sort(IIGLAMFGCPF);
		CDHEPNLOCCP(list, PMHDNNHADGG: true);
		CDHEPNLOCCP(list2, PMHDNNHADGG: false);
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void EAIELJDFLDI()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = ACMGMJDGJHH;
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = ACMGMJDGJHH;
		MHCKECCEIAH.DCCGIKDBLPO(KHDEKMDOJFG).onClick = LJNDCBIFDAL;
		MHCKECCEIAH.DCCGIKDBLPO(HNDNKGCPNLJ).onClick = FEKPNOAFEDJ;
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void HKECDMLBHGB()
	{
		BNIEMHOFCJN.text = HOMJKCMHFCE.OEFJKLGKDEC(920005);
		for (int i = 0; i < 3; i++)
		{
			int num = i + 1;
			int num2 = Singleton<MHKKEJFMAOI>.Instance.LKEHGBEMCPB(OAHOJBKOGII, (uint)num, NEELHNFMFLN);
			int num3 = DMAIBPDOCDD.CNEGNMJOJDI.IKLGCNDLEOE((uint)num);
			switch (num)
			{
			case 1:
				MKBMKNHFAKH.text = $"{num3}/{num2}";
				break;
			case 2:
				HDFIGEBDNAF.text = $"{num3}/{num2}";
				break;
			case 3:
				LCPMGDFEEAD.text = $"{num3}/{num2}";
				break;
			}
		}
	}

	public LNEGCDEMMDF(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
	}
}
