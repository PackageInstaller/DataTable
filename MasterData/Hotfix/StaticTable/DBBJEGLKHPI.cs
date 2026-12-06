using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class DBBJEGLKHPI : FNJFJGIKAEC, IMessage<DBBJEGLKHPI>, IMessage, IEquatable<DBBJEGLKHPI>, IDeepCloneable<DBBJEGLKHPI>
{
	private static readonly MessageParser<DBBJEGLKHPI> MMNJJHHIGGP = new MessageParser<DBBJEGLKHPI>(() => new DBBJEGLKHPI());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int IJPJPAMDJNE = 2;

	private uint BCKPJAIENMK;

	public const int EEGMOAAGOMA = 3;

	private uint EKLHBHHEEEM;

	public const int AHIIGKAKOEP = 4;

	private uint ICJFMKKBMCI;

	public const int OPKDHKLJJBG = 5;

	private string MAFHNBLKLJO = "";

	public const int CFFFDEDFAGM = 6;

	private uint OMLHPJMAMHH;

	public const int EHNCHFHHLOA = 7;

	private JPKBLHJDOAI CNIPJGDNKCI;

	[DebuggerNonUserCode]
	public static MessageParser<DBBJEGLKHPI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsWeaponAttachmentTypeReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint AGOJPOMBPDK
	{
		get
		{
			return BCKPJAIENMK;
		}
		set
		{
			BCKPJAIENMK = value;
		}
	}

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

	[DebuggerNonUserCode]
	public uint JFDCJHCLCCB
	{
		get
		{
			return ICJFMKKBMCI;
		}
		set
		{
			ICJFMKKBMCI = value;
		}
	}

	[DebuggerNonUserCode]
	public string BAJOLIPDNKG
	{
		get
		{
			return MAFHNBLKLJO;
		}
		set
		{
			MAFHNBLKLJO = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint JPDFGOCPFHJ
	{
		get
		{
			return OMLHPJMAMHH;
		}
		set
		{
			OMLHPJMAMHH = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI PKODEHJJAIN
	{
		get
		{
			return CNIPJGDNKCI;
		}
		set
		{
			CNIPJGDNKCI = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint CFMHCDOJPNJ => AGOJPOMBPDK;

	public uint HMAMJFBDMBD => DCPIPPLDOFG;

	public uint LKKDKMMMOKM => JFDCJHCLCCB;

	public string NHMGPMOACEH => BAJOLIPDNKG;

	public uint CJOMMEIABIN => JPDFGOCPFHJ;

	public JPKBLHJDOAI LOLMNEAPMIO => PKODEHJJAIN;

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
				AGOJPOMBPDK = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				DCPIPPLDOFG = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				JFDCJHCLCCB = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				BAJOLIPDNKG = NJLELAOLJLP.ReadString();
				break;
			case 48u:
				JPDFGOCPFHJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 58u:
				if (CNIPJGDNKCI == null)
				{
					CNIPJGDNKCI = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(CNIPJGDNKCI);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public DBBJEGLKHPI()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (AGOJPOMBPDK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AGOJPOMBPDK);
		}
		if (DCPIPPLDOFG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DCPIPPLDOFG);
		}
		if (JFDCJHCLCCB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JFDCJHCLCCB);
		}
		if (BAJOLIPDNKG.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BAJOLIPDNKG);
		}
		if (JPDFGOCPFHJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JPDFGOCPFHJ);
		}
		if (CNIPJGDNKCI != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PKODEHJJAIN);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public DBBJEGLKHPI Clone()
	{
		return new DBBJEGLKHPI(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (AGOJPOMBPDK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(AGOJPOMBPDK);
		}
		if (DCPIPPLDOFG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(DCPIPPLDOFG);
		}
		if (JFDCJHCLCCB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(JFDCJHCLCCB);
		}
		if (BAJOLIPDNKG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(BAJOLIPDNKG);
		}
		if (JPDFGOCPFHJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(JPDFGOCPFHJ);
		}
		if (CNIPJGDNKCI != null)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(PKODEHJJAIN);
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DBBJEGLKHPI);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public DBBJEGLKHPI(DBBJEGLKHPI FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		BCKPJAIENMK = FAGMGGJEEDO.BCKPJAIENMK;
		EKLHBHHEEEM = FAGMGGJEEDO.EKLHBHHEEEM;
		ICJFMKKBMCI = FAGMGGJEEDO.ICJFMKKBMCI;
		MAFHNBLKLJO = FAGMGGJEEDO.MAFHNBLKLJO;
		OMLHPJMAMHH = FAGMGGJEEDO.OMLHPJMAMHH;
		PKODEHJJAIN = ((FAGMGGJEEDO.CNIPJGDNKCI != null) ? FAGMGGJEEDO.PKODEHJJAIN.Clone() : null);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (AGOJPOMBPDK != 0)
		{
			num ^= AGOJPOMBPDK.GetHashCode();
		}
		if (DCPIPPLDOFG != 0)
		{
			num ^= DCPIPPLDOFG.GetHashCode();
		}
		if (JFDCJHCLCCB != 0)
		{
			num ^= JFDCJHCLCCB.GetHashCode();
		}
		if (BAJOLIPDNKG.Length != 0)
		{
			num ^= BAJOLIPDNKG.GetHashCode();
		}
		if (JPDFGOCPFHJ != 0)
		{
			num ^= JPDFGOCPFHJ.GetHashCode();
		}
		if (CNIPJGDNKCI != null)
		{
			num ^= PKODEHJJAIN.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DBBJEGLKHPI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.AGOJPOMBPDK != 0)
		{
			AGOJPOMBPDK = FAGMGGJEEDO.AGOJPOMBPDK;
		}
		if (FAGMGGJEEDO.DCPIPPLDOFG != 0)
		{
			DCPIPPLDOFG = FAGMGGJEEDO.DCPIPPLDOFG;
		}
		if (FAGMGGJEEDO.JFDCJHCLCCB != 0)
		{
			JFDCJHCLCCB = FAGMGGJEEDO.JFDCJHCLCCB;
		}
		if (FAGMGGJEEDO.BAJOLIPDNKG.Length != 0)
		{
			BAJOLIPDNKG = FAGMGGJEEDO.BAJOLIPDNKG;
		}
		if (FAGMGGJEEDO.JPDFGOCPFHJ != 0)
		{
			JPDFGOCPFHJ = FAGMGGJEEDO.JPDFGOCPFHJ;
		}
		if (FAGMGGJEEDO.CNIPJGDNKCI != null)
		{
			if (CNIPJGDNKCI == null)
			{
				CNIPJGDNKCI = new JPKBLHJDOAI();
			}
			PKODEHJJAIN.MergeFrom(FAGMGGJEEDO.PKODEHJJAIN);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(DBBJEGLKHPI FAGMGGJEEDO)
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
		if (AGOJPOMBPDK != FAGMGGJEEDO.AGOJPOMBPDK)
		{
			return false;
		}
		if (DCPIPPLDOFG != FAGMGGJEEDO.DCPIPPLDOFG)
		{
			return false;
		}
		if (JFDCJHCLCCB != FAGMGGJEEDO.JFDCJHCLCCB)
		{
			return false;
		}
		if (BAJOLIPDNKG != FAGMGGJEEDO.BAJOLIPDNKG)
		{
			return false;
		}
		if (JPDFGOCPFHJ != FAGMGGJEEDO.JPDFGOCPFHJ)
		{
			return false;
		}
		if (!object.Equals(PKODEHJJAIN, FAGMGGJEEDO.PKODEHJJAIN))
		{
			return false;
		}
		return true;
	}
}
