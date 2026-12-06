using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class EJACPDCIOIE : FNJFJGIKAEC, IMessage<EJACPDCIOIE>, IMessage, IEquatable<EJACPDCIOIE>, IDeepCloneable<EJACPDCIOIE>
{
	private static readonly MessageParser<EJACPDCIOIE> MMNJJHHIGGP = new MessageParser<EJACPDCIOIE>(() => new EJACPDCIOIE());

	public const int PAIMCPPOHAI = 1;

	private uint BCMPLBCHPBF;

	public const int DPFHIFBOMON = 2;

	private uint MPDGFGNCCCF;

	public const int DLGLBLBPFNP = 3;

	private int HLOHLCDGMDN;

	public const int NCINFPFKICI = 4;

	private string JIOBJNKOKNA = "";

	public const int FAKMHJIJPKI = 5;

	private int BAAIJAJGJBA;

	public const int CKDBEPGPGPG = 6;

	private uint DMIAACJIJEI;

	public const int GFGKFMPPBKP = 7;

	private uint INKHHNBLIJJ;

	public const int ODGFAJJACFC = 8;

	private uint CDLFCJGHCCF;

	public const int DGCFEKDPCGF = 9;

	private bool KFJGJLMFAFP;

	public const int GGKFBHKANLA = 10;

	private int ANIGEPFCIAD;

	[DebuggerNonUserCode]
	public static MessageParser<EJACPDCIOIE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsEnemyDepotV1Reflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint NDOJOCLFNJM
	{
		get
		{
			return MPDGFGNCCCF;
		}
		set
		{
			MPDGFGNCCCF = value;
		}
	}

	[DebuggerNonUserCode]
	public int MMDABBJGEAC
	{
		get
		{
			return HLOHLCDGMDN;
		}
		set
		{
			HLOHLCDGMDN = value;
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

	[DebuggerNonUserCode]
	public int CBLHHMLLKCE
	{
		get
		{
			return ANIGEPFCIAD;
		}
		set
		{
			ANIGEPFCIAD = value;
		}
	}

	public uint FJLPDJOIEAI => EEKPIJAHOFK;

	public uint ALHBKKJKIEO => NDOJOCLFNJM;

	public int CNIAKPFKFJF => MMDABBJGEAC;

	public string OPADFCOKLIM => BMPKMJAHGJB;

	public int DHGMFPJDFNG => IONGNCKDGBP;

	public uint KHKFAGIGPKP => OMABFIDECGE;

	public uint HMIHKGOPOGK => CJFKKFMEJGO;

	public uint HFCJAOMALJA => FMEDOOBLOFB;

	public bool JGLKDGCIIFO => NJPHIOHJBJJ;

	public int JJDBINEHHEK => CBLHHMLLKCE;

	[DebuggerNonUserCode]
	public EJACPDCIOIE Clone()
	{
		return new EJACPDCIOIE(this);
	}

	[DebuggerNonUserCode]
	public EJACPDCIOIE()
	{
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
			case 16u:
				NDOJOCLFNJM = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				MMDABBJGEAC = NJLELAOLJLP.ReadInt32();
				break;
			case 34u:
				BMPKMJAHGJB = NJLELAOLJLP.ReadString();
				break;
			case 40u:
				IONGNCKDGBP = NJLELAOLJLP.ReadInt32();
				break;
			case 48u:
				OMABFIDECGE = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				CJFKKFMEJGO = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				FMEDOOBLOFB = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				NJPHIOHJBJJ = NJLELAOLJLP.ReadBool();
				break;
			case 80u:
				CBLHHMLLKCE = NJLELAOLJLP.ReadInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (EEKPIJAHOFK != 0)
		{
			num ^= EEKPIJAHOFK.GetHashCode();
		}
		if (NDOJOCLFNJM != 0)
		{
			num ^= NDOJOCLFNJM.GetHashCode();
		}
		if (MMDABBJGEAC != 0)
		{
			num ^= MMDABBJGEAC.GetHashCode();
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
		if (CBLHHMLLKCE != 0)
		{
			num ^= CBLHHMLLKCE.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(EJACPDCIOIE FAGMGGJEEDO)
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
		if (NDOJOCLFNJM != FAGMGGJEEDO.NDOJOCLFNJM)
		{
			return false;
		}
		if (MMDABBJGEAC != FAGMGGJEEDO.MMDABBJGEAC)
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
		if (CBLHHMLLKCE != FAGMGGJEEDO.CBLHHMLLKCE)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (EEKPIJAHOFK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(EEKPIJAHOFK);
		}
		if (NDOJOCLFNJM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NDOJOCLFNJM);
		}
		if (MMDABBJGEAC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(MMDABBJGEAC);
		}
		if (BMPKMJAHGJB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(BMPKMJAHGJB);
		}
		if (IONGNCKDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteInt32(IONGNCKDGBP);
		}
		if (OMABFIDECGE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(OMABFIDECGE);
		}
		if (CJFKKFMEJGO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(CJFKKFMEJGO);
		}
		if (FMEDOOBLOFB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(FMEDOOBLOFB);
		}
		if (NJPHIOHJBJJ)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteBool(NJPHIOHJBJJ);
		}
		if (CBLHHMLLKCE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteInt32(CBLHHMLLKCE);
		}
	}

	[DebuggerNonUserCode]
	public EJACPDCIOIE(EJACPDCIOIE FAGMGGJEEDO)
		: this()
	{
		BCMPLBCHPBF = FAGMGGJEEDO.BCMPLBCHPBF;
		MPDGFGNCCCF = FAGMGGJEEDO.MPDGFGNCCCF;
		HLOHLCDGMDN = FAGMGGJEEDO.HLOHLCDGMDN;
		JIOBJNKOKNA = FAGMGGJEEDO.JIOBJNKOKNA;
		BAAIJAJGJBA = FAGMGGJEEDO.BAAIJAJGJBA;
		DMIAACJIJEI = FAGMGGJEEDO.DMIAACJIJEI;
		INKHHNBLIJJ = FAGMGGJEEDO.INKHHNBLIJJ;
		CDLFCJGHCCF = FAGMGGJEEDO.CDLFCJGHCCF;
		KFJGJLMFAFP = FAGMGGJEEDO.KFJGJLMFAFP;
		ANIGEPFCIAD = FAGMGGJEEDO.ANIGEPFCIAD;
	}

	public override long GetID()
	{
		return EEKPIJAHOFK;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EJACPDCIOIE);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EJACPDCIOIE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.EEKPIJAHOFK != 0)
			{
				EEKPIJAHOFK = FAGMGGJEEDO.EEKPIJAHOFK;
			}
			if (FAGMGGJEEDO.NDOJOCLFNJM != 0)
			{
				NDOJOCLFNJM = FAGMGGJEEDO.NDOJOCLFNJM;
			}
			if (FAGMGGJEEDO.MMDABBJGEAC != 0)
			{
				MMDABBJGEAC = FAGMGGJEEDO.MMDABBJGEAC;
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
			if (FAGMGGJEEDO.CBLHHMLLKCE != 0)
			{
				CBLHHMLLKCE = FAGMGGJEEDO.CBLHHMLLKCE;
			}
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (EEKPIJAHOFK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EEKPIJAHOFK);
		}
		if (NDOJOCLFNJM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NDOJOCLFNJM);
		}
		if (MMDABBJGEAC != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MMDABBJGEAC);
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
		if (CBLHHMLLKCE != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CBLHHMLLKCE);
		}
		return num;
	}
}
