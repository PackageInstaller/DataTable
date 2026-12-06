using System;
using System.Collections.Generic;
using CommonFrameWork;

public class JELDHBPGANK : IComparer<LDLDDKKCPLH>
{
	private struct LNIBFANLOFO : IComparable<LNIBFANLOFO>
	{
		public bool DMPFOJNAHJG;

		public int HDLMNDOBBPI;

		public int CompareTo(LNIBFANLOFO FAGMGGJEEDO)
		{
			int num = DMPFOJNAHJG.CompareTo(FAGMGGJEEDO.DMPFOJNAHJG);
			if (num != 0)
			{
				return num;
			}
			return FAGMGGJEEDO.HDLMNDOBBPI.CompareTo(HDLMNDOBBPI);
		}
	}

	private readonly Dictionary<LDLDDKKCPLH, LNIBFANLOFO> FCJOBPPFALO = new Dictionary<LDLDDKKCPLH, LNIBFANLOFO>();

	public int Compare(LDLDDKKCPLH MDLJCPCEJCM, LDLDDKKCPLH JNMGEKPDOCF)
	{
		return AGNLCPMJJAG(MDLJCPCEJCM).CompareTo(AGNLCPMJJAG(JNMGEKPDOCF));
	}

	private LNIBFANLOFO AGNLCPMJJAG(LDLDDKKCPLH APOCEFEPLFD)
	{
		if (!FCJOBPPFALO.TryGetValue(APOCEFEPLFD, out var value))
		{
			value = new LNIBFANLOFO
			{
				DMPFOJNAHJG = Singleton<OILGONAIODM>.Instance.JEAKDGJKIBP(APOCEFEPLFD),
				HDLMNDOBBPI = APOCEFEPLFD.HMPIGGOADGG
			};
			FCJOBPPFALO.set_Item(APOCEFEPLFD, value);
		}
		return value;
	}
}
