using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class HOLDKMJDDLL : IMessage<HOLDKMJDDLL>, IMessage, IEquatable<HOLDKMJDDLL>, IDeepCloneable<HOLDKMJDDLL>, IBufferMessage
{
	private static readonly MessageParser<HOLDKMJDDLL> MMNJJHHIGGP = new MessageParser<HOLDKMJDDLL>(() => new HOLDKMJDDLL());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LPDMKABEHLJ = 1;

	private uint PPEKMLDDNND;

	public const int HKLGPGBBGEP = 2;

	private uint MJPGMLOANAB;

	public const int ECLKOGFOPII = 3;

	private uint HFKKKJOOMBP;

	public const int DACFLNGIDLP = 4;

	private uint DAOHIBGJOCL;

	public const int GLNJBJIBMNB = 5;

	private uint KHKEMLBNHCA;

	public const int HFLJNOGEOIJ = 6;

	private ulong HJHKOLAKLLH;

	public const int ADNFNEMNAFO = 7;

	private ulong JIHPDAMPGHO;

	public const int NNIMKNPBCHC = 8;

	private ulong MODGABPCFDH;

	public const int AMIONJGMEEF = 9;

	private ulong JKCKBPPGHJB;

	public const int NDPMKEELPKM = 10;

	private ulong NFMIOKCJJGD;

	public const int OACMAPKLBBO = 11;

	private ulong IHLEMDIGHCP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<HOLDKMJDDLL> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(110);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint CDKIMPJAELO
	{
		get
		{
			return MJPGMLOANAB;
		}
		set
		{
			MJPGMLOANAB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BAOEPAKCDLP
	{
		get
		{
			return HFKKKJOOMBP;
		}
		set
		{
			HFKKKJOOMBP = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint IEKJDICGJDJ
	{
		get
		{
			return DAOHIBGJOCL;
		}
		set
		{
			DAOHIBGJOCL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint OHDEFNMHJPD
	{
		get
		{
			return KHKEMLBNHCA;
		}
		set
		{
			KHKEMLBNHCA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong NBNMGBCIEOL
	{
		get
		{
			return HJHKOLAKLLH;
		}
		set
		{
			HJHKOLAKLLH = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ulong JKBMACBAMIB
	{
		get
		{
			return JIHPDAMPGHO;
		}
		set
		{
			JIHPDAMPGHO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ulong IGJDAACAFDD
	{
		get
		{
			return MODGABPCFDH;
		}
		set
		{
			MODGABPCFDH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong EMGGDHLIKGB
	{
		get
		{
			return JKCKBPPGHJB;
		}
		set
		{
			JKCKBPPGHJB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong NKGNEHGLNDK
	{
		get
		{
			return NFMIOKCJJGD;
		}
		set
		{
			NFMIOKCJJGD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong HFEHDPDBJEN
	{
		get
		{
			return IHLEMDIGHCP;
		}
		set
		{
			IHLEMDIGHCP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HOLDKMJDDLL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OMPKIALFHKL != FAGMGGJEEDO.OMPKIALFHKL)
		{
			return false;
		}
		if (CDKIMPJAELO != FAGMGGJEEDO.CDKIMPJAELO)
		{
			return false;
		}
		if (BAOEPAKCDLP != FAGMGGJEEDO.BAOEPAKCDLP)
		{
			return false;
		}
		if (IEKJDICGJDJ != FAGMGGJEEDO.IEKJDICGJDJ)
		{
			return false;
		}
		if (OHDEFNMHJPD != FAGMGGJEEDO.OHDEFNMHJPD)
		{
			return false;
		}
		if (NBNMGBCIEOL != FAGMGGJEEDO.NBNMGBCIEOL)
		{
			return false;
		}
		if (JKBMACBAMIB != FAGMGGJEEDO.JKBMACBAMIB)
		{
			return false;
		}
		if (IGJDAACAFDD != FAGMGGJEEDO.IGJDAACAFDD)
		{
			return false;
		}
		if (EMGGDHLIKGB != FAGMGGJEEDO.EMGGDHLIKGB)
		{
			return false;
		}
		if (NKGNEHGLNDK != FAGMGGJEEDO.NKGNEHGLNDK)
		{
			return false;
		}
		if (HFEHDPDBJEN != FAGMGGJEEDO.HFEHDPDBJEN)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				OMPKIALFHKL = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				CDKIMPJAELO = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				BAOEPAKCDLP = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				IEKJDICGJDJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				OHDEFNMHJPD = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				NBNMGBCIEOL = NJLELAOLJLP.ReadUInt64();
				break;
			case 56u:
				JKBMACBAMIB = NJLELAOLJLP.ReadUInt64();
				break;
			case 64u:
				IGJDAACAFDD = NJLELAOLJLP.ReadUInt64();
				break;
			case 72u:
				EMGGDHLIKGB = NJLELAOLJLP.ReadUInt64();
				break;
			case 80u:
				NKGNEHGLNDK = NJLELAOLJLP.ReadUInt64();
				break;
			case 88u:
				HFEHDPDBJEN = NJLELAOLJLP.ReadUInt64();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (OMPKIALFHKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OMPKIALFHKL);
		}
		if (CDKIMPJAELO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(CDKIMPJAELO);
		}
		if (BAOEPAKCDLP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(BAOEPAKCDLP);
		}
		if (IEKJDICGJDJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(IEKJDICGJDJ);
		}
		if (OHDEFNMHJPD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(OHDEFNMHJPD);
		}
		if (NBNMGBCIEOL != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt64(NBNMGBCIEOL);
		}
		if (JKBMACBAMIB != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt64(JKBMACBAMIB);
		}
		if (IGJDAACAFDD != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt64(IGJDAACAFDD);
		}
		if (EMGGDHLIKGB != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt64(EMGGDHLIKGB);
		}
		if (NKGNEHGLNDK != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt64(NKGNEHGLNDK);
		}
		if (HFEHDPDBJEN != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt64(HFEHDPDBJEN);
		}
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HOLDKMJDDLL()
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(HOLDKMJDDLL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.OMPKIALFHKL != 0)
			{
				OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
			}
			if (FAGMGGJEEDO.CDKIMPJAELO != 0)
			{
				CDKIMPJAELO = FAGMGGJEEDO.CDKIMPJAELO;
			}
			if (FAGMGGJEEDO.BAOEPAKCDLP != 0)
			{
				BAOEPAKCDLP = FAGMGGJEEDO.BAOEPAKCDLP;
			}
			if (FAGMGGJEEDO.IEKJDICGJDJ != 0)
			{
				IEKJDICGJDJ = FAGMGGJEEDO.IEKJDICGJDJ;
			}
			if (FAGMGGJEEDO.OHDEFNMHJPD != 0)
			{
				OHDEFNMHJPD = FAGMGGJEEDO.OHDEFNMHJPD;
			}
			if (FAGMGGJEEDO.NBNMGBCIEOL != 0L)
			{
				NBNMGBCIEOL = FAGMGGJEEDO.NBNMGBCIEOL;
			}
			if (FAGMGGJEEDO.JKBMACBAMIB != 0L)
			{
				JKBMACBAMIB = FAGMGGJEEDO.JKBMACBAMIB;
			}
			if (FAGMGGJEEDO.IGJDAACAFDD != 0L)
			{
				IGJDAACAFDD = FAGMGGJEEDO.IGJDAACAFDD;
			}
			if (FAGMGGJEEDO.EMGGDHLIKGB != 0L)
			{
				EMGGDHLIKGB = FAGMGGJEEDO.EMGGDHLIKGB;
			}
			if (FAGMGGJEEDO.NKGNEHGLNDK != 0L)
			{
				NKGNEHGLNDK = FAGMGGJEEDO.NKGNEHGLNDK;
			}
			if (FAGMGGJEEDO.HFEHDPDBJEN != 0L)
			{
				HFEHDPDBJEN = FAGMGGJEEDO.HFEHDPDBJEN;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (OMPKIALFHKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMPKIALFHKL);
		}
		if (CDKIMPJAELO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CDKIMPJAELO);
		}
		if (BAOEPAKCDLP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BAOEPAKCDLP);
		}
		if (IEKJDICGJDJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IEKJDICGJDJ);
		}
		if (OHDEFNMHJPD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OHDEFNMHJPD);
		}
		if (NBNMGBCIEOL != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(NBNMGBCIEOL);
		}
		if (JKBMACBAMIB != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(JKBMACBAMIB);
		}
		if (IGJDAACAFDD != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(IGJDAACAFDD);
		}
		if (EMGGDHLIKGB != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(EMGGDHLIKGB);
		}
		if (NKGNEHGLNDK != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(NKGNEHGLNDK);
		}
		if (HFEHDPDBJEN != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(HFEHDPDBJEN);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HOLDKMJDDLL Clone()
	{
		return new HOLDKMJDDLL(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HOLDKMJDDLL(HOLDKMJDDLL FAGMGGJEEDO)
		: this()
	{
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		MJPGMLOANAB = FAGMGGJEEDO.MJPGMLOANAB;
		HFKKKJOOMBP = FAGMGGJEEDO.HFKKKJOOMBP;
		DAOHIBGJOCL = FAGMGGJEEDO.DAOHIBGJOCL;
		KHKEMLBNHCA = FAGMGGJEEDO.KHKEMLBNHCA;
		HJHKOLAKLLH = FAGMGGJEEDO.HJHKOLAKLLH;
		JIHPDAMPGHO = FAGMGGJEEDO.JIHPDAMPGHO;
		MODGABPCFDH = FAGMGGJEEDO.MODGABPCFDH;
		JKCKBPPGHJB = FAGMGGJEEDO.JKCKBPPGHJB;
		NFMIOKCJJGD = FAGMGGJEEDO.NFMIOKCJJGD;
		IHLEMDIGHCP = FAGMGGJEEDO.IHLEMDIGHCP;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (OMPKIALFHKL != 0)
		{
			num ^= OMPKIALFHKL.GetHashCode();
		}
		if (CDKIMPJAELO != 0)
		{
			num ^= CDKIMPJAELO.GetHashCode();
		}
		if (BAOEPAKCDLP != 0)
		{
			num ^= BAOEPAKCDLP.GetHashCode();
		}
		if (IEKJDICGJDJ != 0)
		{
			num ^= IEKJDICGJDJ.GetHashCode();
		}
		if (OHDEFNMHJPD != 0)
		{
			num ^= OHDEFNMHJPD.GetHashCode();
		}
		if (NBNMGBCIEOL != 0L)
		{
			num ^= NBNMGBCIEOL.GetHashCode();
		}
		if (JKBMACBAMIB != 0L)
		{
			num ^= JKBMACBAMIB.GetHashCode();
		}
		if (IGJDAACAFDD != 0L)
		{
			num ^= IGJDAACAFDD.GetHashCode();
		}
		if (EMGGDHLIKGB != 0L)
		{
			num ^= EMGGDHLIKGB.GetHashCode();
		}
		if (NKGNEHGLNDK != 0L)
		{
			num ^= NKGNEHGLNDK.GetHashCode();
		}
		if (HFEHDPDBJEN != 0L)
		{
			num ^= HFEHDPDBJEN.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HOLDKMJDDLL);
	}
}
