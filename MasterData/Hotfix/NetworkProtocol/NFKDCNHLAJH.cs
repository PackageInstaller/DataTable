using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class NFKDCNHLAJH : IMessage<NFKDCNHLAJH>, IMessage, IEquatable<NFKDCNHLAJH>, IDeepCloneable<NFKDCNHLAJH>, IBufferMessage
{
	private static readonly MessageParser<NFKDCNHLAJH> MMNJJHHIGGP = new MessageParser<NFKDCNHLAJH>(() => new NFKDCNHLAJH());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int ACLDGBKHOCO = 1;

	private int FGKHLDKKLJL;

	public const int BBPFBJKJOKO = 2;

	private int KJMFHMAFOMM;

	public const int OAGMJJIGLHF = 3;

	private uint EMPOALIKOMG;

	public const int OJECHPMHACE = 4;

	private MFOCBPNGPFI FAMPOOOOBCJ;

	public const int HOACFIIJANL = 5;

	private PLCKPFGGCGI IFDIDKAAOJG;

	public const int HBNNFMFEHBE = 6;

	private uint BGBAECDOEGN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<NFKDCNHLAJH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => MonopolyReflection.Descriptor.MessageTypes.get_Item(17);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int EMDBBMAPFPJ
	{
		get
		{
			return FGKHLDKKLJL;
		}
		set
		{
			FGKHLDKKLJL = value;
		}
	}

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ICJGGDOGGGG
	{
		get
		{
			return KJMFHMAFOMM;
		}
		set
		{
			KJMFHMAFOMM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	[Obsolete]
	public uint MCECGOJNAPA
	{
		get
		{
			return EMPOALIKOMG;
		}
		set
		{
			EMPOALIKOMG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MFOCBPNGPFI NDMLNFIJCLI
	{
		get
		{
			return FAMPOOOOBCJ;
		}
		set
		{
			FAMPOOOOBCJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PLCKPFGGCGI MAAHNFPPCKM
	{
		get
		{
			return IFDIDKAAOJG;
		}
		set
		{
			IFDIDKAAOJG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint CECDBGDAFON
	{
		get
		{
			return BGBAECDOEGN;
		}
		set
		{
			BGBAECDOEGN = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NFKDCNHLAJH(NFKDCNHLAJH FAGMGGJEEDO)
		: this()
	{
		FGKHLDKKLJL = FAGMGGJEEDO.FGKHLDKKLJL;
		KJMFHMAFOMM = FAGMGGJEEDO.KJMFHMAFOMM;
		EMPOALIKOMG = FAGMGGJEEDO.EMPOALIKOMG;
		FAMPOOOOBCJ = ((FAGMGGJEEDO.FAMPOOOOBCJ != null) ? FAGMGGJEEDO.FAMPOOOOBCJ.Clone() : null);
		IFDIDKAAOJG = FAGMGGJEEDO.IFDIDKAAOJG;
		BGBAECDOEGN = FAGMGGJEEDO.BGBAECDOEGN;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
				EMDBBMAPFPJ = NJLELAOLJLP.ReadInt32();
				break;
			case 16u:
				ICJGGDOGGGG = NJLELAOLJLP.ReadInt32();
				break;
			case 24u:
				MCECGOJNAPA = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				if (FAMPOOOOBCJ == null)
				{
					NDMLNFIJCLI = new MFOCBPNGPFI();
				}
				NJLELAOLJLP.ReadMessage(NDMLNFIJCLI);
				break;
			case 40u:
				MAAHNFPPCKM = (PLCKPFGGCGI)NJLELAOLJLP.ReadEnum();
				break;
			case 48u:
				CECDBGDAFON = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NFKDCNHLAJH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (EMDBBMAPFPJ != FAGMGGJEEDO.EMDBBMAPFPJ)
		{
			return false;
		}
		if (ICJGGDOGGGG != FAGMGGJEEDO.ICJGGDOGGGG)
		{
			return false;
		}
		if (MCECGOJNAPA != FAGMGGJEEDO.MCECGOJNAPA)
		{
			return false;
		}
		if (!object.Equals(NDMLNFIJCLI, FAGMGGJEEDO.NDMLNFIJCLI))
		{
			return false;
		}
		if (MAAHNFPPCKM != FAGMGGJEEDO.MAAHNFPPCKM)
		{
			return false;
		}
		if (CECDBGDAFON != FAGMGGJEEDO.CECDBGDAFON)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (EMDBBMAPFPJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt32(EMDBBMAPFPJ);
		}
		if (ICJGGDOGGGG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(ICJGGDOGGGG);
		}
		if (MCECGOJNAPA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(MCECGOJNAPA);
		}
		if (FAMPOOOOBCJ != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(NDMLNFIJCLI);
		}
		if (MAAHNFPPCKM != PLCKPFGGCGI.Gm)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteEnum((int)MAAHNFPPCKM);
		}
		if (CECDBGDAFON != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(CECDBGDAFON);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (EMDBBMAPFPJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EMDBBMAPFPJ);
		}
		if (ICJGGDOGGGG != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ICJGGDOGGGG);
		}
		if (MCECGOJNAPA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MCECGOJNAPA);
		}
		if (FAMPOOOOBCJ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NDMLNFIJCLI);
		}
		if (MAAHNFPPCKM != PLCKPFGGCGI.Gm)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)MAAHNFPPCKM);
		}
		if (CECDBGDAFON != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CECDBGDAFON);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NFKDCNHLAJH Clone()
	{
		return new NFKDCNHLAJH(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NFKDCNHLAJH()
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
	public override int GetHashCode()
	{
		int num = 1;
		if (EMDBBMAPFPJ != 0)
		{
			num ^= EMDBBMAPFPJ.GetHashCode();
		}
		if (ICJGGDOGGGG != 0)
		{
			num ^= ICJGGDOGGGG.GetHashCode();
		}
		if (MCECGOJNAPA != 0)
		{
			num ^= MCECGOJNAPA.GetHashCode();
		}
		if (FAMPOOOOBCJ != null)
		{
			num ^= NDMLNFIJCLI.GetHashCode();
		}
		if (MAAHNFPPCKM != PLCKPFGGCGI.Gm)
		{
			num ^= MAAHNFPPCKM.GetHashCode();
		}
		if (CECDBGDAFON != 0)
		{
			num ^= CECDBGDAFON.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NFKDCNHLAJH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.EMDBBMAPFPJ != 0)
		{
			EMDBBMAPFPJ = FAGMGGJEEDO.EMDBBMAPFPJ;
		}
		if (FAGMGGJEEDO.ICJGGDOGGGG != 0)
		{
			ICJGGDOGGGG = FAGMGGJEEDO.ICJGGDOGGGG;
		}
		if (FAGMGGJEEDO.MCECGOJNAPA != 0)
		{
			MCECGOJNAPA = FAGMGGJEEDO.MCECGOJNAPA;
		}
		if (FAGMGGJEEDO.FAMPOOOOBCJ != null)
		{
			if (FAMPOOOOBCJ == null)
			{
				NDMLNFIJCLI = new MFOCBPNGPFI();
			}
			NDMLNFIJCLI.MergeFrom(FAGMGGJEEDO.NDMLNFIJCLI);
		}
		if (FAGMGGJEEDO.MAAHNFPPCKM != PLCKPFGGCGI.Gm)
		{
			MAAHNFPPCKM = FAGMGGJEEDO.MAAHNFPPCKM;
		}
		if (FAGMGGJEEDO.CECDBGDAFON != 0)
		{
			CECDBGDAFON = FAGMGGJEEDO.CECDBGDAFON;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NFKDCNHLAJH);
	}
}
