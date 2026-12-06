using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class HMNFNDPNGHL : IMessage<HMNFNDPNGHL>, IMessage, IEquatable<HMNFNDPNGHL>, IDeepCloneable<HMNFNDPNGHL>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<HMNFNDPNGHL> MMNJJHHIGGP = new MessageParser<HMNFNDPNGHL>(() => new HMNFNDPNGHL());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int JEGEMNFOEMM = 1;

	private static readonly FieldCodec<NFPAIHFKCCO> INIBALNNHEK = FieldCodec.ForMessage(10u, NFPAIHFKCCO.IDHIIDONIOL);

	private readonly RepeatedField<NFPAIHFKCCO> MBNBEKICKEO = new RepeatedField<NFPAIHFKCCO>();

	public const int PIMFBIACHHA = 2;

	private uint JMHKJDNGKAD;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<HMNFNDPNGHL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ChatChannelReflection.Descriptor.MessageTypes.get_Item(11);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<NFPAIHFKCCO> ECOBIJIOKFA => MBNBEKICKEO;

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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		MBNBEKICKEO.WriteTo(ref PIDKCNDGKEF, INIBALNNHEK);
		if (NJHNAPADJAH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NJHNAPADJAH);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HMNFNDPNGHL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			MBNBEKICKEO.Add(FAGMGGJEEDO.MBNBEKICKEO);
			if (FAGMGGJEEDO.NJHNAPADJAH != 0)
			{
				NJHNAPADJAH = FAGMGGJEEDO.NJHNAPADJAH;
			}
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(HMNFNDPNGHL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!MBNBEKICKEO.Equals(FAGMGGJEEDO.MBNBEKICKEO))
		{
			return false;
		}
		if (NJHNAPADJAH != FAGMGGJEEDO.NJHNAPADJAH)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= MBNBEKICKEO.GetHashCode();
		if (NJHNAPADJAH != 0)
		{
			num ^= NJHNAPADJAH.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HMNFNDPNGHL Clone()
	{
		return new HMNFNDPNGHL(this);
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
			case 10u:
				MBNBEKICKEO.AddEntriesFrom(ref NJLELAOLJLP, INIBALNNHEK);
				break;
			case 16u:
				NJHNAPADJAH = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HMNFNDPNGHL);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HMNFNDPNGHL()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HMNFNDPNGHL(HMNFNDPNGHL FAGMGGJEEDO)
		: this()
	{
		MBNBEKICKEO = FAGMGGJEEDO.MBNBEKICKEO.Clone();
		JMHKJDNGKAD = FAGMGGJEEDO.JMHKJDNGKAD;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 11728u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += MBNBEKICKEO.CalculateSize(INIBALNNHEK);
		if (NJHNAPADJAH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NJHNAPADJAH);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
