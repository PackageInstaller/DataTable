using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;

public class GFBJIPDOHNA
{
	[CompilerGenerated]
	private uint PODCBBBFBJM__BackingField;

	[CompilerGenerated]
	private uint PLDELEGFGDC__BackingField;

	[CompilerGenerated]
	private uint MDDGLBLMPKP__BackingField;

	[CompilerGenerated]
	private uint BKNPMDJGFKL__BackingField;

	[CompilerGenerated]
	private long OGIKMMLFLHP__BackingField;

	[CompilerGenerated]
	private long LAAJEDAPJAP__BackingField;

	public List<uint> FBKEOILLGCB = new List<uint>();

	[CompilerGenerated]
	private LPFKNBIDLKJ ICAGIIEDJJE__BackingField;

	public uint EEKPIJAHOFK
	{
		[CompilerGenerated]
		get
		{
			return PODCBBBFBJM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PODCBBBFBJM__BackingField = value;
		}
	}

	public uint HFFFIDCBIPE
	{
		[CompilerGenerated]
		get
		{
			return PLDELEGFGDC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PLDELEGFGDC__BackingField = value;
		}
	}

	public uint IILPPJKCLIO
	{
		[CompilerGenerated]
		get
		{
			return MDDGLBLMPKP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MDDGLBLMPKP__BackingField = value;
		}
	}

	public uint CBLHHMLLKCE
	{
		[CompilerGenerated]
		get
		{
			return BKNPMDJGFKL__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BKNPMDJGFKL__BackingField = value;
		}
	}

	public long FJGEBJEBPJG
	{
		[CompilerGenerated]
		get
		{
			return OGIKMMLFLHP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OGIKMMLFLHP__BackingField = value;
		}
	}

	public long DMLCMJHMNNJ
	{
		[CompilerGenerated]
		get
		{
			return LAAJEDAPJAP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LAAJEDAPJAP__BackingField = value;
		}
	}

	public LPFKNBIDLKJ KFPNKHNMNGK
	{
		[CompilerGenerated]
		get
		{
			return ICAGIIEDJJE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			ICAGIIEDJJE__BackingField = value;
		}
	}

	public int IKMIGMEOAMA(string PAPJDGEPNMB, bool DGEAKCOFJEC = false)
	{
		DEBEHOPAIJC dataById = LKPKEOCIFAI.BDEBEHFJEMJ.GetDataById(CBLHHMLLKCE);
		if (dataById == null)
		{
			return 0;
		}
		float num = 0f;
		if (PAPJDGEPNMB.FOAONKGEGFK(out var EFKLPICPEEE))
		{
			if (CEIECHGFGJH(PAPJDGEPNMB) | DGEAKCOFJEC)
			{
				int num2 = DHCBOKOAOOE.DBCGCFFKLEO(KFPNKHNMNGK.HELCAPODPHF, EFKLPICPEEE);
				int num3 = DHCBOKOAOOE.DBCGCFFKLEO(dataById.FOFDDIEMHCJ, EFKLPICPEEE);
				num = (float)num2 * (1f + (float)num3 * 0.001f);
			}
			else
			{
				num = (float)DHCBOKOAOOE.DBCGCFFKLEO(dataById.FOFDDIEMHCJ, EFKLPICPEEE) * 0.001f;
			}
		}
		return (int)Math.Ceiling(num);
	}

	public void GCBBGFMLILF(uint DFPCKPOIFBK)
	{
		GCBPHKHPKBE dataById = LKPKEOCIFAI.MJNHMBHKGIB.GetDataById(DFPCKPOIFBK, ignoreEmpty: true);
		if (dataById != null && dataById.LFPJDEMLLCC)
		{
			FBKEOILLGCB.Add(DFPCKPOIFBK);
		}
	}

	public GFBJIPDOHNA(uint FJLPDJOIEAI, uint EGJHMJABBFM, uint LLHOLOLDGHL, uint JJDBINEHHEK, long LMPKNNDBFFF)
	{
		EEKPIJAHOFK = FJLPDJOIEAI;
		HFFFIDCBIPE = EGJHMJABBFM;
		CAHHANAPPPC(LMPKNNDBFFF);
		ABAGOKIGIEJ(JJDBINEHHEK);
		BGDEGEFKNLC(LLHOLOLDGHL);
		LIFPHPNPADC(EGJHMJABBFM);
		DMLCMJHMNNJ = FFKALJGKCMB();
	}

	public void CAHHANAPPPC(long LMPKNNDBFFF)
	{
		FJGEBJEBPJG = LMPKNNDBFFF;
	}

	public void BGDEGEFKNLC(uint LLHOLOLDGHL)
	{
		IILPPJKCLIO = LLHOLOLDGHL;
	}

	private void OEHEAAEPNHH()
	{
		FBKEOILLGCB.Clear();
		if (KFPNKHNMNGK.KOPGIMBDJJB != 0)
		{
			GCBBGFMLILF(KFPNKHNMNGK.KOPGIMBDJJB);
		}
		if (KFPNKHNMNGK.ODPBAFHHPOP != 0)
		{
			GCBBGFMLILF(KFPNKHNMNGK.ODPBAFHHPOP);
		}
		if (KFPNKHNMNGK.FKNJFMALPBJ != 0)
		{
			GCBBGFMLILF(KFPNKHNMNGK.FKNJFMALPBJ);
		}
		if (KFPNKHNMNGK.CJLMGGHBLBA != 0)
		{
			GCBBGFMLILF(KFPNKHNMNGK.CJLMGGHBLBA);
		}
		if (KFPNKHNMNGK.CGGEECAOBGO != 0)
		{
			GCBBGFMLILF(KFPNKHNMNGK.CGGEECAOBGO);
		}
		if (KFPNKHNMNGK.GCPLFFLKGMH != 0)
		{
			GCBBGFMLILF(KFPNKHNMNGK.GCPLFFLKGMH);
		}
		if (KFPNKHNMNGK.ODBKPMEJLCO != "")
		{
			string[] array = Regex.Split(KFPNKHNMNGK.ODBKPMEJLCO, ",");
			foreach (string value in array)
			{
				GCBBGFMLILF(Convert.ToUInt32(value));
			}
		}
	}

	public void ABAGOKIGIEJ(uint JJDBINEHHEK)
	{
		CBLHHMLLKCE = JJDBINEHHEK;
	}

	private unsafe bool CEIECHGFGJH(string PAPJDGEPNMB)
	{
		//IL_0004: Invalid comparison between Unknown and I8
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		Unsafe.Write((void*)(nint)/*Error near IL_0003: Stack underflow*/, /*Error near IL_0003: Stack underflow*/);
		if ((long)/*Error near IL_0009: Stack underflow*/ <= (long)checked((ulong)/*Error near IL_0004: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000b: Stack underflow*/ <= /*Error near IL_000b: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 7;
		/*Error near IL_000c: stloc 1 (out-of-bounds)*/;
		if (/*Error near IL_000f: Stack underflow*/ < /*Error near IL_000f: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000f: Unknown opcode: 0xFC*/;
	}

	private void LIFPHPNPADC(uint GHOANJEJADK)
	{
		LPFKNBIDLKJ dataById = LKPKEOCIFAI.ILMNCICGOFK.GetDataById(GHOANJEJADK);
		if (dataById != null)
		{
			KFPNKHNMNGK = dataById;
			OEHEAAEPNHH();
		}
	}

	public int FFKALJGKCMB()
	{
		long count = LKPKEOCIFAI.GOALDFHAOML.Count;
		double[] array = new double[4];
		for (int i = 1; i <= count; i++)
		{
			AHPAGPPCMDF dataById = LKPKEOCIFAI.GOALDFHAOML.GetDataById(i);
			if (dataById != null)
			{
				double num = 0.0;
				if (dataById.PAPJDGEPNMB == 1)
				{
					num = IKMIGMEOAMA(dataById.LOFOELMBDBM) * (1 + KFPNKHNMNGK.CPGAGCGMNCJ);
				}
				else if (dataById.PAPJDGEPNMB != 2 && dataById.PAPJDGEPNMB == 3)
				{
					num = 1.0;
				}
				array[dataById.PAPJDGEPNMB] += num * dataById.IMBDBDFDNLH;
			}
		}
		return GFMath.CeilToInt((float)(array[1] * (array[2] + 1.0) * array[3]));
	}
}
