using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class JKEGHMGGLNJ : IMessage<JKEGHMGGLNJ>, IMessage, IEquatable<JKEGHMGGLNJ>, IDeepCloneable<JKEGHMGGLNJ>, IBufferMessage
{
	private static readonly MessageParser<JKEGHMGGLNJ> MMNJJHHIGGP = new MessageParser<JKEGHMGGLNJ>(() => new JKEGHMGGLNJ());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PGDICCPJIMO = 1;

	private uint LEEGEFDPOFE;

	public const int ODMLBHBOFEG = 2;

	private uint OBLBBPAPCMM;

	public const int CFIKHIBCKCI = 3;

	private uint LOJNGGLGEEC;

	public const int KLAOKACMMFK = 4;

	private long FCOFHIKBPGD;

	public const int JOCOEFPEPHP = 5;

	private uint CPAPLLCAKEK;

	public const int DNCEKDFPNIO = 6;

	private bool DHFCALPCFIO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<JKEGHMGGLNJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => UserReflection.Descriptor.MessageTypes.get_Item(37);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
	public uint AKNKPAIBMKE
	{
		get
		{
			return OBLBBPAPCMM;
		}
		set
		{
			OBLBBPAPCMM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint NAEJIDJEDKH
	{
		get
		{
			return LOJNGGLGEEC;
		}
		set
		{
			LOJNGGLGEEC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long LHHNLIMKJJO
	{
		get
		{
			return FCOFHIKBPGD;
		}
		set
		{
			FCOFHIKBPGD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint AHAIAHBEMPK
	{
		get
		{
			return CPAPLLCAKEK;
		}
		set
		{
			CPAPLLCAKEK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool KFMAPGBEBPE
	{
		get
		{
			return DHFCALPCFIO;
		}
		set
		{
			DHFCALPCFIO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JKEGHMGGLNJ);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JKEGHMGGLNJ()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0004: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(JKEGHMGGLNJ FAGMGGJEEDO)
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
		if (AKNKPAIBMKE != FAGMGGJEEDO.AKNKPAIBMKE)
		{
			return false;
		}
		if (NAEJIDJEDKH != FAGMGGJEEDO.NAEJIDJEDKH)
		{
			return false;
		}
		if (LHHNLIMKJJO != FAGMGGJEEDO.LHHNLIMKJJO)
		{
			return false;
		}
		if (AHAIAHBEMPK != FAGMGGJEEDO.AHAIAHBEMPK)
		{
			return false;
		}
		if (KFMAPGBEBPE != FAGMGGJEEDO.KFMAPGBEBPE)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
		if (AKNKPAIBMKE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(AKNKPAIBMKE);
		}
		if (NAEJIDJEDKH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(NAEJIDJEDKH);
		}
		if (LHHNLIMKJJO != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt64(LHHNLIMKJJO);
		}
		if (AHAIAHBEMPK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(AHAIAHBEMPK);
		}
		if (KFMAPGBEBPE)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteBool(KFMAPGBEBPE);
		}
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
				AKNKPAIBMKE = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				NAEJIDJEDKH = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				LHHNLIMKJJO = NJLELAOLJLP.ReadInt64();
				break;
			case 40u:
				AHAIAHBEMPK = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				KFMAPGBEBPE = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JKEGHMGGLNJ Clone()
	{
		return new JKEGHMGGLNJ(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(JKEGHMGGLNJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.KPHCPDGPJBC != 0)
			{
				KPHCPDGPJBC = FAGMGGJEEDO.KPHCPDGPJBC;
			}
			if (FAGMGGJEEDO.AKNKPAIBMKE != 0)
			{
				AKNKPAIBMKE = FAGMGGJEEDO.AKNKPAIBMKE;
			}
			if (FAGMGGJEEDO.NAEJIDJEDKH != 0)
			{
				NAEJIDJEDKH = FAGMGGJEEDO.NAEJIDJEDKH;
			}
			if (FAGMGGJEEDO.LHHNLIMKJJO != 0L)
			{
				LHHNLIMKJJO = FAGMGGJEEDO.LHHNLIMKJJO;
			}
			if (FAGMGGJEEDO.AHAIAHBEMPK != 0)
			{
				AHAIAHBEMPK = FAGMGGJEEDO.AHAIAHBEMPK;
			}
			if (FAGMGGJEEDO.KFMAPGBEBPE)
			{
				KFMAPGBEBPE = FAGMGGJEEDO.KFMAPGBEBPE;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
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
		if (AKNKPAIBMKE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AKNKPAIBMKE);
		}
		if (NAEJIDJEDKH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NAEJIDJEDKH);
		}
		if (LHHNLIMKJJO != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(LHHNLIMKJJO);
		}
		if (AHAIAHBEMPK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AHAIAHBEMPK);
		}
		if (KFMAPGBEBPE)
		{
			num += 2;
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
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
		if (AKNKPAIBMKE != 0)
		{
			num ^= AKNKPAIBMKE.GetHashCode();
		}
		if (NAEJIDJEDKH != 0)
		{
			num ^= NAEJIDJEDKH.GetHashCode();
		}
		if (LHHNLIMKJJO != 0L)
		{
			num ^= LHHNLIMKJJO.GetHashCode();
		}
		if (AHAIAHBEMPK != 0)
		{
			num ^= AHAIAHBEMPK.GetHashCode();
		}
		if (KFMAPGBEBPE)
		{
			num ^= KFMAPGBEBPE.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JKEGHMGGLNJ(JKEGHMGGLNJ FAGMGGJEEDO)
		: this()
	{
		LEEGEFDPOFE = FAGMGGJEEDO.LEEGEFDPOFE;
		OBLBBPAPCMM = FAGMGGJEEDO.OBLBBPAPCMM;
		LOJNGGLGEEC = FAGMGGJEEDO.LOJNGGLGEEC;
		FCOFHIKBPGD = FAGMGGJEEDO.FCOFHIKBPGD;
		CPAPLLCAKEK = FAGMGGJEEDO.CPAPLLCAKEK;
		DHFCALPCFIO = FAGMGGJEEDO.DHFCALPCFIO;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
