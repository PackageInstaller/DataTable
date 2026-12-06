using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class IEIKKIAMDII
{
	[CompilerGenerated]
	private sealed class LIBPFNLFIAC
	{
		public IEIKKIAMDII _003C_003E4__this;

		public int id;

		internal void CCHFJHFLJLE(float ptc)
		{
			_003C_003E4__this.HNNPDBNDKAL(id, (int)ptc);
		}

		public LIBPFNLFIAC()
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

	private static readonly int HNIODFAEJAP = 1;

	private static readonly int NOGDPPJIFNF = 2;

	private readonly List<AMNFKBNDFOA> AFNGPMOHCIG = new List<AMNFKBNDFOA>();

	public bool BDGOPDJJDBE
	{
		get
		{
			if (NCLIFGJMABN.KMAGMOFBKMM())
			{
				return NCLIFGJMABN.KOBBBMPPEBC();
			}
			return false;
		}
	}

	public void PCPEGGNLDLG()
	{
	}

	private void HNNPDBNDKAL(int IHCHOJFOAAJ, int IMBDBDFDNLH)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ <= /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0007: Unknown opcode: 0xE8*/;
	}

	private MIPGMOJKKFA.GJLHJGOCJNJ IJCNLPHBLKK(int IHCHOJFOAAJ)
	{
		LIBPFNLFIAC CS_0024_003C_003E8__locals5 = new LIBPFNLFIAC();
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		CS_0024_003C_003E8__locals5.id = IHCHOJFOAAJ;
		List<string> list = new List<string>();
		list.Add(HOMJKCMHFCE.OEFJKLGKDEC(710027));
		if (NDLPBGGFIIO.GOMHEDIDMLM())
		{
			list.Add(HOMJKCMHFCE.OEFJKLGKDEC(710028));
		}
		return new MIPGMOJKKFA.GJLHJGOCJNJ
		{
			IHCHOJFOAAJ = CS_0024_003C_003E8__locals5.id,
			PAPJDGEPNMB = 2,
			FGNENDIPBHM = (float ptc) =>
			{
				CS_0024_003C_003E8__locals5._003C_003E4__this.HNNPDBNDKAL(CS_0024_003C_003E8__locals5.id, (int)ptc);
			},
			JPFCMHEDDEJ = list,
			IMBDBDFDNLH = (NDLPBGGFIIO.IFLEJJMAMAL() ? 1 : 0),
			LOFOELMBDBM = HOMJKCMHFCE.OEFJKLGKDEC(710026)
		};
	}

	public void LCDPGLOIAGK(List<AMNFKBNDFOA> PIDKCNDGKEF, uint DONIJOKCEHD)
	{
		AFNGPMOHCIG.Clear();
		if (BDGOPDJJDBE)
		{
			PIDKCNDGKEF.Add(AMNFKBNDFOA.LFCAACDEBMK(HOMJKCMHFCE.OEFJKLGKDEC(710025), DONIJOKCEHD));
			for (int i = HNIODFAEJAP; i < NOGDPPJIFNF; i++)
			{
				AMNFKBNDFOA item = AMNFKBNDFOA.CMBOBBAAMAE(IJCNLPHBLKK(i));
				AFNGPMOHCIG.Add(item);
				PIDKCNDGKEF.Add(item);
			}
		}
	}
}
