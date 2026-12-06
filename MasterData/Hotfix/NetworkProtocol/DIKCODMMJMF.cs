using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class DIKCODMMJMF : IMessage<DIKCODMMJMF>, IMessage, IEquatable<DIKCODMMJMF>, IDeepCloneable<DIKCODMMJMF>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<DIKCODMMJMF> MMNJJHHIGGP = new MessageParser<DIKCODMMJMF>(() => new DIKCODMMJMF());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int CFLEHIOMHBP = 1;

	private static readonly FieldCodec<uint> BEBKJPADDMB = FieldCodec.ForUInt32(10u);

	private readonly RepeatedField<uint> LCHJDJJBNME = new RepeatedField<uint>();

	public const int FAPHOEKJNFG = 2;

	private uint DBNBDFPHEGJ;

	public const int HNDDLILBHBJ = 3;

	private static readonly FieldCodec<uint> GDHHODIDECI = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> KDCIJMEGKLF = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<DIKCODMMJMF> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SystemReflection.Descriptor.MessageTypes.get_Item(17);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> MBKDIPHKEFF => LCHJDJJBNME;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint EOJAHHEKDMA
	{
		get
		{
			return DBNBDFPHEGJ;
		}
		set
		{
			DBNBDFPHEGJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> OFCJCHADMFI => KDCIJMEGKLF;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DIKCODMMJMF(DIKCODMMJMF FAGMGGJEEDO)
		: this()
	{
		LCHJDJJBNME = FAGMGGJEEDO.LCHJDJJBNME.Clone();
		DBNBDFPHEGJ = FAGMGGJEEDO.DBNBDFPHEGJ;
		KDCIJMEGKLF = FAGMGGJEEDO.KDCIJMEGKLF.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DIKCODMMJMF);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += LCHJDJJBNME.CalculateSize(BEBKJPADDMB);
		if (EOJAHHEKDMA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EOJAHHEKDMA);
		}
		num += KDCIJMEGKLF.CalculateSize(GDHHODIDECI);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		LCHJDJJBNME.WriteTo(ref PIDKCNDGKEF, BEBKJPADDMB);
		if (EOJAHHEKDMA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(EOJAHHEKDMA);
		}
		KDCIJMEGKLF.WriteTo(ref PIDKCNDGKEF, GDHHODIDECI);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
	public DIKCODMMJMF()
	{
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
				LCHJDJJBNME.AddEntriesFrom(ref NJLELAOLJLP, BEBKJPADDMB);
				break;
			case 16u:
				EOJAHHEKDMA = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
			case 26u:
				KDCIJMEGKLF.AddEntriesFrom(ref NJLELAOLJLP, GDHHODIDECI);
				break;
			}
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 10421u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(DIKCODMMJMF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!LCHJDJJBNME.Equals(FAGMGGJEEDO.LCHJDJJBNME))
		{
			return false;
		}
		if (EOJAHHEKDMA != FAGMGGJEEDO.EOJAHHEKDMA)
		{
			return false;
		}
		if (!KDCIJMEGKLF.Equals(FAGMGGJEEDO.KDCIJMEGKLF))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= LCHJDJJBNME.GetHashCode();
		if (EOJAHHEKDMA != 0)
		{
			num ^= EOJAHHEKDMA.GetHashCode();
		}
		num ^= KDCIJMEGKLF.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DIKCODMMJMF Clone()
	{
		return new DIKCODMMJMF(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(DIKCODMMJMF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LCHJDJJBNME.Add(FAGMGGJEEDO.LCHJDJJBNME);
			if (FAGMGGJEEDO.EOJAHHEKDMA != 0)
			{
				EOJAHHEKDMA = FAGMGGJEEDO.EOJAHHEKDMA;
			}
			KDCIJMEGKLF.Add(FAGMGGJEEDO.KDCIJMEGKLF);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}
}
