using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class EHNFFHPEJND : IMessage<EHNFFHPEJND>, IMessage, IEquatable<EHNFFHPEJND>, IDeepCloneable<EHNFFHPEJND>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<EHNFFHPEJND> MMNJJHHIGGP = new MessageParser<EHNFFHPEJND>(() => new EHNFFHPEJND());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KFFMBDJNKKP = 1;

	private uint EACCAJKCJAG;

	public const int PMCJCDGEONL = 2;

	private uint KMPIAKPNIMF;

	public const int APOCCIOJKPK = 3;

	private uint HDLOCDPGDAF;

	public const int HFELOPDMGLO = 4;

	private ulong GJMOJCMGPON;

	public const int BDJOEHJOMKO = 5;

	private static readonly FieldCodec<uint> HACOPIMGNPP = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> CDMAEIBMENN = new RepeatedField<uint>();

	public const int LJLIHDAHGGB = 6;

	private static readonly FieldCodec<uint> HLMIPKJCAPB = FieldCodec.ForUInt32(50u);

	private readonly RepeatedField<uint> PHEIMCDNNGH = new RepeatedField<uint>();

	public const int DDGEEEFOMFO = 7;

	private static readonly FieldCodec<uint> FIGDJHOLEPB = FieldCodec.ForUInt32(58u);

	private readonly RepeatedField<uint> JLHCNPNIJIJ = new RepeatedField<uint>();

	public const int ECCFDCDKPLF = 8;

	private uint NGAODNJDPKA;

	public const int IBHFBFIPNHE = 9;

	private static readonly FieldCodec<uint> EOPEAFHCCBM = FieldCodec.ForUInt32(74u);

	private readonly RepeatedField<uint> EFADLEKGPEC = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<EHNFFHPEJND> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildReflection.Descriptor.MessageTypes.get_Item(57);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint NEHAAJCANMG
	{
		get
		{
			return EACCAJKCJAG;
		}
		set
		{
			EACCAJKCJAG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint MHGAHHKJAFJ
	{
		get
		{
			return KMPIAKPNIMF;
		}
		set
		{
			KMPIAKPNIMF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint GICPGENGDIP
	{
		get
		{
			return HDLOCDPGDAF;
		}
		set
		{
			HDLOCDPGDAF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong LBPLNFOLKLG
	{
		get
		{
			return GJMOJCMGPON;
		}
		set
		{
			GJMOJCMGPON = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> JCLNOOOAGEN => CDMAEIBMENN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> GLCKCPJGNOE => PHEIMCDNNGH;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> GFFEAOIHKEK => JLHCNPNIJIJ;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint EJFAAHPPGEJ
	{
		get
		{
			return NGAODNJDPKA;
		}
		set
		{
			NGAODNJDPKA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> FPNLJHEOMGB => EFADLEKGPEC;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
				break;
			case 8u:
				NEHAAJCANMG = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				MHGAHHKJAFJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				GICPGENGDIP = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				LBPLNFOLKLG = NJLELAOLJLP.ReadUInt64();
				break;
			case 40u:
			case 42u:
				CDMAEIBMENN.AddEntriesFrom(ref NJLELAOLJLP, HACOPIMGNPP);
				break;
			case 48u:
			case 50u:
				PHEIMCDNNGH.AddEntriesFrom(ref NJLELAOLJLP, HLMIPKJCAPB);
				break;
			case 56u:
			case 58u:
				JLHCNPNIJIJ.AddEntriesFrom(ref NJLELAOLJLP, FIGDJHOLEPB);
				break;
			case 64u:
				EJFAAHPPGEJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
			case 74u:
				EFADLEKGPEC.AddEntriesFrom(ref NJLELAOLJLP, EOPEAFHCCBM);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(EHNFFHPEJND FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.NEHAAJCANMG != 0)
			{
				NEHAAJCANMG = FAGMGGJEEDO.NEHAAJCANMG;
			}
			if (FAGMGGJEEDO.MHGAHHKJAFJ != 0)
			{
				MHGAHHKJAFJ = FAGMGGJEEDO.MHGAHHKJAFJ;
			}
			if (FAGMGGJEEDO.GICPGENGDIP != 0)
			{
				GICPGENGDIP = FAGMGGJEEDO.GICPGENGDIP;
			}
			if (FAGMGGJEEDO.LBPLNFOLKLG != 0L)
			{
				LBPLNFOLKLG = FAGMGGJEEDO.LBPLNFOLKLG;
			}
			CDMAEIBMENN.Add(FAGMGGJEEDO.CDMAEIBMENN);
			PHEIMCDNNGH.Add(FAGMGGJEEDO.PHEIMCDNNGH);
			JLHCNPNIJIJ.Add(FAGMGGJEEDO.JLHCNPNIJIJ);
			if (FAGMGGJEEDO.EJFAAHPPGEJ != 0)
			{
				EJFAAHPPGEJ = FAGMGGJEEDO.EJFAAHPPGEJ;
			}
			EFADLEKGPEC.Add(FAGMGGJEEDO.EFADLEKGPEC);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EHNFFHPEJND()
	{
	}

	public uint KGGCAEPMFHB()
	{
		return 21953u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EHNFFHPEJND);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(EHNFFHPEJND FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NEHAAJCANMG != FAGMGGJEEDO.NEHAAJCANMG)
		{
			return false;
		}
		if (MHGAHHKJAFJ != FAGMGGJEEDO.MHGAHHKJAFJ)
		{
			return false;
		}
		if (GICPGENGDIP != FAGMGGJEEDO.GICPGENGDIP)
		{
			return false;
		}
		if (LBPLNFOLKLG != FAGMGGJEEDO.LBPLNFOLKLG)
		{
			return false;
		}
		if (!CDMAEIBMENN.Equals(FAGMGGJEEDO.CDMAEIBMENN))
		{
			return false;
		}
		if (!PHEIMCDNNGH.Equals(FAGMGGJEEDO.PHEIMCDNNGH))
		{
			return false;
		}
		if (!JLHCNPNIJIJ.Equals(FAGMGGJEEDO.JLHCNPNIJIJ))
		{
			return false;
		}
		if (EJFAAHPPGEJ != FAGMGGJEEDO.EJFAAHPPGEJ)
		{
			return false;
		}
		if (!EFADLEKGPEC.Equals(FAGMGGJEEDO.EFADLEKGPEC))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EHNFFHPEJND(EHNFFHPEJND FAGMGGJEEDO)
		: this()
	{
		EACCAJKCJAG = FAGMGGJEEDO.EACCAJKCJAG;
		KMPIAKPNIMF = FAGMGGJEEDO.KMPIAKPNIMF;
		HDLOCDPGDAF = FAGMGGJEEDO.HDLOCDPGDAF;
		GJMOJCMGPON = FAGMGGJEEDO.GJMOJCMGPON;
		CDMAEIBMENN = FAGMGGJEEDO.CDMAEIBMENN.Clone();
		PHEIMCDNNGH = FAGMGGJEEDO.PHEIMCDNNGH.Clone();
		JLHCNPNIJIJ = FAGMGGJEEDO.JLHCNPNIJIJ.Clone();
		NGAODNJDPKA = FAGMGGJEEDO.NGAODNJDPKA;
		EFADLEKGPEC = FAGMGGJEEDO.EFADLEKGPEC.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (NEHAAJCANMG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NEHAAJCANMG);
		}
		if (MHGAHHKJAFJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MHGAHHKJAFJ);
		}
		if (GICPGENGDIP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GICPGENGDIP);
		}
		if (LBPLNFOLKLG != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(LBPLNFOLKLG);
		}
		num += CDMAEIBMENN.CalculateSize(HACOPIMGNPP);
		num += PHEIMCDNNGH.CalculateSize(HLMIPKJCAPB);
		num += JLHCNPNIJIJ.CalculateSize(FIGDJHOLEPB);
		if (EJFAAHPPGEJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EJFAAHPPGEJ);
		}
		num += EFADLEKGPEC.CalculateSize(EOPEAFHCCBM);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EHNFFHPEJND Clone()
	{
		return new EHNFFHPEJND(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (NEHAAJCANMG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(NEHAAJCANMG);
		}
		if (MHGAHHKJAFJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(MHGAHHKJAFJ);
		}
		if (GICPGENGDIP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(GICPGENGDIP);
		}
		if (LBPLNFOLKLG != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt64(LBPLNFOLKLG);
		}
		CDMAEIBMENN.WriteTo(ref PIDKCNDGKEF, HACOPIMGNPP);
		PHEIMCDNNGH.WriteTo(ref PIDKCNDGKEF, HLMIPKJCAPB);
		JLHCNPNIJIJ.WriteTo(ref PIDKCNDGKEF, FIGDJHOLEPB);
		if (EJFAAHPPGEJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(EJFAAHPPGEJ);
		}
		EFADLEKGPEC.WriteTo(ref PIDKCNDGKEF, EOPEAFHCCBM);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (NEHAAJCANMG != 0)
		{
			num ^= NEHAAJCANMG.GetHashCode();
		}
		if (MHGAHHKJAFJ != 0)
		{
			num ^= MHGAHHKJAFJ.GetHashCode();
		}
		if (GICPGENGDIP != 0)
		{
			num ^= GICPGENGDIP.GetHashCode();
		}
		if (LBPLNFOLKLG != 0L)
		{
			num ^= LBPLNFOLKLG.GetHashCode();
		}
		num ^= CDMAEIBMENN.GetHashCode();
		num ^= PHEIMCDNNGH.GetHashCode();
		num ^= JLHCNPNIJIJ.GetHashCode();
		if (EJFAAHPPGEJ != 0)
		{
			num ^= EJFAAHPPGEJ.GetHashCode();
		}
		num ^= EFADLEKGPEC.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
