using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class KHBADIGPEIO : FNJFJGIKAEC, IMessage<KHBADIGPEIO>, IMessage, IEquatable<KHBADIGPEIO>, IDeepCloneable<KHBADIGPEIO>
{
	private static readonly MessageParser<KHBADIGPEIO> MMNJJHHIGGP = new MessageParser<KHBADIGPEIO>(() => new KHBADIGPEIO());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int IICKFJMAJPL = 3;

	private string LBCLLGCEHPF = "";

	public const int NOHOEGFJJIN = 4;

	private string ECDJDDPFLNI = "";

	public const int ELNOFIKKIAG = 5;

	private string CIIMHBMNLHC = "";

	public const int JAPKKNGKEEL = 6;

	private bool HBNEHGDAOLG;

	[DebuggerNonUserCode]
	public static MessageParser<KHBADIGPEIO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StspAttributeReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string IIGFHPBHOCL
	{
		get
		{
			return LBCLLGCEHPF;
		}
		set
		{
			LBCLLGCEHPF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string FELEIEMDGOM
	{
		get
		{
			return ECDJDDPFLNI;
		}
		set
		{
			ECDJDDPFLNI = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string HHFFFELNHFH
	{
		get
		{
			return CIIMHBMNLHC;
		}
		set
		{
			CIIMHBMNLHC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public bool DAMAFFHJCHG
	{
		get
		{
			return HBNEHGDAOLG;
		}
		set
		{
			HBNEHGDAOLG = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public string KDOFGHLOOCC => IIGFHPBHOCL;

	public string JMIDHOICHAN => FELEIEMDGOM;

	public string NOEFMOIEJAD => HHFFFELNHFH;

	public bool AAIBFNNFLFD => DAMAFFHJCHG;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public KHBADIGPEIO()
	{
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
		if (IIGFHPBHOCL.Length != 0)
		{
			num ^= IIGFHPBHOCL.GetHashCode();
		}
		if (FELEIEMDGOM.Length != 0)
		{
			num ^= FELEIEMDGOM.GetHashCode();
		}
		if (HHFFFELNHFH.Length != 0)
		{
			num ^= HHFFFELNHFH.GetHashCode();
		}
		if (DAMAFFHJCHG)
		{
			num ^= DAMAFFHJCHG.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public KHBADIGPEIO Clone()
	{
		return new KHBADIGPEIO(this);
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
		if (IIGFHPBHOCL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(IIGFHPBHOCL);
		}
		if (FELEIEMDGOM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(FELEIEMDGOM);
		}
		if (HHFFFELNHFH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(HHFFFELNHFH);
		}
		if (DAMAFFHJCHG)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteBool(DAMAFFHJCHG);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KHBADIGPEIO);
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
		if (IIGFHPBHOCL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(IIGFHPBHOCL);
		}
		if (FELEIEMDGOM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FELEIEMDGOM);
		}
		if (HHFFFELNHFH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HHFFFELNHFH);
		}
		if (DAMAFFHJCHG)
		{
			num += 2;
		}
		return num;
	}

	[DebuggerNonUserCode]
	public KHBADIGPEIO(KHBADIGPEIO FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		LBCLLGCEHPF = FAGMGGJEEDO.LBCLLGCEHPF;
		ECDJDDPFLNI = FAGMGGJEEDO.ECDJDDPFLNI;
		CIIMHBMNLHC = FAGMGGJEEDO.CIIMHBMNLHC;
		HBNEHGDAOLG = FAGMGGJEEDO.HBNEHGDAOLG;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KHBADIGPEIO FAGMGGJEEDO)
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
		if (FAGMGGJEEDO.IIGFHPBHOCL.Length != 0)
		{
			IIGFHPBHOCL = FAGMGGJEEDO.IIGFHPBHOCL;
		}
		if (FAGMGGJEEDO.FELEIEMDGOM.Length != 0)
		{
			FELEIEMDGOM = FAGMGGJEEDO.FELEIEMDGOM;
		}
		if (FAGMGGJEEDO.HHFFFELNHFH.Length != 0)
		{
			HHFFFELNHFH = FAGMGGJEEDO.HHFFFELNHFH;
		}
		if (FAGMGGJEEDO.DAMAFFHJCHG)
		{
			DAMAFFHJCHG = FAGMGGJEEDO.DAMAFFHJCHG;
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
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
				IIGFHPBHOCL = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				FELEIEMDGOM = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				HHFFFELNHFH = NJLELAOLJLP.ReadString();
				break;
			case 48u:
				DAMAFFHJCHG = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(KHBADIGPEIO FAGMGGJEEDO)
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
		if (IIGFHPBHOCL != FAGMGGJEEDO.IIGFHPBHOCL)
		{
			return false;
		}
		if (FELEIEMDGOM != FAGMGGJEEDO.FELEIEMDGOM)
		{
			return false;
		}
		if (HHFFFELNHFH != FAGMGGJEEDO.HHFFFELNHFH)
		{
			return false;
		}
		if (DAMAFFHJCHG != FAGMGGJEEDO.DAMAFFHJCHG)
		{
			return false;
		}
		return true;
	}
}
