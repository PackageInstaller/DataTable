using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class JLJGJIDJPEG : IMessage<JLJGJIDJPEG>, IMessage, IEquatable<JLJGJIDJPEG>, IDeepCloneable<JLJGJIDJPEG>, IBufferMessage
{
	private static readonly MessageParser<JLJGJIDJPEG> MMNJJHHIGGP = new MessageParser<JLJGJIDJPEG>(() => new JLJGJIDJPEG());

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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<JLJGJIDJPEG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => LobbyReflection.Descriptor.MessageTypes.get_Item(36);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> EMMIDNDODPD => BGLBBJFDHII;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> PCACHMDFEKC => MBFJLJFLMEP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, bool> ACMGFKILNHI => BPLLIKCANKO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(JLJGJIDJPEG FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JLJGJIDJPEG);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JLJGJIDJPEG()
	{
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(JLJGJIDJPEG FAGMGGJEEDO)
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
	public JLJGJIDJPEG(JLJGJIDJPEG FAGMGGJEEDO)
		: this()
	{
		BGLBBJFDHII = FAGMGGJEEDO.BGLBBJFDHII.Clone();
		MBFJLJFLMEP = FAGMGGJEEDO.MBFJLJFLMEP.Clone();
		BPLLIKCANKO = FAGMGGJEEDO.BPLLIKCANKO.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JLJGJIDJPEG Clone()
	{
		return new JLJGJIDJPEG(this);
	}
}
