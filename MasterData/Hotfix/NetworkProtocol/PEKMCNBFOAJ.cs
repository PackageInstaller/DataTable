using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class PEKMCNBFOAJ : IMessage<PEKMCNBFOAJ>, IMessage, IEquatable<PEKMCNBFOAJ>, IDeepCloneable<PEKMCNBFOAJ>, IBufferMessage
{
	private static readonly MessageParser<PEKMCNBFOAJ> MMNJJHHIGGP = new MessageParser<PEKMCNBFOAJ>(() => new PEKMCNBFOAJ());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int OAKCNAEHDKL = 1;

	private static readonly FieldCodec<JAHFLAFPBBB> NJEENHPMGLD = FieldCodec.ForMessage(10u, JAHFLAFPBBB.IDHIIDONIOL);

	private readonly RepeatedField<JAHFLAFPBBB> IILHLCPIEPD = new RepeatedField<JAHFLAFPBBB>();

	public const int LFJEOEMODFM = 2;

	private static readonly FieldCodec<JAHFLAFPBBB> EMFJIJKHFKJ = FieldCodec.ForMessage(18u, JAHFLAFPBBB.IDHIIDONIOL);

	private readonly RepeatedField<JAHFLAFPBBB> ONJOPGAFKFF = new RepeatedField<JAHFLAFPBBB>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PEKMCNBFOAJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ChatReflection.Descriptor.MessageTypes.get_Item(6);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<JAHFLAFPBBB> DIIELFEDCEA => IILHLCPIEPD;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<JAHFLAFPBBB> BAKCKLPILJC => ONJOPGAFKFF;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PEKMCNBFOAJ(PEKMCNBFOAJ FAGMGGJEEDO)
		: this()
	{
		IILHLCPIEPD = FAGMGGJEEDO.IILHLCPIEPD.Clone();
		ONJOPGAFKFF = FAGMGGJEEDO.ONJOPGAFKFF.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= IILHLCPIEPD.GetHashCode();
		num ^= ONJOPGAFKFF.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += IILHLCPIEPD.CalculateSize(NJEENHPMGLD);
		num += ONJOPGAFKFF.CalculateSize(EMFJIJKHFKJ);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PEKMCNBFOAJ Clone()
	{
		return new PEKMCNBFOAJ(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(PEKMCNBFOAJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			IILHLCPIEPD.Add(FAGMGGJEEDO.IILHLCPIEPD);
			ONJOPGAFKFF.Add(FAGMGGJEEDO.ONJOPGAFKFF);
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
			case 10u:
				IILHLCPIEPD.AddEntriesFrom(ref NJLELAOLJLP, NJEENHPMGLD);
				break;
			case 18u:
				ONJOPGAFKFF.AddEntriesFrom(ref NJLELAOLJLP, EMFJIJKHFKJ);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PEKMCNBFOAJ()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PEKMCNBFOAJ);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		IILHLCPIEPD.WriteTo(ref PIDKCNDGKEF, NJEENHPMGLD);
		ONJOPGAFKFF.WriteTo(ref PIDKCNDGKEF, EMFJIJKHFKJ);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(PEKMCNBFOAJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!IILHLCPIEPD.Equals(FAGMGGJEEDO.IILHLCPIEPD))
		{
			return false;
		}
		if (!ONJOPGAFKFF.Equals(FAGMGGJEEDO.ONJOPGAFKFF))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}
}
