using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class KJDLJBOAOMB : IMessage<KJDLJBOAOMB>, IMessage, IEquatable<KJDLJBOAOMB>, IDeepCloneable<KJDLJBOAOMB>, IBufferMessage
{
	private static readonly MessageParser<KJDLJBOAOMB> MMNJJHHIGGP = new MessageParser<KJDLJBOAOMB>(() => new KJDLJBOAOMB());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PGDICCPJIMO = 1;

	private uint LEEGEFDPOFE;

	public const int OLIELHOLADP = 2;

	private uint LMHMIGEFCDA;

	public const int DACLMFOHIGB = 3;

	private long AHLBPCAPIEJ;

	public const int FJIJBGIIFEA = 4;

	private PCJJHLAGAKH OPCAHNEPFCP;

	public const int DPKJPNADAMI = 5;

	private static readonly FieldCodec<CEGFPBAPKON> BANEILAOEGE = FieldCodec.ForMessage(42u, CEGFPBAPKON.IDHIIDONIOL);

	private readonly RepeatedField<CEGFPBAPKON> DJFPFGOOLFD = new RepeatedField<CEGFPBAPKON>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<KJDLJBOAOMB> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ActivityReflection.Descriptor.MessageTypes.get_Item(44);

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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint GLHNEJNJLLF
	{
		get
		{
			return LMHMIGEFCDA;
		}
		set
		{
			LMHMIGEFCDA = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long FKJCJHLMCNN
	{
		get
		{
			return AHLBPCAPIEJ;
		}
		set
		{
			AHLBPCAPIEJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PCJJHLAGAKH ELJGMONODGL
	{
		get
		{
			return OPCAHNEPFCP;
		}
		set
		{
			OPCAHNEPFCP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<CEGFPBAPKON> LPAINCEDFNM => DJFPFGOOLFD;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KJDLJBOAOMB(KJDLJBOAOMB FAGMGGJEEDO)
		: this()
	{
		LEEGEFDPOFE = FAGMGGJEEDO.LEEGEFDPOFE;
		LMHMIGEFCDA = FAGMGGJEEDO.LMHMIGEFCDA;
		AHLBPCAPIEJ = FAGMGGJEEDO.AHLBPCAPIEJ;
		OPCAHNEPFCP = FAGMGGJEEDO.OPCAHNEPFCP;
		DJFPFGOOLFD = FAGMGGJEEDO.DJFPFGOOLFD.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (KPHCPDGPJBC != 0)
		{
			num ^= KPHCPDGPJBC.GetHashCode();
		}
		if (GLHNEJNJLLF != 0)
		{
			num ^= GLHNEJNJLLF.GetHashCode();
		}
		if (FKJCJHLMCNN != 0L)
		{
			num ^= FKJCJHLMCNN.GetHashCode();
		}
		if (ELJGMONODGL != PCJJHLAGAKH.NotPaid)
		{
			num ^= ELJGMONODGL.GetHashCode();
		}
		num ^= DJFPFGOOLFD.GetHashCode();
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
		if (KPHCPDGPJBC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(KPHCPDGPJBC);
		}
		if (GLHNEJNJLLF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(GLHNEJNJLLF);
		}
		if (FKJCJHLMCNN != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt64(FKJCJHLMCNN);
		}
		if (ELJGMONODGL != PCJJHLAGAKH.NotPaid)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteEnum((int)ELJGMONODGL);
		}
		DJFPFGOOLFD.WriteTo(ref PIDKCNDGKEF, BANEILAOEGE);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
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
				KPHCPDGPJBC = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				GLHNEJNJLLF = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				FKJCJHLMCNN = NJLELAOLJLP.ReadInt64();
				break;
			case 32u:
				ELJGMONODGL = (PCJJHLAGAKH)NJLELAOLJLP.ReadEnum();
				break;
			case 42u:
				DJFPFGOOLFD.AddEntriesFrom(ref NJLELAOLJLP, BANEILAOEGE);
				break;
			}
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
	public bool Equals(KJDLJBOAOMB FAGMGGJEEDO)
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
		if (GLHNEJNJLLF != FAGMGGJEEDO.GLHNEJNJLLF)
		{
			return false;
		}
		if (FKJCJHLMCNN != FAGMGGJEEDO.FKJCJHLMCNN)
		{
			return false;
		}
		if (ELJGMONODGL != FAGMGGJEEDO.ELJGMONODGL)
		{
			return false;
		}
		if (!DJFPFGOOLFD.Equals(FAGMGGJEEDO.DJFPFGOOLFD))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(KJDLJBOAOMB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.KPHCPDGPJBC != 0)
			{
				KPHCPDGPJBC = FAGMGGJEEDO.KPHCPDGPJBC;
			}
			if (FAGMGGJEEDO.GLHNEJNJLLF != 0)
			{
				GLHNEJNJLLF = FAGMGGJEEDO.GLHNEJNJLLF;
			}
			if (FAGMGGJEEDO.FKJCJHLMCNN != 0L)
			{
				FKJCJHLMCNN = FAGMGGJEEDO.FKJCJHLMCNN;
			}
			if (FAGMGGJEEDO.ELJGMONODGL != PCJJHLAGAKH.NotPaid)
			{
				ELJGMONODGL = FAGMGGJEEDO.ELJGMONODGL;
			}
			DJFPFGOOLFD.Add(FAGMGGJEEDO.DJFPFGOOLFD);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (KPHCPDGPJBC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KPHCPDGPJBC);
		}
		if (GLHNEJNJLLF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GLHNEJNJLLF);
		}
		if (FKJCJHLMCNN != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(FKJCJHLMCNN);
		}
		if (ELJGMONODGL != PCJJHLAGAKH.NotPaid)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ELJGMONODGL);
		}
		num += DJFPFGOOLFD.CalculateSize(BANEILAOEGE);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KJDLJBOAOMB()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KJDLJBOAOMB Clone()
	{
		return new KJDLJBOAOMB(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KJDLJBOAOMB);
	}
}
