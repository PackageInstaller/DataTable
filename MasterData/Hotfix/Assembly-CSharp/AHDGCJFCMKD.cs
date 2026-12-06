using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;

public class AHDGCJFCMKD : IHAJHKNEJLN.GCEEOBPEALE
{
	[CompilerGenerated]
	private sealed class MKOPBHBGKNJ
	{
		public EOICOPLMKAL gunData;

		public AHDGCJFCMKD _003C_003E4__this;

		public MKOPBHBGKNJ()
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
	private sealed class OBALPPBGKMD
	{
		public HBNAENDIDKG modeConfig;

		public HGMCBKNLAEM weaponConfig;

		public string modelAssets;

		public MKOPBHBGKNJ CS_0024_003C_003E8__locals1;

		internal void FHNEBGJLKHM(FPMAOCPFJND result)
		{
			if (!result.NKLKCJCOOIE)
			{
				DPAAPGDMIKK dPCBLCEADPL = DPAAPGDMIKK.HOHCDIKOPPK(CS_0024_003C_003E8__locals1.gunData.BOHJCMEPBHO, CS_0024_003C_003E8__locals1.gunData.DHANAGEHHOM.HJAMBANEMFE);
				ONKBFMIIJCA.LLLBBHNNOIP(result.LJOKKHADJFE, result.GMBKEIFHFIC, modeConfig, weaponConfig, dPCBLCEADPL);
			}
			CS_0024_003C_003E8__locals1._003C_003E4__this.LGJPCKHJJJD.Remove(modelAssets);
		}

		public OBALPPBGKMD()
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

	private HashSet<EOICOPLMKAL> NEEBPPIPBBP = new HashSet<EOICOPLMKAL>();

	private HashSet<string> LGJPCKHJJJD = new HashSet<string>();

	protected override bool HPEMFOAJBLD()
	{
		using (HashSet<EOICOPLMKAL>.Enumerator enumerator = NEEBPPIPBBP.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				MKOPBHBGKNJ mKOPBHBGKNJ = new MKOPBHBGKNJ();
				mKOPBHBGKNJ._003C_003E4__this = this;
				mKOPBHBGKNJ.gunData = enumerator.Current;
				OBALPPBGKMD CS_0024_003C_003E8__locals20 = new OBALPPBGKMD();
				CS_0024_003C_003E8__locals20.CS_0024_003C_003E8__locals1 = mKOPBHBGKNJ;
				if (CS_0024_003C_003E8__locals20.CS_0024_003C_003E8__locals1.gunData.BJHIGAPDGBP <= 0)
				{
					continue;
				}
				CS_0024_003C_003E8__locals20.modeConfig = HOMJKCMHFCE.NMLFEMACNPN(CS_0024_003C_003E8__locals20.CS_0024_003C_003E8__locals1.gunData.DHHOFLAJEIH);
				CS_0024_003C_003E8__locals20.weaponConfig = CS_0024_003C_003E8__locals20.CS_0024_003C_003E8__locals1.gunData.GOOJKACKHMK.HGMCBKNLAEM;
				CS_0024_003C_003E8__locals20.modelAssets = Singleton<JIHMNDGPNMF>.Instance.JECEFMFGDIA(CS_0024_003C_003E8__locals20.modeConfig, CS_0024_003C_003E8__locals20.CS_0024_003C_003E8__locals1.gunData.GEHDGIPELJC);
				string text = ONKBFMIIJCA.NAFMHKIJNHO(CS_0024_003C_003E8__locals20.weaponConfig);
				DMAIBPDOCDD.IDGNLGOPFCO.EJMLGJGJEKE(CS_0024_003C_003E8__locals20.modelAssets, OLOEHHMJKBF.PoolStrategy_TimeRelease, new NHEGBAKNBNO(CS_0024_003C_003E8__locals20.modelAssets, IFBGPBINBAJ: true));
				DMAIBPDOCDD.IDGNLGOPFCO.EJMLGJGJEKE(text, OLOEHHMJKBF.PoolStrategy_TimeRelease, new NHEGBAKNBNO(text, IFBGPBINBAJ: true));
				LGJPCKHJJJD.Add(CS_0024_003C_003E8__locals20.modelAssets);
				DMAIBPDOCDD.IDGNLGOPFCO.IDJLLAONGIH(CS_0024_003C_003E8__locals20.modelAssets, 1, 1, (FPMAOCPFJND result) =>
				{
					if (!result.NKLKCJCOOIE)
					{
						DPAAPGDMIKK dPCBLCEADPL = DPAAPGDMIKK.HOHCDIKOPPK(CS_0024_003C_003E8__locals20.CS_0024_003C_003E8__locals1.gunData.BOHJCMEPBHO, CS_0024_003C_003E8__locals20.CS_0024_003C_003E8__locals1.gunData.DHANAGEHHOM.HJAMBANEMFE);
						ONKBFMIIJCA.LLLBBHNNOIP(result.LJOKKHADJFE, result.GMBKEIFHFIC, CS_0024_003C_003E8__locals20.modeConfig, CS_0024_003C_003E8__locals20.weaponConfig, dPCBLCEADPL);
					}
					CS_0024_003C_003E8__locals20.CS_0024_003C_003E8__locals1._003C_003E4__this.LGJPCKHJJJD.Remove(CS_0024_003C_003E8__locals20.modelAssets);
				});
				DMAIBPDOCDD.IDGNLGOPFCO.IDJLLAONGIH(text, 1, 1);
			}
		}
		return true;
	}

	public AHDGCJFCMKD(Dictionary<uint, JFDMGCFOLLO> DMLAAAJAFLL, uint JGLKDGCIIFO)
	{
		EAAJALKOHIH = 40f;
		JFOIFGNFLPH = "角色预加载";
		foreach (JFDMGCFOLLO value in DMLAAAJAFLL.Values)
		{
			if (value.OMPKIALFHKL != JGLKDGCIIFO)
			{
				NEEBPPIPBBP.Add(value.GOIGHHDIENL);
			}
		}
	}

	protected override bool ICAOIJDCJDO()
	{
		if (LGJPCKHJJJD.Count > 0)
		{
			return GHBEGOKKOIM() > 20f;
		}
		return true;
	}

	protected override bool MLGPBBBLFPD()
	{
		return true;
	}
}
