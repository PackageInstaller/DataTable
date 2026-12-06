using System.Runtime.CompilerServices;
using CommonFrameWork;
using LogEngine;

public static class PMHNEKNEIIC
{
	[CompilerGenerated]
	private sealed class HCAFMEFPOFB
	{
		public DHINCIELGNC storeExchangeData;

		public uint leftTag;

		public HCAFMEFPOFB()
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
	private sealed class BOAGPIHIGLE
	{
		public AMIFOLALMAD storeSideTagData;

		public HCAFMEFPOFB CS_0024_003C_003E8__locals1;

		public BOAGPIHIGLE()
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

		internal void BFPFJGPIAIF(int _)
		{
			PMFKKOLKOEO.LEAPIPKKACH lCHDHKPOFMB = BHNJBFBONNG(CS_0024_003C_003E8__locals1.storeExchangeData, CS_0024_003C_003E8__locals1.leftTag, storeSideTagData);
			Singleton<KOOODOBOGBA>.Instance.COEDIAPMHBB(LODPNJFOIBN.UIStorePanelV2_Clone, lCHDHKPOFMB);
		}
	}

	private static PMFKKOLKOEO.LEAPIPKKACH BHNJBFBONNG(DHINCIELGNC OHOMHJMHJFB, uint CPFJJAHHJDB, AMIFOLALMAD DIMAFMBMHJP)
	{
		return new PMFKKOLKOEO.LEAPIPKKACH
		{
			MICMKHPPDJB = DIMAFMBMHJP.JABNBEOGMJE,
			IALKBGCDBPM = CPFJJAHHJDB,
			NINHHMJAJCI = DIMAFMBMHJP.GOEBBCOMNFP[0],
			MBAKCFBFOND = (OHOMHJMHJFB.NLCEOGLCJCH == 1)
		};
	}

	public static void AOHHKJIGLMJ(DHINCIELGNC OHOMHJMHJFB, uint CPFJJAHHJDB = 0u)
	{
		HCAFMEFPOFB hCAFMEFPOFB = new HCAFMEFPOFB();
		hCAFMEFPOFB.storeExchangeData = OHOMHJMHJFB;
		hCAFMEFPOFB.leftTag = CPFJJAHHJDB;
		if (hCAFMEFPOFB.storeExchangeData == null)
		{
			LoggerHelper.Error("[Store]传入的商城易物所数据为空，无法打开对应商城界面。");
			return;
		}
		if (hCAFMEFPOFB.storeExchangeData.HADLJHNHFNC != 0)
		{
			DALANANJKPD dataById = LKPKEOCIFAI.FHBIFFBLIIF.GetDataById(hCAFMEFPOFB.storeExchangeData.HADLJHNHFNC);
			MFNFLIEADHP mFNFLIEADHP = null;
			if (dataById != null)
			{
				long num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
				for (int i = 0; i < dataById.FOPMADAGIDE.Count; i++)
				{
					KCGABDGICPG dataById2 = LKPKEOCIFAI.JLFLFIOBJGF.GetDataById(dataById.FOPMADAGIDE[i], ignoreEmpty: true);
					if (dataById2 != null)
					{
						FIIHKPPPKLA dataById3 = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(dataById2.JCBIJCJMMHJ, ignoreEmpty: true);
						if (dataById3 != null && num >= dataById3.PJGLDKEOBNI && num < dataById3.DPNEGCDHJHI)
						{
							mFNFLIEADHP = LKPKEOCIFAI.ACLKNDNHHOK.GetDataById(dataById2.FNFIJGALEAC, ignoreEmpty: true);
							break;
						}
					}
				}
				if (mFNFLIEADHP != null)
				{
					PMFKKOLKOEO.LEAPIPKKACH lEAPIPKKACH = new PMFKKOLKOEO.LEAPIPKKACH();
					if (mFNFLIEADHP.JFGMAJNDNND.TryGetValue(11001u, out var value))
					{
						lEAPIPKKACH.MICMKHPPDJB = value;
						lEAPIPKKACH.AEOFEGLOJEC = hCAFMEFPOFB.storeExchangeData.HADLJHNHFNC;
						lEAPIPKKACH.IALKBGCDBPM = hCAFMEFPOFB.leftTag;
						lEAPIPKKACH.MBAKCFBFOND = hCAFMEFPOFB.storeExchangeData.NLCEOGLCJCH == 1;
					}
					else
					{
						LoggerHelper.Error($"Can't find storeType for id:{hCAFMEFPOFB.storeExchangeData.BJHIGAPDGBP}");
					}
					Singleton<KOOODOBOGBA>.Instance.COEDIAPMHBB(LODPNJFOIBN.UIStorePanelV2_Clone, lEAPIPKKACH);
				}
				else
				{
					LoggerHelper.Error($"activityModuleData == null for id:{hCAFMEFPOFB.storeExchangeData.BJHIGAPDGBP}");
				}
			}
			else
			{
				LoggerHelper.Error($"activityConfig == null for id:{hCAFMEFPOFB.storeExchangeData.BJHIGAPDGBP}");
			}
			return;
		}
		BOAGPIHIGLE CS_0024_003C_003E8__locals23 = new BOAGPIHIGLE();
		CS_0024_003C_003E8__locals23.CS_0024_003C_003E8__locals1 = hCAFMEFPOFB;
		if (CS_0024_003C_003E8__locals23.CS_0024_003C_003E8__locals1.leftTag == 0)
		{
			CS_0024_003C_003E8__locals23.CS_0024_003C_003E8__locals1.leftTag = CS_0024_003C_003E8__locals23.CS_0024_003C_003E8__locals1.storeExchangeData.PFMLOCBADPK[0];
		}
		CS_0024_003C_003E8__locals23.storeSideTagData = LKPKEOCIFAI.DAAJOIMGFPN.GetDataById(CS_0024_003C_003E8__locals23.CS_0024_003C_003E8__locals1.leftTag);
		if (CS_0024_003C_003E8__locals23.storeSideTagData == null)
		{
			CS_0024_003C_003E8__locals23.CS_0024_003C_003E8__locals1.leftTag = CS_0024_003C_003E8__locals23.CS_0024_003C_003E8__locals1.storeExchangeData.PFMLOCBADPK[0];
			CS_0024_003C_003E8__locals23.storeSideTagData = LKPKEOCIFAI.DAAJOIMGFPN.GetDataById(CS_0024_003C_003E8__locals23.CS_0024_003C_003E8__locals1.leftTag);
		}
		if (CS_0024_003C_003E8__locals23.storeSideTagData.JABNBEOGMJE == 13)
		{
			if (Singleton<AccountNetCmdHandler>.Instance.BPBIPLODGKL() == 0)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(390300));
				return;
			}
			Singleton<BGOLELMCJCK>.Instance.MLJBPCKPDEN((int _) =>
			{
				PMFKKOLKOEO.LEAPIPKKACH lCHDHKPOFMB3 = BHNJBFBONNG(CS_0024_003C_003E8__locals23.CS_0024_003C_003E8__locals1.storeExchangeData, CS_0024_003C_003E8__locals23.CS_0024_003C_003E8__locals1.leftTag, CS_0024_003C_003E8__locals23.storeSideTagData);
				Singleton<KOOODOBOGBA>.Instance.COEDIAPMHBB(LODPNJFOIBN.UIStorePanelV2_Clone, lCHDHKPOFMB3);
			});
		}
		else if (CS_0024_003C_003E8__locals23.storeSideTagData.JABNBEOGMJE == 17)
		{
			CS_0024_003C_003E8__locals23.storeSideTagData = LKPKEOCIFAI.DAAJOIMGFPN.GetDataById(1005L);
			PMFKKOLKOEO.LEAPIPKKACH lCHDHKPOFMB = BHNJBFBONNG(CS_0024_003C_003E8__locals23.CS_0024_003C_003E8__locals1.storeExchangeData, CS_0024_003C_003E8__locals23.CS_0024_003C_003E8__locals1.leftTag, CS_0024_003C_003E8__locals23.storeSideTagData);
			Singleton<KOOODOBOGBA>.Instance.COEDIAPMHBB(LODPNJFOIBN.UIStoreFurniturePanel, lCHDHKPOFMB);
		}
		else
		{
			PMFKKOLKOEO.LEAPIPKKACH lCHDHKPOFMB2 = BHNJBFBONNG(CS_0024_003C_003E8__locals23.CS_0024_003C_003E8__locals1.storeExchangeData, CS_0024_003C_003E8__locals23.CS_0024_003C_003E8__locals1.leftTag, CS_0024_003C_003E8__locals23.storeSideTagData);
			Singleton<KOOODOBOGBA>.Instance.COEDIAPMHBB(LODPNJFOIBN.UIStorePanelV2_Clone, lCHDHKPOFMB2);
		}
	}
}
