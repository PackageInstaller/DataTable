using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class FGBJBFGGLFA : IMessage<FGBJBFGGLFA>, IMessage, IEquatable<FGBJBFGGLFA>, IDeepCloneable<FGBJBFGGLFA>, IBufferMessage
{
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static class NFCNLPFLIMG
	{
		public enum MHMOHKBBMBC
		{
			[OriginalName("Collection_None")]
			CollectionNone,
			[OriginalName("Collection_Chip")]
			CollectionChip,
			[OriginalName("Collection_Precious")]
			CollectionPrecious,
			[OriginalName("Collection_Ending")]
			CollectionEnding,
			[OriginalName("Collection_Event")]
			CollectionEvent,
			[OriginalName("Collection_Max")]
			CollectionMax
		}
	}

	private static readonly MessageParser<FGBJBFGGLFA> MMNJJHHIGGP = new MessageParser<FGBJBFGGLFA>(() => new FGBJBFGGLFA());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PLOHAOMENGM = 1;

	private NFCNLPFLIMG.MHMOHKBBMBC FOJEDCIAJBI;

	public const int OEJGECFMCOE = 2;

	private static readonly MapField<uint, bool>.Codec JHJDPHGNOOO = new MapField<uint, bool>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForBool(16u, defaultValue: false), 18u);

	private readonly MapField<uint, bool> ACOGPALPAFG = new MapField<uint, bool>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FGBJBFGGLFA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => RougeReflection.Descriptor.MessageTypes.get_Item(16);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NFCNLPFLIMG.MHMOHKBBMBC IABFELBOBMC
	{
		get
		{
			return FOJEDCIAJBI;
		}
		set
		{
			FOJEDCIAJBI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, bool> PBOAIIHLMIN => ACOGPALPAFG;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FGBJBFGGLFA);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (IABFELBOBMC != NFCNLPFLIMG.MHMOHKBBMBC.CollectionNone)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)IABFELBOBMC);
		}
		num += ACOGPALPAFG.CalculateSize(JHJDPHGNOOO);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (IABFELBOBMC != NFCNLPFLIMG.MHMOHKBBMBC.CollectionNone)
		{
			num ^= IABFELBOBMC.GetHashCode();
		}
		num ^= PBOAIIHLMIN.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FGBJBFGGLFA(FGBJBFGGLFA FAGMGGJEEDO)
		: this()
	{
		FOJEDCIAJBI = FAGMGGJEEDO.FOJEDCIAJBI;
		ACOGPALPAFG = FAGMGGJEEDO.ACOGPALPAFG.Clone();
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
				IABFELBOBMC = (NFCNLPFLIMG.MHMOHKBBMBC)NJLELAOLJLP.ReadEnum();
				break;
			case 18u:
				ACOGPALPAFG.AddEntriesFrom(ref NJLELAOLJLP, JHJDPHGNOOO);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(FGBJBFGGLFA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (IABFELBOBMC != FAGMGGJEEDO.IABFELBOBMC)
		{
			return false;
		}
		if (!PBOAIIHLMIN.Equals(FAGMGGJEEDO.PBOAIIHLMIN))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (IABFELBOBMC != NFCNLPFLIMG.MHMOHKBBMBC.CollectionNone)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteEnum((int)IABFELBOBMC);
		}
		ACOGPALPAFG.WriteTo(ref PIDKCNDGKEF, JHJDPHGNOOO);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
	public FGBJBFGGLFA Clone()
	{
		return new FGBJBFGGLFA(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(FGBJBFGGLFA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.IABFELBOBMC != NFCNLPFLIMG.MHMOHKBBMBC.CollectionNone)
			{
				IABFELBOBMC = FAGMGGJEEDO.IABFELBOBMC;
			}
			ACOGPALPAFG.Add(FAGMGGJEEDO.ACOGPALPAFG);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
	public FGBJBFGGLFA()
	{
	}
}
