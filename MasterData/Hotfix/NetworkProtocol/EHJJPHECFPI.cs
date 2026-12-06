using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class EHJJPHECFPI : IMessage<EHJJPHECFPI>, IMessage, IEquatable<EHJJPHECFPI>, IDeepCloneable<EHJJPHECFPI>, IBufferMessage
{
	private static readonly MessageParser<EHJJPHECFPI> MMNJJHHIGGP = new MessageParser<EHJJPHECFPI>(() => new EHJJPHECFPI());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int EOEDNLPKEPN = 1;

	private uint GDIMJDDPNKK;

	public const int HCMMJLDIOFD = 2;

	private static readonly FieldCodec<uint> HCELCOLEMLM = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> ICIBKEBDLAA = new RepeatedField<uint>();

	public const int IDOPKJECLDC = 3;

	private static readonly FieldCodec<uint> PMLOHBIFNMM = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> MADBOAOBKIJ = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<EHJJPHECFPI> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(107);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint OBCNKHDDCMM
	{
		get
		{
			return GDIMJDDPNKK;
		}
		set
		{
			GDIMJDDPNKK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> FLFDANNBIIF => ICIBKEBDLAA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> MCKPIKMCOCC => MADBOAOBKIJ;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EHJJPHECFPI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.OBCNKHDDCMM != 0)
			{
				OBCNKHDDCMM = FAGMGGJEEDO.OBCNKHDDCMM;
			}
			ICIBKEBDLAA.Add(FAGMGGJEEDO.ICIBKEBDLAA);
			MADBOAOBKIJ.Add(FAGMGGJEEDO.MADBOAOBKIJ);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (OBCNKHDDCMM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OBCNKHDDCMM);
		}
		num += ICIBKEBDLAA.CalculateSize(HCELCOLEMLM);
		num += MADBOAOBKIJ.CalculateSize(PMLOHBIFNMM);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EHJJPHECFPI Clone()
	{
		return new EHJJPHECFPI(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EHJJPHECFPI(EHJJPHECFPI FAGMGGJEEDO)
		: this()
	{
		GDIMJDDPNKK = FAGMGGJEEDO.GDIMJDDPNKK;
		ICIBKEBDLAA = FAGMGGJEEDO.ICIBKEBDLAA.Clone();
		MADBOAOBKIJ = FAGMGGJEEDO.MADBOAOBKIJ.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (OBCNKHDDCMM != 0)
		{
			num ^= OBCNKHDDCMM.GetHashCode();
		}
		num ^= ICIBKEBDLAA.GetHashCode();
		num ^= MADBOAOBKIJ.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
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
		return Equals(FAGMGGJEEDO as EHJJPHECFPI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(EHJJPHECFPI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OBCNKHDDCMM != FAGMGGJEEDO.OBCNKHDDCMM)
		{
			return false;
		}
		if (!ICIBKEBDLAA.Equals(FAGMGGJEEDO.ICIBKEBDLAA))
		{
			return false;
		}
		if (!MADBOAOBKIJ.Equals(FAGMGGJEEDO.MADBOAOBKIJ))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (OBCNKHDDCMM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OBCNKHDDCMM);
		}
		ICIBKEBDLAA.WriteTo(ref PIDKCNDGKEF, HCELCOLEMLM);
		MADBOAOBKIJ.WriteTo(ref PIDKCNDGKEF, PMLOHBIFNMM);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EHJJPHECFPI()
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
				OBCNKHDDCMM = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				ICIBKEBDLAA.AddEntriesFrom(ref NJLELAOLJLP, HCELCOLEMLM);
				break;
			case 24u:
			case 26u:
				MADBOAOBKIJ.AddEntriesFrom(ref NJLELAOLJLP, PMLOHBIFNMM);
				break;
			}
		}
	}
}
