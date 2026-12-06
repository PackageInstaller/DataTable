using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class JIEKPGFNHBG : IMessage<JIEKPGFNHBG>, IMessage, IEquatable<JIEKPGFNHBG>, IDeepCloneable<JIEKPGFNHBG>, IBufferMessage
{
	private static readonly MessageParser<JIEKPGFNHBG> MMNJJHHIGGP = new MessageParser<JIEKPGFNHBG>(() => new JIEKPGFNHBG());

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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<JIEKPGFNHBG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkovDbReflection.Descriptor.MessageTypes.get_Item(35);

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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> BGDMIKDINMN => FGLCKLOAGII;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> FFDMKPNJJOC => CPOPCHCCLLA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> CFDANMGIOGE => BDDABOCOPPK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JIEKPGFNHBG);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JIEKPGFNHBG(JIEKPGFNHBG FAGMGGJEEDO)
		: this()
	{
		JIBLHLBHOCC = FAGMGGJEEDO.JIBLHLBHOCC;
		MNNKALNJGFK = FAGMGGJEEDO.MNNKALNJGFK.Clone();
		FGLCKLOAGII = FAGMGGJEEDO.FGLCKLOAGII.Clone();
		CPOPCHCCLLA = FAGMGGJEEDO.CPOPCHCCLLA.Clone();
		BDDABOCOPPK = FAGMGGJEEDO.BDDABOCOPPK.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JIEKPGFNHBG Clone()
	{
		return new JIEKPGFNHBG(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(JIEKPGFNHBG FAGMGGJEEDO)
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
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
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
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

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
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(JIEKPGFNHBG FAGMGGJEEDO)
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
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JIEKPGFNHBG()
	{
	}
}
