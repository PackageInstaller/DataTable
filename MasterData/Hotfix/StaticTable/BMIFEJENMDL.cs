using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BMIFEJENMDL : FNJFJGIKAEC, IMessage<BMIFEJENMDL>, IMessage, IEquatable<BMIFEJENMDL>, IDeepCloneable<BMIFEJENMDL>
{
	private static readonly MessageParser<BMIFEJENMDL> MMNJJHHIGGP = new MessageParser<BMIFEJENMDL>(() => new BMIFEJENMDL());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOAFEDLHIB = 2;

	private static readonly FieldCodec<int> IKBNNECNGMC = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> KLCEJPCELJG = new RepeatedField<int>();

	public const int KJPOHIJDBFF = 3;

	private int JEHGPFCKICG;

	public const int BNDEEKPMCAA = 4;

	private int HDLJMJOCCIA;

	public const int BDJIGINDIFF = 5;

	private uint CLHNFHLPDMI;

	public const int HNJLNPPADLH = 6;

	private static readonly FieldCodec<uint> LCFDMOGDEIF = FieldCodec.ForUInt32(50u);

	private readonly RepeatedField<uint> GKENFCHIIHN = new RepeatedField<uint>();

	public const int IFLAIJMBCOE = 7;

	private static readonly FieldCodec<uint> NAOENANKDGI = FieldCodec.ForUInt32(58u);

	private readonly RepeatedField<uint> DJNNLILANDA = new RepeatedField<uint>();

	public const int JNFNGHNLMHE = 8;

	private uint PBICACJLKNA;

	[DebuggerNonUserCode]
	public static MessageParser<BMIFEJENMDL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneSentinelLevelReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint BJHIGAPDGBP
	{
		get
		{
			return NAJBBPEDLOM;
		}
		set
		{
			NAJBBPEDLOM = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> FKMFAKCMBKL => KLCEJPCELJG;

	[DebuggerNonUserCode]
	public int FMAFCJEAAIC
	{
		get
		{
			return JEHGPFCKICG;
		}
		set
		{
			JEHGPFCKICG = value;
		}
	}

	[DebuggerNonUserCode]
	public int JICINAMINGP
	{
		get
		{
			return HDLJMJOCCIA;
		}
		set
		{
			HDLJMJOCCIA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PIHGKBAKNOL
	{
		get
		{
			return CLHNFHLPDMI;
		}
		set
		{
			CLHNFHLPDMI = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> MGENFCLAJHM => GKENFCHIIHN;

	[DebuggerNonUserCode]
	public RepeatedField<uint> ICBMOLFPHOF => DJNNLILANDA;

	[DebuggerNonUserCode]
	public uint HHBMAJEDPNP
	{
		get
		{
			return PBICACJLKNA;
		}
		set
		{
			PBICACJLKNA = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public RepeatedField<int> NJGPLMENHPN => FKMFAKCMBKL;

	public int CFFCLJAAJAF => FMAFCJEAAIC;

	public int KCMMIDEPNOF => JICINAMINGP;

	public uint GPJCENAOHPN => PIHGKBAKNOL;

	public RepeatedField<uint> JNKFGGBFBLJ => MGENFCLAJHM;

	public RepeatedField<uint> MLIFPOFBLAD => ICBMOLFPHOF;

	public uint KBFMCELJEJA => HHBMAJEDPNP;

	[DebuggerNonUserCode]
	public void MergeFrom(BMIFEJENMDL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			KLCEJPCELJG.Add(FAGMGGJEEDO.KLCEJPCELJG);
			if (FAGMGGJEEDO.FMAFCJEAAIC != 0)
			{
				FMAFCJEAAIC = FAGMGGJEEDO.FMAFCJEAAIC;
			}
			if (FAGMGGJEEDO.JICINAMINGP != 0)
			{
				JICINAMINGP = FAGMGGJEEDO.JICINAMINGP;
			}
			if (FAGMGGJEEDO.PIHGKBAKNOL != 0)
			{
				PIHGKBAKNOL = FAGMGGJEEDO.PIHGKBAKNOL;
			}
			GKENFCHIIHN.Add(FAGMGGJEEDO.GKENFCHIIHN);
			DJNNLILANDA.Add(FAGMGGJEEDO.DJNNLILANDA);
			if (FAGMGGJEEDO.HHBMAJEDPNP != 0)
			{
				HHBMAJEDPNP = FAGMGGJEEDO.HHBMAJEDPNP;
			}
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		num += KLCEJPCELJG.CalculateSize(IKBNNECNGMC);
		if (FMAFCJEAAIC != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FMAFCJEAAIC);
		}
		if (JICINAMINGP != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(JICINAMINGP);
		}
		if (PIHGKBAKNOL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PIHGKBAKNOL);
		}
		num += GKENFCHIIHN.CalculateSize(LCFDMOGDEIF);
		num += DJNNLILANDA.CalculateSize(NAOENANKDGI);
		if (HHBMAJEDPNP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HHBMAJEDPNP);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(BMIFEJENMDL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BJHIGAPDGBP != FAGMGGJEEDO.BJHIGAPDGBP)
		{
			return false;
		}
		if (!KLCEJPCELJG.Equals(FAGMGGJEEDO.KLCEJPCELJG))
		{
			return false;
		}
		if (FMAFCJEAAIC != FAGMGGJEEDO.FMAFCJEAAIC)
		{
			return false;
		}
		if (JICINAMINGP != FAGMGGJEEDO.JICINAMINGP)
		{
			return false;
		}
		if (PIHGKBAKNOL != FAGMGGJEEDO.PIHGKBAKNOL)
		{
			return false;
		}
		if (!GKENFCHIIHN.Equals(FAGMGGJEEDO.GKENFCHIIHN))
		{
			return false;
		}
		if (!DJNNLILANDA.Equals(FAGMGGJEEDO.DJNNLILANDA))
		{
			return false;
		}
		if (HHBMAJEDPNP != FAGMGGJEEDO.HHBMAJEDPNP)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public BMIFEJENMDL()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		num ^= KLCEJPCELJG.GetHashCode();
		if (FMAFCJEAAIC != 0)
		{
			num ^= FMAFCJEAAIC.GetHashCode();
		}
		if (JICINAMINGP != 0)
		{
			num ^= JICINAMINGP.GetHashCode();
		}
		if (PIHGKBAKNOL != 0)
		{
			num ^= PIHGKBAKNOL.GetHashCode();
		}
		num ^= GKENFCHIIHN.GetHashCode();
		num ^= DJNNLILANDA.GetHashCode();
		if (HHBMAJEDPNP != 0)
		{
			num ^= HHBMAJEDPNP.GetHashCode();
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BMIFEJENMDL);
	}

	[DebuggerNonUserCode]
	public BMIFEJENMDL Clone()
	{
		return new BMIFEJENMDL(this);
	}

	[DebuggerNonUserCode]
	public BMIFEJENMDL(BMIFEJENMDL FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		KLCEJPCELJG = FAGMGGJEEDO.KLCEJPCELJG.Clone();
		JEHGPFCKICG = FAGMGGJEEDO.JEHGPFCKICG;
		HDLJMJOCCIA = FAGMGGJEEDO.HDLJMJOCCIA;
		CLHNFHLPDMI = FAGMGGJEEDO.CLHNFHLPDMI;
		GKENFCHIIHN = FAGMGGJEEDO.GKENFCHIIHN.Clone();
		DJNNLILANDA = FAGMGGJEEDO.DJNNLILANDA.Clone();
		PBICACJLKNA = FAGMGGJEEDO.PBICACJLKNA;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		KLCEJPCELJG.WriteTo(PIDKCNDGKEF, IKBNNECNGMC);
		if (FMAFCJEAAIC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(FMAFCJEAAIC);
		}
		if (JICINAMINGP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt32(JICINAMINGP);
		}
		if (PIHGKBAKNOL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(PIHGKBAKNOL);
		}
		GKENFCHIIHN.WriteTo(PIDKCNDGKEF, LCFDMOGDEIF);
		DJNNLILANDA.WriteTo(PIDKCNDGKEF, NAOENANKDGI);
		if (HHBMAJEDPNP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(HHBMAJEDPNP);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				NJLELAOLJLP.SkipLastField();
				break;
			case 8u:
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				KLCEJPCELJG.AddEntriesFrom(NJLELAOLJLP, IKBNNECNGMC);
				break;
			case 24u:
				FMAFCJEAAIC = NJLELAOLJLP.ReadInt32();
				break;
			case 32u:
				JICINAMINGP = NJLELAOLJLP.ReadInt32();
				break;
			case 40u:
				PIHGKBAKNOL = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
			case 50u:
				GKENFCHIIHN.AddEntriesFrom(NJLELAOLJLP, LCFDMOGDEIF);
				break;
			case 56u:
			case 58u:
				DJNNLILANDA.AddEntriesFrom(NJLELAOLJLP, NAOENANKDGI);
				break;
			case 64u:
				HHBMAJEDPNP = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}
}
