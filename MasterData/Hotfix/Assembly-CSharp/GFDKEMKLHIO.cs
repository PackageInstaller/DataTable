using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;

public class GFDKEMKLHIO
{
	[CompilerGenerated]
	private sealed class MMDPFLPGLNL
	{
		public GFDKEMKLHIO _003C_003E4__this;

		public int count;

		public bool playFade;

		internal void CJLJJKAMBBM(object _)
		{
			_003C_003E4__this.HEJDAABBFHH.FHFAPLPACHG(count);
			_003C_003E4__this.HEJDAABBFHH.OOBMAFNFHCM();
			if (playFade)
			{
				_003C_003E4__this.HEJDAABBFHH.HCGEOCMKBIB();
			}
			_003C_003E4__this.OAHLHOCDDHE = null;
		}

		public MMDPFLPGLNL()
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
	private sealed class AOPOMCBJCFC
	{
		public GFDKEMKLHIO _003C_003E4__this;

		public int index;

		public AOPOMCBJCFC()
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

		internal void BKLCDEBOFEM(int i, MJHJCPICCOD commonItem)
		{
			_003C_003E4__this.FMHMBPLFBOJ?.Invoke(index, i, commonItem);
		}
	}

	private ELFHGMIKNKC OAHLHOCDDHE;

	private SuperChatScrollerController HEJDAABBFHH;

	private List<LoopListViewItem2ForChat> FJCKKPPFOEF = new List<LoopListViewItem2ForChat>();

	private Action<int, int, MJHJCPICCOD> FMHMBPLFBOJ;

	private Func<int, NOADNCDGBHJ, int> MFKHDMGENBK;

	private void LHHHPBKIBJF(int JFDBEBMJNEE, LoopListViewItem2ForChat OIAPNLFMIFI)
	{
		AOPOMCBJCFC CS_0024_003C_003E8__locals5 = new AOPOMCBJCFC();
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		CS_0024_003C_003E8__locals5.index = JFDBEBMJNEE;
		if (OIAPNLFMIFI.DMLAAAJAFLL is NOADNCDGBHJ nOADNCDGBHJ && MFKHDMGENBK != null)
		{
			int cCFNJIAIHMB = MFKHDMGENBK(CS_0024_003C_003E8__locals5.index, nOADNCDGBHJ);
			nOADNCDGBHJ.PCHJACLDKCP(cCFNJIAIHMB, (int i, MJHJCPICCOD commonItem) =>
			{
				CS_0024_003C_003E8__locals5._003C_003E4__this.FMHMBPLFBOJ?.Invoke(CS_0024_003C_003E8__locals5.index, i, commonItem);
			});
		}
	}

	public void PPMCEJNKMAK()
	{
		HEJDAABBFHH.FHFAPLPACHG(0);
	}

	public void CHMBEHKCGJE(int JFDBEBMJNEE)
	{
		HEJDAABBFHH.NEFJKEMKFAH(JFDBEBMJNEE);
	}

	public void OOBMAFNFHCM()
	{
		for (int i = 0; i < FJCKKPPFOEF.Count; i++)
		{
			LoopListViewItem2ForChat loopListViewItem2ForChat = FJCKKPPFOEF.get_Item(i);
			if (loopListViewItem2ForChat.isActiveAndEnabled)
			{
				LHHHPBKIBJF(loopListViewItem2ForChat.CKBCDPFIMLH, loopListViewItem2ForChat);
			}
		}
	}

	public void CAPEJFELBFA(Action<int, int, MJHJCPICCOD> NEJHCHLEMOH)
	{
		FMHMBPLFBOJ = NEJHCHLEMOH;
	}

	private void PEFEECLIDJG()
	{
		HEJDAABBFHH.FNDPOPNPFMI = GMEFNBIMCGK;
		HEJDAABBFHH.PLPAJEHLGFB = LHHHPBKIBJF;
	}

	public void JPOJIOKHCIC(Func<int, NOADNCDGBHJ, int> OKFDLLPMFNP)
	{
		MFKHDMGENBK = OKFDLLPMFNP;
	}

	private void GMEFNBIMCGK(LoopListViewItem2ForChat OIAPNLFMIFI)
	{
		NOADNCDGBHJ iMBDBDFDNLH = new NOADNCDGBHJ(OIAPNLFMIFI.HEBBAPGFALO);
		OIAPNLFMIFI.DMLAAAJAFLL = iMBDBDFDNLH;
		FJCKKPPFOEF.Add(OIAPNLFMIFI);
	}

	private GFDKEMKLHIO()
	{
	}

	public void FHFAPLPACHG(int CCFNJIAIHMB, bool MOEHOCDECKG = true)
	{
		MMDPFLPGLNL CS_0024_003C_003E8__locals9 = new MMDPFLPGLNL();
		CS_0024_003C_003E8__locals9._003C_003E4__this = this;
		CS_0024_003C_003E8__locals9.count = CCFNJIAIHMB;
		CS_0024_003C_003E8__locals9.playFade = MOEHOCDECKG;
		if (OAHLHOCDDHE != null)
		{
			OAHLHOCDDHE.OFCHJEBIIKP();
			OAHLHOCDDHE = null;
		}
		OAHLHOCDDHE = Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(1, (object _) =>
		{
			CS_0024_003C_003E8__locals9._003C_003E4__this.HEJDAABBFHH.FHFAPLPACHG(CS_0024_003C_003E8__locals9.count);
			CS_0024_003C_003E8__locals9._003C_003E4__this.HEJDAABBFHH.OOBMAFNFHCM();
			if (CS_0024_003C_003E8__locals9.playFade)
			{
				CS_0024_003C_003E8__locals9._003C_003E4__this.HEJDAABBFHH.HCGEOCMKBIB();
			}
			CS_0024_003C_003E8__locals9._003C_003E4__this.OAHLHOCDDHE = null;
		});
	}

	private void AJADEGGCNOK()
	{
		HEJDAABBFHH.FNDPOPNPFMI = null;
		HEJDAABBFHH.PLPAJEHLGFB = null;
	}

	public void GCOIBHGFMOC()
	{
		AJADEGGCNOK();
		for (int i = 0; i < FJCKKPPFOEF.Count; i++)
		{
			if (FJCKKPPFOEF.get_Item(i).DMLAAAJAFLL is NOADNCDGBHJ nOADNCDGBHJ)
			{
				nOADNCDGBHJ.MHEEICBDOEE();
			}
		}
		FJCKKPPFOEF.Clear();
		if (OAHLHOCDDHE != null)
		{
			OAHLHOCDDHE.OFCHJEBIIKP();
			OAHLHOCDDHE = null;
		}
	}

	public static GFDKEMKLHIO CPHAJOBJLKL(SuperChatScrollerController HEJDAABBFHH)
	{
		if (HEJDAABBFHH == null)
		{
			return null;
		}
		GFDKEMKLHIO gFDKEMKLHIO = new GFDKEMKLHIO();
		gFDKEMKLHIO.HEJDAABBFHH = HEJDAABBFHH;
		gFDKEMKLHIO.PEFEECLIDJG();
		return gFDKEMKLHIO;
	}
}
