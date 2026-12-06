using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class FINNKCHDOKA : FNJFJGIKAEC, IMessage<FINNKCHDOKA>, IMessage, IEquatable<FINNKCHDOKA>, IDeepCloneable<FINNKCHDOKA>
{
	private static readonly MessageParser<FINNKCHDOKA> MMNJJHHIGGP = new MessageParser<FINNKCHDOKA>(() => new FINNKCHDOKA());

	public const int AHIIGKAKOEP = 1;

	private uint ICJFMKKBMCI;

	public const int EHNCHFHHLOA = 2;

	private JPKBLHJDOAI CNIPJGDNKCI;

	public const int NDBAOOJHMOK = 3;

	private string NADPBGIAMCD = "";

	public const int AABNIOKJLMC = 4;

	private uint KFLPGPFKKHM;

	[DebuggerNonUserCode]
	public static MessageParser<FINNKCHDOKA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsCraftTypeReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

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

	[DebuggerNonUserCode]
	public string HNBAJOBBJHJ
	{
		get
		{
			return NADPBGIAMCD;
		}
		set
		{
			NADPBGIAMCD = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint DHDDLGNGIDP
	{
		get
		{
			return KFLPGPFKKHM;
		}
		set
		{
			KFLPGPFKKHM = value;
		}
	}

	public uint LKKDKMMMOKM => JFDCJHCLCCB;

	public JPKBLHJDOAI LOLMNEAPMIO => PKODEHJJAIN;

	public string PEFKNNBECBM => HNBAJOBBJHJ;

	public uint ALKPMKDPIGE => DHDDLGNGIDP;

	[DebuggerNonUserCode]
	public bool Equals(FINNKCHDOKA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (JFDCJHCLCCB != FAGMGGJEEDO.JFDCJHCLCCB)
		{
			return false;
		}
		if (!object.Equals(PKODEHJJAIN, FAGMGGJEEDO.PKODEHJJAIN))
		{
			return false;
		}
		if (HNBAJOBBJHJ != FAGMGGJEEDO.HNBAJOBBJHJ)
		{
			return false;
		}
		if (DHDDLGNGIDP != FAGMGGJEEDO.DHDDLGNGIDP)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override long GetID()
	{
		return JFDCJHCLCCB;
	}

	[DebuggerNonUserCode]
	public FINNKCHDOKA(FINNKCHDOKA FAGMGGJEEDO)
		: this()
	{
		ICJFMKKBMCI = FAGMGGJEEDO.ICJFMKKBMCI;
		PKODEHJJAIN = ((FAGMGGJEEDO.CNIPJGDNKCI != null) ? FAGMGGJEEDO.PKODEHJJAIN.Clone() : null);
		NADPBGIAMCD = FAGMGGJEEDO.NADPBGIAMCD;
		KFLPGPFKKHM = FAGMGGJEEDO.KFLPGPFKKHM;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (JFDCJHCLCCB != 0)
		{
			num ^= JFDCJHCLCCB.GetHashCode();
		}
		if (CNIPJGDNKCI != null)
		{
			num ^= PKODEHJJAIN.GetHashCode();
		}
		if (HNBAJOBBJHJ.Length != 0)
		{
			num ^= HNBAJOBBJHJ.GetHashCode();
		}
		if (DHDDLGNGIDP != 0)
		{
			num ^= DHDDLGNGIDP.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public FINNKCHDOKA Clone()
	{
		return new FINNKCHDOKA(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (JFDCJHCLCCB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(JFDCJHCLCCB);
		}
		if (CNIPJGDNKCI != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(PKODEHJJAIN);
		}
		if (HNBAJOBBJHJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(HNBAJOBBJHJ);
		}
		if (DHDDLGNGIDP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(DHDDLGNGIDP);
		}
	}

	[DebuggerNonUserCode]
	public FINNKCHDOKA()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FINNKCHDOKA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.JFDCJHCLCCB != 0)
		{
			JFDCJHCLCCB = FAGMGGJEEDO.JFDCJHCLCCB;
		}
		if (FAGMGGJEEDO.CNIPJGDNKCI != null)
		{
			if (CNIPJGDNKCI == null)
			{
				CNIPJGDNKCI = new JPKBLHJDOAI();
			}
			PKODEHJJAIN.MergeFrom(FAGMGGJEEDO.PKODEHJJAIN);
		}
		if (FAGMGGJEEDO.HNBAJOBBJHJ.Length != 0)
		{
			HNBAJOBBJHJ = FAGMGGJEEDO.HNBAJOBBJHJ;
		}
		if (FAGMGGJEEDO.DHDDLGNGIDP != 0)
		{
			DHDDLGNGIDP = FAGMGGJEEDO.DHDDLGNGIDP;
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FINNKCHDOKA);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (JFDCJHCLCCB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JFDCJHCLCCB);
		}
		if (CNIPJGDNKCI != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PKODEHJJAIN);
		}
		if (HNBAJOBBJHJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HNBAJOBBJHJ);
		}
		if (DHDDLGNGIDP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DHDDLGNGIDP);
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
				JFDCJHCLCCB = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				if (CNIPJGDNKCI == null)
				{
					CNIPJGDNKCI = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(CNIPJGDNKCI);
				break;
			case 26u:
				HNBAJOBBJHJ = NJLELAOLJLP.ReadString();
				break;
			case 32u:
				DHDDLGNGIDP = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}
}
