using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HPEMNPEKEHP : LAFHHMMEIFI
{
	[CompilerGenerated]
	private sealed class GLPONJNMPFK
	{
		public uint partyId;

		public GLPONJNMPFK()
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

		internal void CGNGKGJJJAC(int code)
		{
			if (code == -1000001)
			{
				FPDHLLPDCIB.HNDAONHBICF lCHDHKPOFMB = new FPDHLLPDCIB.HNDAONHBICF(partyId);
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyPartyRecordPanel, lCHDHKPOFMB);
			}
		}
	}

	[CompilerGenerated]
	private sealed class FDDCPGINNDE
	{
		public OJDEJMLFBJN conf;

		public CFOGLNCPGHF data;

		public HPEMNPEKEHP _003C_003E4__this;

		internal void FCIMJHJNDHF(int code)
		{
			if (code == -1000001)
			{
				_003C_003E4__this.AJKEHEMABPP.text = conf.KCMOFNBPBLH.EFBNCCHMFCE;
				_003C_003E4__this.NKAAGIMNAFP.get_Item(0).JCPAMPBACBB(data, conf, 0);
				_003C_003E4__this.NKAAGIMNAFP.get_Item(1).JCPAMPBACBB(data, conf, 1);
				_003C_003E4__this.NKAAGIMNAFP.get_Item(2).JCPAMPBACBB(data, conf, 2);
			}
		}

		public FDDCPGINNDE()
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

	private List<MJHJCPICCOD> JHDGFPINPLC = new List<MJHJCPICCOD>();

	private List<MDDMGJJAIBP> NKAAGIMNAFP = new List<MDDMGJJAIBP>();

	protected string JCONCDCJEBL = "Activity/Lobby/Party2/Img_ActivityLobbyParty2_Num{0}";

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Text EANMNJCIKNF;

	private UICountdown AEAEMNGPIFA;

	private Button MFOACPGPPMN;

	private RectTransform HFGHFMJGDEH;

	private RectTransform ODEIELMOHKJ;

	private Text AJKEHEMABPP;

	private ScrollListChild OLELLMBHFGI;

	private Button JEPLCIEJPFF;

	private RectTransform JEEEKEMGOOE;

	private Image LCHBCFFMCDK;

	private Image JGBDEDKNOMH;

	private Text ALECGJNLLNK;

	private void OKCIDFPCPOB()
	{
		uint[] array = Singleton<AGGGDPHMFMI>.Instance.ACDBAAPEGLC(FNGJOOCFPDL);
		if (array != null)
		{
			for (int i = 0; i < array.Length; i++)
			{
				MJHJCPICCOD mJHJCPICCOD = new MJHJCPICCOD(HFGHFMJGDEH, OCGOGGDCOFE: true);
				OIJFLKHENML oEDJAIAEONJ = HOMJKCMHFCE.OMFPOKKFHHO(array[i]);
				mJHJCPICCOD.GIPDDBFAEND(oEDJAIAEONJ);
				JHDGFPINPLC.Add(mJHJCPICCOD);
			}
		}
	}

	public override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		FFOIIHJFIBC();
	}

	public void MHEEICBDOEE()
	{
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		EANMNJCIKNF = EBPOFLJGDIC.GMBACJEEACH<Text>("mTextFit_Info");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<UICountdown>("mText_Time");
		MFOACPGPPMN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Goto");
		HFGHFMJGDEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Content");
		ODEIELMOHKJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PartyInfo");
		AJKEHEMABPP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_PartyQuestion");
		OLELLMBHFGI = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSLC_PartyAnswers");
		JEPLCIEJPFF = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Record");
		JEEEKEMGOOE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Des");
		LCHBCFFMCDK = EBPOFLJGDIC.GMBACJEEACH<Image>("mImage_TenD");
		JGBDEDKNOMH = EBPOFLJGDIC.GMBACJEEACH<Image>("mImage_OneD");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void PPPODDKFIIB(GameObject PJIBLJBPEAO)
	{
		GLPONJNMPFK CS_0024_003C_003E8__locals4 = new GLPONJNMPFK();
		CS_0024_003C_003E8__locals4.partyId = Singleton<ELCLECKEIGP>.Instance.KPCPCCBPCLA();
		if (CS_0024_003C_003E8__locals4.partyId == 0)
		{
			return;
		}
		Singleton<NFEBLKDCHJI>.Instance.JEBEDOJOAEM(CS_0024_003C_003E8__locals4.partyId, (int code) =>
		{
			if (code == -1000001)
			{
				FPDHLLPDCIB.HNDAONHBICF lCHDHKPOFMB = new FPDHLLPDCIB.HNDAONHBICF(CS_0024_003C_003E8__locals4.partyId);
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyPartyRecordPanel, lCHDHKPOFMB);
			}
		});
	}

	private void FFOIIHJFIBC()
	{
		for (int num = JHDGFPINPLC.Count - 1; num >= 0; num--)
		{
			JHDGFPINPLC.get_Item(num).MHEEICBDOEE();
		}
		JHDGFPINPLC.Clear();
	}

	protected virtual void AGIGMAGLPOC()
	{
		uint num = Singleton<ELCLECKEIGP>.Instance.KPCPCCBPCLA();
		if (num != 0)
		{
			uint num2 = 0u;
			PGHHLLCJJJH dataById = LKPKEOCIFAI.EBBBJOHEIII.GetDataById(num);
			Dictionary<uint, CFOGLNCPGHF> dictionary = Singleton<NFEBLKDCHJI>.Instance.OAEIBMFIPKK(num);
			int num3 = 0;
			for (int i = 0; i < dataById.MHPJKALLJHA.Count; i++)
			{
				uint num4 = dataById.MHPJKALLJHA[i];
				foreach (KeyValuePair<uint, CFOGLNCPGHF> item in dictionary)
				{
					if (item.Value.DMHCKOJOPNN == num4 && item.Value.BNGMEMKFBKJ > 0)
					{
						num2 = num4;
						num3 = i + 1;
					}
				}
			}
			if (num3 > 0)
			{
				if (JGBDEDKNOMH != null && LCHBCFFMCDK != null)
				{
					string cLPIBAHMDDP = string.Format(JCONCDCJEBL, num3 % 10);
					string cLPIBAHMDDP2 = string.Format(JCONCDCJEBL, num3 / 10);
					JGBDEDKNOMH.sprite = APCFNMEIDEM.ELMBHNGLMGJ(cLPIBAHMDDP);
					LCHBCFFMCDK.sprite = APCFNMEIDEM.ELMBHNGLMGJ(cLPIBAHMDDP2);
				}
				if (ALECGJNLLNK != null)
				{
					ALECGJNLLNK.text = string.Format(num3.ToString("D2"));
				}
			}
			if (num2 != 0)
			{
				FDDCPGINNDE CS_0024_003C_003E8__locals21 = new FDDCPGINNDE();
				CS_0024_003C_003E8__locals21._003C_003E4__this = this;
				ODEIELMOHKJ.KJKHOEOBEPE(JLDANEKNAAH: true);
				JEPLCIEJPFF.KJKHOEOBEPE(JLDANEKNAAH: true);
				JEEEKEMGOOE.KJKHOEOBEPE(JLDANEKNAAH: false);
				CS_0024_003C_003E8__locals21.conf = LKPKEOCIFAI.OMFGPANNOFJ.GetDataById(num2);
				CS_0024_003C_003E8__locals21.data = Singleton<NFEBLKDCHJI>.Instance.EHCCFMPBLHH(num, num2);
				AJKEHEMABPP.text = CS_0024_003C_003E8__locals21.conf.KCMOFNBPBLH.EFBNCCHMFCE;
				Singleton<NFEBLKDCHJI>.Instance.JEBEDOJOAEM(num, (int code) =>
				{
					if (code == -1000001)
					{
						CS_0024_003C_003E8__locals21._003C_003E4__this.AJKEHEMABPP.text = CS_0024_003C_003E8__locals21.conf.KCMOFNBPBLH.EFBNCCHMFCE;
						CS_0024_003C_003E8__locals21._003C_003E4__this.NKAAGIMNAFP.get_Item(0).JCPAMPBACBB(CS_0024_003C_003E8__locals21.data, CS_0024_003C_003E8__locals21.conf, 0);
						CS_0024_003C_003E8__locals21._003C_003E4__this.NKAAGIMNAFP.get_Item(1).JCPAMPBACBB(CS_0024_003C_003E8__locals21.data, CS_0024_003C_003E8__locals21.conf, 1);
						CS_0024_003C_003E8__locals21._003C_003E4__this.NKAAGIMNAFP.get_Item(2).JCPAMPBACBB(CS_0024_003C_003E8__locals21.data, CS_0024_003C_003E8__locals21.conf, 2);
					}
				});
				NKAAGIMNAFP.get_Item(0).JCPAMPBACBB(CS_0024_003C_003E8__locals21.data, CS_0024_003C_003E8__locals21.conf, 0);
				NKAAGIMNAFP.get_Item(1).JCPAMPBACBB(CS_0024_003C_003E8__locals21.data, CS_0024_003C_003E8__locals21.conf, 1);
				NKAAGIMNAFP.get_Item(2).JCPAMPBACBB(CS_0024_003C_003E8__locals21.data, CS_0024_003C_003E8__locals21.conf, 2);
				return;
			}
		}
		ODEIELMOHKJ.KJKHOEOBEPE(JLDANEKNAAH: false);
		JEPLCIEJPFF.KJKHOEOBEPE(JLDANEKNAAH: false);
		JEEEKEMGOOE.KJKHOEOBEPE(JLDANEKNAAH: true);
	}

	public override GameObject PJAAFIACCHN()
	{
		return IIOABMACGMK.gameObject;
	}

	public override void OHFINPJHGHO()
	{
		base.OHFINPJHGHO();
		PPLLHILLAJP();
	}

	private void NFAMDIMLLCC(GameObject PJIBLJBPEAO)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ * 3 == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000a: Stack underflow*/ < /*Error near IL_000a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 6;
		/*Error: End of method reached without returning.*/;
	}

	public HPEMNPEKEHP(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		for (int i = 0; i < 3; i++)
		{
			NKAAGIMNAFP.Add(new MDDMGJJAIBP(OLELLMBHFGI.GHHMGPGKEBD()));
		}
	}

	private void PPLLHILLAJP()
	{
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(FNGJOOCFPDL);
		DCLHIBHKHKB.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
		AEAEMNGPIFA.GMBABDPHHIL(DFENLGALDEA);
		EANMNJCIKNF.text = dataById.CKDEHPPKOEB.EFBNCCHMFCE;
		FFOIIHJFIBC();
		OKCIDFPCPOB();
		AGIGMAGLPOC();
		MHCKECCEIAH.DCCGIKDBLPO(MFOACPGPPMN).onClick = NFAMDIMLLCC;
		MHCKECCEIAH.DCCGIKDBLPO(JEPLCIEJPFF).onClick = PPPODDKFIIB;
	}
}
