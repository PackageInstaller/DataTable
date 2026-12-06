using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class PCLILGIBBCH : FNJFJGIKAEC, IMessage<PCLILGIBBCH>, IMessage, IEquatable<PCLILGIBBCH>, IDeepCloneable<PCLILGIBBCH>
{
	private static readonly MessageParser<PCLILGIBBCH> MMNJJHHIGGP = new MessageParser<PCLILGIBBCH>(() => new PCLILGIBBCH());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int PPEOADLFBHG = 2;

	private uint ILLNCNILOCD;

	public const int HLKLICFGOMO = 3;

	private JPKBLHJDOAI OFHNGGNAHOJ;

	public const int EBKOLFJDPGC = 4;

	private JPKBLHJDOAI FIJFFDCHJMA;

	public const int DJBJHJIMHOE = 5;

	private string GLFFIODGAAB = "";

	public const int MDKIOBIJHMM = 6;

	private NGPLBPOGHBA DGJBMAJDDKE;

	public const int FCCLGDMLGOI = 7;

	private uint AJCJLAJCCLB;

	public const int BBFDOKEJAGA = 8;

	private uint NJMBDCJNENM;

	[DebuggerNonUserCode]
	public static MessageParser<PCLILGIBBCH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DungeonEntryReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint DDAFIKMCAIK
	{
		get
		{
			return ILLNCNILOCD;
		}
		set
		{
			ILLNCNILOCD = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI MIEKODOKIJH
	{
		get
		{
			return OFHNGGNAHOJ;
		}
		set
		{
			OFHNGGNAHOJ = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI FFLBCBOKIOE
	{
		get
		{
			return FIJFFDCHJMA;
		}
		set
		{
			FIJFFDCHJMA = value;
		}
	}

	[DebuggerNonUserCode]
	public string NHDDFGDCEEM
	{
		get
		{
			return GLFFIODGAAB;
		}
		set
		{
			GLFFIODGAAB = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public NGPLBPOGHBA DJNJCIINLKG
	{
		get
		{
			return DGJBMAJDDKE;
		}
		set
		{
			DGJBMAJDDKE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HNNPHBPJAGJ
	{
		get
		{
			return AJCJLAJCCLB;
		}
		set
		{
			AJCJLAJCCLB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint EOINAPBGDGK
	{
		get
		{
			return NJMBDCJNENM;
		}
		set
		{
			NJMBDCJNENM = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint ENEEDLGEDNF => DDAFIKMCAIK;

	public JPKBLHJDOAI FLGLPAMIMHI => MIEKODOKIJH;

	public JPKBLHJDOAI ICKJMHOCOJN => FFLBCBOKIOE;

	public string MAMIMOCIBNA => NHDDFGDCEEM;

	public NGPLBPOGHBA JCLAEPBOIDK => DJNJCIINLKG;

	public uint BHIEICHOPHI => HNNPHBPJAGJ;

	public uint PAAKFABPLAO => EOINAPBGDGK;

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PCLILGIBBCH);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public PCLILGIBBCH()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (DDAFIKMCAIK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(DDAFIKMCAIK);
		}
		if (OFHNGGNAHOJ != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(MIEKODOKIJH);
		}
		if (FIJFFDCHJMA != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(FFLBCBOKIOE);
		}
		if (NHDDFGDCEEM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(NHDDFGDCEEM);
		}
		if (DJNJCIINLKG != NGPLBPOGHBA.None)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteEnum((int)DJNJCIINLKG);
		}
		if (HNNPHBPJAGJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(HNNPHBPJAGJ);
		}
		if (EOINAPBGDGK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(EOINAPBGDGK);
		}
	}

	[DebuggerNonUserCode]
	public PCLILGIBBCH(PCLILGIBBCH FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		ILLNCNILOCD = FAGMGGJEEDO.ILLNCNILOCD;
		MIEKODOKIJH = ((FAGMGGJEEDO.OFHNGGNAHOJ != null) ? FAGMGGJEEDO.MIEKODOKIJH.Clone() : null);
		FFLBCBOKIOE = ((FAGMGGJEEDO.FIJFFDCHJMA != null) ? FAGMGGJEEDO.FFLBCBOKIOE.Clone() : null);
		GLFFIODGAAB = FAGMGGJEEDO.GLFFIODGAAB;
		DGJBMAJDDKE = FAGMGGJEEDO.DGJBMAJDDKE;
		AJCJLAJCCLB = FAGMGGJEEDO.AJCJLAJCCLB;
		NJMBDCJNENM = FAGMGGJEEDO.NJMBDCJNENM;
	}

	[DebuggerNonUserCode]
	public PCLILGIBBCH Clone()
	{
		return new PCLILGIBBCH(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (DDAFIKMCAIK != 0)
		{
			num ^= DDAFIKMCAIK.GetHashCode();
		}
		if (OFHNGGNAHOJ != null)
		{
			num ^= MIEKODOKIJH.GetHashCode();
		}
		if (FIJFFDCHJMA != null)
		{
			num ^= FFLBCBOKIOE.GetHashCode();
		}
		if (NHDDFGDCEEM.Length != 0)
		{
			num ^= NHDDFGDCEEM.GetHashCode();
		}
		if (DJNJCIINLKG != NGPLBPOGHBA.None)
		{
			num ^= DJNJCIINLKG.GetHashCode();
		}
		if (HNNPHBPJAGJ != 0)
		{
			num ^= HNNPHBPJAGJ.GetHashCode();
		}
		if (EOINAPBGDGK != 0)
		{
			num ^= EOINAPBGDGK.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PCLILGIBBCH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.DDAFIKMCAIK != 0)
		{
			DDAFIKMCAIK = FAGMGGJEEDO.DDAFIKMCAIK;
		}
		if (FAGMGGJEEDO.OFHNGGNAHOJ != null)
		{
			if (OFHNGGNAHOJ == null)
			{
				OFHNGGNAHOJ = new JPKBLHJDOAI();
			}
			MIEKODOKIJH.MergeFrom(FAGMGGJEEDO.MIEKODOKIJH);
		}
		if (FAGMGGJEEDO.FIJFFDCHJMA != null)
		{
			if (FIJFFDCHJMA == null)
			{
				FIJFFDCHJMA = new JPKBLHJDOAI();
			}
			FFLBCBOKIOE.MergeFrom(FAGMGGJEEDO.FFLBCBOKIOE);
		}
		if (FAGMGGJEEDO.NHDDFGDCEEM.Length != 0)
		{
			NHDDFGDCEEM = FAGMGGJEEDO.NHDDFGDCEEM;
		}
		if (FAGMGGJEEDO.DJNJCIINLKG != NGPLBPOGHBA.None)
		{
			DJNJCIINLKG = FAGMGGJEEDO.DJNJCIINLKG;
		}
		if (FAGMGGJEEDO.HNNPHBPJAGJ != 0)
		{
			HNNPHBPJAGJ = FAGMGGJEEDO.HNNPHBPJAGJ;
		}
		if (FAGMGGJEEDO.EOINAPBGDGK != 0)
		{
			EOINAPBGDGK = FAGMGGJEEDO.EOINAPBGDGK;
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
		if (DDAFIKMCAIK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DDAFIKMCAIK);
		}
		if (OFHNGGNAHOJ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MIEKODOKIJH);
		}
		if (FIJFFDCHJMA != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FFLBCBOKIOE);
		}
		if (NHDDFGDCEEM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NHDDFGDCEEM);
		}
		if (DJNJCIINLKG != NGPLBPOGHBA.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)DJNJCIINLKG);
		}
		if (HNNPHBPJAGJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HNNPHBPJAGJ);
		}
		if (EOINAPBGDGK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EOINAPBGDGK);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(PCLILGIBBCH FAGMGGJEEDO)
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
		if (DDAFIKMCAIK != FAGMGGJEEDO.DDAFIKMCAIK)
		{
			return false;
		}
		if (!object.Equals(MIEKODOKIJH, FAGMGGJEEDO.MIEKODOKIJH))
		{
			return false;
		}
		if (!object.Equals(FFLBCBOKIOE, FAGMGGJEEDO.FFLBCBOKIOE))
		{
			return false;
		}
		if (NHDDFGDCEEM != FAGMGGJEEDO.NHDDFGDCEEM)
		{
			return false;
		}
		if (DJNJCIINLKG != FAGMGGJEEDO.DJNJCIINLKG)
		{
			return false;
		}
		if (HNNPHBPJAGJ != FAGMGGJEEDO.HNNPHBPJAGJ)
		{
			return false;
		}
		if (EOINAPBGDGK != FAGMGGJEEDO.EOINAPBGDGK)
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
				DDAFIKMCAIK = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				if (OFHNGGNAHOJ == null)
				{
					OFHNGGNAHOJ = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(OFHNGGNAHOJ);
				break;
			case 34u:
				if (FIJFFDCHJMA == null)
				{
					FIJFFDCHJMA = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(FIJFFDCHJMA);
				break;
			case 42u:
				NHDDFGDCEEM = NJLELAOLJLP.ReadString();
				break;
			case 48u:
				DGJBMAJDDKE = (NGPLBPOGHBA)NJLELAOLJLP.ReadEnum();
				break;
			case 56u:
				HNNPHBPJAGJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				EOINAPBGDGK = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}
}
