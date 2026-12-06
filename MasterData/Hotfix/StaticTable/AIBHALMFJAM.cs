using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class AIBHALMFJAM : FNJFJGIKAEC, IMessage<AIBHALMFJAM>, IMessage, IEquatable<AIBHALMFJAM>, IDeepCloneable<AIBHALMFJAM>
{
	private static readonly MessageParser<AIBHALMFJAM> MMNJJHHIGGP = new MessageParser<AIBHALMFJAM>(() => new AIBHALMFJAM());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int LPDMKABEHLJ = 2;

	private uint PPEKMLDDNND;

	public const int IGBOPAOFCDF = 3;

	private uint BMJHDPNBAFN;

	public const int EKDLBCMECBP = 4;

	private uint AGKMHGFOBKN;

	public const int PGFDEBLFKOA = 5;

	private string JLEDAHENJBI = "";

	public const int EGLMFEHGMGF = 6;

	private JPKBLHJDOAI FGOCNMKIBAL;

	public const int LKDCLIBOPLH = 7;

	private string LBCBEGEEJKB = "";

	public const int CKMNBHJCMNK = 8;

	private string DFJIFOLCFMH = "";

	public const int KDCEHABGEKO = 9;

	private string MNODJKDHMGH = "";

	[DebuggerNonUserCode]
	public static MessageParser<AIBHALMFJAM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => FestivalCareGunReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint OLOJKOEMGAK
	{
		get
		{
			return BMJHDPNBAFN;
		}
		set
		{
			BMJHDPNBAFN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HDCGNPHGLHE
	{
		get
		{
			return AGKMHGFOBKN;
		}
		set
		{
			AGKMHGFOBKN = value;
		}
	}

	[DebuggerNonUserCode]
	public string BEIDIMMGABB
	{
		get
		{
			return JLEDAHENJBI;
		}
		set
		{
			JLEDAHENJBI = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI DCIKBDEABHE
	{
		get
		{
			return FGOCNMKIBAL;
		}
		set
		{
			FGOCNMKIBAL = value;
		}
	}

	[DebuggerNonUserCode]
	public string ECIGCKFIDFH
	{
		get
		{
			return LBCBEGEEJKB;
		}
		set
		{
			LBCBEGEEJKB = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string FPGGLHNLPPA
	{
		get
		{
			return DFJIFOLCFMH;
		}
		set
		{
			DFJIFOLCFMH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string CJEHCAOIMIB
	{
		get
		{
			return MNODJKDHMGH;
		}
		set
		{
			MNODJKDHMGH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint KOPEKKOAHAD => OMPKIALFHKL;

	public uint IMLBKNJIBFE => OLOJKOEMGAK;

	public uint HGCOLMDIJFH => HDCGNPHGLHE;

	public string JFMFBOBOLGN => BEIDIMMGABB;

	public JPKBLHJDOAI AADGHENAEHF => DCIKBDEABHE;

	public string IKAPGNMDCNE => ECIGCKFIDFH;

	public string FNOONIMGPFN => FPGGLHNLPPA;

	public string ODOAMLHIMGM => CJEHCAOIMIB;

	[DebuggerNonUserCode]
	public bool Equals(AIBHALMFJAM FAGMGGJEEDO)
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
		if (OMPKIALFHKL != FAGMGGJEEDO.OMPKIALFHKL)
		{
			return false;
		}
		if (OLOJKOEMGAK != FAGMGGJEEDO.OLOJKOEMGAK)
		{
			return false;
		}
		if (HDCGNPHGLHE != FAGMGGJEEDO.HDCGNPHGLHE)
		{
			return false;
		}
		if (BEIDIMMGABB != FAGMGGJEEDO.BEIDIMMGABB)
		{
			return false;
		}
		if (!object.Equals(DCIKBDEABHE, FAGMGGJEEDO.DCIKBDEABHE))
		{
			return false;
		}
		if (ECIGCKFIDFH != FAGMGGJEEDO.ECIGCKFIDFH)
		{
			return false;
		}
		if (FPGGLHNLPPA != FAGMGGJEEDO.FPGGLHNLPPA)
		{
			return false;
		}
		if (CJEHCAOIMIB != FAGMGGJEEDO.CJEHCAOIMIB)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public AIBHALMFJAM(AIBHALMFJAM FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		BMJHDPNBAFN = FAGMGGJEEDO.BMJHDPNBAFN;
		AGKMHGFOBKN = FAGMGGJEEDO.AGKMHGFOBKN;
		JLEDAHENJBI = FAGMGGJEEDO.JLEDAHENJBI;
		DCIKBDEABHE = ((FAGMGGJEEDO.FGOCNMKIBAL != null) ? FAGMGGJEEDO.DCIKBDEABHE.Clone() : null);
		LBCBEGEEJKB = FAGMGGJEEDO.LBCBEGEEJKB;
		DFJIFOLCFMH = FAGMGGJEEDO.DFJIFOLCFMH;
		MNODJKDHMGH = FAGMGGJEEDO.MNODJKDHMGH;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (OMPKIALFHKL != 0)
		{
			num ^= OMPKIALFHKL.GetHashCode();
		}
		if (OLOJKOEMGAK != 0)
		{
			num ^= OLOJKOEMGAK.GetHashCode();
		}
		if (HDCGNPHGLHE != 0)
		{
			num ^= HDCGNPHGLHE.GetHashCode();
		}
		if (BEIDIMMGABB.Length != 0)
		{
			num ^= BEIDIMMGABB.GetHashCode();
		}
		if (FGOCNMKIBAL != null)
		{
			num ^= DCIKBDEABHE.GetHashCode();
		}
		if (ECIGCKFIDFH.Length != 0)
		{
			num ^= ECIGCKFIDFH.GetHashCode();
		}
		if (FPGGLHNLPPA.Length != 0)
		{
			num ^= FPGGLHNLPPA.GetHashCode();
		}
		if (CJEHCAOIMIB.Length != 0)
		{
			num ^= CJEHCAOIMIB.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AIBHALMFJAM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.OMPKIALFHKL != 0)
		{
			OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
		}
		if (FAGMGGJEEDO.OLOJKOEMGAK != 0)
		{
			OLOJKOEMGAK = FAGMGGJEEDO.OLOJKOEMGAK;
		}
		if (FAGMGGJEEDO.HDCGNPHGLHE != 0)
		{
			HDCGNPHGLHE = FAGMGGJEEDO.HDCGNPHGLHE;
		}
		if (FAGMGGJEEDO.BEIDIMMGABB.Length != 0)
		{
			BEIDIMMGABB = FAGMGGJEEDO.BEIDIMMGABB;
		}
		if (FAGMGGJEEDO.FGOCNMKIBAL != null)
		{
			if (FGOCNMKIBAL == null)
			{
				FGOCNMKIBAL = new JPKBLHJDOAI();
			}
			DCIKBDEABHE.MergeFrom(FAGMGGJEEDO.DCIKBDEABHE);
		}
		if (FAGMGGJEEDO.ECIGCKFIDFH.Length != 0)
		{
			ECIGCKFIDFH = FAGMGGJEEDO.ECIGCKFIDFH;
		}
		if (FAGMGGJEEDO.FPGGLHNLPPA.Length != 0)
		{
			FPGGLHNLPPA = FAGMGGJEEDO.FPGGLHNLPPA;
		}
		if (FAGMGGJEEDO.CJEHCAOIMIB.Length != 0)
		{
			CJEHCAOIMIB = FAGMGGJEEDO.CJEHCAOIMIB;
		}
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
				OMPKIALFHKL = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				OLOJKOEMGAK = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				HDCGNPHGLHE = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				BEIDIMMGABB = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				if (FGOCNMKIBAL == null)
				{
					FGOCNMKIBAL = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(FGOCNMKIBAL);
				break;
			case 58u:
				ECIGCKFIDFH = NJLELAOLJLP.ReadString();
				break;
			case 66u:
				FPGGLHNLPPA = NJLELAOLJLP.ReadString();
				break;
			case 74u:
				CJEHCAOIMIB = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (OMPKIALFHKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMPKIALFHKL);
		}
		if (OLOJKOEMGAK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OLOJKOEMGAK);
		}
		if (HDCGNPHGLHE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HDCGNPHGLHE);
		}
		if (BEIDIMMGABB.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BEIDIMMGABB);
		}
		if (FGOCNMKIBAL != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DCIKBDEABHE);
		}
		if (ECIGCKFIDFH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ECIGCKFIDFH);
		}
		if (FPGGLHNLPPA.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FPGGLHNLPPA);
		}
		if (CJEHCAOIMIB.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CJEHCAOIMIB);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public AIBHALMFJAM()
	{
	}

	[DebuggerNonUserCode]
	public AIBHALMFJAM Clone()
	{
		return new AIBHALMFJAM(this);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AIBHALMFJAM);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (OMPKIALFHKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(OMPKIALFHKL);
		}
		if (OLOJKOEMGAK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(OLOJKOEMGAK);
		}
		if (HDCGNPHGLHE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(HDCGNPHGLHE);
		}
		if (BEIDIMMGABB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(BEIDIMMGABB);
		}
		if (FGOCNMKIBAL != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(DCIKBDEABHE);
		}
		if (ECIGCKFIDFH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(ECIGCKFIDFH);
		}
		if (FPGGLHNLPPA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(FPGGLHNLPPA);
		}
		if (CJEHCAOIMIB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteString(CJEHCAOIMIB);
		}
	}
}
