using System;
using System.Threading;

public sealed class EIIJGCDBNDI : IDisposable
{
	private readonly long HGBFLAPDKOG;

	private readonly byte[] EJAPKFKLGAL;

	private readonly bool CIKFOKEDCGG;

	private long GOMCKKDCJHN;

	private long DGHKDPIENPC;

	private readonly long BCDLGENOHEG;

	private object LNIKABHOMKH;

	public int OIONPMGFGGK => (int)HGBFLAPDKOG;

	public object HDGOOGKEFAH
	{
		get
		{
			if (LNIKABHOMKH == null)
			{
				Interlocked.CompareExchange(ref LNIKABHOMKH, new object(), null);
			}
			return LNIKABHOMKH;
		}
	}

	public bool BPOPDACPIFJ => IKBBPABPAPL() > 0;

	public void MLLJGOONJAF()
	{
		GOMCKKDCJHN = 0L;
		DGHKDPIENPC = 0L;
		Array.Clear(EJAPKFKLGAL, 0, EJAPKFKLGAL.Length);
	}

	public bool CLLKEBOBHKJ()
	{
		return CLLKEBOBHKJ(1);
	}

	private static int GDNOHNGFMMG(int AHODKMPDNEP)
	{
		AHODKMPDNEP = Math.Max(0, AHODKMPDNEP);
		for (int num = 2; num < int.MaxValue; num <<= 1)
		{
			if (num >= AHODKMPDNEP)
			{
				return num;
			}
		}
		throw new Exception("Can not get prime");
	}

	public int DIIELFEDCEA(byte[] EJAPKFKLGAL, int MKEMAJFGGCH)
	{
		return DIIELFEDCEA(EJAPKFKLGAL, MKEMAJFGGCH, EJAPKFKLGAL.Length - MKEMAJFGGCH);
	}

	public int DIIELFEDCEA(byte[] EJAPKFKLGAL)
	{
		return DIIELFEDCEA(EJAPKFKLGAL, 0, EJAPKFKLGAL.Length);
	}

	public int KKOFLOEDLCF(byte[] EJAPKFKLGAL, int MKEMAJFGGCH, int CCFNJIAIHMB)
	{
		long num = PEAIFHKADGH();
		if (num > CCFNJIAIHMB)
		{
			num = CCFNJIAIHMB;
		}
		if (num <= 0)
		{
			return 0;
		}
		long num2 = GOMCKKDCJHN + num;
		long num3 = GOMCKKDCJHN & BCDLGENOHEG;
		if ((num2 & BCDLGENOHEG) > num3)
		{
			Buffer.BlockCopy(EJAPKFKLGAL, MKEMAJFGGCH, this.EJAPKFKLGAL, (int)num3, (int)num);
		}
		else
		{
			int num4 = (int)(HGBFLAPDKOG - num3);
			Buffer.BlockCopy(EJAPKFKLGAL, MKEMAJFGGCH, this.EJAPKFKLGAL, (int)num3, num4);
			if (num - num4 > 0)
			{
				Buffer.BlockCopy(EJAPKFKLGAL, MKEMAJFGGCH + num4, this.EJAPKFKLGAL, 0, (int)num - num4);
			}
		}
		GOMCKKDCJHN = num2;
		return (int)GOMCKKDCJHN;
	}

	public EIIJGCDBNDI(int HGBFLAPDKOG, bool CIKFOKEDCGG = true)
	{
		EJAPKFKLGAL = new byte[this.HGBFLAPDKOG = GDNOHNGFMMG(HGBFLAPDKOG)];
		BCDLGENOHEG = this.HGBFLAPDKOG - 1;
		GOMCKKDCJHN = 0L;
		DGHKDPIENPC = 0L;
		this.CIKFOKEDCGG = CIKFOKEDCGG;
	}

	public byte[] DIIELFEDCEA()
	{
		long num = IKBBPABPAPL();
		if (num <= 0)
		{
			return null;
		}
		byte[] array = new byte[num];
		DIIELFEDCEA(array);
		return array;
	}

	public byte[] OMNGILHGJBB()
	{
		if (!CIKFOKEDCGG)
		{
			throw new UnauthorizedAccessException("Unable to access original array");
		}
		return EJAPKFKLGAL;
	}

	private long IKBBPABPAPL()
	{
		return GOMCKKDCJHN - DGHKDPIENPC;
	}

	public int KKOFLOEDLCF(byte[] EJAPKFKLGAL)
	{
		return KKOFLOEDLCF(EJAPKFKLGAL, 0, EJAPKFKLGAL.Length);
	}

	public long PEAIFHKADGH()
	{
		return Math.Max(0L, HGBFLAPDKOG - IKBBPABPAPL());
	}

	public bool CLLKEBOBHKJ(int CCFNJIAIHMB)
	{
		return PEAIFHKADGH() >= CCFNJIAIHMB;
	}

	public int DIIELFEDCEA(byte[] EJAPKFKLGAL, int MKEMAJFGGCH, int CCFNJIAIHMB)
	{
		long num = IKBBPABPAPL();
		if (num > CCFNJIAIHMB)
		{
			num = CCFNJIAIHMB;
		}
		if (num <= 0)
		{
			return 0;
		}
		long num2 = DGHKDPIENPC + num;
		long num3 = DGHKDPIENPC & BCDLGENOHEG;
		if ((num2 & BCDLGENOHEG) > num3)
		{
			Buffer.BlockCopy(this.EJAPKFKLGAL, (int)num3, EJAPKFKLGAL, MKEMAJFGGCH, (int)num);
		}
		else
		{
			int num4 = (int)(HGBFLAPDKOG - num3);
			Buffer.BlockCopy(this.EJAPKFKLGAL, (int)num3, EJAPKFKLGAL, MKEMAJFGGCH, num4);
			if (num - num4 > 0)
			{
				Buffer.BlockCopy(this.EJAPKFKLGAL, 0, EJAPKFKLGAL, MKEMAJFGGCH + num4, (int)num - num4);
			}
		}
		DGHKDPIENPC = num2;
		return (int)num;
	}

	public void Dispose()
	{
		MLLJGOONJAF();
	}

	public int KKOFLOEDLCF(byte[] EJAPKFKLGAL, int MKEMAJFGGCH)
	{
		return KKOFLOEDLCF(EJAPKFKLGAL, MKEMAJFGGCH, EJAPKFKLGAL.Length);
	}
}
