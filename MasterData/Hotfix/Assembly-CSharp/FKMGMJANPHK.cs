using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FKMGMJANPHK : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private uint LKJGADKBJFL;

	private string GDNKPCKMJJC = HOMJKCMHFCE.OEFJKLGKDEC(560013);

	private string AIAJFFBFIDJ = HOMJKCMHFCE.OEFJKLGKDEC(560014);

	private HHJMIOFNAOC GGOAFPJADHM;

	private List<AAMIONOAJFP> AICMGMFABMP = new List<AAMIONOAJFP>();

	private List<MJHJCPICCOD> ILGGFPCLDGM = new List<MJHJCPICCOD>();

	private List<MJHJCPICCOD> DHGCNILNHAI = new List<MJHJCPICCOD>();

	private List<OMDBBJONJND> EPAHOLDKHGP = new List<OMDBBJONJND>();

	private Dictionary<int, uint> OENLKIHIJPB = new Dictionary<int, uint>();

	private LuaBindingNew EBPOFLJGDIC;

	private Text BALFKDJCOBC;

	private Text GAPBBEOBNKF;

	private Text JHLCGCEPODD;

	private Text ALIDMLDGBGK;

	private Text DDIJEDOJOMC;

	private Text OHACGDCPPNK;

	private Text NPHPHLEEJIO;

	private Button GFKJCDIECBK;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private Button HKOJPDINBFE;

	private ScrollListChild IFBMJMHFBHJ;

	private ScrollListChild FAALMOIFKAC;

	private ScrollListChild EMDFAECEFCL;

	private ScrollListChild FEAMEJNNALG;

	private Text APCGOKGBMKG;

	private RectTransform AEEAFLDLLDG;

	private RectTransform ADKIAFLJOLI;

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		BALFKDJCOBC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Description_Task");
		GAPBBEOBNKF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv");
		JHLCGCEPODD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Max");
		ALIDMLDGBGK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_LvChr");
		DDIJEDOJOMC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Reward");
		OHACGDCPPNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name_Stage");
		NPHPHLEEJIO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Content_Stage");
		GFKJCDIECBK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnStart");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		HKOJPDINBFE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnDescription");
		IFBMJMHFBHJ = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpAttributeItem");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		EMDFAECEFCL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content_1");
		FEAMEJNNALG = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content_2");
		APCGOKGBMKG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_StageName");
		AEEAFLDLLDG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mImg_Hong");
		ADKIAFLJOLI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mImg_Hui");
	}

	private void NOBJCPKKCJJ(GameObject PJIBLJBPEAO)
	{
		_ = 3;
		/*Error near IL_0001: Unknown opcode: 0xEC*/;
	}

	private void MBAHNPNHPLH(GameObject PJIBLJBPEAO)
	{
		HOALBBIDICP dataById = LKPKEOCIFAI.PFANBALMIKP.GetDataById(LKJGADKBJFL);
		if (!Singleton<LMKIDGKIIJK>.Instance.NJKCHEDCHIL(LKJGADKBJFL))
		{
			PDNHDPKADLI();
			return;
		}
		if (Singleton<LMKIDGKIIJK>.Instance.MPPHKMCJMAF(LKJGADKBJFL) >= dataById.ACAPCNCFILK)
		{
			PDNHDPKADLI();
			return;
		}
		if (OOIBPELEFIF() >= dataById.ACAPCNCFILK)
		{
			PDNHDPKADLI();
			return;
		}
		MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(64), HOMJKCMHFCE.OEFJKLGKDEC(560019), null, (object BPNAMLNEDMJ) =>
		{
			PDNHDPKADLI();
		}, null, KOOODOBOGBA.OFPKOLFGBEM.SystemPopMessage);
	}

	private void NECGNMNOAGI(int JFDBEBMJNEE, uint JDIOPLGDMBD)
	{
		OENLKIHIJPB.set_Item(JFDBEBMJNEE, JDIOPLGDMBD);
		NOEKCDLJBPP();
	}

	private void KOPBEGBIPAH()
	{
		HOALBBIDICP dataById = LKPKEOCIFAI.PFANBALMIKP.GetDataById(LKJGADKBJFL);
		for (int i = 0; i < dataById.LNACJKKBFCK.Count; i++)
		{
			OMDBBJONJND oMDBBJONJND;
			if (EPAHOLDKHGP.Count <= i)
			{
				oMDBBJONJND = new OMDBBJONJND(IFBMJMHFBHJ.GHHMGPGKEBD());
				EPAHOLDKHGP.Add(oMDBBJONJND);
			}
			else
			{
				oMDBBJONJND = EPAHOLDKHGP.get_Item(i);
			}
			oMDBBJONJND.DOBDKAFNMLP(i, dataById.LNACJKKBFCK[i]);
			oMDBBJONJND.PPCLPDHBEPJ(NECGNMNOAGI);
		}
	}

	[CompilerGenerated]
	private void CPNHPKFKCPP(object BPNAMLNEDMJ)
	{
		PDNHDPKADLI();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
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

	private void ABHNPMLLOKN()
	{
		HOALBBIDICP dataById = LKPKEOCIFAI.PFANBALMIKP.GetDataById(LKJGADKBJFL);
		HNOIJIAPLAD dataById2 = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(dataById.GICFPAGICGE);
		GGOAFPJADHM = HOMJKCMHFCE.JPIBJONFMDH(dataById.GICFPAGICGE);
		if (dataById2 != null)
		{
			APCGOKGBMKG.text = dataById2.FKDGELDHGHP;
			OHACGDCPPNK.text = JPKBLHJDOAI.MEKONCAOKFG(dataById2.MOLMKCBPIAH);
			NPHPHLEEJIO.text = JPKBLHJDOAI.MEKONCAOKFG(dataById2.HGJOJJNDECG);
			BALFKDJCOBC.text = JPKBLHJDOAI.MEKONCAOKFG(dataById2.CKODOHIKMIF);
			ALIDMLDGBGK.text = ((dataById2.EOKOKEOPBGK == 0) ? "" : string.Format(AIAJFFBFIDJ, dataById2.EOKOKEOPBGK));
		}
		if (GGOAFPJADHM != null)
		{
			JHLCGCEPODD.text = string.Format(GDNKPCKMJJC, GGOAFPJADHM.BMHPKCIODBM);
		}
		bool flag = Singleton<LMKIDGKIIJK>.Instance.NJKCHEDCHIL(LKJGADKBJFL);
		Dictionary<uint, int> dictionary = new Dictionary<uint, int>();
		foreach (KeyValuePair<uint, uint> item in dataById.NFHBMIDOHMF)
		{
			if (dictionary.ContainsKey(item.Key))
			{
				dictionary.set_Item(item.Key, dictionary.get_Item(item.Key) + (int)item.Value);
			}
			else
			{
				dictionary.Add(item.Key, (int)item.Value);
			}
		}
		List<uint> list = dictionary.Keys.ToList();
		list.Sort((uint x, uint y) => CPCHHGOFGPK.NDIENLMJBPC(x, y));
		int num = 0;
		foreach (uint item2 in list)
		{
			int iNBEPFFJIJG = dictionary.get_Item(item2);
			MJHJCPICCOD mJHJCPICCOD;
			if (ILGGFPCLDGM.Count <= num)
			{
				mJHJCPICCOD = new MJHJCPICCOD(EMDFAECEFCL.GHHMGPGKEBD());
				ILGGFPCLDGM.Add(mJHJCPICCOD);
			}
			else
			{
				mJHJCPICCOD = ILGGFPCLDGM.get_Item(num);
			}
			mJHJCPICCOD.OEFDOBHINHI(item2, iNBEPFFJIJG, 0L);
			mJHJCPICCOD.EJPEDHAFEKI(!flag);
			mJHJCPICCOD.FJMNGEOGJKF(flag);
			num++;
		}
		bool flag2 = Singleton<LMKIDGKIIJK>.Instance.MPPHKMCJMAF(LKJGADKBJFL) >= dataById.ACAPCNCFILK;
		Dictionary<uint, int> dictionary2 = new Dictionary<uint, int>();
		foreach (KeyValuePair<uint, uint> item3 in dataById.DHMJJNLLCPG)
		{
			if (dictionary2.ContainsKey(item3.Key))
			{
				dictionary2.set_Item(item3.Key, dictionary2.get_Item(item3.Key) + (int)item3.Value);
			}
			else
			{
				dictionary2.Add(item3.Key, (int)item3.Value);
			}
		}
		List<uint> list2 = dictionary2.Keys.ToList();
		list2.Sort((uint x, uint y) => CPCHHGOFGPK.NDIENLMJBPC(x, y));
		num = 0;
		foreach (uint item4 in list2)
		{
			int iNBEPFFJIJG2 = dictionary2.get_Item(item4);
			MJHJCPICCOD mJHJCPICCOD2;
			if (DHGCNILNHAI.Count <= num)
			{
				mJHJCPICCOD2 = new MJHJCPICCOD(FEAMEJNNALG.GHHMGPGKEBD());
				DHGCNILNHAI.Add(mJHJCPICCOD2);
			}
			else
			{
				mJHJCPICCOD2 = DHGCNILNHAI.get_Item(num);
			}
			mJHJCPICCOD2.OEFDOBHINHI(item4, iNBEPFFJIJG2, 0L);
			num++;
			mJHJCPICCOD2.EJPEDHAFEKI(!flag2);
			mJHJCPICCOD2.FJMNGEOGJKF(flag2);
		}
		DJPDBBFCGCE(dataById.GICFPAGICGE);
	}

	private void MPCNKJNKGOL()
	{
	}

	protected override void HEIOIBOCHLK()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected I4, but got Unknown
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)(/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/);
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private int OOIBPELEFIF()
	{
		int num = 0;
		foreach (KeyValuePair<int, uint> item in OENLKIHIJPB)
		{
			if (item.Value != 0)
			{
				MBDIDLLOBNH dataById = LKPKEOCIFAI.JGKICHOOLLD.GetDataById(item.Value);
				num += (int)dataById.CBLHHMLLKCE;
			}
		}
		return num;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		BKLNOBHICGJ();
		ABHNPMLLOKN();
		KOPBEGBIPAH();
		PIHIIEPFGFD();
		MPCNKJNKGOL();
	}

	private void BKLNOBHICGJ()
	{
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = FPACMHCIAJP;
		MHCKECCEIAH.DCCGIKDBLPO(MKFMPMFFOLA).onClick = NOBJCPKKCJJ;
		MHCKECCEIAH.DCCGIKDBLPO(GFKJCDIECBK).onClick = MBAHNPNHPLH;
	}

	private void PIHIIEPFGFD()
	{
		Dictionary<int, uint> dictionary = Singleton<LMKIDGKIIJK>.Instance.HJCHIBKHPEG(LKJGADKBJFL);
		if (dictionary == null || dictionary.Count <= 0)
		{
			return;
		}
		HOALBBIDICP dataById = LKPKEOCIFAI.PFANBALMIKP.GetDataById(LKJGADKBJFL);
		for (int i = 0; i < dataById.LNACJKKBFCK.Count; i++)
		{
			if (i >= EPAHOLDKHGP.Count)
			{
				continue;
			}
			OMDBBJONJND oMDBBJONJND = EPAHOLDKHGP.get_Item(i);
			if (dictionary.ContainsKey(i))
			{
				uint jDIOPLGDMBD = dictionary.get_Item(i);
				if (oMDBBJONJND.PLCKMMNMOFK(i, dataById.LNACJKKBFCK[i], jDIOPLGDMBD))
				{
					HMEPIPEFJFE(i, jDIOPLGDMBD);
				}
			}
		}
	}

	private void DJPDBBFCGCE(uint FHKKMEDHLEG)
	{
		HNOIJIAPLAD dataById = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(FHKKMEDHLEG);
		HHJMIOFNAOC dataById2 = LKPKEOCIFAI.EKAILJAPOFG.GetDataById(dataById.DABMILPHGHA);
		int count = dataById2.CJMNKOPNMGO.Count;
		if (count < AICMGMFABMP.Count)
		{
			for (int i = count; i < AICMGMFABMP.Count; i++)
			{
				AICMGMFABMP.get_Item(i).FPNPPHIPMGF(JLDANEKNAAH: false);
			}
		}
		for (int j = 0; j < count; j++)
		{
			AAMIONOAJFP aAMIONOAJFP;
			if (AICMGMFABMP.Count <= j)
			{
				aAMIONOAJFP = new AAMIONOAJFP(FAALMOIFKAC.GHHMGPGKEBD());
				AICMGMFABMP.Add(aAMIONOAJFP);
			}
			else
			{
				aAMIONOAJFP = AICMGMFABMP.get_Item(j);
			}
			aAMIONOAJFP.FPNPPHIPMGF(JLDANEKNAAH: true);
			KIGIFPPMDJM cLPIBAHMDDP = HOMJKCMHFCE.BCAMEMFLENF(dataById2.CJMNKOPNMGO[j]);
			aAMIONOAJFP.PKBKGFGNFBL(cLPIBAHMDDP, (int)dataById.BDJMJJMOJBK);
			aAMIONOAJFP.ONLKCBEJPPC(NMBFAHLNFFF: true);
		}
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void NOEKCDLJBPP()
	{
		int num = OOIBPELEFIF();
		GAPBBEOBNKF.text = num.ToString();
		HOALBBIDICP dataById = LKPKEOCIFAI.PFANBALMIKP.GetDataById(LKJGADKBJFL);
		DDIJEDOJOMC.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(393017), num, dataById.ACAPCNCFILK);
		AEEAFLDLLDG.gameObject.JMHGAPHAOEO(num < dataById.ACAPCNCFILK);
		ADKIAFLJOLI.gameObject.JMHGAPHAOEO(num >= dataById.ACAPCNCFILK);
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void PDNHDPKADLI()
	{
		Singleton<LMKIDGKIIJK>.Instance.AKKGCIHLJPM(LKJGADKBJFL, OENLKIHIJPB);
		RepeatedField<uint> repeatedField = new RepeatedField<uint>();
		foreach (KeyValuePair<int, uint> item in OENLKIHIJPB)
		{
			if (item.Value != 0)
			{
				repeatedField.Add(item.Value);
			}
		}
		HOALBBIDICP dataById = LKPKEOCIFAI.PFANBALMIKP.GetDataById(LKJGADKBJFL);
		HNOIJIAPLAD dataById2 = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(dataById.GICFPAGICGE);
		uint lKJGADKBJFL = LKJGADKBJFL;
		OJKLJBHFLLF hBPIDIGCCAA = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(dataById2.IHCHOJFOAAJ);
		Singleton<FBMILMFLJFI>.Instance.HHPBMINKLMM(dataById2, hBPIDIGCCAA, lKJGADKBJFL, repeatedField);
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		for (int i = 0; i < ILGGFPCLDGM.Count; i++)
		{
			ILGGFPCLDGM.get_Item(i).MHEEICBDOEE();
		}
		for (int j = 0; j < DHGCNILNHAI.Count; j++)
		{
			DHGCNILNHAI.get_Item(j).MHEEICBDOEE();
		}
		for (int k = 0; k < AICMGMFABMP.Count; k++)
		{
			AICMGMFABMP.get_Item(k).MHEEICBDOEE();
		}
		for (int l = 0; l < EPAHOLDKHGP.Count; l++)
		{
			EPAHOLDKHGP.get_Item(l).MHEEICBDOEE();
		}
		ILGGFPCLDGM.Clear();
		DHGCNILNHAI.Clear();
		AICMGMFABMP.Clear();
		EPAHOLDKHGP.Clear();
	}

	private void HMEPIPEFJFE(int JFDBEBMJNEE, uint JDIOPLGDMBD)
	{
		OENLKIHIJPB.set_Item(JFDBEBMJNEE, JDIOPLGDMBD);
	}

	public FKMGMJANPHK(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		EIJFLKEIEOB = false;
		NGHOELNANMG = false;
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		LKJGADKBJFL = (uint)BLBAOLKJKLI.CEGOMBCLFEM;
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		NOEKCDLJBPP();
		Singleton<LMKIDGKIIJK>.Instance.CDBMFLNGDCK(2);
	}
}
