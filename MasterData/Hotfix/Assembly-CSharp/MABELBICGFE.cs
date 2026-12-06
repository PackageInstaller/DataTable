using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;

public class MABELBICGFE : CNIGJLLFHJL
{
	[CompilerGenerated]
	private sealed class JJNAOGHECEC
	{
		public JBMCOJOIJKO.FNFAPNNDOMG.HNAFMFPLIFC.NEGJIGMKIEN.BEPFMHLBBOM result;

		internal void FHNEBGJLKHM(object o)
		{
			MLOBFBNHHHG lCHDHKPOFMB = new MLOBFBNHHHG((result.KPKKJEPOBKD == null || result.KPKKJEPOBKD.Count == 0) ? 1 : 2, result.EKBDOEHHIKL, null, result.KMJFHKHIHJC, result.KNJOBLKPBAO);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIActivityTourSlotsDialog, lCHDHKPOFMB);
		}

		public JJNAOGHECEC()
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

	public uint DLJMAMKMBKA;

	public uint HLHKEFEJCOJ;

	protected override void MHEEICBDOEE()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(LNMNGHLKAMN.OnConfirmEvent, LCJPHCHEHGO);
	}

	private void LCJPHCHEHGO(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if ((JBMCOJOIJKO.FNFAPNNDOMG.PMBOGKDFDJP)DKMPBDOFJNA.PGLIFEADPLM == JBMCOJOIJKO.FNFAPNNDOMG.PMBOGKDFDJP.MiniGameSlot)
		{
			HOBJOPKIAIN();
		}
	}

	protected override void EANFJGHKCNK()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(LNMNGHLKAMN.OnConfirmEvent, LCJPHCHEHGO);
		if (HLHKEFEJCOJ == 5)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnActorReactionChat, DLJMAMKMBKA, KNEIEALBCIK.LECPLDOLIBO.SlotRankMax);
		}
	}

	protected override void HPEMFOAJBLD(JBMCOJOIJKO.FNFAPNNDOMG.HNAFMFPLIFC.NEGJIGMKIEN.BEPFMHLBBOM PLDNADKNAIA)
	{
		JJNAOGHECEC CS_0024_003C_003E8__locals9 = new JJNAOGHECEC();
		CS_0024_003C_003E8__locals9.result = PLDNADKNAIA;
		DLJMAMKMBKA = CS_0024_003C_003E8__locals9.result.KKGEHCPMFDC;
		CGDHPKGCMEG dataById = LKPKEOCIFAI.CJEBKEMLJOF.GetDataById(CS_0024_003C_003E8__locals9.result.KMJFHKHIHJC);
		HLHKEFEJCOJ = dataById.IILPPJKCLIO;
		if (DLJMAMKMBKA != 0)
		{
			string content = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(410254), LKPKEOCIFAI.EKGPIOGKFNM.GetDataById(5L)?.LOFOELMBDBM.EFBNCCHMFCE);
			Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnAIEventUpdate, DLJMAMKMBKA, content);
			if (CS_0024_003C_003E8__locals9.result.KNJOBLKPBAO != 0)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnAIEventUpdate, DLJMAMKMBKA, HOMJKCMHFCE.OEFJKLGKDEC(410260));
			}
			HOBJOPKIAIN();
		}
		else
		{
			Singleton<MessageSystemEx>.Instance.AddListener(LNMNGHLKAMN.OnConfirmEvent, LCJPHCHEHGO);
			Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.BlockActivityTourMainPanel, null, null);
			Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.HideCommandPanel, null, null);
			IGEEDENCGJL(0.1f, (object o) =>
			{
				MLOBFBNHHHG lCHDHKPOFMB = new MLOBFBNHHHG((CS_0024_003C_003E8__locals9.result.KPKKJEPOBKD == null || CS_0024_003C_003E8__locals9.result.KPKKJEPOBKD.Count == 0) ? 1 : 2, CS_0024_003C_003E8__locals9.result.EKBDOEHHIKL, null, CS_0024_003C_003E8__locals9.result.KMJFHKHIHJC, CS_0024_003C_003E8__locals9.result.KNJOBLKPBAO);
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIActivityTourSlotsDialog, lCHDHKPOFMB);
			});
		}
	}
}
