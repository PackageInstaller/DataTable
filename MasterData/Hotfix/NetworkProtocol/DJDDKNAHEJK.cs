using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class DJDDKNAHEJK : IMessage<DJDDKNAHEJK>, IMessage, IEquatable<DJDDKNAHEJK>, IDeepCloneable<DJDDKNAHEJK>, IBufferMessage
{
	private static readonly MessageParser<DJDDKNAHEJK> MMNJJHHIGGP = new MessageParser<DJDDKNAHEJK>(() => new DJDDKNAHEJK());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LPDMKABEHLJ = 1;

	private uint PPEKMLDDNND;

	public const int HKLGPGBBGEP = 2;

	private uint MJPGMLOANAB;

	public const int ECLKOGFOPII = 3;

	private uint HFKKKJOOMBP;

	public const int KPBBOGNHFNA = 4;

	private uint JHNFLAMDEOK;

	public const int KAHDKLCMLGK = 5;

	private uint HLMHPBGFCAK;

	public const int GMMBALOLLNE = 6;

	private uint LDJMCJJCFDN;

	public const int JJGPPMMHFDK = 7;

	private uint NHNGPKPODFG;

	public const int OALPKOHCOKK = 8;

	private uint DENGIKGLKLJ;

	public const int LGPCFGBBGOD = 9;

	private uint NLPAJGABLHA;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<DJDDKNAHEJK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(80);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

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
	public uint BANMMIHPPFC
	{
		get
		{
			return JHNFLAMDEOK;
		}
		set
		{
			JHNFLAMDEOK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint ICALFOBKBBM
	{
		get
		{
			return HLMHPBGFCAK;
		}
		set
		{
			HLMHPBGFCAK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint FIMNFHMIDIM
	{
		get
		{
			return LDJMCJJCFDN;
		}
		set
		{
			LDJMCJJCFDN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint EKOGLCCPAPK
	{
		get
		{
			return NHNGPKPODFG;
		}
		set
		{
			NHNGPKPODFG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint GMLGEMMLNAB
	{
		get
		{
			return DENGIKGLKLJ;
		}
		set
		{
			DENGIKGLKLJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint MKACNEEAPKN
	{
		get
		{
			return NLPAJGABLHA;
		}
		set
		{
			NLPAJGABLHA = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(DJDDKNAHEJK FAGMGGJEEDO)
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
		if (BANMMIHPPFC != FAGMGGJEEDO.BANMMIHPPFC)
		{
			return false;
		}
		if (ICALFOBKBBM != FAGMGGJEEDO.ICALFOBKBBM)
		{
			return false;
		}
		if (FIMNFHMIDIM != FAGMGGJEEDO.FIMNFHMIDIM)
		{
			return false;
		}
		if (EKOGLCCPAPK != FAGMGGJEEDO.EKOGLCCPAPK)
		{
			return false;
		}
		if (GMLGEMMLNAB != FAGMGGJEEDO.GMLGEMMLNAB)
		{
			return false;
		}
		if (MKACNEEAPKN != FAGMGGJEEDO.MKACNEEAPKN)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(DJDDKNAHEJK FAGMGGJEEDO)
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
			if (FAGMGGJEEDO.BANMMIHPPFC != 0)
			{
				BANMMIHPPFC = FAGMGGJEEDO.BANMMIHPPFC;
			}
			if (FAGMGGJEEDO.ICALFOBKBBM != 0)
			{
				ICALFOBKBBM = FAGMGGJEEDO.ICALFOBKBBM;
			}
			if (FAGMGGJEEDO.FIMNFHMIDIM != 0)
			{
				FIMNFHMIDIM = FAGMGGJEEDO.FIMNFHMIDIM;
			}
			if (FAGMGGJEEDO.EKOGLCCPAPK != 0)
			{
				EKOGLCCPAPK = FAGMGGJEEDO.EKOGLCCPAPK;
			}
			if (FAGMGGJEEDO.GMLGEMMLNAB != 0)
			{
				GMLGEMMLNAB = FAGMGGJEEDO.GMLGEMMLNAB;
			}
			if (FAGMGGJEEDO.MKACNEEAPKN != 0)
			{
				MKACNEEAPKN = FAGMGGJEEDO.MKACNEEAPKN;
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
		if (BANMMIHPPFC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(BANMMIHPPFC);
		}
		if (ICALFOBKBBM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(ICALFOBKBBM);
		}
		if (FIMNFHMIDIM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(FIMNFHMIDIM);
		}
		if (EKOGLCCPAPK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(EKOGLCCPAPK);
		}
		if (GMLGEMMLNAB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(GMLGEMMLNAB);
		}
		if (MKACNEEAPKN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(MKACNEEAPKN);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DJDDKNAHEJK()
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
	public DJDDKNAHEJK(DJDDKNAHEJK FAGMGGJEEDO)
		: this()
	{
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		MJPGMLOANAB = FAGMGGJEEDO.MJPGMLOANAB;
		HFKKKJOOMBP = FAGMGGJEEDO.HFKKKJOOMBP;
		JHNFLAMDEOK = FAGMGGJEEDO.JHNFLAMDEOK;
		HLMHPBGFCAK = FAGMGGJEEDO.HLMHPBGFCAK;
		LDJMCJJCFDN = FAGMGGJEEDO.LDJMCJJCFDN;
		NHNGPKPODFG = FAGMGGJEEDO.NHNGPKPODFG;
		DENGIKGLKLJ = FAGMGGJEEDO.DENGIKGLKLJ;
		NLPAJGABLHA = FAGMGGJEEDO.NLPAJGABLHA;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DJDDKNAHEJK);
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
		if (BANMMIHPPFC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BANMMIHPPFC);
		}
		if (ICALFOBKBBM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ICALFOBKBBM);
		}
		if (FIMNFHMIDIM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FIMNFHMIDIM);
		}
		if (EKOGLCCPAPK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EKOGLCCPAPK);
		}
		if (GMLGEMMLNAB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GMLGEMMLNAB);
		}
		if (MKACNEEAPKN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MKACNEEAPKN);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DJDDKNAHEJK Clone()
	{
		return new DJDDKNAHEJK(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
				OMPKIALFHKL = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				CDKIMPJAELO = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				BAOEPAKCDLP = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				BANMMIHPPFC = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				ICALFOBKBBM = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				FIMNFHMIDIM = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				EKOGLCCPAPK = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				GMLGEMMLNAB = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				MKACNEEAPKN = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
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
		if (BANMMIHPPFC != 0)
		{
			num ^= BANMMIHPPFC.GetHashCode();
		}
		if (ICALFOBKBBM != 0)
		{
			num ^= ICALFOBKBBM.GetHashCode();
		}
		if (FIMNFHMIDIM != 0)
		{
			num ^= FIMNFHMIDIM.GetHashCode();
		}
		if (EKOGLCCPAPK != 0)
		{
			num ^= EKOGLCCPAPK.GetHashCode();
		}
		if (GMLGEMMLNAB != 0)
		{
			num ^= GMLGEMMLNAB.GetHashCode();
		}
		if (MKACNEEAPKN != 0)
		{
			num ^= MKACNEEAPKN.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
