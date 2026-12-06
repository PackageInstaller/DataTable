using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class HIIPMCCGABE
{
	[CompilerGenerated]
	private sealed class GPKBNIOJEGA
	{
		public Action<int> listener;

		public GPKBNIOJEGA()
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

		internal void KAINKFHBPLO(float ptc)
		{
			listener((int)ptc);
		}
	}

	private const int IBKFLCGBKHN = 90000;

	private readonly DFOIFJAPJLD JPFCMHEDDEJ;

	private readonly List<AMNFKBNDFOA> AFNGPMOHCIG = new List<AMNFKBNDFOA>();

	private readonly List<Func<int>> DGAHHHCENPL = new List<Func<int>>();

	private void BHMPFKIADEE(List<AMNFKBNDFOA> PIDKCNDGKEF, string LOFOELMBDBM, Func<int> KKDEPGHAECN, List<string> EGDBNFCGDDA, bool JJGCJDLBELD, Action<int> FGNENDIPBHM)
	{
		GPKBNIOJEGA CS_0024_003C_003E8__locals2 = new GPKBNIOJEGA();
		CS_0024_003C_003E8__locals2.listener = FGNENDIPBHM;
		int iHCHOJFOAAJ = 90000 + AFNGPMOHCIG.Count;
		AMNFKBNDFOA item = AMNFKBNDFOA.CMBOBBAAMAE(new MIPGMOJKKFA.GJLHJGOCJNJ
		{
			IHCHOJFOAAJ = iHCHOJFOAAJ,
			LOFOELMBDBM = LOFOELMBDBM,
			PAPJDGEPNMB = 2,
			IMBDBDFDNLH = KKDEPGHAECN(),
			JJGCJDLBELD = JJGCJDLBELD,
			JPFCMHEDDEJ = EGDBNFCGDDA,
			FGNENDIPBHM = (float ptc) =>
			{
				CS_0024_003C_003E8__locals2.listener((int)ptc);
			}
		});
		AFNGPMOHCIG.Add(item);
		DGAHHHCENPL.Add(KKDEPGHAECN);
		PIDKCNDGKEF.Add(item);
	}

	private List<string> AEDJIFFBHEN()
	{
		return new List<string>
		{
			HOMJKCMHFCE.OEFJKLGKDEC(80364),
			HOMJKCMHFCE.OEFJKLGKDEC(80363),
			HOMJKCMHFCE.OEFJKLGKDEC(80362)
		};
	}

	private static int OFJLCMEGOPJ()
	{
		if (Mathf.Approximately(DOIAAKIFOEE.JJCKEGMLLEG, DOIAAKIFOEE.HLGMCCPMDPJ))
		{
			return 0;
		}
		if (!Mathf.Approximately(DOIAAKIFOEE.JJCKEGMLLEG, DOIAAKIFOEE.APPKFCMCALF))
		{
			return 2;
		}
		return 1;
	}

	public HIIPMCCGABE(DFOIFJAPJLD JPFCMHEDDEJ)
	{
		this.JPFCMHEDDEJ = JPFCMHEDDEJ;
	}

	public void PCPEGGNLDLG()
	{
		for (int i = 0; i < AFNGPMOHCIG.Count; i++)
		{
			if (AFNGPMOHCIG.get_Item(i).JMMIOGKNOAD != null)
			{
				AFNGPMOHCIG.get_Item(i).JMMIOGKNOAD.IMBDBDFDNLH = DGAHHHCENPL.get_Item(i)();
			}
		}
	}

	public void LCDPGLOIAGK(List<AMNFKBNDFOA> PIDKCNDGKEF, uint DONIJOKCEHD)
	{
		AFNGPMOHCIG.Clear();
		DGAHHHCENPL.Clear();
		DOIAAKIFOEE.KBPGKHCOKII();
		PIDKCNDGKEF.Add(AMNFKBNDFOA.LFCAACDEBMK(HOMJKCMHFCE.OEFJKLGKDEC(80374), DONIJOKCEHD));
		BHMPFKIADEE(PIDKCNDGKEF, HOMJKCMHFCE.OEFJKLGKDEC(80029), DNBMFJECHGO, new List<string>
		{
			HOMJKCMHFCE.OEFJKLGKDEC(80033),
			HOMJKCMHFCE.OEFJKLGKDEC(80034)
		}, JJGCJDLBELD: true, (int value) =>
		{
			switch (value)
			{
			case 0:
				DOIAAKIFOEE.HGIFCJABNKJ = JEDDCELOEPH.JEEDBIGHHOM.Performance;
				break;
			case 1:
				DOIAAKIFOEE.HGIFCJABNKJ = JEDDCELOEPH.JEEDBIGHHOM.Strategy;
				break;
			case 2:
				DOIAAKIFOEE.HGIFCJABNKJ = JEDDCELOEPH.JEEDBIGHHOM.Standard;
				break;
			}
		});
		BHMPFKIADEE(PIDKCNDGKEF, HOMJKCMHFCE.OEFJKLGKDEC(80398), () => (!DOIAAKIFOEE.DMBKNJJLPEJ) ? 1 : 0, new List<string>
		{
			HOMJKCMHFCE.OEFJKLGKDEC(80106),
			HOMJKCMHFCE.OEFJKLGKDEC(80107)
		}, JJGCJDLBELD: false, (int value) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error near IL_0002: Unknown opcode: 0xC7*/;
			}
			if (/*Error near IL_0032: Stack underflow*/ >= /*Error near IL_0032: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0034: Read out of bounds.*/;
		});
		BHMPFKIADEE(PIDKCNDGKEF, HOMJKCMHFCE.OEFJKLGKDEC(80361), () => DOIAAKIFOEE.PNAIJIOMCBO, AEDJIFFBHEN(), JJGCJDLBELD: false, (int value) =>
		{
			DOIAAKIFOEE.PNAIJIOMCBO = value;
		});
		BHMPFKIADEE(PIDKCNDGKEF, HOMJKCMHFCE.OEFJKLGKDEC(80406), () => DOIAAKIFOEE.EILABNCCLCN, AEDJIFFBHEN(), JJGCJDLBELD: false, (int value) =>
		{
			DOIAAKIFOEE.EILABNCCLCN = value;
		});
		BHMPFKIADEE(PIDKCNDGKEF, HOMJKCMHFCE.OEFJKLGKDEC(80415), () => DOIAAKIFOEE.FNPFFHAGKMJ, AEDJIFFBHEN(), JJGCJDLBELD: false, (int value) =>
		{
			DOIAAKIFOEE.FNPFFHAGKMJ = value;
		});
		BHMPFKIADEE(PIDKCNDGKEF, HOMJKCMHFCE.OEFJKLGKDEC(80037), OFJLCMEGOPJ, new List<string>
		{
			HOMJKCMHFCE.OEFJKLGKDEC(80038),
			HOMJKCMHFCE.OEFJKLGKDEC(80039),
			HOMJKCMHFCE.OEFJKLGKDEC(80040)
		}, JJGCJDLBELD: true, (int value) =>
		{
			//IL_003f: Invalid comparison between I4 and Unknown
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0004: Stack underflow*/ != /*Error near IL_0004: Stack underflow*/)
			{
				if (7 <= (int)/*Error near IL_003d: ldloc 52 (out-of-bounds)*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0041: Metadata token must be either a methoddef, memberref or methodspec*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ >= /*Error near IL_0006: Stack underflow*/)
			{
				/*Error near IL_0006: Invalid branch target*/;
			}
			if ((int)/*Error near IL_003f: Stack underflow*/ == 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0041: Stack underflow*/ <= /*Error near IL_0041: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0041: Metadata token must be either a methoddef, memberref or methodspec*/;
		});
		if (!NCLIFGJMABN.HMPIAHGAOHN())
		{
			BHMPFKIADEE(PIDKCNDGKEF, HOMJKCMHFCE.OEFJKLGKDEC(80050), () => (!DOIAAKIFOEE.MEFGNCFIJIH) ? 1 : 0, new List<string>
			{
				HOMJKCMHFCE.OEFJKLGKDEC(80035),
				HOMJKCMHFCE.OEFJKLGKDEC(80036)
			}, JJGCJDLBELD: false, (int value) =>
			{
				DOIAAKIFOEE.MEFGNCFIJIH = value == 0;
			});
			BHMPFKIADEE(PIDKCNDGKEF, HOMJKCMHFCE.OEFJKLGKDEC(80105), () => DOIAAKIFOEE.FPGMLHJBCMP, new List<string>
			{
				HOMJKCMHFCE.OEFJKLGKDEC(80106),
				HOMJKCMHFCE.OEFJKLGKDEC(80107)
			}, JJGCJDLBELD: false, (int value) =>
			{
				DOIAAKIFOEE.FPGMLHJBCMP = value;
			});
		}
		BHMPFKIADEE(PIDKCNDGKEF, HOMJKCMHFCE.OEFJKLGKDEC(80341), () => (!DOIAAKIFOEE.HGLFLOIKNKO) ? 1 : 0, new List<string>
		{
			HOMJKCMHFCE.OEFJKLGKDEC(80343),
			HOMJKCMHFCE.OEFJKLGKDEC(80342)
		}, JJGCJDLBELD: false, (int value) =>
		{
			DOIAAKIFOEE.HGLFLOIKNKO = value == 0;
		});
		BHMPFKIADEE(PIDKCNDGKEF, HOMJKCMHFCE.OEFJKLGKDEC(80345), () => DOIAAKIFOEE.BMMABFOLLPO, new List<string>
		{
			HOMJKCMHFCE.OEFJKLGKDEC(80346),
			HOMJKCMHFCE.OEFJKLGKDEC(80347),
			HOMJKCMHFCE.OEFJKLGKDEC(80348)
		}, JJGCJDLBELD: false, (int value) =>
		{
			DOIAAKIFOEE.BMMABFOLLPO = value;
		});
		BHMPFKIADEE(PIDKCNDGKEF, HOMJKCMHFCE.OEFJKLGKDEC(80370), () => (!DOIAAKIFOEE.GBHNNEPCAEG) ? 1 : 0, new List<string>
		{
			HOMJKCMHFCE.OEFJKLGKDEC(80371),
			HOMJKCMHFCE.OEFJKLGKDEC(80372)
		}, JJGCJDLBELD: false, (int value) =>
		{
			DOIAAKIFOEE.GBHNNEPCAEG = value == 0;
		});
		BHMPFKIADEE(PIDKCNDGKEF, HOMJKCMHFCE.OEFJKLGKDEC(399001), () => (!DOIAAKIFOEE.MLFKOCCGEKG) ? 1 : 0, new List<string>
		{
			HOMJKCMHFCE.OEFJKLGKDEC(399002),
			HOMJKCMHFCE.OEFJKLGKDEC(399003)
		}, JJGCJDLBELD: false, (int value) =>
		{
			DOIAAKIFOEE.MLFKOCCGEKG = value == 0;
		});
	}

	private static int DNBMFJECHGO()
	{
		return DOIAAKIFOEE.HGIFCJABNKJ switch
		{
			JEDDCELOEPH.JEEDBIGHHOM.Performance => 0, 
			JEDDCELOEPH.JEEDBIGHHOM.Strategy => 1, 
			JEDDCELOEPH.JEEDBIGHHOM.Standard => 2, 
			_ => 1, 
		};
	}
}
