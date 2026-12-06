using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class GDNNKCBOAIJ : FNJFJGIKAEC, IMessage<GDNNKCBOAIJ>, IMessage, IEquatable<GDNNKCBOAIJ>, IDeepCloneable<GDNNKCBOAIJ>
{
	private static readonly MessageParser<GDNNKCBOAIJ> MMNJJHHIGGP = new MessageParser<GDNNKCBOAIJ>(() => new GDNNKCBOAIJ());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private string BIEBIKNGKIC = "";

	public const int GICOAPODJLL = 3;

	private string MNLKNBHIAGC = "";

	public const int MIFLKHPGLIH = 4;

	private bool LPECGLJFENJ;

	public const int HCPHJDAMIAG = 5;

	private bool CDMBOOCIHCB;

	public const int JCPFIHABGJF = 6;

	private string EBCFFIJJPBG = "";

	public const int PNPEMPPABAH = 7;

	private string OMDNDIHBLOM = "";

	[DebuggerNonUserCode]
	public static MessageParser<GDNNKCBOAIJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LoungePathReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string NOKABCIEPAB
	{
		get
		{
			return MNLKNBHIAGC;
		}
		set
		{
			MNLKNBHIAGC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public bool HGHHDANHPID
	{
		get
		{
			return LPECGLJFENJ;
		}
		set
		{
			LPECGLJFENJ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool HCHAKBKDJOI
	{
		get
		{
			return CDMBOOCIHCB;
		}
		set
		{
			CDMBOOCIHCB = value;
		}
	}

	[DebuggerNonUserCode]
	public string FMGBEOFMIDM
	{
		get
		{
			return EBCFFIJJPBG;
		}
		set
		{
			EBCFFIJJPBG = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string IOAGMPDHOMG
	{
		get
		{
			return OMDNDIHBLOM;
		}
		set
		{
			OMDNDIHBLOM = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string LOFOELMBDBM => MOLMKCBPIAH;

	public string LHAHMPGAFPD => NOKABCIEPAB;

	public bool FHCMOMELIFC => HGHHDANHPID;

	public bool CNCBBEAGKCC => HCHAKBKDJOI;

	public string PLBJLNMMDCI => FMGBEOFMIDM;

	public string FJNMJHHEEME => IOAGMPDHOMG;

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
		if (NOKABCIEPAB.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NOKABCIEPAB);
		}
		if (HGHHDANHPID)
		{
			num += 2;
		}
		if (HCHAKBKDJOI)
		{
			num += 2;
		}
		if (FMGBEOFMIDM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FMGBEOFMIDM);
		}
		if (IOAGMPDHOMG.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(IOAGMPDHOMG);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public GDNNKCBOAIJ()
	{
	}

	[DebuggerNonUserCode]
	public GDNNKCBOAIJ Clone()
	{
		return new GDNNKCBOAIJ(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GDNNKCBOAIJ FAGMGGJEEDO)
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
			if (FAGMGGJEEDO.NOKABCIEPAB.Length != 0)
			{
				NOKABCIEPAB = FAGMGGJEEDO.NOKABCIEPAB;
			}
			if (FAGMGGJEEDO.HGHHDANHPID)
			{
				HGHHDANHPID = FAGMGGJEEDO.HGHHDANHPID;
			}
			if (FAGMGGJEEDO.HCHAKBKDJOI)
			{
				HCHAKBKDJOI = FAGMGGJEEDO.HCHAKBKDJOI;
			}
			if (FAGMGGJEEDO.FMGBEOFMIDM.Length != 0)
			{
				FMGBEOFMIDM = FAGMGGJEEDO.FMGBEOFMIDM;
			}
			if (FAGMGGJEEDO.IOAGMPDHOMG.Length != 0)
			{
				IOAGMPDHOMG = FAGMGGJEEDO.IOAGMPDHOMG;
			}
		}
	}

	[DebuggerNonUserCode]
	public GDNNKCBOAIJ(GDNNKCBOAIJ FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		BIEBIKNGKIC = FAGMGGJEEDO.BIEBIKNGKIC;
		MNLKNBHIAGC = FAGMGGJEEDO.MNLKNBHIAGC;
		LPECGLJFENJ = FAGMGGJEEDO.LPECGLJFENJ;
		CDMBOOCIHCB = FAGMGGJEEDO.CDMBOOCIHCB;
		EBCFFIJJPBG = FAGMGGJEEDO.EBCFFIJJPBG;
		OMDNDIHBLOM = FAGMGGJEEDO.OMDNDIHBLOM;
	}

	[DebuggerNonUserCode]
	public bool Equals(GDNNKCBOAIJ FAGMGGJEEDO)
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
		if (NOKABCIEPAB != FAGMGGJEEDO.NOKABCIEPAB)
		{
			return false;
		}
		if (HGHHDANHPID != FAGMGGJEEDO.HGHHDANHPID)
		{
			return false;
		}
		if (HCHAKBKDJOI != FAGMGGJEEDO.HCHAKBKDJOI)
		{
			return false;
		}
		if (FMGBEOFMIDM != FAGMGGJEEDO.FMGBEOFMIDM)
		{
			return false;
		}
		if (IOAGMPDHOMG != FAGMGGJEEDO.IOAGMPDHOMG)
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
				NOKABCIEPAB = NJLELAOLJLP.ReadString();
				break;
			case 32u:
				HGHHDANHPID = NJLELAOLJLP.ReadBool();
				break;
			case 40u:
				HCHAKBKDJOI = NJLELAOLJLP.ReadBool();
				break;
			case 50u:
				FMGBEOFMIDM = NJLELAOLJLP.ReadString();
				break;
			case 58u:
				IOAGMPDHOMG = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GDNNKCBOAIJ);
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
		if (NOKABCIEPAB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(NOKABCIEPAB);
		}
		if (HGHHDANHPID)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteBool(HGHHDANHPID);
		}
		if (HCHAKBKDJOI)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteBool(HCHAKBKDJOI);
		}
		if (FMGBEOFMIDM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(FMGBEOFMIDM);
		}
		if (IOAGMPDHOMG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(IOAGMPDHOMG);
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
		if (MOLMKCBPIAH.Length != 0)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (NOKABCIEPAB.Length != 0)
		{
			num ^= NOKABCIEPAB.GetHashCode();
		}
		if (HGHHDANHPID)
		{
			num ^= HGHHDANHPID.GetHashCode();
		}
		if (HCHAKBKDJOI)
		{
			num ^= HCHAKBKDJOI.GetHashCode();
		}
		if (FMGBEOFMIDM.Length != 0)
		{
			num ^= FMGBEOFMIDM.GetHashCode();
		}
		if (IOAGMPDHOMG.Length != 0)
		{
			num ^= IOAGMPDHOMG.GetHashCode();
		}
		return num;
	}
}
