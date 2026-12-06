using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

[Obsolete]
public sealed class AIENNFFOJEB : IMessage<AIENNFFOJEB>, IMessage, IEquatable<AIENNFFOJEB>, IDeepCloneable<AIENNFFOJEB>, IBufferMessage
{
	private static readonly MessageParser<AIENNFFOJEB> MMNJJHHIGGP = new MessageParser<AIENNFFOJEB>(() => new AIENNFFOJEB());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int BKBBBACCAGJ = 1;

	private static readonly FieldCodec<uint> EEFAPCPBLKG = FieldCodec.ForUInt32(10u);

	private readonly RepeatedField<uint> HLJADHNPAAP = new RepeatedField<uint>();

	public const int DODNCOBHHPM = 2;

	private static readonly FieldCodec<uint> IAIDCCLCLEL = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> KIPNHDGIKPG = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<AIENNFFOJEB> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DbBaseReflection.Descriptor.MessageTypes.get_Item(17);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> GMOOPNMCNKE => HLJADHNPAAP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> NOFOPEFGJNM => KIPNHDGIKPG;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += HLJADHNPAAP.CalculateSize(EEFAPCPBLKG);
		num += KIPNHDGIKPG.CalculateSize(IAIDCCLCLEL);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(AIENNFFOJEB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			HLJADHNPAAP.Add(FAGMGGJEEDO.HLJADHNPAAP);
			KIPNHDGIKPG.Add(FAGMGGJEEDO.KIPNHDGIKPG);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AIENNFFOJEB()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AIENNFFOJEB);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AIENNFFOJEB Clone()
	{
		return new AIENNFFOJEB(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AIENNFFOJEB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!HLJADHNPAAP.Equals(FAGMGGJEEDO.HLJADHNPAAP))
		{
			return false;
		}
		if (!KIPNHDGIKPG.Equals(FAGMGGJEEDO.KIPNHDGIKPG))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				HLJADHNPAAP.AddEntriesFrom(ref NJLELAOLJLP, EEFAPCPBLKG);
				break;
			case 16u:
			case 18u:
				KIPNHDGIKPG.AddEntriesFrom(ref NJLELAOLJLP, IAIDCCLCLEL);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		HLJADHNPAAP.WriteTo(ref PIDKCNDGKEF, EEFAPCPBLKG);
		KIPNHDGIKPG.WriteTo(ref PIDKCNDGKEF, IAIDCCLCLEL);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AIENNFFOJEB(AIENNFFOJEB FAGMGGJEEDO)
		: this()
	{
		HLJADHNPAAP = FAGMGGJEEDO.HLJADHNPAAP.Clone();
		KIPNHDGIKPG = FAGMGGJEEDO.KIPNHDGIKPG.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= HLJADHNPAAP.GetHashCode();
		num ^= KIPNHDGIKPG.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
