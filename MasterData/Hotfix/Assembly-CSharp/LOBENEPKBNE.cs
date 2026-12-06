using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using TMPro;

public class LOBENEPKBNE : INMFMEFPLDH
{
	[CompilerGenerated]
	private sealed class FKEBLBIOCOL
	{
		public string captured;

		public LOBENEPKBNE _003C_003E4__this;

		internal void CPNDNLOENBC()
		{
			_003C_003E4__this.EIMLIMJHBIE(captured);
		}

		public FKEBLBIOCOL()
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

	private const float APPKPNDLFFN = 250f;

	private const int EMBLHAJNDJI = 64;

	private readonly CFBHFDKHMPL DPHKIJKNJMH;

	private readonly Action IKPLOLAPOMA;

	private readonly OPECCPMHBLH HIFGGCNLOJH;

	private void EIMLIMJHBIE(string AIAFJJENNMK)
	{
		HIFGGCNLOJH.HCNACLAIJAB(DPHKIJKNJMH, AIAFJJENNMK);
		if (IKPLOLAPOMA != null)
		{
			IKPLOLAPOMA();
		}
	}

	public LOBENEPKBNE(CFBHFDKHMPL PAPJDGEPNMB, Action FIDMNMMCLJI)
	{
		DPHKIJKNJMH = PAPJDGEPNMB;
		IKPLOLAPOMA = FIDMNMMCLJI;
		HIFGGCNLOJH = OPECCPMHBLH.PALIFCKHMGC();
	}

	private static string IFPGGNFBDKI(string AIAFJJENNMK)
	{
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(AIAFJJENNMK);
		if (fileNameWithoutExtension.Length <= 64)
		{
			return fileNameWithoutExtension;
		}
		return fileNameWithoutExtension.Substring(0, 63) + "…";
	}

	public void LCDPGLOIAGK(PDKKCMKOBFH ILNNHDBMNMF)
	{
		List<string> list = HIFGGCNLOJH.NKKAEACPOKF(DPHKIJKNJMH);
		if (list.Count == 0)
		{
			ILNNHDBMNMF.ODABMLGKIBL(OPECCPMHBLH.OPPEDEJLOLG(DPHKIJKNJMH), 12, GFHFGNBNGKC.IIKACOPPOAI);
			return;
		}
		using (ILNNHDBMNMF.CPKMPFHDBDO(250f))
		{
			for (int i = 0; i < list.Count; i++)
			{
				FKEBLBIOCOL CS_0024_003C_003E8__locals5 = new FKEBLBIOCOL();
				CS_0024_003C_003E8__locals5._003C_003E4__this = this;
				CS_0024_003C_003E8__locals5.captured = list.get_Item(i);
				ILNNHDBMNMF.EFDKONBCKGP(IFPGGNFBDKI(CS_0024_003C_003E8__locals5.captured), () =>
				{
					CS_0024_003C_003E8__locals5._003C_003E4__this.EIMLIMJHBIE(CS_0024_003C_003E8__locals5.captured);
				}, TextAlignmentOptions.Left, 8f);
			}
		}
	}
}
