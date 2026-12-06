using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class MJMMGICIOHO : FNJFJGIKAEC, IMessage<MJMMGICIOHO>, IMessage, IEquatable<MJMMGICIOHO>, IDeepCloneable<MJMMGICIOHO>
{
	private static readonly MessageParser<MJMMGICIOHO> MMNJJHHIGGP = new MessageParser<MJMMGICIOHO>(() => new MJMMGICIOHO());

	public const int BNKKNAFEJLO = 1;

	private uint ICFBKCJAPOK;

	public const int MINENHPEAEA = 2;

	private uint CBJCEKMGAIJ;

	public const int LJOJCCCKHDB = 3;

	private JPKBLHJDOAI COPMKJPEAEH;

	public const int ALLFMMKEGPC = 4;

	private uint OLGJPOIBPMM;

	public const int IAPCBKHGMBB = 5;

	private uint IFOJIMDNEAD;

	public const int FGHBIEJGPAL = 6;

	private uint PNAEENDMOFE;

	public const int LPDMKABEHLJ = 7;

	private uint PPEKMLDDNND;

	public const int ILGNCEKLDCI = 8;

	private uint JNLKMFNAODC;

	public const int DCNILFMJKJN = 9;

	private JPKBLHJDOAI LBMHDAOMMEB;

	public const int EJOHHBAHCEJ = 10;

	private uint DPENDGLNNDG;

	[DebuggerNonUserCode]
	public static MessageParser<MJMMGICIOHO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => FitnessgameLevelReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint KJCIKGFCDEP
	{
		get
		{
			return ICFBKCJAPOK;
		}
		set
		{
			ICFBKCJAPOK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HADLJHNHFNC
	{
		get
		{
			return CBJCEKMGAIJ;
		}
		set
		{
			CBJCEKMGAIJ = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI MOMHFEJGMIF
	{
		get
		{
			return COPMKJPEAEH;
		}
		set
		{
			COPMKJPEAEH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint INGKKACELNO
	{
		get
		{
			return OLGJPOIBPMM;
		}
		set
		{
			OLGJPOIBPMM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CHGBBMFBFFN
	{
		get
		{
			return IFOJIMDNEAD;
		}
		set
		{
			IFOJIMDNEAD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NGKDJOAJPGD
	{
		get
		{
			return PNAEENDMOFE;
		}
		set
		{
			PNAEENDMOFE = value;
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
	public uint LCGJGHODNLB
	{
		get
		{
			return JNLKMFNAODC;
		}
		set
		{
			JNLKMFNAODC = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI CBKAMNBKFLA
	{
		get
		{
			return LBMHDAOMMEB;
		}
		set
		{
			LBMHDAOMMEB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OENEJHIJDPC
	{
		get
		{
			return DPENDGLNNDG;
		}
		set
		{
			DPENDGLNNDG = value;
		}
	}

	public uint CGBPBKEOHLI => KJCIKGFCDEP;

	public uint FCOKPLKDGLF => HADLJHNHFNC;

	public JPKBLHJDOAI KFJCBOOLFIP => MOMHFEJGMIF;

	public uint PJGLDKEOBNI => INGKKACELNO;

	public uint IFAGECONKEA => CHGBBMFBFFN;

	public uint FCMKJABEDAA => NGKDJOAJPGD;

	public uint KOPEKKOAHAD => OMPKIALFHKL;

	public uint NFNNCOGKONI => LCGJGHODNLB;

	public JPKBLHJDOAI JNKJGPLPKNN => CBKAMNBKFLA;

	public uint EHPGDGCOFFM => OENEJHIJDPC;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MJMMGICIOHO);
	}

	[DebuggerNonUserCode]
	public MJMMGICIOHO()
	{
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
				KJCIKGFCDEP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				HADLJHNHFNC = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				if (COPMKJPEAEH == null)
				{
					COPMKJPEAEH = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(COPMKJPEAEH);
				break;
			case 32u:
				INGKKACELNO = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				CHGBBMFBFFN = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				NGKDJOAJPGD = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				OMPKIALFHKL = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				LCGJGHODNLB = NJLELAOLJLP.ReadUInt32();
				break;
			case 74u:
				if (LBMHDAOMMEB == null)
				{
					LBMHDAOMMEB = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(LBMHDAOMMEB);
				break;
			case 80u:
				OENEJHIJDPC = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MJMMGICIOHO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.KJCIKGFCDEP != 0)
		{
			KJCIKGFCDEP = FAGMGGJEEDO.KJCIKGFCDEP;
		}
		if (FAGMGGJEEDO.HADLJHNHFNC != 0)
		{
			HADLJHNHFNC = FAGMGGJEEDO.HADLJHNHFNC;
		}
		if (FAGMGGJEEDO.COPMKJPEAEH != null)
		{
			if (COPMKJPEAEH == null)
			{
				COPMKJPEAEH = new JPKBLHJDOAI();
			}
			MOMHFEJGMIF.MergeFrom(FAGMGGJEEDO.MOMHFEJGMIF);
		}
		if (FAGMGGJEEDO.INGKKACELNO != 0)
		{
			INGKKACELNO = FAGMGGJEEDO.INGKKACELNO;
		}
		if (FAGMGGJEEDO.CHGBBMFBFFN != 0)
		{
			CHGBBMFBFFN = FAGMGGJEEDO.CHGBBMFBFFN;
		}
		if (FAGMGGJEEDO.NGKDJOAJPGD != 0)
		{
			NGKDJOAJPGD = FAGMGGJEEDO.NGKDJOAJPGD;
		}
		if (FAGMGGJEEDO.OMPKIALFHKL != 0)
		{
			OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
		}
		if (FAGMGGJEEDO.LCGJGHODNLB != 0)
		{
			LCGJGHODNLB = FAGMGGJEEDO.LCGJGHODNLB;
		}
		if (FAGMGGJEEDO.LBMHDAOMMEB != null)
		{
			if (LBMHDAOMMEB == null)
			{
				LBMHDAOMMEB = new JPKBLHJDOAI();
			}
			CBKAMNBKFLA.MergeFrom(FAGMGGJEEDO.CBKAMNBKFLA);
		}
		if (FAGMGGJEEDO.OENEJHIJDPC != 0)
		{
			OENEJHIJDPC = FAGMGGJEEDO.OENEJHIJDPC;
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (KJCIKGFCDEP != 0)
		{
			num ^= KJCIKGFCDEP.GetHashCode();
		}
		if (HADLJHNHFNC != 0)
		{
			num ^= HADLJHNHFNC.GetHashCode();
		}
		if (COPMKJPEAEH != null)
		{
			num ^= MOMHFEJGMIF.GetHashCode();
		}
		if (INGKKACELNO != 0)
		{
			num ^= INGKKACELNO.GetHashCode();
		}
		if (CHGBBMFBFFN != 0)
		{
			num ^= CHGBBMFBFFN.GetHashCode();
		}
		if (NGKDJOAJPGD != 0)
		{
			num ^= NGKDJOAJPGD.GetHashCode();
		}
		if (OMPKIALFHKL != 0)
		{
			num ^= OMPKIALFHKL.GetHashCode();
		}
		if (LCGJGHODNLB != 0)
		{
			num ^= LCGJGHODNLB.GetHashCode();
		}
		if (LBMHDAOMMEB != null)
		{
			num ^= CBKAMNBKFLA.GetHashCode();
		}
		if (OENEJHIJDPC != 0)
		{
			num ^= OENEJHIJDPC.GetHashCode();
		}
		return num;
	}

	public override long GetID()
	{
		return KJCIKGFCDEP;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(MJMMGICIOHO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (KJCIKGFCDEP != FAGMGGJEEDO.KJCIKGFCDEP)
		{
			return false;
		}
		if (HADLJHNHFNC != FAGMGGJEEDO.HADLJHNHFNC)
		{
			return false;
		}
		if (!object.Equals(MOMHFEJGMIF, FAGMGGJEEDO.MOMHFEJGMIF))
		{
			return false;
		}
		if (INGKKACELNO != FAGMGGJEEDO.INGKKACELNO)
		{
			return false;
		}
		if (CHGBBMFBFFN != FAGMGGJEEDO.CHGBBMFBFFN)
		{
			return false;
		}
		if (NGKDJOAJPGD != FAGMGGJEEDO.NGKDJOAJPGD)
		{
			return false;
		}
		if (OMPKIALFHKL != FAGMGGJEEDO.OMPKIALFHKL)
		{
			return false;
		}
		if (LCGJGHODNLB != FAGMGGJEEDO.LCGJGHODNLB)
		{
			return false;
		}
		if (!object.Equals(CBKAMNBKFLA, FAGMGGJEEDO.CBKAMNBKFLA))
		{
			return false;
		}
		if (OENEJHIJDPC != FAGMGGJEEDO.OENEJHIJDPC)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public MJMMGICIOHO Clone()
	{
		return new MJMMGICIOHO(this);
	}

	[DebuggerNonUserCode]
	public MJMMGICIOHO(MJMMGICIOHO FAGMGGJEEDO)
		: this()
	{
		ICFBKCJAPOK = FAGMGGJEEDO.ICFBKCJAPOK;
		CBJCEKMGAIJ = FAGMGGJEEDO.CBJCEKMGAIJ;
		MOMHFEJGMIF = ((FAGMGGJEEDO.COPMKJPEAEH != null) ? FAGMGGJEEDO.MOMHFEJGMIF.Clone() : null);
		OLGJPOIBPMM = FAGMGGJEEDO.OLGJPOIBPMM;
		IFOJIMDNEAD = FAGMGGJEEDO.IFOJIMDNEAD;
		PNAEENDMOFE = FAGMGGJEEDO.PNAEENDMOFE;
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		JNLKMFNAODC = FAGMGGJEEDO.JNLKMFNAODC;
		CBKAMNBKFLA = ((FAGMGGJEEDO.LBMHDAOMMEB != null) ? FAGMGGJEEDO.CBKAMNBKFLA.Clone() : null);
		DPENDGLNNDG = FAGMGGJEEDO.DPENDGLNNDG;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (KJCIKGFCDEP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KJCIKGFCDEP);
		}
		if (HADLJHNHFNC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HADLJHNHFNC);
		}
		if (COPMKJPEAEH != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOMHFEJGMIF);
		}
		if (INGKKACELNO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(INGKKACELNO);
		}
		if (CHGBBMFBFFN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CHGBBMFBFFN);
		}
		if (NGKDJOAJPGD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NGKDJOAJPGD);
		}
		if (OMPKIALFHKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMPKIALFHKL);
		}
		if (LCGJGHODNLB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LCGJGHODNLB);
		}
		if (LBMHDAOMMEB != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CBKAMNBKFLA);
		}
		if (OENEJHIJDPC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OENEJHIJDPC);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (KJCIKGFCDEP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(KJCIKGFCDEP);
		}
		if (HADLJHNHFNC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(HADLJHNHFNC);
		}
		if (COPMKJPEAEH != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(MOMHFEJGMIF);
		}
		if (INGKKACELNO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(INGKKACELNO);
		}
		if (CHGBBMFBFFN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(CHGBBMFBFFN);
		}
		if (NGKDJOAJPGD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(NGKDJOAJPGD);
		}
		if (OMPKIALFHKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(OMPKIALFHKL);
		}
		if (LCGJGHODNLB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(LCGJGHODNLB);
		}
		if (LBMHDAOMMEB != null)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteMessage(CBKAMNBKFLA);
		}
		if (OENEJHIJDPC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(OENEJHIJDPC);
		}
	}
}
