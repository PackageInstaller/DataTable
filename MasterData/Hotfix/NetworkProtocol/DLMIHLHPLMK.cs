using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class DLMIHLHPLMK : IMessage<DLMIHLHPLMK>, IMessage, IEquatable<DLMIHLHPLMK>, IDeepCloneable<DLMIHLHPLMK>, IBufferMessage
{
	private static readonly MessageParser<DLMIHLHPLMK> MMNJJHHIGGP = new MessageParser<DLMIHLHPLMK>(() => new DLMIHLHPLMK());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GMLHFKMDDLI = 1;

	private static readonly FieldCodec<uint> MAEHOAJEAIM = FieldCodec.ForUInt32(10u);

	private readonly RepeatedField<uint> GONCCBDPACK = new RepeatedField<uint>();

	public const int ACIFPGPPJDH = 2;

	private static readonly FieldCodec<FBGCLIOMHED> BAHHGONPGBE = FieldCodec.ForMessage(18u, FBGCLIOMHED.IDHIIDONIOL);

	private readonly RepeatedField<FBGCLIOMHED> KPEAIGLOPDF = new RepeatedField<FBGCLIOMHED>();

	public const int MAKEKFIHEOH = 3;

	private CJIDAJJBHAJ CCOFNGHLHHN;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<DLMIHLHPLMK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => RougeReflection.Descriptor.MessageTypes.get_Item(3);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> JMMOBMCIOMI => GONCCBDPACK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<FBGCLIOMHED> ECMKELOIKFJ => KPEAIGLOPDF;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DLMIHLHPLMK);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DLMIHLHPLMK(DLMIHLHPLMK FAGMGGJEEDO)
		: this()
	{
		GONCCBDPACK = FAGMGGJEEDO.GONCCBDPACK.Clone();
		KPEAIGLOPDF = FAGMGGJEEDO.KPEAIGLOPDF.Clone();
		CCOFNGHLHHN = ((FAGMGGJEEDO.CCOFNGHLHHN != null) ? FAGMGGJEEDO.CCOFNGHLHHN.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DLMIHLHPLMK Clone()
	{
		return new DLMIHLHPLMK(this);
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
			case 18u:
				KPEAIGLOPDF.AddEntriesFrom(ref NJLELAOLJLP, BAHHGONPGBE);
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
	public override int GetHashCode()
	{
		int num = 1;
		num ^= GONCCBDPACK.GetHashCode();
		num ^= KPEAIGLOPDF.GetHashCode();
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
	public bool Equals(DLMIHLHPLMK FAGMGGJEEDO)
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
		if (!KPEAIGLOPDF.Equals(FAGMGGJEEDO.KPEAIGLOPDF))
		{
			return false;
		}
		if (!object.Equals(BGDAPPGGDKP, FAGMGGJEEDO.BGDAPPGGDKP))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DLMIHLHPLMK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		GONCCBDPACK.Add(FAGMGGJEEDO.GONCCBDPACK);
		KPEAIGLOPDF.Add(FAGMGGJEEDO.KPEAIGLOPDF);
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
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		GONCCBDPACK.WriteTo(ref PIDKCNDGKEF, MAEHOAJEAIM);
		KPEAIGLOPDF.WriteTo(ref PIDKCNDGKEF, BAHHGONPGBE);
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
	public DLMIHLHPLMK()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += GONCCBDPACK.CalculateSize(MAEHOAJEAIM);
		num += KPEAIGLOPDF.CalculateSize(BAHHGONPGBE);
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
}
