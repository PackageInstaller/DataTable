using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class OCMJBICKEDE : IMessage<OCMJBICKEDE>, IMessage, IEquatable<OCMJBICKEDE>, IDeepCloneable<OCMJBICKEDE>, IBufferMessage
{
	private static readonly MessageParser<OCMJBICKEDE> MMNJJHHIGGP = new MessageParser<OCMJBICKEDE>(() => new OCMJBICKEDE());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LPDMKABEHLJ = 1;

	private uint PPEKMLDDNND;

	public const int HKLGPGBBGEP = 2;

	private uint MJPGMLOANAB;

	public const int CNIPODJKHHP = 3;

	private uint JBIJDBGMFDG;

	public const int NIFEBDHMJJN = 4;

	private uint DOBPFDLOMFM;

	public const int EEGMOAAGOMA = 5;

	private uint EKLHBHHEEEM;

	public const int EOEDNLPKEPN = 6;

	private uint GDIMJDDPNKK;

	public const int OPHPMIHIMBC = 7;

	private static readonly MapField<uint, uint>.Codec PHODOHHPOMH = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 58u);

	private readonly MapField<uint, uint> AHKMEGOCLCE = new MapField<uint, uint>();

	public const int JIKLCHCLMCD = 8;

	private ulong GPPIGNMINGP;

	public const int NNHJBOMNIIO = 9;

	private bool HAGLJOBLPMC;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<OCMJBICKEDE> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(38);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
	public uint LHLFAGFGPJG
	{
		get
		{
			return JBIJDBGMFDG;
		}
		set
		{
			JBIJDBGMFDG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint KJKEECPAJGF
	{
		get
		{
			return DOBPFDLOMFM;
		}
		set
		{
			DOBPFDLOMFM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint DCPIPPLDOFG
	{
		get
		{
			return EKLHBHHEEEM;
		}
		set
		{
			EKLHBHHEEEM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> BKKNADNIFMO => AHKMEGOCLCE;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ulong IFHJCGMKEPH
	{
		get
		{
			return GPPIGNMINGP;
		}
		set
		{
			GPPIGNMINGP = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool EEBALJBFGDE
	{
		get
		{
			return HAGLJOBLPMC;
		}
		set
		{
			HAGLJOBLPMC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(OCMJBICKEDE FAGMGGJEEDO)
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
			if (FAGMGGJEEDO.LHLFAGFGPJG != 0)
			{
				LHLFAGFGPJG = FAGMGGJEEDO.LHLFAGFGPJG;
			}
			if (FAGMGGJEEDO.KJKEECPAJGF != 0)
			{
				KJKEECPAJGF = FAGMGGJEEDO.KJKEECPAJGF;
			}
			if (FAGMGGJEEDO.DCPIPPLDOFG != 0)
			{
				DCPIPPLDOFG = FAGMGGJEEDO.DCPIPPLDOFG;
			}
			if (FAGMGGJEEDO.OBCNKHDDCMM != 0)
			{
				OBCNKHDDCMM = FAGMGGJEEDO.OBCNKHDDCMM;
			}
			AHKMEGOCLCE.Add(FAGMGGJEEDO.AHKMEGOCLCE);
			if (FAGMGGJEEDO.IFHJCGMKEPH != 0L)
			{
				IFHJCGMKEPH = FAGMGGJEEDO.IFHJCGMKEPH;
			}
			if (FAGMGGJEEDO.EEBALJBFGDE)
			{
				EEBALJBFGDE = FAGMGGJEEDO.EEBALJBFGDE;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OCMJBICKEDE Clone()
	{
		return new OCMJBICKEDE(this);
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
				LHLFAGFGPJG = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				KJKEECPAJGF = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				DCPIPPLDOFG = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				OBCNKHDDCMM = NJLELAOLJLP.ReadUInt32();
				break;
			case 58u:
				AHKMEGOCLCE.AddEntriesFrom(ref NJLELAOLJLP, PHODOHHPOMH);
				break;
			case 64u:
				IFHJCGMKEPH = NJLELAOLJLP.ReadUInt64();
				break;
			case 72u:
				EEBALJBFGDE = NJLELAOLJLP.ReadBool();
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
		if (LHLFAGFGPJG != 0)
		{
			num ^= LHLFAGFGPJG.GetHashCode();
		}
		if (KJKEECPAJGF != 0)
		{
			num ^= KJKEECPAJGF.GetHashCode();
		}
		if (DCPIPPLDOFG != 0)
		{
			num ^= DCPIPPLDOFG.GetHashCode();
		}
		if (OBCNKHDDCMM != 0)
		{
			num ^= OBCNKHDDCMM.GetHashCode();
		}
		num ^= BKKNADNIFMO.GetHashCode();
		if (IFHJCGMKEPH != 0L)
		{
			num ^= IFHJCGMKEPH.GetHashCode();
		}
		if (EEBALJBFGDE)
		{
			num ^= EEBALJBFGDE.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
		if (LHLFAGFGPJG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(LHLFAGFGPJG);
		}
		if (KJKEECPAJGF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(KJKEECPAJGF);
		}
		if (DCPIPPLDOFG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(DCPIPPLDOFG);
		}
		if (OBCNKHDDCMM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(OBCNKHDDCMM);
		}
		AHKMEGOCLCE.WriteTo(ref PIDKCNDGKEF, PHODOHHPOMH);
		if (IFHJCGMKEPH != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt64(IFHJCGMKEPH);
		}
		if (EEBALJBFGDE)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteBool(EEBALJBFGDE);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OCMJBICKEDE(OCMJBICKEDE FAGMGGJEEDO)
		: this()
	{
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		MJPGMLOANAB = FAGMGGJEEDO.MJPGMLOANAB;
		JBIJDBGMFDG = FAGMGGJEEDO.JBIJDBGMFDG;
		DOBPFDLOMFM = FAGMGGJEEDO.DOBPFDLOMFM;
		EKLHBHHEEEM = FAGMGGJEEDO.EKLHBHHEEEM;
		GDIMJDDPNKK = FAGMGGJEEDO.GDIMJDDPNKK;
		AHKMEGOCLCE = FAGMGGJEEDO.AHKMEGOCLCE.Clone();
		GPPIGNMINGP = FAGMGGJEEDO.GPPIGNMINGP;
		HAGLJOBLPMC = FAGMGGJEEDO.HAGLJOBLPMC;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(OCMJBICKEDE FAGMGGJEEDO)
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
		if (LHLFAGFGPJG != FAGMGGJEEDO.LHLFAGFGPJG)
		{
			return false;
		}
		if (KJKEECPAJGF != FAGMGGJEEDO.KJKEECPAJGF)
		{
			return false;
		}
		if (DCPIPPLDOFG != FAGMGGJEEDO.DCPIPPLDOFG)
		{
			return false;
		}
		if (OBCNKHDDCMM != FAGMGGJEEDO.OBCNKHDDCMM)
		{
			return false;
		}
		if (!BKKNADNIFMO.Equals(FAGMGGJEEDO.BKKNADNIFMO))
		{
			return false;
		}
		if (IFHJCGMKEPH != FAGMGGJEEDO.IFHJCGMKEPH)
		{
			return false;
		}
		if (EEBALJBFGDE != FAGMGGJEEDO.EEBALJBFGDE)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OCMJBICKEDE);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
		if (LHLFAGFGPJG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LHLFAGFGPJG);
		}
		if (KJKEECPAJGF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KJKEECPAJGF);
		}
		if (DCPIPPLDOFG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DCPIPPLDOFG);
		}
		if (OBCNKHDDCMM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OBCNKHDDCMM);
		}
		num += AHKMEGOCLCE.CalculateSize(PHODOHHPOMH);
		if (IFHJCGMKEPH != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(IFHJCGMKEPH);
		}
		if (EEBALJBFGDE)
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
	public OCMJBICKEDE()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
