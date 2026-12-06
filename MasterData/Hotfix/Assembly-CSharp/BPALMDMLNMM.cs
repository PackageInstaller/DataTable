using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;
using LogEngine;

public class BPALMDMLNMM : Singleton<BPALMDMLNMM>
{
	[CompilerGenerated]
	private sealed class AOAJNBOBDHA
	{
		public GCAMDDBFMEA currInform;

		public BPALMDMLNMM _003C_003E4__this;

		public uint key;

		public AOAJNBOBDHA()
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
	private sealed class DKLJAHOHAMF
	{
		public long lastTime;

		public AOAJNBOBDHA CS_0024_003C_003E8__locals1;

		public DKLJAHOHAMF()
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

		internal void ENFLKBAFDBG(object o2)
		{
			LoggerHelper.Info("热更Tip" + lastTime + " " + CS_0024_003C_003E8__locals1.currInform.NBJEHICDHHH);
			PDOCNHDPILG.LJOPELOONCL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(65), CS_0024_003C_003E8__locals1.currInform.NBJEHICDHHH));
			CS_0024_003C_003E8__locals1._003C_003E4__this.PEIEIOMAKFM.Remove(CS_0024_003C_003E8__locals1.key);
			CS_0024_003C_003E8__locals1._003C_003E4__this.PBPBDHKNNMH();
		}
	}

	private MapField<uint, GCAMDDBFMEA> PEIEIOMAKFM;

	private AJKNCHEJGEA IGGJIGCDGHA;

	public void HIEEPMPIBJD()
	{
		PEIEIOMAKFM = null;
		PBPBDHKNNMH();
	}

	public void DHANMJGGAFN()
	{
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<NBHIEIEBHOG>(AFKDMDMGOAJ.MsgScHotfixNoticeSync, CPEEAMKFKEO);
	}

	public void LPGHBBNLIFA()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<NBHIEIEBHOG>(AFKDMDMGOAJ.MsgScHotfixNoticeSync, CPEEAMKFKEO);
	}

	private void PBPBDHKNNMH()
	{
		AOAJNBOBDHA aOAJNBOBDHA = new AOAJNBOBDHA();
		aOAJNBOBDHA._003C_003E4__this = this;
		if (IGGJIGCDGHA != null)
		{
			LoggerHelper.Info("停止热更倒计时");
			IGGJIGCDGHA.OFCHJEBIIKP();
			IGGJIGCDGHA = null;
		}
		aOAJNBOBDHA.currInform = null;
		aOAJNBOBDHA.key = 0u;
		if (PEIEIOMAKFM != null)
		{
			foreach (KeyValuePair<uint, GCAMDDBFMEA> item in PEIEIOMAKFM)
			{
				if (item.Value.JGBOPJGLHIM >= DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() && (aOAJNBOBDHA.currInform == null || aOAJNBOBDHA.currInform.JGBOPJGLHIM > item.Value.JGBOPJGLHIM))
				{
					aOAJNBOBDHA.currInform = item.Value;
					aOAJNBOBDHA.key = item.Key;
				}
			}
		}
		if (aOAJNBOBDHA.currInform != null)
		{
			DKLJAHOHAMF CS_0024_003C_003E8__locals11 = new DKLJAHOHAMF();
			CS_0024_003C_003E8__locals11.CS_0024_003C_003E8__locals1 = aOAJNBOBDHA;
			CS_0024_003C_003E8__locals11.lastTime = CS_0024_003C_003E8__locals11.CS_0024_003C_003E8__locals1.currInform.JGBOPJGLHIM - DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
			LoggerHelper.Info("热更倒计时启动" + CS_0024_003C_003E8__locals11.lastTime);
			IGGJIGCDGHA = Singleton<GIFAMAJJIJH>.Instance.JGLPFCOJFHL(CS_0024_003C_003E8__locals11.lastTime, (object o2) =>
			{
				LoggerHelper.Info("热更Tip" + CS_0024_003C_003E8__locals11.lastTime + " " + CS_0024_003C_003E8__locals11.CS_0024_003C_003E8__locals1.currInform.NBJEHICDHHH);
				PDOCNHDPILG.LJOPELOONCL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(65), CS_0024_003C_003E8__locals11.CS_0024_003C_003E8__locals1.currInform.NBJEHICDHHH));
				CS_0024_003C_003E8__locals11.CS_0024_003C_003E8__locals1._003C_003E4__this.PEIEIOMAKFM.Remove(CS_0024_003C_003E8__locals11.CS_0024_003C_003E8__locals1.key);
				CS_0024_003C_003E8__locals11.CS_0024_003C_003E8__locals1._003C_003E4__this.PBPBDHKNNMH();
			});
		}
	}

	private void CPEEAMKFKEO(NBHIEIEBHOG DCAPJGFNDFA)
	{
		PEIEIOMAKFM = DCAPJGFNDFA.EDDPKIBLOND;
		PBPBDHKNNMH();
	}
}
