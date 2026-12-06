using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class HEPJPOBEHLM : IMessage<HEPJPOBEHLM>, IMessage, IEquatable<HEPJPOBEHLM>, IDeepCloneable<HEPJPOBEHLM>, IBufferMessage
{
	private static readonly MessageParser<HEPJPOBEHLM> MMNJJHHIGGP = new MessageParser<HEPJPOBEHLM>(() => new HEPJPOBEHLM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PPIGIEDNGOK = 1;

	private uint FAAGEKGPLAO;

	public const int NHHODFNMDPI = 2;

	private static readonly FieldCodec<DEGPPBAFLOE> CBIGNJJADLD = FieldCodec.ForMessage(18u, DEGPPBAFLOE.IDHIIDONIOL);

	private readonly RepeatedField<DEGPPBAFLOE> MOGOBOFNLAN = new RepeatedField<DEGPPBAFLOE>();

	public const int FFOABMHGOCK = 3;

	private uint DGMNDEFGJCG;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<HEPJPOBEHLM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => RougeReflection.Descriptor.MessageTypes.get_Item(28);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint DIPFOJBBAKF
	{
		get
		{
			return FAAGEKGPLAO;
		}
		set
		{
			FAAGEKGPLAO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<DEGPPBAFLOE> KNNLEEGHJAI => MOGOBOFNLAN;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint JACCEOALOGN
	{
		get
		{
			return DGMNDEFGJCG;
		}
		set
		{
			DGMNDEFGJCG = value;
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
	public HEPJPOBEHLM(HEPJPOBEHLM FAGMGGJEEDO)
		: this()
	{
		FAAGEKGPLAO = FAGMGGJEEDO.FAAGEKGPLAO;
		MOGOBOFNLAN = FAGMGGJEEDO.MOGOBOFNLAN.Clone();
		DGMNDEFGJCG = FAGMGGJEEDO.DGMNDEFGJCG;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
				DIPFOJBBAKF = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				MOGOBOFNLAN.AddEntriesFrom(ref NJLELAOLJLP, CBIGNJJADLD);
				break;
			case 24u:
				JACCEOALOGN = NJLELAOLJLP.ReadUInt32();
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HEPJPOBEHLM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (DIPFOJBBAKF != FAGMGGJEEDO.DIPFOJBBAKF)
		{
			return false;
		}
		if (!MOGOBOFNLAN.Equals(FAGMGGJEEDO.MOGOBOFNLAN))
		{
			return false;
		}
		if (JACCEOALOGN != FAGMGGJEEDO.JACCEOALOGN)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HEPJPOBEHLM()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HEPJPOBEHLM Clone()
	{
		return new HEPJPOBEHLM(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (DIPFOJBBAKF != 0)
		{
			num ^= DIPFOJBBAKF.GetHashCode();
		}
		num ^= MOGOBOFNLAN.GetHashCode();
		if (JACCEOALOGN != 0)
		{
			num ^= JACCEOALOGN.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(HEPJPOBEHLM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.DIPFOJBBAKF != 0)
			{
				DIPFOJBBAKF = FAGMGGJEEDO.DIPFOJBBAKF;
			}
			MOGOBOFNLAN.Add(FAGMGGJEEDO.MOGOBOFNLAN);
			if (FAGMGGJEEDO.JACCEOALOGN != 0)
			{
				JACCEOALOGN = FAGMGGJEEDO.JACCEOALOGN;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (DIPFOJBBAKF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(DIPFOJBBAKF);
		}
		MOGOBOFNLAN.WriteTo(ref PIDKCNDGKEF, CBIGNJJADLD);
		if (JACCEOALOGN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(JACCEOALOGN);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HEPJPOBEHLM);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (DIPFOJBBAKF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DIPFOJBBAKF);
		}
		num += MOGOBOFNLAN.CalculateSize(CBIGNJJADLD);
		if (JACCEOALOGN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JACCEOALOGN);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
