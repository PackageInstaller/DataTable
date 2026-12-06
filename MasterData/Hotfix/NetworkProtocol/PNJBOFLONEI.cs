using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class PNJBOFLONEI : IMessage<PNJBOFLONEI>, IMessage, IEquatable<PNJBOFLONEI>, IDeepCloneable<PNJBOFLONEI>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<PNJBOFLONEI> MMNJJHHIGGP = new MessageParser<PNJBOFLONEI>(() => new PNJBOFLONEI());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PGDICCPJIMO = 1;

	private uint LEEGEFDPOFE;

	public const int LPDMKABEHLJ = 2;

	private uint PPEKMLDDNND;

	public const int NOMLOFEHAPB = 3;

	private uint FHNHJIAGHHC;

	public const int NPFNEGDIHAL = 4;

	private bool OPKDOGDCNPH;

	public const int HLLKEOKJPMC = 5;

	private static readonly FieldCodec<uint> ONIPEFCPAFI = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> MFHGAONGJDJ = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PNJBOFLONEI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ActivityReflection.Descriptor.MessageTypes.get_Item(166);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint KPHCPDGPJBC
	{
		get
		{
			return LEEGEFDPOFE;
		}
		set
		{
			LEEGEFDPOFE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint OMPKIALFHKL
	{
		get
		{
			return PPEKMLDDNND;
		}
		set
		{
			PPEKMLDDNND = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint HOHEFNPLCLH
	{
		get
		{
			return FHNHJIAGHHC;
		}
		set
		{
			FHNHJIAGHHC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool JLMCHDFBPNG
	{
		get
		{
			return OPKDOGDCNPH;
		}
		set
		{
			OPKDOGDCNPH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> LBGCJMLAJBK => MFHGAONGJDJ;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PNJBOFLONEI(PNJBOFLONEI FAGMGGJEEDO)
		: this()
	{
		LEEGEFDPOFE = FAGMGGJEEDO.LEEGEFDPOFE;
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		FHNHJIAGHHC = FAGMGGJEEDO.FHNHJIAGHHC;
		OPKDOGDCNPH = FAGMGGJEEDO.OPKDOGDCNPH;
		MFHGAONGJDJ = FAGMGGJEEDO.MFHGAONGJDJ.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (KPHCPDGPJBC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(KPHCPDGPJBC);
		}
		if (OMPKIALFHKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(OMPKIALFHKL);
		}
		if (HOHEFNPLCLH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(HOHEFNPLCLH);
		}
		if (JLMCHDFBPNG)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteBool(JLMCHDFBPNG);
		}
		MFHGAONGJDJ.WriteTo(ref PIDKCNDGKEF, ONIPEFCPAFI);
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
		if (KPHCPDGPJBC != 0)
		{
			num ^= KPHCPDGPJBC.GetHashCode();
		}
		if (OMPKIALFHKL != 0)
		{
			num ^= OMPKIALFHKL.GetHashCode();
		}
		if (HOHEFNPLCLH != 0)
		{
			num ^= HOHEFNPLCLH.GetHashCode();
		}
		if (JLMCHDFBPNG)
		{
			num ^= JLMCHDFBPNG.GetHashCode();
		}
		num ^= MFHGAONGJDJ.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PNJBOFLONEI()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 10863u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(PNJBOFLONEI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (KPHCPDGPJBC != FAGMGGJEEDO.KPHCPDGPJBC)
		{
			return false;
		}
		if (OMPKIALFHKL != FAGMGGJEEDO.OMPKIALFHKL)
		{
			return false;
		}
		if (HOHEFNPLCLH != FAGMGGJEEDO.HOHEFNPLCLH)
		{
			return false;
		}
		if (JLMCHDFBPNG != FAGMGGJEEDO.JLMCHDFBPNG)
		{
			return false;
		}
		if (!MFHGAONGJDJ.Equals(FAGMGGJEEDO.MFHGAONGJDJ))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(PNJBOFLONEI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.KPHCPDGPJBC != 0)
			{
				KPHCPDGPJBC = FAGMGGJEEDO.KPHCPDGPJBC;
			}
			if (FAGMGGJEEDO.OMPKIALFHKL != 0)
			{
				OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
			}
			if (FAGMGGJEEDO.HOHEFNPLCLH != 0)
			{
				HOHEFNPLCLH = FAGMGGJEEDO.HOHEFNPLCLH;
			}
			if (FAGMGGJEEDO.JLMCHDFBPNG)
			{
				JLMCHDFBPNG = FAGMGGJEEDO.JLMCHDFBPNG;
			}
			MFHGAONGJDJ.Add(FAGMGGJEEDO.MFHGAONGJDJ);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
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
				KPHCPDGPJBC = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				OMPKIALFHKL = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				HOHEFNPLCLH = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				JLMCHDFBPNG = NJLELAOLJLP.ReadBool();
				break;
			case 40u:
			case 42u:
				MFHGAONGJDJ.AddEntriesFrom(ref NJLELAOLJLP, ONIPEFCPAFI);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (KPHCPDGPJBC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KPHCPDGPJBC);
		}
		if (OMPKIALFHKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMPKIALFHKL);
		}
		if (HOHEFNPLCLH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HOHEFNPLCLH);
		}
		if (JLMCHDFBPNG)
		{
			num += 2;
		}
		num += MFHGAONGJDJ.CalculateSize(ONIPEFCPAFI);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PNJBOFLONEI Clone()
	{
		return new PNJBOFLONEI(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PNJBOFLONEI);
	}
}
