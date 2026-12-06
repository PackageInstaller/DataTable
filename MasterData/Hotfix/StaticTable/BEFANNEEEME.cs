using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class BEFANNEEEME : FNJFJGIKAEC, IMessage<BEFANNEEEME>, IMessage, IEquatable<BEFANNEEEME>, IDeepCloneable<BEFANNEEEME>
{
	private static readonly MessageParser<BEFANNEEEME> MMNJJHHIGGP = new MessageParser<BEFANNEEEME>(() => new BEFANNEEEME());

	public const int JCNHNCNDDBK = 1;

	private uint HIFDLOJEAGJ;

	public const int CEDFCIFDKNH = 2;

	private string HNODNBILEPF = "";

	public const int MEHMJNHCBCC = 3;

	private string ADJDCAIIPIL = "";

	public const int CMLKCIDCFED = 4;

	private string HEJJBMAADHB = "";

	public const int APPHLCBDMGK = 5;

	private string OMFCPGGJPBA = "";

	public const int JIONFJPKNPI = 6;

	private string MCCABCLKAKK = "";

	[DebuggerNonUserCode]
	public static MessageParser<BEFANNEEEME> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MultiWaveEnemyReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint OIMHNFMLBBF
	{
		get
		{
			return HIFDLOJEAGJ;
		}
		set
		{
			HIFDLOJEAGJ = value;
		}
	}

	[DebuggerNonUserCode]
	public string LIBLKGEACBI
	{
		get
		{
			return HNODNBILEPF;
		}
		set
		{
			HNODNBILEPF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string PDAHCKKIMPH
	{
		get
		{
			return ADJDCAIIPIL;
		}
		set
		{
			ADJDCAIIPIL = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string FIBJDIIFCDH
	{
		get
		{
			return HEJJBMAADHB;
		}
		set
		{
			HEJJBMAADHB = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string BIGLOPMBNPP
	{
		get
		{
			return OMFCPGGJPBA;
		}
		set
		{
			OMFCPGGJPBA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string AHNMJODMOAM
	{
		get
		{
			return MCCABCLKAKK;
		}
		set
		{
			MCCABCLKAKK = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint MGBAPBJJLJG => OIMHNFMLBBF;

	public string CEOICIIJGNG => LIBLKGEACBI;

	public string FGJPLGAPHDM => PDAHCKKIMPH;

	public string ANFBEELJJLL => FIBJDIIFCDH;

	public string JIDIPGMLNNM => BIGLOPMBNPP;

	public string LBAMLKGMGGD => AHNMJODMOAM;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BEFANNEEEME);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (OIMHNFMLBBF != 0)
		{
			num ^= OIMHNFMLBBF.GetHashCode();
		}
		if (LIBLKGEACBI.Length != 0)
		{
			num ^= LIBLKGEACBI.GetHashCode();
		}
		if (PDAHCKKIMPH.Length != 0)
		{
			num ^= PDAHCKKIMPH.GetHashCode();
		}
		if (FIBJDIIFCDH.Length != 0)
		{
			num ^= FIBJDIIFCDH.GetHashCode();
		}
		if (BIGLOPMBNPP.Length != 0)
		{
			num ^= BIGLOPMBNPP.GetHashCode();
		}
		if (AHNMJODMOAM.Length != 0)
		{
			num ^= AHNMJODMOAM.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BEFANNEEEME FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.OIMHNFMLBBF != 0)
			{
				OIMHNFMLBBF = FAGMGGJEEDO.OIMHNFMLBBF;
			}
			if (FAGMGGJEEDO.LIBLKGEACBI.Length != 0)
			{
				LIBLKGEACBI = FAGMGGJEEDO.LIBLKGEACBI;
			}
			if (FAGMGGJEEDO.PDAHCKKIMPH.Length != 0)
			{
				PDAHCKKIMPH = FAGMGGJEEDO.PDAHCKKIMPH;
			}
			if (FAGMGGJEEDO.FIBJDIIFCDH.Length != 0)
			{
				FIBJDIIFCDH = FAGMGGJEEDO.FIBJDIIFCDH;
			}
			if (FAGMGGJEEDO.BIGLOPMBNPP.Length != 0)
			{
				BIGLOPMBNPP = FAGMGGJEEDO.BIGLOPMBNPP;
			}
			if (FAGMGGJEEDO.AHNMJODMOAM.Length != 0)
			{
				AHNMJODMOAM = FAGMGGJEEDO.AHNMJODMOAM;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(BEFANNEEEME FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OIMHNFMLBBF != FAGMGGJEEDO.OIMHNFMLBBF)
		{
			return false;
		}
		if (LIBLKGEACBI != FAGMGGJEEDO.LIBLKGEACBI)
		{
			return false;
		}
		if (PDAHCKKIMPH != FAGMGGJEEDO.PDAHCKKIMPH)
		{
			return false;
		}
		if (FIBJDIIFCDH != FAGMGGJEEDO.FIBJDIIFCDH)
		{
			return false;
		}
		if (BIGLOPMBNPP != FAGMGGJEEDO.BIGLOPMBNPP)
		{
			return false;
		}
		if (AHNMJODMOAM != FAGMGGJEEDO.AHNMJODMOAM)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public BEFANNEEEME(BEFANNEEEME FAGMGGJEEDO)
		: this()
	{
		HIFDLOJEAGJ = FAGMGGJEEDO.HIFDLOJEAGJ;
		HNODNBILEPF = FAGMGGJEEDO.HNODNBILEPF;
		ADJDCAIIPIL = FAGMGGJEEDO.ADJDCAIIPIL;
		HEJJBMAADHB = FAGMGGJEEDO.HEJJBMAADHB;
		OMFCPGGJPBA = FAGMGGJEEDO.OMFCPGGJPBA;
		MCCABCLKAKK = FAGMGGJEEDO.MCCABCLKAKK;
	}

	public override long GetID()
	{
		return OIMHNFMLBBF;
	}

	[DebuggerNonUserCode]
	public BEFANNEEEME()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (OIMHNFMLBBF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OIMHNFMLBBF);
		}
		if (LIBLKGEACBI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(LIBLKGEACBI);
		}
		if (PDAHCKKIMPH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(PDAHCKKIMPH);
		}
		if (FIBJDIIFCDH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(FIBJDIIFCDH);
		}
		if (BIGLOPMBNPP.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(BIGLOPMBNPP);
		}
		if (AHNMJODMOAM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(AHNMJODMOAM);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public BEFANNEEEME Clone()
	{
		return new BEFANNEEEME(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (OIMHNFMLBBF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OIMHNFMLBBF);
		}
		if (LIBLKGEACBI.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LIBLKGEACBI);
		}
		if (PDAHCKKIMPH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PDAHCKKIMPH);
		}
		if (FIBJDIIFCDH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FIBJDIIFCDH);
		}
		if (BIGLOPMBNPP.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BIGLOPMBNPP);
		}
		if (AHNMJODMOAM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AHNMJODMOAM);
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
				OIMHNFMLBBF = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				LIBLKGEACBI = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				PDAHCKKIMPH = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				FIBJDIIFCDH = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				BIGLOPMBNPP = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				AHNMJODMOAM = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}
}
