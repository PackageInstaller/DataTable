using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class MAMGJCKKPIB : IMessage<MAMGJCKKPIB>, IMessage, IEquatable<MAMGJCKKPIB>, IDeepCloneable<MAMGJCKKPIB>, IBufferMessage
{
	private static readonly MessageParser<MAMGJCKKPIB> MMNJJHHIGGP = new MessageParser<MAMGJCKKPIB>(() => new MAMGJCKKPIB());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PMFHODLCIII = 10;

	private static readonly MapField<uint, HKMLENGALDP>.Codec BPJJAABBGBA = new MapField<uint, HKMLENGALDP>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, HKMLENGALDP.IDHIIDONIOL), 82u);

	private readonly MapField<uint, HKMLENGALDP> OMHHLGKEMPP = new MapField<uint, HKMLENGALDP>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<MAMGJCKKPIB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneSystemReflection.Descriptor.MessageTypes.get_Item(30);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, HKMLENGALDP> JBPDIDKHCFN => OMHHLGKEMPP;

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
		OMHHLGKEMPP.WriteTo(ref PIDKCNDGKEF, BPJJAABBGBA);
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
		num ^= JBPDIDKHCFN.GetHashCode();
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
		num += OMHHLGKEMPP.CalculateSize(BPJJAABBGBA);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MAMGJCKKPIB);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			if (num != 82)
			{
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
			}
			else
			{
				OMHHLGKEMPP.AddEntriesFrom(ref NJLELAOLJLP, BPJJAABBGBA);
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MAMGJCKKPIB Clone()
	{
		return new MAMGJCKKPIB(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MAMGJCKKPIB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!JBPDIDKHCFN.Equals(FAGMGGJEEDO.JBPDIDKHCFN))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MAMGJCKKPIB(MAMGJCKKPIB FAGMGGJEEDO)
		: this()
	{
		OMHHLGKEMPP = FAGMGGJEEDO.OMHHLGKEMPP.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MAMGJCKKPIB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			OMHHLGKEMPP.Add(FAGMGGJEEDO.OMHHLGKEMPP);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MAMGJCKKPIB()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}
}
