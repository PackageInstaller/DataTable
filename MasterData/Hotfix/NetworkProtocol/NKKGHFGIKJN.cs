using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class NKKGHFGIKJN : IMessage<NKKGHFGIKJN>, IMessage, IEquatable<NKKGHFGIKJN>, IDeepCloneable<NKKGHFGIKJN>, IBufferMessage
{
	private static readonly MessageParser<NKKGHFGIKJN> MMNJJHHIGGP = new MessageParser<NKKGHFGIKJN>(() => new NKKGHFGIKJN());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LKMFBFFEDAK = 1;

	private uint JIBLHLBHOCC;

	public const int DCICMEMKNEG = 2;

	private static readonly FieldCodec<uint> FEFGLMOEBCH = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> MNNKALNJGFK = new RepeatedField<uint>();

	public const int JKNMCOKOGOG = 3;

	private static readonly FieldCodec<uint> EKAGPMHIJFG = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> FGLCKLOAGII = new RepeatedField<uint>();

	public const int JNHMKAJDGHB = 4;

	private static readonly FieldCodec<uint> ALGLEHOBENF = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> CPOPCHCCLLA = new RepeatedField<uint>();

	public const int IECEGDOEOGH = 5;

	private static readonly FieldCodec<uint> BFLOBHJIPOD = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> BDDABOCOPPK = new RepeatedField<uint>();

	public const int MPLBLKGKNOO = 6;

	private long DHCMLNDHLOD;

	public const int EIJEKIHHKMP = 7;

	private static readonly FieldCodec<uint> CKCLIMINALE = FieldCodec.ForUInt32(58u);

	private readonly RepeatedField<uint> PPKPCONAJBG = new RepeatedField<uint>();

	public const int HMDKGNOOOPN = 8;

	private static readonly MapField<int, JGKHKCPAJMH>.Codec BMPPEPMILGE = new MapField<int, JGKHKCPAJMH>.Codec(FieldCodec.ForInt32(8u, 0), FieldCodec.ForMessage(18u, JGKHKCPAJMH.IDHIIDONIOL), 66u);

	private readonly MapField<int, JGKHKCPAJMH> FHCMHLMOONH = new MapField<int, JGKHKCPAJMH>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<NKKGHFGIKJN> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovDbReflection.Descriptor.MessageTypes.get_Item(15);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint GICFPAGICGE
	{
		get
		{
			return JIBLHLBHOCC;
		}
		set
		{
			JIBLHLBHOCC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> NCCAHIALOCL => MNNKALNJGFK;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> BGDMIKDINMN => FGLCKLOAGII;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> FFDMKPNJJOC => CPOPCHCCLLA;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> CFDANMGIOGE => BDDABOCOPPK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long FKNCLGAKINJ
	{
		get
		{
			return DHCMLNDHLOD;
		}
		set
		{
			DHCMLNDHLOD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> PBBFKEAHGEH => PPKPCONAJBG;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, JGKHKCPAJMH> PKDCMOHFJNI => FHCMHLMOONH;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (GICFPAGICGE != 0)
		{
			num ^= GICFPAGICGE.GetHashCode();
		}
		num ^= MNNKALNJGFK.GetHashCode();
		num ^= FGLCKLOAGII.GetHashCode();
		num ^= CPOPCHCCLLA.GetHashCode();
		num ^= BDDABOCOPPK.GetHashCode();
		if (FKNCLGAKINJ != 0L)
		{
			num ^= FKNCLGAKINJ.GetHashCode();
		}
		num ^= PPKPCONAJBG.GetHashCode();
		num ^= PKDCMOHFJNI.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
				GICFPAGICGE = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				MNNKALNJGFK.AddEntriesFrom(ref NJLELAOLJLP, FEFGLMOEBCH);
				break;
			case 24u:
			case 26u:
				FGLCKLOAGII.AddEntriesFrom(ref NJLELAOLJLP, EKAGPMHIJFG);
				break;
			case 32u:
			case 34u:
				CPOPCHCCLLA.AddEntriesFrom(ref NJLELAOLJLP, ALGLEHOBENF);
				break;
			case 40u:
			case 42u:
				BDDABOCOPPK.AddEntriesFrom(ref NJLELAOLJLP, BFLOBHJIPOD);
				break;
			case 48u:
				FKNCLGAKINJ = NJLELAOLJLP.ReadInt64();
				break;
			case 56u:
			case 58u:
				PPKPCONAJBG.AddEntriesFrom(ref NJLELAOLJLP, CKCLIMINALE);
				break;
			case 66u:
				FHCMHLMOONH.AddEntriesFrom(ref NJLELAOLJLP, BMPPEPMILGE);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NKKGHFGIKJN()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (GICFPAGICGE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(GICFPAGICGE);
		}
		MNNKALNJGFK.WriteTo(ref PIDKCNDGKEF, FEFGLMOEBCH);
		FGLCKLOAGII.WriteTo(ref PIDKCNDGKEF, EKAGPMHIJFG);
		CPOPCHCCLLA.WriteTo(ref PIDKCNDGKEF, ALGLEHOBENF);
		BDDABOCOPPK.WriteTo(ref PIDKCNDGKEF, BFLOBHJIPOD);
		if (FKNCLGAKINJ != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteInt64(FKNCLGAKINJ);
		}
		PPKPCONAJBG.WriteTo(ref PIDKCNDGKEF, CKCLIMINALE);
		FHCMHLMOONH.WriteTo(ref PIDKCNDGKEF, BMPPEPMILGE);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NKKGHFGIKJN Clone()
	{
		return new NKKGHFGIKJN(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NKKGHFGIKJN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (GICFPAGICGE != FAGMGGJEEDO.GICFPAGICGE)
		{
			return false;
		}
		if (!MNNKALNJGFK.Equals(FAGMGGJEEDO.MNNKALNJGFK))
		{
			return false;
		}
		if (!FGLCKLOAGII.Equals(FAGMGGJEEDO.FGLCKLOAGII))
		{
			return false;
		}
		if (!CPOPCHCCLLA.Equals(FAGMGGJEEDO.CPOPCHCCLLA))
		{
			return false;
		}
		if (!BDDABOCOPPK.Equals(FAGMGGJEEDO.BDDABOCOPPK))
		{
			return false;
		}
		if (FKNCLGAKINJ != FAGMGGJEEDO.FKNCLGAKINJ)
		{
			return false;
		}
		if (!PPKPCONAJBG.Equals(FAGMGGJEEDO.PPKPCONAJBG))
		{
			return false;
		}
		if (!PKDCMOHFJNI.Equals(FAGMGGJEEDO.PKDCMOHFJNI))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NKKGHFGIKJN(NKKGHFGIKJN FAGMGGJEEDO)
		: this()
	{
		JIBLHLBHOCC = FAGMGGJEEDO.JIBLHLBHOCC;
		MNNKALNJGFK = FAGMGGJEEDO.MNNKALNJGFK.Clone();
		FGLCKLOAGII = FAGMGGJEEDO.FGLCKLOAGII.Clone();
		CPOPCHCCLLA = FAGMGGJEEDO.CPOPCHCCLLA.Clone();
		BDDABOCOPPK = FAGMGGJEEDO.BDDABOCOPPK.Clone();
		DHCMLNDHLOD = FAGMGGJEEDO.DHCMLNDHLOD;
		PPKPCONAJBG = FAGMGGJEEDO.PPKPCONAJBG.Clone();
		FHCMHLMOONH = FAGMGGJEEDO.FHCMHLMOONH.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(NKKGHFGIKJN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.GICFPAGICGE != 0)
			{
				GICFPAGICGE = FAGMGGJEEDO.GICFPAGICGE;
			}
			MNNKALNJGFK.Add(FAGMGGJEEDO.MNNKALNJGFK);
			FGLCKLOAGII.Add(FAGMGGJEEDO.FGLCKLOAGII);
			CPOPCHCCLLA.Add(FAGMGGJEEDO.CPOPCHCCLLA);
			BDDABOCOPPK.Add(FAGMGGJEEDO.BDDABOCOPPK);
			if (FAGMGGJEEDO.FKNCLGAKINJ != 0L)
			{
				FKNCLGAKINJ = FAGMGGJEEDO.FKNCLGAKINJ;
			}
			PPKPCONAJBG.Add(FAGMGGJEEDO.PPKPCONAJBG);
			FHCMHLMOONH.Add(FAGMGGJEEDO.FHCMHLMOONH);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (GICFPAGICGE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GICFPAGICGE);
		}
		num += MNNKALNJGFK.CalculateSize(FEFGLMOEBCH);
		num += FGLCKLOAGII.CalculateSize(EKAGPMHIJFG);
		num += CPOPCHCCLLA.CalculateSize(ALGLEHOBENF);
		num += BDDABOCOPPK.CalculateSize(BFLOBHJIPOD);
		if (FKNCLGAKINJ != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(FKNCLGAKINJ);
		}
		num += PPKPCONAJBG.CalculateSize(CKCLIMINALE);
		num += FHCMHLMOONH.CalculateSize(BMPPEPMILGE);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NKKGHFGIKJN);
	}
}
