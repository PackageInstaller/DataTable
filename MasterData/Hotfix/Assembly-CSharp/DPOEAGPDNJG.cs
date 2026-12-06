using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;

public class DPOEAGPDNJG : global::IDMLPJNFGGC<DPOEAGPDNJG>
{
	private uint OFOFPFBDFDE;

	private uint MGHDIOBGPBO;

	public uint CFPDINLKEEA => OFOFPFBDFDE;

	public override void PDMONGPIPCG()
	{
	}

	public override void AFKBACPDFDO()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<POBHCIOOJOL>(AFKDMDMGOAJ.MsgScActivityLotteryInfo, DPDEDIALOPP);
	}

	public override void PLHFJANIKPL()
	{
	}

	public override void HIEEPMPIBJD()
	{
	}

	public override string JCMFDADMGFG()
	{
		return "Main/Activity/Lottery";
	}

	public override void NNMHNLKPCHP()
	{
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<POBHCIOOJOL>(AFKDMDMGOAJ.MsgScActivityLotteryInfo, DPDEDIALOPP);
	}

	public override bool KKEACBCCELD(uint BBADBPKMNDA)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public override uint FIHBBJAHPIM(uint BBADBPKMNDA)
	{
		if (!Singleton<AGGGDPHMFMI>.Instance.PHLDKILCHMB(BBADBPKMNDA, 1))
		{
			return 1u;
		}
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(BBADBPKMNDA);
		RepeatedField<uint> repeatedField = dataById.FJOHFBDLKDH;
		long num = dataById.PJGLDKEOBNI + repeatedField[0] * 3600;
		long num2 = dataById.PJGLDKEOBNI + repeatedField[1] * 3600;
		long num3 = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (num > num3)
		{
			LOLAFOALBFK dataById2 = LKPKEOCIFAI.IPOKMJDIJDK.GetDataById(BBADBPKMNDA);
			RepeatedField<uint> repeatedField2 = LKPKEOCIFAI.OLIINJIEKCA.GetDataById(dataById2.CBOOLGJMJEO).BJHIGAPDGBP;
			uint num4 = 0u;
			uint num5 = 0u;
			foreach (uint item in repeatedField2)
			{
				if (Singleton<JIOGEJPBIEP>.Instance.CLLAIBHOJJE(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.Lottery, item))
				{
					num4++;
				}
				if (LKPKEOCIFAI.HHFIFAJDILM.GetDataById(item).CFPDINLKEEA <= CFPDINLKEEA)
				{
					num5++;
				}
			}
			return num5 - num4;
		}
		if (num2 > num3)
		{
			return 0u;
		}
		if (!Singleton<AGGGDPHMFMI>.Instance.PHLDKILCHMB(BBADBPKMNDA, 2))
		{
			return 1u;
		}
		return 0u;
	}

	public override NKBNNLJBDCN BBEDDENLMAH()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public override bool EAHDCDDPDIF(uint BBADBPKMNDA)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	private void DPDEDIALOPP(POBHCIOOJOL BGDIJMLOPCD)
	{
		foreach (KeyValuePair<uint, JGDIIPFEFFA> item in BGDIJMLOPCD.ICLACCEDHBA)
		{
			MGHDIOBGPBO = item.Key;
			OFOFPFBDFDE = item.Value.OOPCDMFNNIE;
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(PFPGICKPKGL.OnUpdate, null, null);
		LPMJBJNIIGE();
	}

	public override void FCJANODCMOJ()
	{
		if (Singleton<NCKLJKNEGLD>.Instance.DLDODDIOEEN(100059) == 1)
		{
			BAKCFIDJHNH dKMPBDOFJNA = new BAKCFIDJHNH();
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA);
		}
	}

	public uint PNIGIDAHIKB(uint BBADBPKMNDA)
	{
		LOLAFOALBFK dataById = LKPKEOCIFAI.IPOKMJDIJDK.GetDataById(BBADBPKMNDA);
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.OLIINJIEKCA.GetDataById(dataById.CBOOLGJMJEO).BJHIGAPDGBP;
		uint num = 0u;
		foreach (uint item in repeatedField)
		{
			if (Singleton<JIOGEJPBIEP>.Instance.CLLAIBHOJJE(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.Lottery, item))
			{
				num++;
			}
		}
		return num;
	}
}
