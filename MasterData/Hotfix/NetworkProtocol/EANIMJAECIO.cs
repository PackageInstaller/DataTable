using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

[Obsolete]
public sealed class EANIMJAECIO : IMessage<EANIMJAECIO>, IMessage, IEquatable<EANIMJAECIO>, IDeepCloneable<EANIMJAECIO>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<EANIMJAECIO> MMNJJHHIGGP = new MessageParser<EANIMJAECIO>(() => new EANIMJAECIO());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GHIFMDKICNB = 1;

	private uint NEBEOEIEGAI;

	public const int GANJKIFJGNL = 2;

	private uint HMDNPLIMFDN;

	public const int IKMAALEJAJO = 3;

	private static readonly FieldCodec<uint> LAEGAEBALGE = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> FHNHHMKHFDL = new RepeatedField<uint>();

	public const int PPJPEPFKIIO = 4;

	private static readonly FieldCodec<uint> OGJBNPGPHFA = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> IKFOKBKHELE = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<EANIMJAECIO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => SandboxReflection.Descriptor.MessageTypes.get_Item(18);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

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

	[DebuggerNonUserCode]
	[Obsolete]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> NCJEBBJBGDG => FHNHHMKHFDL;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> KCMJKJAKGOD => IKFOKBKHELE;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (FHIJJKLFAHG != 0)
		{
			num ^= FHIJJKLFAHG.GetHashCode();
		}
		if (BMIIGAFHLBN != 0)
		{
			num ^= BMIIGAFHLBN.GetHashCode();
		}
		num ^= FHNHHMKHFDL.GetHashCode();
		num ^= IKFOKBKHELE.GetHashCode();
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
		if (FHIJJKLFAHG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(FHIJJKLFAHG);
		}
		if (BMIIGAFHLBN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BMIIGAFHLBN);
		}
		FHNHHMKHFDL.WriteTo(ref PIDKCNDGKEF, LAEGAEBALGE);
		IKFOKBKHELE.WriteTo(ref PIDKCNDGKEF, OGJBNPGPHFA);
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
		if (FHIJJKLFAHG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FHIJJKLFAHG);
		}
		if (BMIIGAFHLBN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BMIIGAFHLBN);
		}
		num += FHNHHMKHFDL.CalculateSize(LAEGAEBALGE);
		num += IKFOKBKHELE.CalculateSize(OGJBNPGPHFA);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EANIMJAECIO Clone()
	{
		return new EANIMJAECIO(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EANIMJAECIO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.FHIJJKLFAHG != 0)
			{
				FHIJJKLFAHG = FAGMGGJEEDO.FHIJJKLFAHG;
			}
			if (FAGMGGJEEDO.BMIIGAFHLBN != 0)
			{
				BMIIGAFHLBN = FAGMGGJEEDO.BMIIGAFHLBN;
			}
			FHNHHMKHFDL.Add(FAGMGGJEEDO.FHNHHMKHFDL);
			IKFOKBKHELE.Add(FAGMGGJEEDO.IKFOKBKHELE);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 21418u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EANIMJAECIO);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EANIMJAECIO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (FHIJJKLFAHG != FAGMGGJEEDO.FHIJJKLFAHG)
		{
			return false;
		}
		if (BMIIGAFHLBN != FAGMGGJEEDO.BMIIGAFHLBN)
		{
			return false;
		}
		if (!FHNHHMKHFDL.Equals(FAGMGGJEEDO.FHNHHMKHFDL))
		{
			return false;
		}
		if (!IKFOKBKHELE.Equals(FAGMGGJEEDO.IKFOKBKHELE))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				FHIJJKLFAHG = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				BMIIGAFHLBN = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
			case 26u:
				FHNHHMKHFDL.AddEntriesFrom(ref NJLELAOLJLP, LAEGAEBALGE);
				break;
			case 32u:
			case 34u:
				IKFOKBKHELE.AddEntriesFrom(ref NJLELAOLJLP, OGJBNPGPHFA);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EANIMJAECIO()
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
	public EANIMJAECIO(EANIMJAECIO FAGMGGJEEDO)
		: this()
	{
		NEBEOEIEGAI = FAGMGGJEEDO.NEBEOEIEGAI;
		HMDNPLIMFDN = FAGMGGJEEDO.HMDNPLIMFDN;
		FHNHHMKHFDL = FAGMGGJEEDO.FHNHHMKHFDL.Clone();
		IKFOKBKHELE = FAGMGGJEEDO.IKFOKBKHELE.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
