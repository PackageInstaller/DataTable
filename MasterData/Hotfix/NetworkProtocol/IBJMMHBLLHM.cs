using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class IBJMMHBLLHM : IMessage<IBJMMHBLLHM>, IMessage, IEquatable<IBJMMHBLLHM>, IDeepCloneable<IBJMMHBLLHM>, IBufferMessage
{
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static class MMNIDKAMEOH
	{
		public enum GKEAAFKDHOB
		{
			[OriginalName("AddFunction")]
			AddFunction,
			[OriginalName("RemoveFunction")]
			RemoveFunction,
			[OriginalName("OnOff")]
			OnOff
		}
	}

	private static readonly MessageParser<IBJMMHBLLHM> MMNJJHHIGGP = new MessageParser<IBJMMHBLLHM>(() => new IBJMMHBLLHM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int OPGLOHMMIII = 1;

	private MMNIDKAMEOH.GKEAAFKDHOB PCOKJCMEKPM;

	public const int GANJKIFJGNL = 2;

	private uint HMDNPLIMFDN;

	public const int PGNNAFDJJOM = 3;

	private static readonly MapField<uint, bool>.Codec HICBDEKGNGE = new MapField<uint, bool>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForBool(16u, defaultValue: false), 26u);

	private readonly MapField<uint, bool> AMKOEELMPFE = new MapField<uint, bool>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<IBJMMHBLLHM> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MonopolyReflection.Descriptor.MessageTypes.get_Item(41);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MMNIDKAMEOH.GKEAAFKDHOB BDECDKOIEJO
	{
		get
		{
			return PCOKJCMEKPM;
		}
		set
		{
			PCOKJCMEKPM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint BMIIGAFHLBN
	{
		get
		{
			return HMDNPLIMFDN;
		}
		set
		{
			HMDNPLIMFDN = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, bool> FPMABPNNOJD => AMKOEELMPFE;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IBJMMHBLLHM Clone()
	{
		return new IBJMMHBLLHM(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BDECDKOIEJO != MMNIDKAMEOH.GKEAAFKDHOB.AddFunction)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)BDECDKOIEJO);
		}
		if (BMIIGAFHLBN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BMIIGAFHLBN);
		}
		num += AMKOEELMPFE.CalculateSize(HICBDEKGNGE);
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
				BDECDKOIEJO = (MMNIDKAMEOH.GKEAAFKDHOB)NJLELAOLJLP.ReadEnum();
				break;
			case 16u:
				BMIIGAFHLBN = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				AMKOEELMPFE.AddEntriesFrom(ref NJLELAOLJLP, HICBDEKGNGE);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BDECDKOIEJO != MMNIDKAMEOH.GKEAAFKDHOB.AddFunction)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteEnum((int)BDECDKOIEJO);
		}
		if (BMIIGAFHLBN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BMIIGAFHLBN);
		}
		AMKOEELMPFE.WriteTo(ref PIDKCNDGKEF, HICBDEKGNGE);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IBJMMHBLLHM()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IBJMMHBLLHM);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IBJMMHBLLHM(IBJMMHBLLHM FAGMGGJEEDO)
		: this()
	{
		PCOKJCMEKPM = FAGMGGJEEDO.PCOKJCMEKPM;
		HMDNPLIMFDN = FAGMGGJEEDO.HMDNPLIMFDN;
		AMKOEELMPFE = FAGMGGJEEDO.AMKOEELMPFE.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(IBJMMHBLLHM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BDECDKOIEJO != FAGMGGJEEDO.BDECDKOIEJO)
		{
			return false;
		}
		if (BMIIGAFHLBN != FAGMGGJEEDO.BMIIGAFHLBN)
		{
			return false;
		}
		if (!FPMABPNNOJD.Equals(FAGMGGJEEDO.FPMABPNNOJD))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (BDECDKOIEJO != MMNIDKAMEOH.GKEAAFKDHOB.AddFunction)
		{
			num ^= BDECDKOIEJO.GetHashCode();
		}
		if (BMIIGAFHLBN != 0)
		{
			num ^= BMIIGAFHLBN.GetHashCode();
		}
		num ^= FPMABPNNOJD.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(IBJMMHBLLHM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BDECDKOIEJO != MMNIDKAMEOH.GKEAAFKDHOB.AddFunction)
			{
				BDECDKOIEJO = FAGMGGJEEDO.BDECDKOIEJO;
			}
			if (FAGMGGJEEDO.BMIIGAFHLBN != 0)
			{
				BMIIGAFHLBN = FAGMGGJEEDO.BMIIGAFHLBN;
			}
			AMKOEELMPFE.Add(FAGMGGJEEDO.AMKOEELMPFE);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}
}
