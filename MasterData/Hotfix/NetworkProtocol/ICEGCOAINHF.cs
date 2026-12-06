using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class ICEGCOAINHF : IMessage<ICEGCOAINHF>, IMessage, IEquatable<ICEGCOAINHF>, IDeepCloneable<ICEGCOAINHF>, IBufferMessage
{
	private static readonly MessageParser<ICEGCOAINHF> MMNJJHHIGGP = new MessageParser<ICEGCOAINHF>(() => new ICEGCOAINHF());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GMLHFKMDDLI = 1;

	private static readonly FieldCodec<uint> MAEHOAJEAIM = FieldCodec.ForUInt32(10u);

	private readonly RepeatedField<uint> GONCCBDPACK = new RepeatedField<uint>();

	public const int BOLIIJGLOBE = 2;

	private static readonly FieldCodec<uint> DJOJHOBEDDH = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> DGCCAKFDIIN = new RepeatedField<uint>();

	public const int MAKEKFIHEOH = 3;

	private CJIDAJJBHAJ CCOFNGHLHHN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ICEGCOAINHF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => RougeReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> JMMOBMCIOMI => GONCCBDPACK;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> IEOHIKGAEDG => DGCCAKFDIIN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CJIDAJJBHAJ BGDAPPGGDKP
	{
		get
		{
			return CCOFNGHLHHN;
		}
		set
		{
			CCOFNGHLHHN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ICEGCOAINHF);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		GONCCBDPACK.WriteTo(ref PIDKCNDGKEF, MAEHOAJEAIM);
		DGCCAKFDIIN.WriteTo(ref PIDKCNDGKEF, DJOJHOBEDDH);
		if (CCOFNGHLHHN != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(BGDAPPGGDKP);
		}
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
		num += GONCCBDPACK.CalculateSize(MAEHOAJEAIM);
		num += DGCCAKFDIIN.CalculateSize(DJOJHOBEDDH);
		if (CCOFNGHLHHN != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BGDAPPGGDKP);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ICEGCOAINHF(ICEGCOAINHF FAGMGGJEEDO)
		: this()
	{
		GONCCBDPACK = FAGMGGJEEDO.GONCCBDPACK.Clone();
		DGCCAKFDIIN = FAGMGGJEEDO.DGCCAKFDIIN.Clone();
		CCOFNGHLHHN = ((FAGMGGJEEDO.CCOFNGHLHHN != null) ? FAGMGGJEEDO.CCOFNGHLHHN.Clone() : null);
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
			case 10u:
				GONCCBDPACK.AddEntriesFrom(ref NJLELAOLJLP, MAEHOAJEAIM);
				break;
			case 16u:
			case 18u:
				DGCCAKFDIIN.AddEntriesFrom(ref NJLELAOLJLP, DJOJHOBEDDH);
				break;
			case 26u:
				if (CCOFNGHLHHN == null)
				{
					BGDAPPGGDKP = new CJIDAJJBHAJ();
				}
				NJLELAOLJLP.ReadMessage(BGDAPPGGDKP);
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
	public ICEGCOAINHF Clone()
	{
		return new ICEGCOAINHF(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ICEGCOAINHF()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(ICEGCOAINHF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		GONCCBDPACK.Add(FAGMGGJEEDO.GONCCBDPACK);
		DGCCAKFDIIN.Add(FAGMGGJEEDO.DGCCAKFDIIN);
		if (FAGMGGJEEDO.CCOFNGHLHHN != null)
		{
			if (CCOFNGHLHHN == null)
			{
				BGDAPPGGDKP = new CJIDAJJBHAJ();
			}
			BGDAPPGGDKP.MergeFrom(FAGMGGJEEDO.BGDAPPGGDKP);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= GONCCBDPACK.GetHashCode();
		num ^= DGCCAKFDIIN.GetHashCode();
		if (CCOFNGHLHHN != null)
		{
			num ^= BGDAPPGGDKP.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(ICEGCOAINHF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!GONCCBDPACK.Equals(FAGMGGJEEDO.GONCCBDPACK))
		{
			return false;
		}
		if (!DGCCAKFDIIN.Equals(FAGMGGJEEDO.DGCCAKFDIIN))
		{
			return false;
		}
		if (!object.Equals(BGDAPPGGDKP, FAGMGGJEEDO.BGDAPPGGDKP))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
