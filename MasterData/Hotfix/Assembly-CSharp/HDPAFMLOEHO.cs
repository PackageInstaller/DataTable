using System;
using System.Collections.Generic;

public class HDPAFMLOEHO : IComparer<LDLDDKKCPLH>
{
	private struct LPAICFIABNP : IComparable<LPAICFIABNP>
	{
		public bool ANIGFJEMAFD;

		public bool NCLIMDHOOID;

		public int HDLBLNMJEIF;

		public uint IHCHOJFOAAJ;

		public int CompareTo(LPAICFIABNP FAGMGGJEEDO)
		{
			int num = FAGMGGJEEDO.ANIGFJEMAFD.CompareTo(ANIGFJEMAFD);
			if (num != 0)
			{
				return num;
			}
			num = NCLIMDHOOID.CompareTo(FAGMGGJEEDO.NCLIMDHOOID);
			if (num != 0)
			{
				return num;
			}
			num = HDLBLNMJEIF.CompareTo(FAGMGGJEEDO.HDLBLNMJEIF);
			if (num != 0)
			{
				return num;
			}
			return IHCHOJFOAAJ.CompareTo(FAGMGGJEEDO.IHCHOJFOAAJ);
		}
	}

	private readonly Dictionary<LDLDDKKCPLH, LPAICFIABNP> FCJOBPPFALO = new Dictionary<LDLDDKKCPLH, LPAICFIABNP>();

	private readonly bool CCADBMMEHJJ;

	public int Compare(LDLDDKKCPLH MDLJCPCEJCM, LDLDDKKCPLH JNMGEKPDOCF)
	{
		return AGNLCPMJJAG(MDLJCPCEJCM).CompareTo(AGNLCPMJJAG(JNMGEKPDOCF));
	}

	public HDPAFMLOEHO(bool IBILIBNFIFI = false)
	{
		CCADBMMEHJJ = IBILIBNFIFI;
	}

	private LPAICFIABNP AGNLCPMJJAG(LDLDDKKCPLH APOCEFEPLFD)
	{
		if (!FCJOBPPFALO.TryGetValue(APOCEFEPLFD, out var value))
		{
			value = new LPAICFIABNP
			{
				ANIGFJEMAFD = APOCEFEPLFD.OMCJCKLMEGC,
				NCLIMDHOOID = ((!CCADBMMEHJJ) ? (APOCEFEPLFD.NGIAOPAAMNG() || APOCEFEPLFD.NABCGPPIHOL()) : (APOCEFEPLFD.PICIBPNAGBN() || APOCEFEPLFD.NABCGPPIHOL())),
				HDLBLNMJEIF = APOCEFEPLFD.HDLBLNMJEIF,
				IHCHOJFOAAJ = APOCEFEPLFD.IHCHOJFOAAJ
			};
			FCJOBPPFALO.set_Item(APOCEFEPLFD, value);
		}
		return value;
	}
}
