using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class EMCBPBHKLKF : IMessage<EMCBPBHKLKF>, IMessage, IEquatable<EMCBPBHKLKF>, IDeepCloneable<EMCBPBHKLKF>, IBufferMessage
{
	private static readonly MessageParser<EMCBPBHKLKF> MMNJJHHIGGP = new MessageParser<EMCBPBHKLKF>(() => new EMCBPBHKLKF());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int AFDLJKJACPF = 1;

	private static readonly MapField<int, uint>.Codec MENFFMBGDKF = new MapField<int, uint>.Codec(FieldCodec.ForInt32(8u, 0), FieldCodec.ForUInt32(16u, 0u), 10u);

	private readonly MapField<int, uint> ENKHHFMNEDH = new MapField<int, uint>();

	public const int JLADHCGLJHE = 3;

	private CIPNJNHFNCC CHMFPCOPFHH;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<EMCBPBHKLKF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => StageReflection.Descriptor.MessageTypes.get_Item(43);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<int, uint> JECALPKCGAH => ENKHHFMNEDH;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CIPNJNHFNCC OJAKCAPLHAF
	{
		get
		{
			return CHMFPCOPFHH;
		}
		set
		{
			CHMFPCOPFHH = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EMCBPBHKLKF()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= JECALPKCGAH.GetHashCode();
		if (CHMFPCOPFHH != null)
		{
			num ^= OJAKCAPLHAF.GetHashCode();
		}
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
		ENKHHFMNEDH.WriteTo(ref PIDKCNDGKEF, MENFFMBGDKF);
		if (CHMFPCOPFHH != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(OJAKCAPLHAF);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
				ENKHHFMNEDH.AddEntriesFrom(ref NJLELAOLJLP, MENFFMBGDKF);
				break;
			case 26u:
				if (CHMFPCOPFHH == null)
				{
					OJAKCAPLHAF = new CIPNJNHFNCC();
				}
				NJLELAOLJLP.ReadMessage(OJAKCAPLHAF);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += ENKHHFMNEDH.CalculateSize(MENFFMBGDKF);
		if (CHMFPCOPFHH != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OJAKCAPLHAF);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EMCBPBHKLKF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!JECALPKCGAH.Equals(FAGMGGJEEDO.JECALPKCGAH))
		{
			return false;
		}
		if (!object.Equals(OJAKCAPLHAF, FAGMGGJEEDO.OJAKCAPLHAF))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(EMCBPBHKLKF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		ENKHHFMNEDH.Add(FAGMGGJEEDO.ENKHHFMNEDH);
		if (FAGMGGJEEDO.CHMFPCOPFHH != null)
		{
			if (CHMFPCOPFHH == null)
			{
				OJAKCAPLHAF = new CIPNJNHFNCC();
			}
			OJAKCAPLHAF.MergeFrom(FAGMGGJEEDO.OJAKCAPLHAF);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EMCBPBHKLKF Clone()
	{
		return new EMCBPBHKLKF(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EMCBPBHKLKF(EMCBPBHKLKF FAGMGGJEEDO)
		: this()
	{
		ENKHHFMNEDH = FAGMGGJEEDO.ENKHHFMNEDH.Clone();
		CHMFPCOPFHH = ((FAGMGGJEEDO.CHMFPCOPFHH != null) ? FAGMGGJEEDO.CHMFPCOPFHH.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EMCBPBHKLKF);
	}
}
