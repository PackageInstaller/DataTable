using System;
using System.Runtime.CompilerServices;
using System.Threading;
using CommonFrameWork;

public class CKCHGMELCHC : BLBBEJCIHBF, BFOEJOFNAPB, BKDIKBOHMPD
{
	[CompilerGenerated]
	private sealed class FPPFNNNKODF
	{
		public CKCHGMELCHC _003C_003E4__this;

		public uint prevId;

		internal void MLJJHKDJAIF()
		{
			_003C_003E4__this.IIDBKIDFILH?.Invoke(prevId);
		}

		public FPPFNNNKODF()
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

	private Action<uint> IIDBKIDFILH;

	[CompilerGenerated]
	private DMLBPMDHABO GDOILKANOHI__BackingField;

	public DMLBPMDHABO BADCBGPKNCM
	{
		[CompilerGenerated]
		get
		{
			return GDOILKANOHI__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GDOILKANOHI__BackingField = value;
		}
	}

	public void BJPGHFMJBIP(Action<uint> JJKNCOLEFOO)
	{
		IIDBKIDFILH = JJKNCOLEFOO;
	}

	public CKCHGMELCHC(uint JIIPEPEMJPO)
	{
		NJEGBHOINFP nJEGBHOINFP = new NJEGBHOINFP();
		nJEGBHOINFP.PKBKGFGNFBL(JIIPEPEMJPO);
		BADCBGPKNCM = nJEGBHOINFP;
	}

	public async void CIACOGHIOHE()
	{
		FPPFNNNKODF CS_0024_003C_003E8__locals4 = new FPPFNNNKODF();
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP jDHFDOCGBMJ = BADCBGPKNCM.JDHFDOCGBMJ;
		uint questId = BADCBGPKNCM.BJHIGAPDGBP;
		bool flag = Singleton<JIOGEJPBIEP>.Instance.PJJEOBAKIAN(jDHFDOCGBMJ, questId);
		bool flag2 = Singleton<JIOGEJPBIEP>.Instance.PFFEHNLGLAG(jDHFDOCGBMJ, questId);
		if (!(!flag | flag2) && (await OGOCIJPIFPC.KJPKCHKOFOC(jDHFDOCGBMJ, questId, CancellationToken.None)).Item2.PDGJBGCPCDD())
		{
			CS_0024_003C_003E8__locals4.prevId = questId;
			PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(null, () =>
			{
				CS_0024_003C_003E8__locals4._003C_003E4__this.IIDBKIDFILH?.Invoke(CS_0024_003C_003E8__locals4.prevId);
			}, EGNEOBEKBEO: true);
			await Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ).LFCIBIJEMJO(CancellationToken.None);
		}
	}
}
