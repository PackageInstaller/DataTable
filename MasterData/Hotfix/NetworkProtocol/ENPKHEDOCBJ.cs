using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

[Obsolete]
public sealed class ENPKHEDOCBJ : IMessage<ENPKHEDOCBJ>, IMessage, IEquatable<ENPKHEDOCBJ>, IDeepCloneable<ENPKHEDOCBJ>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<ENPKHEDOCBJ> MMNJJHHIGGP = new MessageParser<ENPKHEDOCBJ>(() => new ENPKHEDOCBJ());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int IKMAALEJAJO = 1;

	private static readonly FieldCodec<uint> LAEGAEBALGE = FieldCodec.ForUInt32(10u);

	private readonly RepeatedField<uint> FHNHHMKHFDL = new RepeatedField<uint>();

	public const int GHIFMDKICNB = 2;

	private uint NEBEOEIEGAI;

	public const int GANJKIFJGNL = 3;

	private uint HMDNPLIMFDN;

	public const int PPJPEPFKIIO = 4;

	private static readonly FieldCodec<uint> OGJBNPGPHFA = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> IKFOKBKHELE = new RepeatedField<uint>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<ENPKHEDOCBJ> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SandboxReflection.Descriptor.MessageTypes.get_Item(19);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> NCJEBBJBGDG => FHNHHMKHFDL;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint FHIJJKLFAHG
	{
		get
		{
			return NEBEOEIEGAI;
		}
		set
		{
			NEBEOEIEGAI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> KCMJKJAKGOD => IKFOKBKHELE;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ENPKHEDOCBJ(ENPKHEDOCBJ FAGMGGJEEDO)
		: this()
	{
		FHNHHMKHFDL = FAGMGGJEEDO.FHNHHMKHFDL.Clone();
		NEBEOEIEGAI = FAGMGGJEEDO.NEBEOEIEGAI;
		HMDNPLIMFDN = FAGMGGJEEDO.HMDNPLIMFDN;
		IKFOKBKHELE = FAGMGGJEEDO.IKFOKBKHELE.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
				FHNHHMKHFDL.AddEntriesFrom(ref NJLELAOLJLP, LAEGAEBALGE);
				break;
			case 16u:
				FHIJJKLFAHG = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				BMIIGAFHLBN = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
			case 34u:
				IKFOKBKHELE.AddEntriesFrom(ref NJLELAOLJLP, OGJBNPGPHFA);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ENPKHEDOCBJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			FHNHHMKHFDL.Add(FAGMGGJEEDO.FHNHHMKHFDL);
			if (FAGMGGJEEDO.FHIJJKLFAHG != 0)
			{
				FHIJJKLFAHG = FAGMGGJEEDO.FHIJJKLFAHG;
			}
			if (FAGMGGJEEDO.BMIIGAFHLBN != 0)
			{
				BMIIGAFHLBN = FAGMGGJEEDO.BMIIGAFHLBN;
			}
			IKFOKBKHELE.Add(FAGMGGJEEDO.IKFOKBKHELE);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ENPKHEDOCBJ);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ENPKHEDOCBJ()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ENPKHEDOCBJ Clone()
	{
		return new ENPKHEDOCBJ(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		FHNHHMKHFDL.WriteTo(ref PIDKCNDGKEF, LAEGAEBALGE);
		if (FHIJJKLFAHG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(FHIJJKLFAHG);
		}
		if (BMIIGAFHLBN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(BMIIGAFHLBN);
		}
		IKFOKBKHELE.WriteTo(ref PIDKCNDGKEF, OGJBNPGPHFA);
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
		num ^= FHNHHMKHFDL.GetHashCode();
		if (FHIJJKLFAHG != 0)
		{
			num ^= FHIJJKLFAHG.GetHashCode();
		}
		if (BMIIGAFHLBN != 0)
		{
			num ^= BMIIGAFHLBN.GetHashCode();
		}
		num ^= IKFOKBKHELE.GetHashCode();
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
		num += FHNHHMKHFDL.CalculateSize(LAEGAEBALGE);
		if (FHIJJKLFAHG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FHIJJKLFAHG);
		}
		if (BMIIGAFHLBN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BMIIGAFHLBN);
		}
		num += IKFOKBKHELE.CalculateSize(OGJBNPGPHFA);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	public uint KGGCAEPMFHB()
	{
		return 21419u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ENPKHEDOCBJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!FHNHHMKHFDL.Equals(FAGMGGJEEDO.FHNHHMKHFDL))
		{
			return false;
		}
		if (FHIJJKLFAHG != FAGMGGJEEDO.FHIJJKLFAHG)
		{
			return false;
		}
		if (BMIIGAFHLBN != FAGMGGJEEDO.BMIIGAFHLBN)
		{
			return false;
		}
		if (!IKFOKBKHELE.Equals(FAGMGGJEEDO.IKFOKBKHELE))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
