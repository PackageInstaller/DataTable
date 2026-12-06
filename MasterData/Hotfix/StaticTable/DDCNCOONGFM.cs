using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class DDCNCOONGFM : FNJFJGIKAEC, IMessage<DDCNCOONGFM>, IMessage, IEquatable<DDCNCOONGFM>, IDeepCloneable<DDCNCOONGFM>
{
	private static readonly MessageParser<DDCNCOONGFM> MMNJJHHIGGP = new MessageParser<DDCNCOONGFM>(() => new DDCNCOONGFM());

	public const int PAIMCPPOHAI = 1;

	private uint BCMPLBCHPBF;

	public const int NCINFPFKICI = 2;

	private string JIOBJNKOKNA = "";

	public const int FAKMHJIJPKI = 3;

	private int BAAIJAJGJBA;

	public const int CKDBEPGPGPG = 4;

	private uint DMIAACJIJEI;

	public const int GFGKFMPPBKP = 5;

	private uint INKHHNBLIJJ;

	public const int ODGFAJJACFC = 6;

	private uint CDLFCJGHCCF;

	public const int DGCFEKDPCGF = 7;

	private bool KFJGJLMFAFP;

	[DebuggerNonUserCode]
	public static MessageParser<DDCNCOONGFM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsEnemyDepotReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint EEKPIJAHOFK
	{
		get
		{
			return BCMPLBCHPBF;
		}
		set
		{
			BCMPLBCHPBF = value;
		}
	}

	[DebuggerNonUserCode]
	public string BMPKMJAHGJB
	{
		get
		{
			return JIOBJNKOKNA;
		}
		set
		{
			JIOBJNKOKNA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int IONGNCKDGBP
	{
		get
		{
			return BAAIJAJGJBA;
		}
		set
		{
			BAAIJAJGJBA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OMABFIDECGE
	{
		get
		{
			return DMIAACJIJEI;
		}
		set
		{
			DMIAACJIJEI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CJFKKFMEJGO
	{
		get
		{
			return INKHHNBLIJJ;
		}
		set
		{
			INKHHNBLIJJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FMEDOOBLOFB
	{
		get
		{
			return CDLFCJGHCCF;
		}
		set
		{
			CDLFCJGHCCF = value;
		}
	}

	[DebuggerNonUserCode]
	public bool NJPHIOHJBJJ
	{
		get
		{
			return KFJGJLMFAFP;
		}
		set
		{
			KFJGJLMFAFP = value;
		}
	}

	public uint FJLPDJOIEAI => EEKPIJAHOFK;

	public string OPADFCOKLIM => BMPKMJAHGJB;

	public int DHGMFPJDFNG => IONGNCKDGBP;

	public uint KHKFAGIGPKP => OMABFIDECGE;

	public uint HMIHKGOPOGK => CJFKKFMEJGO;

	public uint HFCJAOMALJA => FMEDOOBLOFB;

	public bool JGLKDGCIIFO => NJPHIOHJBJJ;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (EEKPIJAHOFK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(EEKPIJAHOFK);
		}
		if (BMPKMJAHGJB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(BMPKMJAHGJB);
		}
		if (IONGNCKDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(IONGNCKDGBP);
		}
		if (OMABFIDECGE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(OMABFIDECGE);
		}
		if (CJFKKFMEJGO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(CJFKKFMEJGO);
		}
		if (FMEDOOBLOFB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(FMEDOOBLOFB);
		}
		if (NJPHIOHJBJJ)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteBool(NJPHIOHJBJJ);
		}
	}

	public override long GetID()
	{
		return EEKPIJAHOFK;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (EEKPIJAHOFK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EEKPIJAHOFK);
		}
		if (BMPKMJAHGJB.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BMPKMJAHGJB);
		}
		if (IONGNCKDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IONGNCKDGBP);
		}
		if (OMABFIDECGE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMABFIDECGE);
		}
		if (CJFKKFMEJGO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CJFKKFMEJGO);
		}
		if (FMEDOOBLOFB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FMEDOOBLOFB);
		}
		if (NJPHIOHJBJJ)
		{
			num += 2;
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
				EEKPIJAHOFK = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				BMPKMJAHGJB = NJLELAOLJLP.ReadString();
				break;
			case 24u:
				IONGNCKDGBP = NJLELAOLJLP.ReadInt32();
				break;
			case 32u:
				OMABFIDECGE = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				CJFKKFMEJGO = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				FMEDOOBLOFB = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				NJPHIOHJBJJ = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DDCNCOONGFM);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DDCNCOONGFM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.EEKPIJAHOFK != 0)
			{
				EEKPIJAHOFK = FAGMGGJEEDO.EEKPIJAHOFK;
			}
			if (FAGMGGJEEDO.BMPKMJAHGJB.Length != 0)
			{
				BMPKMJAHGJB = FAGMGGJEEDO.BMPKMJAHGJB;
			}
			if (FAGMGGJEEDO.IONGNCKDGBP != 0)
			{
				IONGNCKDGBP = FAGMGGJEEDO.IONGNCKDGBP;
			}
			if (FAGMGGJEEDO.OMABFIDECGE != 0)
			{
				OMABFIDECGE = FAGMGGJEEDO.OMABFIDECGE;
			}
			if (FAGMGGJEEDO.CJFKKFMEJGO != 0)
			{
				CJFKKFMEJGO = FAGMGGJEEDO.CJFKKFMEJGO;
			}
			if (FAGMGGJEEDO.FMEDOOBLOFB != 0)
			{
				FMEDOOBLOFB = FAGMGGJEEDO.FMEDOOBLOFB;
			}
			if (FAGMGGJEEDO.NJPHIOHJBJJ)
			{
				NJPHIOHJBJJ = FAGMGGJEEDO.NJPHIOHJBJJ;
			}
		}
	}

	[DebuggerNonUserCode]
	public DDCNCOONGFM(DDCNCOONGFM FAGMGGJEEDO)
		: this()
	{
		BCMPLBCHPBF = FAGMGGJEEDO.BCMPLBCHPBF;
		JIOBJNKOKNA = FAGMGGJEEDO.JIOBJNKOKNA;
		BAAIJAJGJBA = FAGMGGJEEDO.BAAIJAJGJBA;
		DMIAACJIJEI = FAGMGGJEEDO.DMIAACJIJEI;
		INKHHNBLIJJ = FAGMGGJEEDO.INKHHNBLIJJ;
		CDLFCJGHCCF = FAGMGGJEEDO.CDLFCJGHCCF;
		KFJGJLMFAFP = FAGMGGJEEDO.KFJGJLMFAFP;
	}

	[DebuggerNonUserCode]
	public DDCNCOONGFM Clone()
	{
		return new DDCNCOONGFM(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (EEKPIJAHOFK != 0)
		{
			num ^= EEKPIJAHOFK.GetHashCode();
		}
		if (BMPKMJAHGJB.Length != 0)
		{
			num ^= BMPKMJAHGJB.GetHashCode();
		}
		if (IONGNCKDGBP != 0)
		{
			num ^= IONGNCKDGBP.GetHashCode();
		}
		if (OMABFIDECGE != 0)
		{
			num ^= OMABFIDECGE.GetHashCode();
		}
		if (CJFKKFMEJGO != 0)
		{
			num ^= CJFKKFMEJGO.GetHashCode();
		}
		if (FMEDOOBLOFB != 0)
		{
			num ^= FMEDOOBLOFB.GetHashCode();
		}
		if (NJPHIOHJBJJ)
		{
			num ^= NJPHIOHJBJJ.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public DDCNCOONGFM()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(DDCNCOONGFM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (EEKPIJAHOFK != FAGMGGJEEDO.EEKPIJAHOFK)
		{
			return false;
		}
		if (BMPKMJAHGJB != FAGMGGJEEDO.BMPKMJAHGJB)
		{
			return false;
		}
		if (IONGNCKDGBP != FAGMGGJEEDO.IONGNCKDGBP)
		{
			return false;
		}
		if (OMABFIDECGE != FAGMGGJEEDO.OMABFIDECGE)
		{
			return false;
		}
		if (CJFKKFMEJGO != FAGMGGJEEDO.CJFKKFMEJGO)
		{
			return false;
		}
		if (FMEDOOBLOFB != FAGMGGJEEDO.FMEDOOBLOFB)
		{
			return false;
		}
		if (NJPHIOHJBJJ != FAGMGGJEEDO.NJPHIOHJBJJ)
		{
			return false;
		}
		return true;
	}
}
