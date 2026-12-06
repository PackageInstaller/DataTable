using System.Collections.Generic;
using CommonFrameWork;
using Google.Protobuf.Collections;
using LogEngine;

public class LFKMGDBADNM : global::IDMLPJNFGGC<LFKMGDBADNM>
{
	private Dictionary<uint, FHAHFAJODJC> ILEKOCGMDLJ = new Dictionary<uint, FHAHFAJODJC>(5);

	public void FAFJFLFBKCN(uint JDOAEINPJFL, FPMEMJGMAJF JJKNCOLEFOO)
	{
		AOHJCBALOIM dKMPBDOFJNA = new AOHJCBALOIM
		{
			KPHCPDGPJBC = JDOAEINPJFL
		};
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public override void AFKBACPDFDO()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<LMMFEFPFHBJ>(AFKDMDMGOAJ.MsgScActivityDelaySignInGetInfo, HNKNHGBCCGL);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<GAKPNHMHEIL>(AFKDMDMGOAJ.MsgScActivityDelaySignIn, POGMBIIEALD);
	}

	public uint DEONMKLEMOJ(uint BBADBPKMNDA)
	{
		ABODIJCIPCF aBODIJCIPCF = Singleton<AGGGDPHMFMI>.Instance.HMJBLFCBCGG(BBADBPKMNDA);
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(BBADBPKMNDA);
		KBGJHDGKDMN dataById2 = LKPKEOCIFAI.LKPHMDPDHBK.GetDataById(BBADBPKMNDA);
		if (aBODIJCIPCF == null || dataById2 == null || dataById == null)
		{
			return 0u;
		}
		uint num = (uint)aBODIJCIPCF.INGKKACELNO;
		if (dataById.FJOHFBDLKDH != null && dataById.FJOHFBDLKDH.Count > 0)
		{
			num += dataById.FJOHFBDLKDH[0] * 3600;
		}
		return num;
	}

	public override uint FIHBBJAHPIM(uint BBADBPKMNDA)
	{
		if (ILEKOCGMDLJ == null)
		{
			return 0u;
		}
		if (!ONJEFNGPFOB(BBADBPKMNDA))
		{
			return 0u;
		}
		if (ILEKOCGMDLJ.TryGetValue(BBADBPKMNDA, out var value))
		{
			int num = GMBHIFCJCIH(BBADBPKMNDA);
			if (value.APEJLAGPNBJ < num && !value.INGDNGOJBEE)
			{
				return 1u;
			}
			return 0u;
		}
		return 1u;
	}

	public override string JCMFDADMGFG()
	{
		if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0005: Read out of bounds.*/;
	}

	public override void PDMONGPIPCG()
	{
	}

	public override void COOBIHKCEOJ(uint JDOAEINPJFL)
	{
		KFNANFGBDNK dKMPBDOFJNA = new KFNANFGBDNK
		{
			KPHCPDGPJBC = JDOAEINPJFL
		};
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA);
	}

	public override bool KKEACBCCELD(uint BBADBPKMNDA)
	{
		if (ILEKOCGMDLJ.TryGetValue(BBADBPKMNDA, out var value))
		{
			RepeatedField<uint> repeatedField = LKPKEOCIFAI.DGLNCNNFAGD.GetDataById(BBADBPKMNDA).BJHIGAPDGBP;
			return value.APEJLAGPNBJ >= repeatedField.Count;
		}
		return false;
	}

	private int GMBHIFCJCIH(uint BBADBPKMNDA)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0007: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*// 5)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 7.772408535255007E-173;
		/*Error near IL_0010: Unknown opcode: 0x24*/;
	}

	public void HNKNHGBCCGL(LMMFEFPFHBJ FJIJPJEHALB)
	{
		if (ILEKOCGMDLJ == null)
		{
			ILEKOCGMDLJ = new Dictionary<uint, FHAHFAJODJC>();
		}
		if (FJIJPJEHALB != null && FJIJPJEHALB.BAJPKBODDHE != null)
		{
			FHAHFAJODJC value = new FHAHFAJODJC(FJIJPJEHALB.KPHCPDGPJBC, FJIJPJEHALB.BAJPKBODDHE.FGFLJALLNNH, FJIJPJEHALB.BAJPKBODDHE.GHCENHKAJGF);
			ILEKOCGMDLJ.set_Item(FJIJPJEHALB.KPHCPDGPJBC, value);
		}
	}

	public override NKBNNLJBDCN BBEDDENLMAH()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public bool ONJEFNGPFOB(uint BBADBPKMNDA)
	{
		ABODIJCIPCF aBODIJCIPCF = Singleton<AGGGDPHMFMI>.Instance.HMJBLFCBCGG(BBADBPKMNDA);
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(BBADBPKMNDA);
		KBGJHDGKDMN dataById2 = LKPKEOCIFAI.LKPHMDPDHBK.GetDataById(BBADBPKMNDA);
		if (aBODIJCIPCF == null || dataById2 == null || dataById == null)
		{
			return false;
		}
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		uint num2 = 0u;
		if (dataById.FJOHFBDLKDH != null && dataById.FJOHFBDLKDH.Count > 0)
		{
			num2 = (uint)(int)aBODIJCIPCF.INGKKACELNO + dataById.FJOHFBDLKDH[0] * 3600;
		}
		return num >= num2;
	}

	public void POGMBIIEALD(GAKPNHMHEIL FJIJPJEHALB)
	{
		if (FJIJPJEHALB == null || FJIJPJEHALB.BAJPKBODDHE == null)
		{
			return;
		}
		if (ILEKOCGMDLJ == null)
		{
			ILEKOCGMDLJ = new Dictionary<uint, FHAHFAJODJC>();
		}
		if (ILEKOCGMDLJ.ContainsKey(FJIJPJEHALB.KPHCPDGPJBC))
		{
			FHAHFAJODJC fHAHFAJODJC = ILEKOCGMDLJ.get_Item(FJIJPJEHALB.KPHCPDGPJBC);
			if (fHAHFAJODJC != null)
			{
				fHAHFAJODJC.INGDNGOJBEE = FJIJPJEHALB.BAJPKBODDHE.FGFLJALLNNH;
				fHAHFAJODJC.APEJLAGPNBJ = FJIJPJEHALB.BAJPKBODDHE.GHCENHKAJGF;
			}
		}
	}

	public override void FCJANODCMOJ()
	{
	}

	public override void HIEEPMPIBJD()
	{
		ILEKOCGMDLJ?.Clear();
	}

	public override bool EAHDCDDPDIF(uint BBADBPKMNDA)
	{
		KBGJHDGKDMN dataById = LKPKEOCIFAI.LKPHMDPDHBK.GetDataById(BBADBPKMNDA);
		if (dataById == null)
		{
			LoggerHelper.Error($"Activity {BBADBPKMNDA} Not In event_signin.xlsx");
			return false;
		}
		if (dataById.JJNNAHJCANP == 1 && ILEKOCGMDLJ.TryGetValue(BBADBPKMNDA, out var value))
		{
			int num = GMBHIFCJCIH(BBADBPKMNDA);
			bool iNGDNGOJBEE = value.INGDNGOJBEE;
			if (value.APEJLAGPNBJ >= num)
			{
				return !iNGDNGOJBEE;
			}
			return false;
		}
		return false;
	}

	public override void NNMHNLKPCHP()
	{
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<LMMFEFPFHBJ>(AFKDMDMGOAJ.MsgScActivityDelaySignInGetInfo, HNKNHGBCCGL);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<GAKPNHMHEIL>(AFKDMDMGOAJ.MsgScActivityDelaySignIn, POGMBIIEALD);
	}
}
