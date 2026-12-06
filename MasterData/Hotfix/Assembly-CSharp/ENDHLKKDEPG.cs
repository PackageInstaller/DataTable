using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

public sealed class ENDHLKKDEPG
{
	internal sealed class OOJMLHLOLMA : MKJJGBIFPPL
	{
		private readonly Random NIGPOHOPBAP = new Random();

		public int HNEGHFKKBBJ(int OHGNCLJIIIE)
		{
			return NIGPOHOPBAP.Next(OHGNCLJIIIE);
		}
	}

	internal sealed class MFNMGGBMFMP : AMINIABJBLC
	{
		public long CNFHLMJFGAJ()
		{
			return Stopwatch.GetTimestamp();
		}

		public long OGFJJJNPFAM()
		{
			return Stopwatch.Frequency;
		}

		public MFNMGGBMFMP()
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

	private DDAGPFOHOGC EEAIBJJONNL;

	private DDAGPFOHOGC GCKNIJCEGOK;

	[CompilerGenerated]
	private readonly IDictionary<Type, object> GFDCFIOFDOA__BackingField = new Dictionary<Type, object>();

	[CompilerGenerated]
	private MKJJGBIFPPL PBHNCBPFOBB__BackingField;

	[CompilerGenerated]
	private AMINIABJBLC PBAHPMAOHBB__BackingField;

	[CompilerGenerated]
	private uint NLBOCIHEDHJ__BackingField;

	public DDAGPFOHOGC KMINPCPMAPL => EEAIBJJONNL;

	public DDAGPFOHOGC HIKCLNIPPMA => GCKNIJCEGOK;

	public IDictionary<Type, object> ILFIDIPOOFM
	{
		[CompilerGenerated]
		get
		{
			return GFDCFIOFDOA__BackingField;
		}
	}

	public MKJJGBIFPPL HPDKHEDKEFP
	{
		[CompilerGenerated]
		get
		{
			return PBHNCBPFOBB__BackingField;
		}
		[CompilerGenerated]
		set
		{
			PBHNCBPFOBB__BackingField = value;
		}
	}

	public AMINIABJBLC KFFDPKCLPJH
	{
		[CompilerGenerated]
		get
		{
			return PBAHPMAOHBB__BackingField;
		}
		[CompilerGenerated]
		set
		{
			PBAHPMAOHBB__BackingField = value;
		}
	}

	public uint OKNPJEMAEGG
	{
		[CompilerGenerated]
		get
		{
			return NLBOCIHEDHJ__BackingField;
		}
		[CompilerGenerated]
		set
		{
			NLBOCIHEDHJ__BackingField = value;
		}
	}

	public void MBKJMCHIMMD(Type BBLEOBKBFMJ, object IMBDBDFDNLH)
	{
		if (BBLEOBKBFMJ == null)
		{
			throw new ArgumentNullException("typeKey");
		}
		ILFIDIPOOFM.set_Item(BBLEOBKBFMJ, IMBDBDFDNLH);
	}

	public void AADHMKGDKGA(DDAGPFOHOGC JMPFMEIHELG)
	{
		if (JMPFMEIHELG == null)
		{
			throw new ArgumentNullException("blackboard");
		}
		EEAIBJJONNL = JMPFMEIHELG;
	}

	public void MBKJMCHIMMD<T>(T IMBDBDFDNLH)
	{
		MBKJMCHIMMD(typeof(T), IMBDBDFDNLH);
	}

	public bool TryGetItem<T>(out T value)
	{
		Type typeFromHandle = typeof(T);
		if (ILFIDIPOOFM.TryGetValue(typeFromHandle, out var value2) && value2 is T val)
		{
			value = val;
			return true;
		}
		value = default;
		return false;
	}

	public void PIPHGIJDOEG(DDAGPFOHOGC JMPFMEIHELG)
	{
		if (JMPFMEIHELG == null)
		{
			throw new ArgumentNullException("blackboard");
		}
		GCKNIJCEGOK = JMPFMEIHELG;
	}
}
