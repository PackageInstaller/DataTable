using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class DFKIFNDGCDC : FNJFJGIKAEC, IMessage<DFKIFNDGCDC>, IMessage, IEquatable<DFKIFNDGCDC>, IDeepCloneable<DFKIFNDGCDC>
{
	private static readonly MessageParser<DFKIFNDGCDC> MMNJJHHIGGP = new MessageParser<DFKIFNDGCDC>(() => new DFKIFNDGCDC());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MBKDANLEPDK = 2;

	private uint GCMIOPOCHGH;

	public const int KLLHIBHONCG = 3;

	private uint JOGKMPEINDB;

	public const int GGOECJMOCLC = 4;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int MFEIMPBPFDG = 5;

	private string DANNGMOMDMH = "";

	public const int CLNGGAHAHFD = 6;

	private string MELOIKAJAPA = "";

	public const int CIENFAGDMAL = 7;

	private string FPJNOJHPHAO = "";

	public const int KPPMBKMNJOE = 8;

	private uint DGJAAMINNLC;

	public const int PDOEEHEHIIF = 9;

	private string OOLEIHMOAAA = "";

	public const int FMMGBCDAAMC = 10;

	private string POMKJJPNPJN = "";

	public const int LBCBCODHLAN = 11;

	private string MJCCDGCGDFO = "";

	public const int IIKEBIBLFAP = 12;

	private string FCHDBAGLGBL = "";

	[DebuggerNonUserCode]
	public static MessageParser<DFKIFNDGCDC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => FestivalCareGlobalGoReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint BJHIGAPDGBP
	{
		get
		{
			return NAJBBPEDLOM;
		}
		set
		{
			NAJBBPEDLOM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NLCEOGLCJCH
	{
		get
		{
			return GCMIOPOCHGH;
		}
		set
		{
			GCMIOPOCHGH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KLNLEALIDHO
	{
		get
		{
			return JOGKMPEINDB;
		}
		set
		{
			JOGKMPEINDB = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI MOLMKCBPIAH
	{
		get
		{
			return BIEBIKNGKIC;
		}
		set
		{
			BIEBIKNGKIC = value;
		}
	}

	[DebuggerNonUserCode]
	public string CGGDBKDMMPF
	{
		get
		{
			return DANNGMOMDMH;
		}
		set
		{
			DANNGMOMDMH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string OBEDBAKKJAG
	{
		get
		{
			return MELOIKAJAPA;
		}
		set
		{
			MELOIKAJAPA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string GHMBHBCEBJN
	{
		get
		{
			return FPJNOJHPHAO;
		}
		set
		{
			FPJNOJHPHAO = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint INOBHKDOBAO
	{
		get
		{
			return DGJAAMINNLC;
		}
		set
		{
			DGJAAMINNLC = value;
		}
	}

	[DebuggerNonUserCode]
	public string EALJECLNFOG
	{
		get
		{
			return OOLEIHMOAAA;
		}
		set
		{
			OOLEIHMOAAA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string HGFNGPGDCJL
	{
		get
		{
			return POMKJJPNPJN;
		}
		set
		{
			POMKJJPNPJN = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string LLHMEMINMPO
	{
		get
		{
			return MJCCDGCGDFO;
		}
		set
		{
			MJCCDGCGDFO = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string NPEOIBPKGAB
	{
		get
		{
			return FCHDBAGLGBL;
		}
		set
		{
			FCHDBAGLGBL = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public uint HDFOBDNJFEI => KLNLEALIDHO;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public string HOLIGFLIEDK => CGGDBKDMMPF;

	public string LHGLJBLJGGN => OBEDBAKKJAG;

	public string ELGCCFANLAG => GHMBHBCEBJN;

	public uint CFLGJEJJKHE => INOBHKDOBAO;

	public string NFBFBDKFJGB => EALJECLNFOG;

	public string ILJNBNKIIMD => HGFNGPGDCJL;

	public string INJOJFONDCC => LLHMEMINMPO;

	public string BPMDGODJIMM => NPEOIBPKGAB;

	[DebuggerNonUserCode]
	public DFKIFNDGCDC Clone()
	{
		return new DFKIFNDGCDC(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		if (KLNLEALIDHO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(KLNLEALIDHO);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (CGGDBKDMMPF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(CGGDBKDMMPF);
		}
		if (OBEDBAKKJAG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(OBEDBAKKJAG);
		}
		if (GHMBHBCEBJN.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(GHMBHBCEBJN);
		}
		if (INOBHKDOBAO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(INOBHKDOBAO);
		}
		if (EALJECLNFOG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteString(EALJECLNFOG);
		}
		if (HGFNGPGDCJL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteString(HGFNGPGDCJL);
		}
		if (LLHMEMINMPO.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteString(LLHMEMINMPO);
		}
		if (NPEOIBPKGAB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(98);
			PIDKCNDGKEF.WriteString(NPEOIBPKGAB);
		}
	}

	[DebuggerNonUserCode]
	public DFKIFNDGCDC(DFKIFNDGCDC FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		JOGKMPEINDB = FAGMGGJEEDO.JOGKMPEINDB;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		DANNGMOMDMH = FAGMGGJEEDO.DANNGMOMDMH;
		MELOIKAJAPA = FAGMGGJEEDO.MELOIKAJAPA;
		FPJNOJHPHAO = FAGMGGJEEDO.FPJNOJHPHAO;
		DGJAAMINNLC = FAGMGGJEEDO.DGJAAMINNLC;
		OOLEIHMOAAA = FAGMGGJEEDO.OOLEIHMOAAA;
		POMKJJPNPJN = FAGMGGJEEDO.POMKJJPNPJN;
		MJCCDGCGDFO = FAGMGGJEEDO.MJCCDGCGDFO;
		FCHDBAGLGBL = FAGMGGJEEDO.FCHDBAGLGBL;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (KLNLEALIDHO != 0)
		{
			num ^= KLNLEALIDHO.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (CGGDBKDMMPF.Length != 0)
		{
			num ^= CGGDBKDMMPF.GetHashCode();
		}
		if (OBEDBAKKJAG.Length != 0)
		{
			num ^= OBEDBAKKJAG.GetHashCode();
		}
		if (GHMBHBCEBJN.Length != 0)
		{
			num ^= GHMBHBCEBJN.GetHashCode();
		}
		if (INOBHKDOBAO != 0)
		{
			num ^= INOBHKDOBAO.GetHashCode();
		}
		if (EALJECLNFOG.Length != 0)
		{
			num ^= EALJECLNFOG.GetHashCode();
		}
		if (HGFNGPGDCJL.Length != 0)
		{
			num ^= HGFNGPGDCJL.GetHashCode();
		}
		if (LLHMEMINMPO.Length != 0)
		{
			num ^= LLHMEMINMPO.GetHashCode();
		}
		if (NPEOIBPKGAB.Length != 0)
		{
			num ^= NPEOIBPKGAB.GetHashCode();
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public bool Equals(DFKIFNDGCDC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BJHIGAPDGBP != FAGMGGJEEDO.BJHIGAPDGBP)
		{
			return false;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (KLNLEALIDHO != FAGMGGJEEDO.KLNLEALIDHO)
		{
			return false;
		}
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (CGGDBKDMMPF != FAGMGGJEEDO.CGGDBKDMMPF)
		{
			return false;
		}
		if (OBEDBAKKJAG != FAGMGGJEEDO.OBEDBAKKJAG)
		{
			return false;
		}
		if (GHMBHBCEBJN != FAGMGGJEEDO.GHMBHBCEBJN)
		{
			return false;
		}
		if (INOBHKDOBAO != FAGMGGJEEDO.INOBHKDOBAO)
		{
			return false;
		}
		if (EALJECLNFOG != FAGMGGJEEDO.EALJECLNFOG)
		{
			return false;
		}
		if (HGFNGPGDCJL != FAGMGGJEEDO.HGFNGPGDCJL)
		{
			return false;
		}
		if (LLHMEMINMPO != FAGMGGJEEDO.LLHMEMINMPO)
		{
			return false;
		}
		if (NPEOIBPKGAB != FAGMGGJEEDO.NPEOIBPKGAB)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				NJLELAOLJLP.SkipLastField();
				break;
			case 8u:
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				KLNLEALIDHO = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 42u:
				CGGDBKDMMPF = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				OBEDBAKKJAG = NJLELAOLJLP.ReadString();
				break;
			case 58u:
				GHMBHBCEBJN = NJLELAOLJLP.ReadString();
				break;
			case 64u:
				INOBHKDOBAO = NJLELAOLJLP.ReadUInt32();
				break;
			case 74u:
				EALJECLNFOG = NJLELAOLJLP.ReadString();
				break;
			case 82u:
				HGFNGPGDCJL = NJLELAOLJLP.ReadString();
				break;
			case 90u:
				LLHMEMINMPO = NJLELAOLJLP.ReadString();
				break;
			case 98u:
				NPEOIBPKGAB = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public DFKIFNDGCDC()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DFKIFNDGCDC);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		if (KLNLEALIDHO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KLNLEALIDHO);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (CGGDBKDMMPF.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CGGDBKDMMPF);
		}
		if (OBEDBAKKJAG.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OBEDBAKKJAG);
		}
		if (GHMBHBCEBJN.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GHMBHBCEBJN);
		}
		if (INOBHKDOBAO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(INOBHKDOBAO);
		}
		if (EALJECLNFOG.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EALJECLNFOG);
		}
		if (HGFNGPGDCJL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HGFNGPGDCJL);
		}
		if (LLHMEMINMPO.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LLHMEMINMPO);
		}
		if (NPEOIBPKGAB.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NPEOIBPKGAB);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DFKIFNDGCDC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
		{
			NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
		}
		if (FAGMGGJEEDO.KLNLEALIDHO != 0)
		{
			KLNLEALIDHO = FAGMGGJEEDO.KLNLEALIDHO;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.CGGDBKDMMPF.Length != 0)
		{
			CGGDBKDMMPF = FAGMGGJEEDO.CGGDBKDMMPF;
		}
		if (FAGMGGJEEDO.OBEDBAKKJAG.Length != 0)
		{
			OBEDBAKKJAG = FAGMGGJEEDO.OBEDBAKKJAG;
		}
		if (FAGMGGJEEDO.GHMBHBCEBJN.Length != 0)
		{
			GHMBHBCEBJN = FAGMGGJEEDO.GHMBHBCEBJN;
		}
		if (FAGMGGJEEDO.INOBHKDOBAO != 0)
		{
			INOBHKDOBAO = FAGMGGJEEDO.INOBHKDOBAO;
		}
		if (FAGMGGJEEDO.EALJECLNFOG.Length != 0)
		{
			EALJECLNFOG = FAGMGGJEEDO.EALJECLNFOG;
		}
		if (FAGMGGJEEDO.HGFNGPGDCJL.Length != 0)
		{
			HGFNGPGDCJL = FAGMGGJEEDO.HGFNGPGDCJL;
		}
		if (FAGMGGJEEDO.LLHMEMINMPO.Length != 0)
		{
			LLHMEMINMPO = FAGMGGJEEDO.LLHMEMINMPO;
		}
		if (FAGMGGJEEDO.NPEOIBPKGAB.Length != 0)
		{
			NPEOIBPKGAB = FAGMGGJEEDO.NPEOIBPKGAB;
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
