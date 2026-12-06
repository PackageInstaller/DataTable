using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;

public class MNLGMLLGCCK : IMHOCDOPHBO
{
	[CompilerGenerated]
	private sealed class EIEDMKEABCN
	{
		public HNOIJIAPLAD stageData;

		public MNLGMLLGCCK _003C_003E4__this;

		internal void LCIOBIIOBOL(int errorCode)
		{
			if (errorCode != -1000001)
			{
				Singleton<FBMILMFLJFI>.Instance.CPJMIPAOJBJ();
				return;
			}
			KECMOMBLHJL.MJCGJPPMLNB(stageData.IHCHOJFOAAJ, POAGNKEACJG.PLOT_POINT, (Action EKKHGACDHMG, bool FFCKJDNJJJE) =>
			{
				_003C_003E4__this.CHPLBNMNKEE();
			});
		}

		public EIEDMKEABCN()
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
	private void IBICBGLNDMM(Action EKKHGACDHMG, bool FFCKJDNJJJE)
	{
		CHPLBNMNKEE();
	}

	protected override void MHEEICBDOEE()
	{
		base.MHEEICBDOEE();
	}

	public MNLGMLLGCCK()
	{
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ < -108)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	protected override void GDFIIIIBNKO()
	{
		base.GDFIIIIBNKO();
		CHPLBNMNKEE();
	}

	private void CHPLBNMNKEE()
	{
		foreach (CNIHEGJDDHA item in Singleton<ANLAMDLLMCM>.Instance.KKAOKJFIOCA())
		{
			EIEDMKEABCN CS_0024_003C_003E8__locals6 = new EIEDMKEABCN();
			CS_0024_003C_003E8__locals6._003C_003E4__this = this;
			if (!Singleton<ANLAMDLLMCM>.Instance.EGPBMIHPMAH(item.IHCHOJFOAAJ))
			{
				continue;
			}
			CS_0024_003C_003E8__locals6.stageData = HOMJKCMHFCE.AFEFBLCNOHI(item.AKLDKDNDKIP);
			OJKLJBHFLLF oJKLJBHFLLF = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(item.AKLDKDNDKIP);
			if (oJKLJBHFLLF != null && oJKLJBHFLLF.IGAHIEELFOG > 0)
			{
				continue;
			}
			if (Singleton<AccountNetCmdHandler>.Instance.AJNIKHOFMBG == JKOOCLMHKOP.StatusBattle)
			{
				Singleton<AccountNetCmdHandler>.Instance.LLBKPOMGMKF(JKOOCLMHKOP.StatusNormal);
			}
			if (item.PAPJDGEPNMB == 2)
			{
				Singleton<MFLIDGNAOFD>.Instance.CIPPLHGGIMD(CS_0024_003C_003E8__locals6.stageData.IHCHOJFOAAJ, HAEDHHEFILE: false, null, (int errorCode) =>
				{
					if (errorCode != -1000001)
					{
						Singleton<FBMILMFLJFI>.Instance.CPJMIPAOJBJ();
					}
					else
					{
						KECMOMBLHJL.MJCGJPPMLNB(CS_0024_003C_003E8__locals6.stageData.IHCHOJFOAAJ, POAGNKEACJG.PLOT_POINT, (Action EKKHGACDHMG, bool FFCKJDNJJJE) =>
						{
							CS_0024_003C_003E8__locals6._003C_003E4__this.CHPLBNMNKEE();
						});
					}
				});
			}
			else
			{
				Singleton<FBMILMFLJFI>.Instance.LIKKNABGLED(CS_0024_003C_003E8__locals6.stageData, oJKLJBHFLLF, item.IHCHOJFOAAJ);
			}
			return;
		}
		Singleton<FBMILMFLJFI>.Instance.CPJMIPAOJBJ(KLPOLAPCBLG: true, KFAEDMADGKO: true);
	}
}
