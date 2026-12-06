using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;

public class MBJCAAAKCFH
{
	[CompilerGenerated]
	private sealed class IOKLHOIICLF
	{
		public uint topTag;

		public MBJCAAAKCFH _003C_003E4__this;

		internal int PDBCHIGAAGO(MFIGHDBBMCJ info)
		{
			return _003C_003E4__this.LPNHKCCNPGF(info, topTag);
		}

		public IOKLHOIICLF()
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

		internal int KPDGEIKHKCH(MFIGHDBBMCJ info)
		{
			return _003C_003E4__this.AHKKJPPNCID(info, topTag);
		}
	}

	private static uint GGCGHLEGMFC = 1u;

	private Dictionary<uint, List<uint>> CNLIMCJJOFG = new Dictionary<uint, List<uint>>();

	private AJKNCHEJGEA PJLNJOOEAPG;

	public string JBFCGPLIIDK(uint BNNMHPAMBPG)
	{
		return $"Main/Store/LeftTab_{BNNMHPAMBPG}";
	}

	public bool NFILJDCEMCK(uint NMMIHBFINLM)
	{
		return GGCGHLEGMFC == NMMIHBFINLM;
	}

	public bool GFEFEKIACJG(uint LBDGPDDJFGL)
	{
		LDLDDKKCPLH lDLDDKKCPLH = Singleton<OILGONAIODM>.Instance.KBAOOIEIGHE(LBDGPDDJFGL);
		if (lDLDDKKCPLH == null)
		{
			return false;
		}
		return ECLPOCIJHAE(lDLDDKKCPLH);
	}

	public string MBOKCNOCCIG(uint BNNMHPAMBPG, uint OAPBDPNMAFI)
	{
		return $"Main/Store/LeftTab_{BNNMHPAMBPG}/TopTab_{OAPBDPNMAFI}";
	}

	public bool ECLPOCIJHAE(uint LBDGPDDJFGL)
	{
		LDLDDKKCPLH dMLAAAJAFLL = Singleton<OILGONAIODM>.Instance.KBAOOIEIGHE(LBDGPDDJFGL);
		return ECLPOCIJHAE(dMLAAAJAFLL);
	}

	public void PNALCCADLEG(LDLDDKKCPLH DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL != null && ECLPOCIJHAE(DMLAAAJAFLL))
		{
			PGCDLFJOLEL.JLMFMPLFJFL($"StoreGoodsNewMarkClear_{DMLAAAJAFLL.IHCHOJFOAAJ}", (int)DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD());
			MPLJGPKLBMA(DMLAAAJAFLL.IHCHOJFOAAJ);
		}
	}

	private void CENKPBNELDK(DNJBEJGCEKM IHIJNGMLPPK)
	{
		EBGFGDGPJPE();
	}

	public string MGOOJFKGHOB(uint BNNMHPAMBPG)
	{
		return $"Main/Store/LeftTab_NewGoods_{BNNMHPAMBPG}";
	}

	private int AHKKJPPNCID(MFIGHDBBMCJ CBJNHMPKKCN, uint OAPBDPNMAFI)
	{
		AHCAKHPDHFF dataById = LKPKEOCIFAI.KLIAADNFOLL.GetDataById(OAPBDPNMAFI);
		if (dataById == null || dataById.BJHIGAPDGBP == null)
		{
			return 0;
		}
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			if (GFEFEKIACJG(dataById.BJHIGAPDGBP[i]))
			{
				return 1;
			}
		}
		return 0;
	}

	private void EBGFGDGPJPE()
	{
		HDNJLPJHINA dataById = LKPKEOCIFAI.GHLBACFFLLH.GetDataById(1L);
		if (dataById != null)
		{
			for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
			{
				string jOKMLKMJMFD = MGOOJFKGHOB(dataById.BJHIGAPDGBP[i]);
				Singleton<EDKIFPKEJCF>.Instance.NIHOFCBKNGI(jOKMLKMJMFD);
			}
		}
	}

	public void MPLJGPKLBMA(uint LBDGPDDJFGL)
	{
		KHLHEMECDPM dataById = LKPKEOCIFAI.GFPDNAOJING.GetDataById(LBDGPDDJFGL);
		if (!CNLIMCJJOFG.TryGetValue(dataById.LCHEENAAGGA, out var value))
		{
			return;
		}
		for (int i = 0; i < value.Count; i++)
		{
			uint num = value.get_Item(i);
			if (LKPKEOCIFAI.DAAJOIMGFPN.GetDataById(num).MDDMEIPDLPC)
			{
				string jOKMLKMJMFD = POGMIBNMEJP(num, dataById.LCHEENAAGGA);
				Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN(jOKMLKMJMFD);
			}
		}
	}

	public void DFCBJJPEPBK(uint MGAFECDCLGH)
	{
		AHCAKHPDHFF dataById = LKPKEOCIFAI.KLIAADNFOLL.GetDataById(MGAFECDCLGH);
		if (dataById == null)
		{
			return;
		}
		bool flag = false;
		int iMBDBDFDNLH = (int)DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			uint num = dataById.BJHIGAPDGBP[i];
			if (ECLPOCIJHAE(num))
			{
				PGCDLFJOLEL.JLMFMPLFJFL($"StoreGoodsNewMarkClear_{num}", iMBDBDFDNLH);
				flag = true;
			}
		}
		if (!flag || !CNLIMCJJOFG.TryGetValue(MGAFECDCLGH, out var value))
		{
			return;
		}
		for (int j = 0; j < value.Count; j++)
		{
			uint num2 = value.get_Item(j);
			if (LKPKEOCIFAI.DAAJOIMGFPN.GetDataById(num2).MDDMEIPDLPC)
			{
				string jOKMLKMJMFD = POGMIBNMEJP(num2, MGAFECDCLGH);
				Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN(jOKMLKMJMFD);
			}
		}
	}

	public void GKJKHJFOKIF(uint LBDGPDDJFGL)
	{
		KHLHEMECDPM dataById = LKPKEOCIFAI.GFPDNAOJING.GetDataById(LBDGPDDJFGL);
		if (CNLIMCJJOFG.TryGetValue(dataById.LCHEENAAGGA, out var value))
		{
			for (int i = 0; i < value.Count; i++)
			{
				uint bNNMHPAMBPG = value.get_Item(i);
				string jOKMLKMJMFD = MBOKCNOCCIG(bNNMHPAMBPG, dataById.LCHEENAAGGA);
				Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN(jOKMLKMJMFD);
			}
		}
	}

	public void HIEEPMPIBJD()
	{
		HGMMDLKIBHD dataById = LKPKEOCIFAI.ELPMJIAEALO.GetDataById(GGCGHLEGMFC);
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			AMIFOLALMAD dataById2 = LKPKEOCIFAI.DAAJOIMGFPN.GetDataById(dataById.BJHIGAPDGBP[i]);
			for (int j = 0; j < dataById2.OINKMJNEJLD.Count; j++)
			{
				uint bNNMHPAMBPG = dataById2.IHCHOJFOAAJ;
				uint oAPBDPNMAFI = dataById2.OINKMJNEJLD[j];
				string jOKMLKMJMFD = MBOKCNOCCIG(bNNMHPAMBPG, oAPBDPNMAFI);
				Singleton<EDKIFPKEJCF>.Instance.BPPPLLEIOLJ(jOKMLKMJMFD);
				if (dataById2.MDDMEIPDLPC)
				{
					string jOKMLKMJMFD2 = POGMIBNMEJP(bNNMHPAMBPG, oAPBDPNMAFI);
					Singleton<EDKIFPKEJCF>.Instance.BPPPLLEIOLJ(jOKMLKMJMFD2);
				}
			}
		}
		CNLIMCJJOFG.Clear();
		if (PJLNJOOEAPG != null)
		{
			Singleton<GIFAMAJJIJH>.Instance.LACFIFENPBK(PJLNJOOEAPG);
			PJLNJOOEAPG = null;
		}
		Singleton<MessageSystemEx>.Instance.RemoveListener(5014u, CENKPBNELDK);
	}

	[CompilerGenerated]
	private void FJPCJNNIPHK(object NAPOICNDPCB)
	{
		CPJKAHEOHJM();
	}

	public int DOJFMNLNJDP(uint BNNMHPAMBPG, uint OAPBDPNMAFI)
	{
		string jOKMLKMJMFD = POGMIBNMEJP(BNNMHPAMBPG, OAPBDPNMAFI);
		return Singleton<EDKIFPKEJCF>.Instance.KNNDKJODPIM(jOKMLKMJMFD);
	}

	private void CPJKAHEOHJM()
	{
		EBGFGDGPJPE();
		EFBLJBFICHM();
	}

	private int LPNHKCCNPGF(MFIGHDBBMCJ CBJNHMPKKCN, uint OAPBDPNMAFI)
	{
		return Singleton<OILGONAIODM>.Instance.LNNNPKDHHJG(OAPBDPNMAFI);
	}

	public string POGMIBNMEJP(uint BNNMHPAMBPG, uint OAPBDPNMAFI)
	{
		return $"Main/Store/LeftTab_NewGoods_{BNNMHPAMBPG}/TopTab_{OAPBDPNMAFI}";
	}

	public bool ECLPOCIJHAE(LDLDDKKCPLH DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL == null)
		{
			return false;
		}
		int num = (int)DMLAAAJAFLL.MNHAHNPNCGH;
		if (PGCDLFJOLEL.OOCOIBFDPPE($"StoreGoodsNewMarkClear_{DMLAAAJAFLL.IHCHOJFOAAJ}", 0) >= num)
		{
			return false;
		}
		if (DMLAAAJAFLL.NGIAOPAAMNG() || DMLAAAJAFLL.NABCGPPIHOL())
		{
			return false;
		}
		if (!DMLAAAJAFLL.NFMJLLHLHJE())
		{
			return false;
		}
		int num2 = ODINMLFOCOO();
		int num3 = (int)DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() - num;
		if (num3 >= 0 && num3 < num2)
		{
			return true;
		}
		return false;
	}

	private int ODINMLFOCOO()
	{
		return LKPKEOCIFAI.HJEOEEHIBHG.IDEHBFOCAIL * 86400;
	}

	private void EFBLJBFICHM()
	{
		HDNJLPJHINA dataById = LKPKEOCIFAI.GHLBACFFLLH.GetDataById(1L);
		if (dataById == null)
		{
			return;
		}
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		uint num2 = 0u;
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			AMIFOLALMAD dataById2 = LKPKEOCIFAI.DAAJOIMGFPN.GetDataById(dataById.BJHIGAPDGBP[i]);
			for (int j = 0; j < dataById2.OINKMJNEJLD.Count; j++)
			{
				uint num3 = dataById2.OINKMJNEJLD[j];
				AHCAKHPDHFF dataById3 = LKPKEOCIFAI.KLIAADNFOLL.GetDataById(num3);
				if (dataById3 == null)
				{
					continue;
				}
				for (int k = 0; k < dataById3.BJHIGAPDGBP.Count; k++)
				{
					LDLDDKKCPLH lDLDDKKCPLH = Singleton<OILGONAIODM>.Instance.ELPNKPBEDFN(dataById3.BJHIGAPDGBP[k]);
					if (lDLDDKKCPLH.MNHAHNPNCGH > num && (lDLDDKKCPLH.MNHAHNPNCGH < num2 || num2 == 0))
					{
						num2 = (uint)lDLDDKKCPLH.MNHAHNPNCGH;
					}
					if (ECLPOCIJHAE(lDLDDKKCPLH))
					{
						int num4 = ODINMLFOCOO() + (int)lDLDDKKCPLH.MNHAHNPNCGH;
						if (num4 > num && (num4 < num2 || num2 == 0))
						{
							num2 = (uint)num4;
						}
					}
				}
			}
		}
		if (num2 > num)
		{
			uint num5 = num2 - num;
			PJLNJOOEAPG = Singleton<GIFAMAJJIJH>.Instance.JGLPFCOJFHL(num5, (object NAPOICNDPCB) =>
			{
				CPJKAHEOHJM();
			});
		}
	}

	public void LPGHBBNLIFA()
	{
		HIEEPMPIBJD();
		HGMMDLKIBHD dataById = LKPKEOCIFAI.ELPMJIAEALO.GetDataById(GGCGHLEGMFC);
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			AMIFOLALMAD dataById2 = LKPKEOCIFAI.DAAJOIMGFPN.GetDataById(dataById.BJHIGAPDGBP[i]);
			for (int j = 0; j < dataById2.OINKMJNEJLD.Count; j++)
			{
				IOKLHOIICLF CS_0024_003C_003E8__locals10 = new IOKLHOIICLF();
				CS_0024_003C_003E8__locals10._003C_003E4__this = this;
				uint num = dataById2.IHCHOJFOAAJ;
				CS_0024_003C_003E8__locals10.topTag = dataById2.OINKMJNEJLD[j];
				if (!CNLIMCJJOFG.TryGetValue(CS_0024_003C_003E8__locals10.topTag, out var value))
				{
					value = new List<uint>();
					CNLIMCJJOFG.Add(CS_0024_003C_003E8__locals10.topTag, value);
				}
				value.Add(num);
				string jOKMLKMJMFD = MBOKCNOCCIG(num, CS_0024_003C_003E8__locals10.topTag);
				Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB(jOKMLKMJMFD, (MFIGHDBBMCJ info) => CS_0024_003C_003E8__locals10._003C_003E4__this.LPNHKCCNPGF(info, CS_0024_003C_003E8__locals10.topTag));
				Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN(jOKMLKMJMFD);
				if (dataById2.MDDMEIPDLPC)
				{
					string jOKMLKMJMFD2 = POGMIBNMEJP(num, CS_0024_003C_003E8__locals10.topTag);
					Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB(jOKMLKMJMFD2, (MFIGHDBBMCJ info) => CS_0024_003C_003E8__locals10._003C_003E4__this.AHKKJPPNCID(info, CS_0024_003C_003E8__locals10.topTag));
					Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN(jOKMLKMJMFD2);
				}
			}
		}
		EFBLJBFICHM();
		Singleton<MessageSystemEx>.Instance.AddListener(5014u, CENKPBNELDK);
	}
}
