using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;

public class OKFGMLFEPHC : global::IDMLPJNFGGC<OKFGMLFEPHC>
{
	[CompilerGenerated]
	private sealed class LNAFEDELMCL
	{
		public uint id;

		internal void ENFKLMBFLME(int errorCode)
		{
			if (errorCode == -1000001)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.SnsFollowLog, null, id);
			}
		}

		public LNAFEDELMCL()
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

	private MapField<uint, GEAEPJCBPKE> KAHMFODFOIB = new MapField<uint, GEAEPJCBPKE>();

	private void KFGCBBDHHIG(OBKAPNAOOHE FJIJPJEHALB)
	{
		if (!KAHMFODFOIB.ContainsKey(FJIJPJEHALB.BJHIGAPDGBP))
		{
			KAHMFODFOIB[FJIJPJEHALB.BJHIGAPDGBP] = new GEAEPJCBPKE();
		}
		KAHMFODFOIB[FJIJPJEHALB.BJHIGAPDGBP].BFNMHCFDELN = NMKOLJCEHFA.Getted;
	}

	public override bool KKEACBCCELD(uint BBADBPKMNDA)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public override uint FIHBBJAHPIM(uint BBADBPKMNDA)
	{
		if (!MCDLHOJKAPB(BBADBPKMNDA))
		{
			return 1u;
		}
		return 0u;
	}

	public override string JCMFDADMGFG()
	{
		return "Main/Activity/Guiding";
	}

	private void IHEIIJHPLEK(MLJNHGCGKOF FJIJPJEHALB)
	{
		if (!KAHMFODFOIB.ContainsKey(FJIJPJEHALB.BJHIGAPDGBP))
		{
			KAHMFODFOIB[FJIJPJEHALB.BJHIGAPDGBP] = new GEAEPJCBPKE();
		}
		KAHMFODFOIB[FJIJPJEHALB.BJHIGAPDGBP].BFNMHCFDELN = NMKOLJCEHFA.Checked;
	}

	public override void NNMHNLKPCHP()
	{
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<NIBAFBIJAEJ>(AFKDMDMGOAJ.MsgScActivityGetMedium, CBDLDAKMFCP);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<OBKAPNAOOHE>(AFKDMDMGOAJ.MsgScActivityGetMediumReward, KFGCBBDHHIG);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<MLJNHGCGKOF>(AFKDMDMGOAJ.MsgScActivityMediumRewardCanGet, IHEIIJHPLEK);
	}

	private void CBDLDAKMFCP(NIBAFBIJAEJ FJIJPJEHALB)
	{
		KAHMFODFOIB = FJIJPJEHALB.HENIOGOGFOI;
	}

	public override bool EAHDCDDPDIF(uint BBADBPKMNDA)
	{
		if (KAHMFODFOIB != null)
		{
			foreach (KeyValuePair<uint, GEAEPJCBPKE> item in KAHMFODFOIB)
			{
				if (item.Value.BFNMHCFDELN != NMKOLJCEHFA.Getted)
				{
					return false;
				}
			}
		}
		List<ONFEOKGDFMJ> list = LKPKEOCIFAI.FJJFDMJOEPA.GetList();
		if (KAHMFODFOIB == null)
		{
			return true;
		}
		foreach (ONFEOKGDFMJ item2 in list)
		{
			if (!KAHMFODFOIB.ContainsKey(item2.IHCHOJFOAAJ))
			{
				return false;
			}
		}
		return true;
	}

	public void HNHJEDFHEEP(uint IHCHOJFOAAJ)
	{
		PlayerPrefs.SetInt("MediumViewed_" + Singleton<AccountNetCmdHandler>.Instance.GetUID() + "_" + IHCHOJFOAAJ, 1);
	}

	public void CPJNPGFKAED(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		KLADHBOHKNF dKMPBDOFJNA = new KLADHBOHKNF();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public GEAEPJCBPKE ONGIAJCCOKF(uint IHCHOJFOAAJ)
	{
		if (KAHMFODFOIB != null && KAHMFODFOIB.ContainsKey(IHCHOJFOAAJ))
		{
			return KAHMFODFOIB[IHCHOJFOAAJ];
		}
		return null;
	}

	public override void PLHFJANIKPL()
	{
	}

	public override void AFKBACPDFDO()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<NIBAFBIJAEJ>(AFKDMDMGOAJ.MsgScActivityGetMedium, CBDLDAKMFCP);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<OBKAPNAOOHE>(AFKDMDMGOAJ.MsgScActivityGetMediumReward, KFGCBBDHHIG);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<MLJNHGCGKOF>(AFKDMDMGOAJ.MsgScActivityMediumRewardCanGet, IHEIIJHPLEK);
	}

	public override void PDMONGPIPCG()
	{
	}

	public override NKBNNLJBDCN BBEDDENLMAH()
	{
		/*Error: Read out of bounds.*/;
	}

	public override void FCJANODCMOJ()
	{
		CPJNPGFKAED();
	}

	public void DIMELHONMOK()
	{
		uint num = Singleton<AGGGDPHMFMI>.Instance.KENOIEPMJFP(NKBNNLJBDCN.Guiding);
		if (num != 0)
		{
			Singleton<AGGGDPHMFMI>.Instance.CBIOEBBOBEL(num, 1);
			LPMJBJNIIGE();
		}
	}

	public void NIONDGBPGCG(Image PAAGKCEAOCH)
	{
		Texture2D texture2D = new Texture2D((int)PAAGKCEAOCH.sprite.rect.width, (int)PAAGKCEAOCH.sprite.rect.height);
		Color[] pixels = PAAGKCEAOCH.sprite.texture.GetPixels(0, 0, (int)PAAGKCEAOCH.sprite.rect.width, (int)PAAGKCEAOCH.sprite.rect.height);
		texture2D.SetPixels(pixels);
		texture2D.Apply();
		texture2D.EncodeToPNG();
		_ = Application.persistentDataPath;
	}

	public override void HIEEPMPIBJD()
	{
	}

	public bool EOGLFFGCAAF(uint IHCHOJFOAAJ)
	{
		return PlayerPrefs.HasKey("MediumViewed_" + Singleton<AccountNetCmdHandler>.Instance.GetUID() + "_" + IHCHOJFOAAJ);
	}

	public bool MCDLHOJKAPB(uint BBADBPKMNDA)
	{
		_ = 4;
		/*Error near IL_0001: Unknown opcode: 0xBB*/;
	}

	public void MHJMNKAIKIP(uint IHCHOJFOAAJ, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		LNAFEDELMCL CS_0024_003C_003E8__locals3 = new LNAFEDELMCL();
		CS_0024_003C_003E8__locals3.id = IHCHOJFOAAJ;
		JJKNCOLEFOO = (FPMEMJGMAJF)Delegate.Combine(JJKNCOLEFOO, (FPMEMJGMAJF)((int errorCode) =>
		{
			if (errorCode == -1000001)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.SnsFollowLog, null, CS_0024_003C_003E8__locals3.id);
			}
		}));
		FJDNLGOKJKC fJDNLGOKJKC = new FJDNLGOKJKC();
		fJDNLGOKJKC.BJHIGAPDGBP = CS_0024_003C_003E8__locals3.id;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(fJDNLGOKJKC, JJKNCOLEFOO);
	}
}
