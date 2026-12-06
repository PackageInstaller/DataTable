using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class CALCBGMAOGP : FNJFJGIKAEC, IMessage<CALCBGMAOGP>, IMessage, IEquatable<CALCBGMAOGP>, IDeepCloneable<CALCBGMAOGP>
{
	private static readonly MessageParser<CALCBGMAOGP> MMNJJHHIGGP = new MessageParser<CALCBGMAOGP>(() => new CALCBGMAOGP());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private string BIEBIKNGKIC = "";

	public const int DCNILFMJKJN = 3;

	private string LBMHDAOMMEB = "";

	public const int HNKCOMCHNCG = 4;

	private int EPDPJKIAPDI;

	public const int FPDDNOCOGNP = 5;

	private uint FLICMDNLAFG;

	[DebuggerNonUserCode]
	public static MessageParser<CALCBGMAOGP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RoleTemplateReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string MOLMKCBPIAH
	{
		get
		{
			return BIEBIKNGKIC;
		}
		set
		{
			BIEBIKNGKIC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string CBKAMNBKFLA
	{
		get
		{
			return LBMHDAOMMEB;
		}
		set
		{
			LBMHDAOMMEB = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int AENAHKGIEBP
	{
		get
		{
			return EPDPJKIAPDI;
		}
		set
		{
			EPDPJKIAPDI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MPFHIJHNEIP
	{
		get
		{
			return FLICMDNLAFG;
		}
		set
		{
			FLICMDNLAFG = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string LOFOELMBDBM => MOLMKCBPIAH;

	public string JNKJGPLPKNN => CBKAMNBKFLA;

	public int PMPAMOCPNCK => AENAHKGIEBP;

	public uint DMNKAJIIKHO => MPFHIJHNEIP;

	[DebuggerNonUserCode]
	public CALCBGMAOGP()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CALCBGMAOGP);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (CBKAMNBKFLA.Length != 0)
		{
			num ^= CBKAMNBKFLA.GetHashCode();
		}
		if (AENAHKGIEBP != 0)
		{
			num ^= AENAHKGIEBP.GetHashCode();
		}
		if (MPFHIJHNEIP != 0)
		{
			num ^= MPFHIJHNEIP.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public CALCBGMAOGP(CALCBGMAOGP FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		BIEBIKNGKIC = FAGMGGJEEDO.BIEBIKNGKIC;
		LBMHDAOMMEB = FAGMGGJEEDO.LBMHDAOMMEB;
		EPDPJKIAPDI = FAGMGGJEEDO.EPDPJKIAPDI;
		FLICMDNLAFG = FAGMGGJEEDO.FLICMDNLAFG;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CALCBGMAOGP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.MOLMKCBPIAH.Length != 0)
			{
				MOLMKCBPIAH = FAGMGGJEEDO.MOLMKCBPIAH;
			}
			if (FAGMGGJEEDO.CBKAMNBKFLA.Length != 0)
			{
				CBKAMNBKFLA = FAGMGGJEEDO.CBKAMNBKFLA;
			}
			if (FAGMGGJEEDO.AENAHKGIEBP != 0)
			{
				AENAHKGIEBP = FAGMGGJEEDO.AENAHKGIEBP;
			}
			if (FAGMGGJEEDO.MPFHIJHNEIP != 0)
			{
				MPFHIJHNEIP = FAGMGGJEEDO.MPFHIJHNEIP;
			}
		}
	}

	[DebuggerNonUserCode]
	public CALCBGMAOGP Clone()
	{
		return new CALCBGMAOGP(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(MOLMKCBPIAH);
		}
		if (CBKAMNBKFLA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(CBKAMNBKFLA);
		}
		if (AENAHKGIEBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt32(AENAHKGIEBP);
		}
		if (MPFHIJHNEIP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(MPFHIJHNEIP);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(CALCBGMAOGP FAGMGGJEEDO)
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
		if (MOLMKCBPIAH != FAGMGGJEEDO.MOLMKCBPIAH)
		{
			return false;
		}
		if (CBKAMNBKFLA != FAGMGGJEEDO.CBKAMNBKFLA)
		{
			return false;
		}
		if (AENAHKGIEBP != FAGMGGJEEDO.AENAHKGIEBP)
		{
			return false;
		}
		if (MPFHIJHNEIP != FAGMGGJEEDO.MPFHIJHNEIP)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MOLMKCBPIAH);
		}
		if (CBKAMNBKFLA.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CBKAMNBKFLA);
		}
		if (AENAHKGIEBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AENAHKGIEBP);
		}
		if (MPFHIJHNEIP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MPFHIJHNEIP);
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
				MOLMKCBPIAH = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				CBKAMNBKFLA = NJLELAOLJLP.ReadString();
				break;
			case 32u:
				AENAHKGIEBP = NJLELAOLJLP.ReadInt32();
				break;
			case 40u:
				MPFHIJHNEIP = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}
}
