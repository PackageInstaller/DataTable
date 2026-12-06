using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;

public class IFJDJAGJNEB : Singleton<IFJDJAGJNEB>
{
	[CompilerGenerated]
	private sealed class OEKJNMMJKII
	{
		public uint type;

		public IFJDJAGJNEB _003C_003E4__this;

		internal int KFLGFCENABD(MFIGHDBBMCJ _)
		{
			return _003C_003E4__this.JGACKOEGNMF(type);
		}

		public OEKJNMMJKII()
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

		internal int PIPHILENKGM(MFIGHDBBMCJ _)
		{
			return _003C_003E4__this.FILJJONDFKN(type);
		}
	}

	public void LPGHBBNLIFA()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(35012u, IJPODGDABOP);
		Singleton<MessageSystemEx>.Instance.AddListener(6001u, KLLEGNMELOJ);
		Singleton<MessageSystemEx>.Instance.AddListener(6009u, KLLEGNMELOJ);
		Singleton<MessageSystemEx>.Instance.AddListener(6007u, GNDOFDGADAB);
		Singleton<MessageSystemEx>.Instance.AddListener(6011u, GNDOFDGADAB);
	}

	private void IJPODGDABOP(DNJBEJGCEKM IHIJNGMLPPK)
	{
		long count = LKPKEOCIFAI.PMFGEMHKDJF.Count;
		for (int i = 0; i < count; i++)
		{
			OEKJNMMJKII CS_0024_003C_003E8__locals8 = new OEKJNMMJKII();
			CS_0024_003C_003E8__locals8._003C_003E4__this = this;
			KHJCKAEIBGJ dataByIndex = LKPKEOCIFAI.PMFGEMHKDJF.GetDataByIndex(i);
			CS_0024_003C_003E8__locals8.type = dataByIndex.NLCEOGLCJCH;
			string jOKMLKMJMFD = DIMDDAKHCEB.BDJKEFIIEMC(CS_0024_003C_003E8__locals8.type);
			Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB(jOKMLKMJMFD, (MFIGHDBBMCJ _) => CS_0024_003C_003E8__locals8._003C_003E4__this.JGACKOEGNMF(CS_0024_003C_003E8__locals8.type));
			Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN(jOKMLKMJMFD);
			jOKMLKMJMFD = DIMDDAKHCEB.JBLGPBCFJFH(CS_0024_003C_003E8__locals8.type);
			Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB(jOKMLKMJMFD, (MFIGHDBBMCJ _) => CS_0024_003C_003E8__locals8._003C_003E4__this.FILJJONDFKN(CS_0024_003C_003E8__locals8.type));
			Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN(jOKMLKMJMFD);
		}
	}

	private void GNDOFDGADAB(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if ((uint)IHIJNGMLPPK.PGLIFEADPLM == 53)
		{
			long count = LKPKEOCIFAI.HJDBIIEGKDE.Count;
			for (int i = 0; i < count; i++)
			{
				string jOKMLKMJMFD = DIMDDAKHCEB.JBLGPBCFJFH(LKPKEOCIFAI.HJDBIIEGKDE.GetDataByIndex(i).OBMPCABEPHF);
				Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN(jOKMLKMJMFD);
			}
		}
	}

	public bool HPIBHMKLOAG(uint IHCHOJFOAAJ)
	{
		return PGCDLFJOLEL.OOCOIBFDPPE("PastStageReadState_{0}", 0, IHCHOJFOAAJ) <= 0;
	}

	public void HIEEPMPIBJD()
	{
		long count = LKPKEOCIFAI.PMFGEMHKDJF.Count;
		for (int i = 0; i < count; i++)
		{
			uint pAPJDGEPNMB = LKPKEOCIFAI.PMFGEMHKDJF.GetDataByIndex(i).NLCEOGLCJCH;
			Singleton<EDKIFPKEJCF>.Instance.BPPPLLEIOLJ(DIMDDAKHCEB.BDJKEFIIEMC(pAPJDGEPNMB));
			Singleton<EDKIFPKEJCF>.Instance.BPPPLLEIOLJ(DIMDDAKHCEB.JBLGPBCFJFH(pAPJDGEPNMB));
		}
	}

	public void PFKMCJFHFIP(uint IHCHOJFOAAJ)
	{
		if (HPIBHMKLOAG(IHCHOJFOAAJ))
		{
			CMBFPNALIKG dataById = LKPKEOCIFAI.GFLKGBHNDDD.GetDataById(IHCHOJFOAAJ);
			PGCDLFJOLEL.JLMFMPLFJFL("PastStageReadState_{0}", 1, IHCHOJFOAAJ);
			Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN(DIMDDAKHCEB.BDJKEFIIEMC(dataById.PAPJDGEPNMB));
		}
	}

	private int JGACKOEGNMF(uint PAPJDGEPNMB)
	{
		KHJCKAEIBGJ dataById = LKPKEOCIFAI.PMFGEMHKDJF.GetDataById(PAPJDGEPNMB);
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			if (HPIBHMKLOAG(dataById.BJHIGAPDGBP[i]))
			{
				return 1;
			}
		}
		return 0;
	}

	private void KLLEGNMELOJ(DNJBEJGCEKM IHIJNGMLPPK)
	{
		long count = LKPKEOCIFAI.HJDBIIEGKDE.Count;
		for (int i = 0; i < count; i++)
		{
			string jOKMLKMJMFD = DIMDDAKHCEB.JBLGPBCFJFH(LKPKEOCIFAI.PMFGEMHKDJF.GetDataByIndex(i).NLCEOGLCJCH);
			Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN(jOKMLKMJMFD);
		}
	}

	public int FILJJONDFKN(uint PAPJDGEPNMB)
	{
		HGBJNCBHLCJ dataById = LKPKEOCIFAI.HJDBIIEGKDE.GetDataById(PAPJDGEPNMB);
		if (dataById == null)
		{
			return 0;
		}
		int num = 0;
		foreach (uint item in dataById.BJHIGAPDGBP)
		{
			bool flag = Singleton<JIOGEJPBIEP>.Instance.PJJEOBAKIAN(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.PastEventStage, item);
			bool flag2 = Singleton<JIOGEJPBIEP>.Instance.PFFEHNLGLAG(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.PastEventStage, item);
			if (flag && !flag2)
			{
				num++;
			}
		}
		return num;
	}

	public void BCFPBHNMAOC()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(35012u, IJPODGDABOP);
		Singleton<MessageSystemEx>.Instance.RemoveListener(6001u, KLLEGNMELOJ);
		Singleton<MessageSystemEx>.Instance.RemoveListener(6009u, KLLEGNMELOJ);
		Singleton<MessageSystemEx>.Instance.RemoveListener(6011u, GNDOFDGADAB);
		Singleton<MessageSystemEx>.Instance.RemoveListener(6007u, GNDOFDGADAB);
	}
}
