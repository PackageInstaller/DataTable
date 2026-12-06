using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class AOCCPMINCPI : IMessage<AOCCPMINCPI>, IMessage, IEquatable<AOCCPMINCPI>, IDeepCloneable<AOCCPMINCPI>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<AOCCPMINCPI> MMNJJHHIGGP = new MessageParser<AOCCPMINCPI>(() => new AOCCPMINCPI());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PIMFBIACHHA = 1;

	private uint JMHKJDNGKAD;

	public const int JEGEMNFOEMM = 2;

	private static readonly FieldCodec<NFPAIHFKCCO> INIBALNNHEK = FieldCodec.ForMessage(18u, NFPAIHFKCCO.IDHIIDONIOL);

	private readonly RepeatedField<NFPAIHFKCCO> MBNBEKICKEO = new RepeatedField<NFPAIHFKCCO>();

	public const int KDNDIOKOEIB = 3;

	private static readonly MapField<uint, uint>.Codec LEGBHHEPBIF = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 26u);

	private readonly MapField<uint, uint> CCBJIGCMCBH = new MapField<uint, uint>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<AOCCPMINCPI> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ChatChannelReflection.Descriptor.MessageTypes.get_Item(16);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint NJHNAPADJAH
	{
		get
		{
			return JMHKJDNGKAD;
		}
		set
		{
			JMHKJDNGKAD = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<NFPAIHFKCCO> ECOBIJIOKFA => MBNBEKICKEO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> NLDIEBOKMDP => CCBJIGCMCBH;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public AOCCPMINCPI(AOCCPMINCPI FAGMGGJEEDO)
		: this()
	{
		JMHKJDNGKAD = FAGMGGJEEDO.JMHKJDNGKAD;
		MBNBEKICKEO = FAGMGGJEEDO.MBNBEKICKEO.Clone();
		CCBJIGCMCBH = FAGMGGJEEDO.CCBJIGCMCBH.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
				NJHNAPADJAH = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				MBNBEKICKEO.AddEntriesFrom(ref NJLELAOLJLP, INIBALNNHEK);
				break;
			case 26u:
				CCBJIGCMCBH.AddEntriesFrom(ref NJLELAOLJLP, LEGBHHEPBIF);
				break;
			}
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 11733u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (NJHNAPADJAH != 0)
		{
			num ^= NJHNAPADJAH.GetHashCode();
		}
		num ^= MBNBEKICKEO.GetHashCode();
		num ^= NLDIEBOKMDP.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AOCCPMINCPI Clone()
	{
		return new AOCCPMINCPI(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AOCCPMINCPI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NJHNAPADJAH != FAGMGGJEEDO.NJHNAPADJAH)
		{
			return false;
		}
		if (!MBNBEKICKEO.Equals(FAGMGGJEEDO.MBNBEKICKEO))
		{
			return false;
		}
		if (!NLDIEBOKMDP.Equals(FAGMGGJEEDO.NLDIEBOKMDP))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (NJHNAPADJAH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(NJHNAPADJAH);
		}
		MBNBEKICKEO.WriteTo(ref PIDKCNDGKEF, INIBALNNHEK);
		CCBJIGCMCBH.WriteTo(ref PIDKCNDGKEF, LEGBHHEPBIF);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AOCCPMINCPI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public AOCCPMINCPI()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (NJHNAPADJAH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NJHNAPADJAH);
		}
		num += MBNBEKICKEO.CalculateSize(INIBALNNHEK);
		num += CCBJIGCMCBH.CalculateSize(LEGBHHEPBIF);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AOCCPMINCPI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.NJHNAPADJAH != 0)
			{
				NJHNAPADJAH = FAGMGGJEEDO.NJHNAPADJAH;
			}
			MBNBEKICKEO.Add(FAGMGGJEEDO.MBNBEKICKEO);
			CCBJIGCMCBH.Add(FAGMGGJEEDO.CCBJIGCMCBH);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}
}
