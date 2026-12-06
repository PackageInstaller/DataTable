using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class FPBGLOIICBO : FNJFJGIKAEC, IMessage<FPBGLOIICBO>, IMessage, IEquatable<FPBGLOIICBO>, IDeepCloneable<FPBGLOIICBO>
{
	private static readonly MessageParser<FPBGLOIICBO> MMNJJHHIGGP = new MessageParser<FPBGLOIICBO>(() => new FPBGLOIICBO());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int OGJPGABPCLH = 3;

	private JPKBLHJDOAI LPCLOBNDOPB;

	public const int HBGOFNHFGNK = 4;

	private string IJLNFFBALJC = "";

	public const int DOGNGHCJEIM = 5;

	private uint JKHGLFBGMDF;

	public const int ALIBLCGLHOL = 6;

	private uint DMOMNFNGFMF;

	[DebuggerNonUserCode]
	public static MessageParser<FPBGLOIICBO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => WeatherReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI MOLMKCBPIAH
	{
		get
		{
			return BIEBIKNGKIC;
		}
		set
		{
			BIEBIKNGKIC = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI IFLMPGBDGJI
	{
		get
		{
			return LPCLOBNDOPB;
		}
		set
		{
			LPCLOBNDOPB = value;
		}
	}

	[DebuggerNonUserCode]
	public string GPCAEFFCAME
	{
		get
		{
			return IJLNFFBALJC;
		}
		set
		{
			IJLNFFBALJC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint NPPAMLKFKNA
	{
		get
		{
			return JKHGLFBGMDF;
		}
		set
		{
			JKHGLFBGMDF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LPEFOPBDIHO
	{
		get
		{
			return DMOMNFNGFMF;
		}
		set
		{
			DMOMNFNGFMF = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public JPKBLHJDOAI AFAFLDCKAAO => IFLMPGBDGJI;

	public string HJANMMINPGN => GPCAEFFCAME;

	public uint OLNCLMIIDAK => NPPAMLKFKNA;

	public uint BGAMIGJAMAI => LPEFOPBDIHO;

	[DebuggerNonUserCode]
	public FPBGLOIICBO(FPBGLOIICBO FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		IFLMPGBDGJI = ((FAGMGGJEEDO.LPCLOBNDOPB != null) ? FAGMGGJEEDO.IFLMPGBDGJI.Clone() : null);
		IJLNFFBALJC = FAGMGGJEEDO.IJLNFFBALJC;
		JKHGLFBGMDF = FAGMGGJEEDO.JKHGLFBGMDF;
		DMOMNFNGFMF = FAGMGGJEEDO.DMOMNFNGFMF;
	}

	[DebuggerNonUserCode]
	public FPBGLOIICBO Clone()
	{
		return new FPBGLOIICBO(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FPBGLOIICBO);
	}

	[DebuggerNonUserCode]
	public bool Equals(FPBGLOIICBO FAGMGGJEEDO)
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
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (!object.Equals(IFLMPGBDGJI, FAGMGGJEEDO.IFLMPGBDGJI))
		{
			return false;
		}
		if (GPCAEFFCAME != FAGMGGJEEDO.GPCAEFFCAME)
		{
			return false;
		}
		if (NPPAMLKFKNA != FAGMGGJEEDO.NPPAMLKFKNA)
		{
			return false;
		}
		if (LPEFOPBDIHO != FAGMGGJEEDO.LPEFOPBDIHO)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (LPCLOBNDOPB != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(IFLMPGBDGJI);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(GPCAEFFCAME);
		}
		if (NPPAMLKFKNA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(NPPAMLKFKNA);
		}
		if (LPEFOPBDIHO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(LPEFOPBDIHO);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FPBGLOIICBO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.LPCLOBNDOPB != null)
		{
			if (LPCLOBNDOPB == null)
			{
				LPCLOBNDOPB = new JPKBLHJDOAI();
			}
			IFLMPGBDGJI.MergeFrom(FAGMGGJEEDO.IFLMPGBDGJI);
		}
		if (FAGMGGJEEDO.GPCAEFFCAME.Length != 0)
		{
			GPCAEFFCAME = FAGMGGJEEDO.GPCAEFFCAME;
		}
		if (FAGMGGJEEDO.NPPAMLKFKNA != 0)
		{
			NPPAMLKFKNA = FAGMGGJEEDO.NPPAMLKFKNA;
		}
		if (FAGMGGJEEDO.LPEFOPBDIHO != 0)
		{
			LPEFOPBDIHO = FAGMGGJEEDO.LPEFOPBDIHO;
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public FPBGLOIICBO()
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
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (LPCLOBNDOPB != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(IFLMPGBDGJI);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GPCAEFFCAME);
		}
		if (NPPAMLKFKNA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NPPAMLKFKNA);
		}
		if (LPEFOPBDIHO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LPEFOPBDIHO);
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 26u:
				if (LPCLOBNDOPB == null)
				{
					LPCLOBNDOPB = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(LPCLOBNDOPB);
				break;
			case 34u:
				GPCAEFFCAME = NJLELAOLJLP.ReadString();
				break;
			case 40u:
				NPPAMLKFKNA = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				LPEFOPBDIHO = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (LPCLOBNDOPB != null)
		{
			num ^= IFLMPGBDGJI.GetHashCode();
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num ^= GPCAEFFCAME.GetHashCode();
		}
		if (NPPAMLKFKNA != 0)
		{
			num ^= NPPAMLKFKNA.GetHashCode();
		}
		if (LPEFOPBDIHO != 0)
		{
			num ^= LPEFOPBDIHO.GetHashCode();
		}
		return num;
	}
}
