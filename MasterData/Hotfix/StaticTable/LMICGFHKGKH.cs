using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class LMICGFHKGKH : FNJFJGIKAEC, IMessage<LMICGFHKGKH>, IMessage, IEquatable<LMICGFHKGKH>, IDeepCloneable<LMICGFHKGKH>
{
	private static readonly MessageParser<LMICGFHKGKH> MMNJJHHIGGP = new MessageParser<LMICGFHKGKH>(() => new LMICGFHKGKH());

	public const int EEGMOAAGOMA = 1;

	private uint EKLHBHHEEEM;

	public const int AHIIGKAKOEP = 2;

	private uint ICJFMKKBMCI;

	public const int OPKDHKLJJBG = 3;

	private string MAFHNBLKLJO = "";

	public const int CFFFDEDFAGM = 4;

	private uint OMLHPJMAMHH;

	public const int EHNCHFHHLOA = 5;

	private JPKBLHJDOAI CNIPJGDNKCI;

	[DebuggerNonUserCode]
	public static MessageParser<LMICGFHKGKH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ExclusiveWeaponAttachmenTypeReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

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

	public uint HMAMJFBDMBD => DCPIPPLDOFG;

	public uint LKKDKMMMOKM => JFDCJHCLCCB;

	public string NHMGPMOACEH => BAJOLIPDNKG;

	public uint CJOMMEIABIN => JPDFGOCPFHJ;

	public JPKBLHJDOAI LOLMNEAPMIO => PKODEHJJAIN;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (DCPIPPLDOFG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(DCPIPPLDOFG);
		}
		if (JFDCJHCLCCB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(JFDCJHCLCCB);
		}
		if (BAJOLIPDNKG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(BAJOLIPDNKG);
		}
		if (JPDFGOCPFHJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(JPDFGOCPFHJ);
		}
		if (CNIPJGDNKCI != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(PKODEHJJAIN);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(LMICGFHKGKH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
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

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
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
				DCPIPPLDOFG = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				JFDCJHCLCCB = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				BAJOLIPDNKG = NJLELAOLJLP.ReadString();
				break;
			case 32u:
				JPDFGOCPFHJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LMICGFHKGKH);
	}

	public override long GetID()
	{
		return DCPIPPLDOFG;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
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
	public LMICGFHKGKH Clone()
	{
		return new LMICGFHKGKH(this);
	}

	[DebuggerNonUserCode]
	public LMICGFHKGKH(LMICGFHKGKH FAGMGGJEEDO)
		: this()
	{
		EKLHBHHEEEM = FAGMGGJEEDO.EKLHBHHEEEM;
		ICJFMKKBMCI = FAGMGGJEEDO.ICJFMKKBMCI;
		MAFHNBLKLJO = FAGMGGJEEDO.MAFHNBLKLJO;
		OMLHPJMAMHH = FAGMGGJEEDO.OMLHPJMAMHH;
		PKODEHJJAIN = ((FAGMGGJEEDO.CNIPJGDNKCI != null) ? FAGMGGJEEDO.PKODEHJJAIN.Clone() : null);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LMICGFHKGKH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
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
	public LMICGFHKGKH()
	{
	}
}
