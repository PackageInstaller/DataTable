using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class IMLPDBIBFOM : IMessage<IMLPDBIBFOM>, IMessage, IEquatable<IMLPDBIBFOM>, IDeepCloneable<IMLPDBIBFOM>, IBufferMessage
{
	private static readonly MessageParser<IMLPDBIBFOM> MMNJJHHIGGP = new MessageParser<IMLPDBIBFOM>(() => new IMLPDBIBFOM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int BNKGODHODHO = 1;

	private static readonly FieldCodec<uint> EMLOAPNBIJC = FieldCodec.ForUInt32(10u);

	private readonly RepeatedField<uint> JACHGOKLCGF = new RepeatedField<uint>();

	public const int OOBHHOFEEKJ = 2;

	private int GIJKPBAGBNF;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<IMLPDBIBFOM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => RougeReflection.Descriptor.MessageTypes.get_Item(24);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> PCHKALIDBIK => JACHGOKLCGF;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BJHFMJFFPHO
	{
		get
		{
			return GIJKPBAGBNF;
		}
		set
		{
			GIJKPBAGBNF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= JACHGOKLCGF.GetHashCode();
		if (BJHFMJFFPHO != 0)
		{
			num ^= BJHFMJFFPHO.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += JACHGOKLCGF.CalculateSize(EMLOAPNBIJC);
		if (BJHFMJFFPHO != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BJHFMJFFPHO);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		JACHGOKLCGF.WriteTo(ref PIDKCNDGKEF, EMLOAPNBIJC);
		if (BJHFMJFFPHO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(BJHFMJFFPHO);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(IMLPDBIBFOM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			JACHGOKLCGF.Add(FAGMGGJEEDO.JACHGOKLCGF);
			if (FAGMGGJEEDO.BJHFMJFFPHO != 0)
			{
				BJHFMJFFPHO = FAGMGGJEEDO.BJHFMJFFPHO;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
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
			case 10u:
				JACHGOKLCGF.AddEntriesFrom(ref NJLELAOLJLP, EMLOAPNBIJC);
				break;
			case 16u:
				BJHFMJFFPHO = NJLELAOLJLP.ReadInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IMLPDBIBFOM);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IMLPDBIBFOM()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IMLPDBIBFOM Clone()
	{
		return new IMLPDBIBFOM(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(IMLPDBIBFOM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!JACHGOKLCGF.Equals(FAGMGGJEEDO.JACHGOKLCGF))
		{
			return false;
		}
		if (BJHFMJFFPHO != FAGMGGJEEDO.BJHFMJFFPHO)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IMLPDBIBFOM(IMLPDBIBFOM FAGMGGJEEDO)
		: this()
	{
		JACHGOKLCGF = FAGMGGJEEDO.JACHGOKLCGF.Clone();
		GIJKPBAGBNF = FAGMGGJEEDO.GIJKPBAGBNF;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
