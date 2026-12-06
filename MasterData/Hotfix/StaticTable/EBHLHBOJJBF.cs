using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class EBHLHBOJJBF : FNJFJGIKAEC, IMessage<EBHLHBOJJBF>, IMessage, IEquatable<EBHLHBOJJBF>, IDeepCloneable<EBHLHBOJJBF>
{
	private static readonly MessageParser<EBHLHBOJJBF> MMNJJHHIGGP = new MessageParser<EBHLHBOJJBF>(() => new EBHLHBOJJBF());

	public const int KFDMBOGKPAG = 1;

	private uint FLBKMPHKMMK;

	public const int MKCBGJIIGOI = 2;

	private uint CLPCHHENAMK;

	public const int GGKFBHKANLA = 3;

	private uint ANIGEPFCIAD;

	public const int OLKBFIGCHCP = 4;

	private string CCODHGKAEHK = "";

	public const int FMPIBHLABBL = 5;

	private string CPEFDPAHJKL = "";

	public const int GFFABINJJOO = 6;

	private uint PLBFDACJKHP;

	public const int LGJGEALGIBK = 7;

	private uint JCGGNJMJEHE;

	public const int BAMAAHBJNNO = 8;

	private uint HAJDBPAFANG;

	public const int BBPMPKLFOPN = 9;

	private uint OCLOJBDMIIN;

	public const int OGABDJGGHPO = 10;

	private JHCFGJPMEPJ DCGNBMJNAKL;

	[DebuggerNonUserCode]
	public static MessageParser<EBHLHBOJJBF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => KittyCafeGradeReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint OCIDOHDCKOC
	{
		get
		{
			return FLBKMPHKMMK;
		}
		set
		{
			FLBKMPHKMMK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JHNKHJBCFJM
	{
		get
		{
			return CLPCHHENAMK;
		}
		set
		{
			CLPCHHENAMK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CBLHHMLLKCE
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

	[DebuggerNonUserCode]
	public string DJABACCPEIB
	{
		get
		{
			return CCODHGKAEHK;
		}
		set
		{
			CCODHGKAEHK = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string MLGDDLNOKAI
	{
		get
		{
			return CPEFDPAHJKL;
		}
		set
		{
			CPEFDPAHJKL = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint DIEHIJGCDJD
	{
		get
		{
			return PLBFDACJKHP;
		}
		set
		{
			PLBFDACJKHP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OOPCDMFNNIE
	{
		get
		{
			return JCGGNJMJEHE;
		}
		set
		{
			JCGGNJMJEHE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OHLALNDFBKG
	{
		get
		{
			return HAJDBPAFANG;
		}
		set
		{
			HAJDBPAFANG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FFDJFHBGADI
	{
		get
		{
			return OCLOJBDMIIN;
		}
		set
		{
			OCLOJBDMIIN = value;
		}
	}

	[DebuggerNonUserCode]
	public JHCFGJPMEPJ DABNOEPPGIB
	{
		get
		{
			return DCGNBMJNAKL;
		}
		set
		{
			DCGNBMJNAKL = value;
		}
	}

	public uint HBAJGBJBAAD => OCIDOHDCKOC;

	public uint KIAHDDCCKFI => JHNKHJBCFJM;

	public uint JJDBINEHHEK => CBLHHMLLKCE;

	public string LBAHFFPMGPP => DJABACCPEIB;

	public string HEKAPLDLAML => MLGDDLNOKAI;

	public uint LNOPKIOKCKE => DIEHIJGCDJD;

	public uint CFPDINLKEEA => OOPCDMFNNIE;

	public uint PPBJEJDMBGE => OHLALNDFBKG;

	public uint GLFDHAJJJHK => FFDJFHBGADI;

	public JHCFGJPMEPJ OHDGDCALNGB => DABNOEPPGIB;

	public override long GetID()
	{
		return OCIDOHDCKOC;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (OCIDOHDCKOC != 0)
		{
			num ^= OCIDOHDCKOC.GetHashCode();
		}
		if (JHNKHJBCFJM != 0)
		{
			num ^= JHNKHJBCFJM.GetHashCode();
		}
		if (CBLHHMLLKCE != 0)
		{
			num ^= CBLHHMLLKCE.GetHashCode();
		}
		if (DJABACCPEIB.Length != 0)
		{
			num ^= DJABACCPEIB.GetHashCode();
		}
		if (MLGDDLNOKAI.Length != 0)
		{
			num ^= MLGDDLNOKAI.GetHashCode();
		}
		if (DIEHIJGCDJD != 0)
		{
			num ^= DIEHIJGCDJD.GetHashCode();
		}
		if (OOPCDMFNNIE != 0)
		{
			num ^= OOPCDMFNNIE.GetHashCode();
		}
		if (OHLALNDFBKG != 0)
		{
			num ^= OHLALNDFBKG.GetHashCode();
		}
		if (FFDJFHBGADI != 0)
		{
			num ^= FFDJFHBGADI.GetHashCode();
		}
		if (DCGNBMJNAKL != null)
		{
			num ^= DABNOEPPGIB.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (OCIDOHDCKOC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OCIDOHDCKOC);
		}
		if (JHNKHJBCFJM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JHNKHJBCFJM);
		}
		if (CBLHHMLLKCE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CBLHHMLLKCE);
		}
		if (DJABACCPEIB.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DJABACCPEIB);
		}
		if (MLGDDLNOKAI.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MLGDDLNOKAI);
		}
		if (DIEHIJGCDJD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DIEHIJGCDJD);
		}
		if (OOPCDMFNNIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OOPCDMFNNIE);
		}
		if (OHLALNDFBKG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OHLALNDFBKG);
		}
		if (FFDJFHBGADI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FFDJFHBGADI);
		}
		if (DCGNBMJNAKL != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DABNOEPPGIB);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EBHLHBOJJBF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.OCIDOHDCKOC != 0)
		{
			OCIDOHDCKOC = FAGMGGJEEDO.OCIDOHDCKOC;
		}
		if (FAGMGGJEEDO.JHNKHJBCFJM != 0)
		{
			JHNKHJBCFJM = FAGMGGJEEDO.JHNKHJBCFJM;
		}
		if (FAGMGGJEEDO.CBLHHMLLKCE != 0)
		{
			CBLHHMLLKCE = FAGMGGJEEDO.CBLHHMLLKCE;
		}
		if (FAGMGGJEEDO.DJABACCPEIB.Length != 0)
		{
			DJABACCPEIB = FAGMGGJEEDO.DJABACCPEIB;
		}
		if (FAGMGGJEEDO.MLGDDLNOKAI.Length != 0)
		{
			MLGDDLNOKAI = FAGMGGJEEDO.MLGDDLNOKAI;
		}
		if (FAGMGGJEEDO.DIEHIJGCDJD != 0)
		{
			DIEHIJGCDJD = FAGMGGJEEDO.DIEHIJGCDJD;
		}
		if (FAGMGGJEEDO.OOPCDMFNNIE != 0)
		{
			OOPCDMFNNIE = FAGMGGJEEDO.OOPCDMFNNIE;
		}
		if (FAGMGGJEEDO.OHLALNDFBKG != 0)
		{
			OHLALNDFBKG = FAGMGGJEEDO.OHLALNDFBKG;
		}
		if (FAGMGGJEEDO.FFDJFHBGADI != 0)
		{
			FFDJFHBGADI = FAGMGGJEEDO.FFDJFHBGADI;
		}
		if (FAGMGGJEEDO.DCGNBMJNAKL != null)
		{
			if (DCGNBMJNAKL == null)
			{
				DCGNBMJNAKL = new JHCFGJPMEPJ();
			}
			DABNOEPPGIB.MergeFrom(FAGMGGJEEDO.DABNOEPPGIB);
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (OCIDOHDCKOC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OCIDOHDCKOC);
		}
		if (JHNKHJBCFJM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(JHNKHJBCFJM);
		}
		if (CBLHHMLLKCE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(CBLHHMLLKCE);
		}
		if (DJABACCPEIB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(DJABACCPEIB);
		}
		if (MLGDDLNOKAI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(MLGDDLNOKAI);
		}
		if (DIEHIJGCDJD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(DIEHIJGCDJD);
		}
		if (OOPCDMFNNIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(OOPCDMFNNIE);
		}
		if (OHLALNDFBKG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(OHLALNDFBKG);
		}
		if (FFDJFHBGADI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(FFDJFHBGADI);
		}
		if (DCGNBMJNAKL != null)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteMessage(DABNOEPPGIB);
		}
	}

	[DebuggerNonUserCode]
	public EBHLHBOJJBF Clone()
	{
		return new EBHLHBOJJBF(this);
	}

	[DebuggerNonUserCode]
	public EBHLHBOJJBF()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EBHLHBOJJBF);
	}

	[DebuggerNonUserCode]
	public bool Equals(EBHLHBOJJBF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OCIDOHDCKOC != FAGMGGJEEDO.OCIDOHDCKOC)
		{
			return false;
		}
		if (JHNKHJBCFJM != FAGMGGJEEDO.JHNKHJBCFJM)
		{
			return false;
		}
		if (CBLHHMLLKCE != FAGMGGJEEDO.CBLHHMLLKCE)
		{
			return false;
		}
		if (DJABACCPEIB != FAGMGGJEEDO.DJABACCPEIB)
		{
			return false;
		}
		if (MLGDDLNOKAI != FAGMGGJEEDO.MLGDDLNOKAI)
		{
			return false;
		}
		if (DIEHIJGCDJD != FAGMGGJEEDO.DIEHIJGCDJD)
		{
			return false;
		}
		if (OOPCDMFNNIE != FAGMGGJEEDO.OOPCDMFNNIE)
		{
			return false;
		}
		if (OHLALNDFBKG != FAGMGGJEEDO.OHLALNDFBKG)
		{
			return false;
		}
		if (FFDJFHBGADI != FAGMGGJEEDO.FFDJFHBGADI)
		{
			return false;
		}
		if (!object.Equals(DABNOEPPGIB, FAGMGGJEEDO.DABNOEPPGIB))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public EBHLHBOJJBF(EBHLHBOJJBF FAGMGGJEEDO)
		: this()
	{
		FLBKMPHKMMK = FAGMGGJEEDO.FLBKMPHKMMK;
		CLPCHHENAMK = FAGMGGJEEDO.CLPCHHENAMK;
		ANIGEPFCIAD = FAGMGGJEEDO.ANIGEPFCIAD;
		CCODHGKAEHK = FAGMGGJEEDO.CCODHGKAEHK;
		CPEFDPAHJKL = FAGMGGJEEDO.CPEFDPAHJKL;
		PLBFDACJKHP = FAGMGGJEEDO.PLBFDACJKHP;
		JCGGNJMJEHE = FAGMGGJEEDO.JCGGNJMJEHE;
		HAJDBPAFANG = FAGMGGJEEDO.HAJDBPAFANG;
		OCLOJBDMIIN = FAGMGGJEEDO.OCLOJBDMIIN;
		DABNOEPPGIB = ((FAGMGGJEEDO.DCGNBMJNAKL != null) ? FAGMGGJEEDO.DABNOEPPGIB.Clone() : null);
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
				OCIDOHDCKOC = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				JHNKHJBCFJM = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				CBLHHMLLKCE = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				DJABACCPEIB = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				MLGDDLNOKAI = NJLELAOLJLP.ReadString();
				break;
			case 48u:
				DIEHIJGCDJD = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				OOPCDMFNNIE = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				OHLALNDFBKG = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				FFDJFHBGADI = NJLELAOLJLP.ReadUInt32();
				break;
			case 82u:
				if (DCGNBMJNAKL == null)
				{
					DCGNBMJNAKL = new JHCFGJPMEPJ();
				}
				NJLELAOLJLP.ReadMessage(DCGNBMJNAKL);
				break;
			}
		}
	}
}
