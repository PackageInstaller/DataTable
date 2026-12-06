using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class JMHJOAALMLL : IMessage<JMHJOAALMLL>, IMessage, IEquatable<JMHJOAALMLL>, IDeepCloneable<JMHJOAALMLL>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<JMHJOAALMLL> MMNJJHHIGGP = new MessageParser<JMHJOAALMLL>(() => new JMHJOAALMLL());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int IOOHPKIBOHH = 1;

	private static readonly FieldCodec<uint> EBJDCAGNNBM = FieldCodec.ForUInt32(10u);

	private readonly RepeatedField<uint> BGLBBJFDHII = new RepeatedField<uint>();

	public const int KNBMMFOGKNB = 2;

	private static readonly FieldCodec<uint> NCBOHIFNOPK = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> MBFJLJFLMEP = new RepeatedField<uint>();

	public const int DFDCHILMGCA = 3;

	private static readonly MapField<uint, bool>.Codec JIAECGPLKGM = new MapField<uint, bool>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForBool(16u, defaultValue: false), 26u);

	private readonly MapField<uint, bool> BPLLIKCANKO = new MapField<uint, bool>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<JMHJOAALMLL> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyReflection.Descriptor.MessageTypes.get_Item(95);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> EMMIDNDODPD => BGLBBJFDHII;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> PCACHMDFEKC => MBFJLJFLMEP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, bool> ACMGFKILNHI => BPLLIKCANKO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JMHJOAALMLL Clone()
	{
		return new JMHJOAALMLL(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JMHJOAALMLL(JMHJOAALMLL FAGMGGJEEDO)
		: this()
	{
		BGLBBJFDHII = FAGMGGJEEDO.BGLBBJFDHII.Clone();
		MBFJLJFLMEP = FAGMGGJEEDO.MBFJLJFLMEP.Clone();
		BPLLIKCANKO = FAGMGGJEEDO.BPLLIKCANKO.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	public uint KGGCAEPMFHB()
	{
		return 29110u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(JMHJOAALMLL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!BGLBBJFDHII.Equals(FAGMGGJEEDO.BGLBBJFDHII))
		{
			return false;
		}
		if (!MBFJLJFLMEP.Equals(FAGMGGJEEDO.MBFJLJFLMEP))
		{
			return false;
		}
		if (!ACMGFKILNHI.Equals(FAGMGGJEEDO.ACMGFKILNHI))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		BGLBBJFDHII.WriteTo(ref PIDKCNDGKEF, EBJDCAGNNBM);
		MBFJLJFLMEP.WriteTo(ref PIDKCNDGKEF, NCBOHIFNOPK);
		BPLLIKCANKO.WriteTo(ref PIDKCNDGKEF, JIAECGPLKGM);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JMHJOAALMLL);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= BGLBBJFDHII.GetHashCode();
		num ^= MBFJLJFLMEP.GetHashCode();
		num ^= ACMGFKILNHI.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(JMHJOAALMLL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			BGLBBJFDHII.Add(FAGMGGJEEDO.BGLBBJFDHII);
			MBFJLJFLMEP.Add(FAGMGGJEEDO.MBFJLJFLMEP);
			BPLLIKCANKO.Add(FAGMGGJEEDO.BPLLIKCANKO);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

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
			case 10u:
				BGLBBJFDHII.AddEntriesFrom(ref NJLELAOLJLP, EBJDCAGNNBM);
				break;
			case 16u:
			case 18u:
				MBFJLJFLMEP.AddEntriesFrom(ref NJLELAOLJLP, NCBOHIFNOPK);
				break;
			case 26u:
				BPLLIKCANKO.AddEntriesFrom(ref NJLELAOLJLP, JIAECGPLKGM);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += BGLBBJFDHII.CalculateSize(EBJDCAGNNBM);
		num += MBFJLJFLMEP.CalculateSize(NCBOHIFNOPK);
		num += BPLLIKCANKO.CalculateSize(JIAECGPLKGM);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JMHJOAALMLL()
	{
	}
}
