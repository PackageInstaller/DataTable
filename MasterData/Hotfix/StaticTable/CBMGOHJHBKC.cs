using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class CBMGOHJHBKC : FNJFJGIKAEC, IMessage<CBMGOHJHBKC>, IMessage, IEquatable<CBMGOHJHBKC>, IDeepCloneable<CBMGOHJHBKC>
{
	private static readonly MessageParser<CBMGOHJHBKC> MMNJJHHIGGP = new MessageParser<CBMGOHJHBKC>(() => new CBMGOHJHBKC());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int OFJJDDOEBAP = 2;

	private uint HJPHIGGLCOB;

	public const int GGOECJMOCLC = 3;

	private string BIEBIKNGKIC = "";

	public const int GNABEMECHHL = 4;

	private string AFHICBNGCPM = "";

	public const int GOJKEGLKFPI = 5;

	private string IPAFHBLJIAF = "";

	public const int HJPHGMCDJJP = 6;

	private uint BOMHDIKLNOJ;

	public const int LGOEFDKEKBA = 7;

	private string EPNMOBPHPBJ = "";

	public const int GOBBPDCJNLK = 8;

	private uint DILDGEDCFCD;

	[DebuggerNonUserCode]
	public static MessageParser<CBMGOHJHBKC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DormActionsReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint BANDPFPIJAN
	{
		get
		{
			return HJPHIGGLCOB;
		}
		set
		{
			HJPHIGGLCOB = value;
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
	public string ELCNJHBCOJD
	{
		get
		{
			return AFHICBNGCPM;
		}
		set
		{
			AFHICBNGCPM = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string FGNBCAKDHEP
	{
		get
		{
			return IPAFHBLJIAF;
		}
		set
		{
			IPAFHBLJIAF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint GJJIONKAPKO
	{
		get
		{
			return BOMHDIKLNOJ;
		}
		set
		{
			BOMHDIKLNOJ = value;
		}
	}

	[DebuggerNonUserCode]
	public string BPBEECCKMDE
	{
		get
		{
			return EPNMOBPHPBJ;
		}
		set
		{
			EPNMOBPHPBJ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint IHEJNFHOBFL
	{
		get
		{
			return DILDGEDCFCD;
		}
		set
		{
			DILDGEDCFCD = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint HDBIFGGEIDB => BANDPFPIJAN;

	public string LOFOELMBDBM => MOLMKCBPIAH;

	public string BIKLMOOONNP => ELCNJHBCOJD;

	public string ELCCGHFPCJJ => FGNBCAKDHEP;

	public uint CPGBGHAJMLI => GJJIONKAPKO;

	public string DDBCGNCNOKG => BPBEECCKMDE;

	public uint LMIFKJHGACJ => IHEJNFHOBFL;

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
				BANDPFPIJAN = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				MOLMKCBPIAH = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				ELCNJHBCOJD = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				FGNBCAKDHEP = NJLELAOLJLP.ReadString();
				break;
			case 48u:
				GJJIONKAPKO = NJLELAOLJLP.ReadUInt32();
				break;
			case 58u:
				BPBEECCKMDE = NJLELAOLJLP.ReadString();
				break;
			case 64u:
				IHEJNFHOBFL = NJLELAOLJLP.ReadUInt32();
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
		if (BANDPFPIJAN != 0)
		{
			num ^= BANDPFPIJAN.GetHashCode();
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (ELCNJHBCOJD.Length != 0)
		{
			num ^= ELCNJHBCOJD.GetHashCode();
		}
		if (FGNBCAKDHEP.Length != 0)
		{
			num ^= FGNBCAKDHEP.GetHashCode();
		}
		if (GJJIONKAPKO != 0)
		{
			num ^= GJJIONKAPKO.GetHashCode();
		}
		if (BPBEECCKMDE.Length != 0)
		{
			num ^= BPBEECCKMDE.GetHashCode();
		}
		if (IHEJNFHOBFL != 0)
		{
			num ^= IHEJNFHOBFL.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (BANDPFPIJAN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BANDPFPIJAN);
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MOLMKCBPIAH);
		}
		if (ELCNJHBCOJD.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ELCNJHBCOJD);
		}
		if (FGNBCAKDHEP.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FGNBCAKDHEP);
		}
		if (GJJIONKAPKO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GJJIONKAPKO);
		}
		if (BPBEECCKMDE.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BPBEECCKMDE);
		}
		if (IHEJNFHOBFL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IHEJNFHOBFL);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public CBMGOHJHBKC(CBMGOHJHBKC FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		HJPHIGGLCOB = FAGMGGJEEDO.HJPHIGGLCOB;
		BIEBIKNGKIC = FAGMGGJEEDO.BIEBIKNGKIC;
		AFHICBNGCPM = FAGMGGJEEDO.AFHICBNGCPM;
		IPAFHBLJIAF = FAGMGGJEEDO.IPAFHBLJIAF;
		BOMHDIKLNOJ = FAGMGGJEEDO.BOMHDIKLNOJ;
		EPNMOBPHPBJ = FAGMGGJEEDO.EPNMOBPHPBJ;
		DILDGEDCFCD = FAGMGGJEEDO.DILDGEDCFCD;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CBMGOHJHBKC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.BANDPFPIJAN != 0)
			{
				BANDPFPIJAN = FAGMGGJEEDO.BANDPFPIJAN;
			}
			if (FAGMGGJEEDO.MOLMKCBPIAH.Length != 0)
			{
				MOLMKCBPIAH = FAGMGGJEEDO.MOLMKCBPIAH;
			}
			if (FAGMGGJEEDO.ELCNJHBCOJD.Length != 0)
			{
				ELCNJHBCOJD = FAGMGGJEEDO.ELCNJHBCOJD;
			}
			if (FAGMGGJEEDO.FGNBCAKDHEP.Length != 0)
			{
				FGNBCAKDHEP = FAGMGGJEEDO.FGNBCAKDHEP;
			}
			if (FAGMGGJEEDO.GJJIONKAPKO != 0)
			{
				GJJIONKAPKO = FAGMGGJEEDO.GJJIONKAPKO;
			}
			if (FAGMGGJEEDO.BPBEECCKMDE.Length != 0)
			{
				BPBEECCKMDE = FAGMGGJEEDO.BPBEECCKMDE;
			}
			if (FAGMGGJEEDO.IHEJNFHOBFL != 0)
			{
				IHEJNFHOBFL = FAGMGGJEEDO.IHEJNFHOBFL;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (BANDPFPIJAN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BANDPFPIJAN);
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(MOLMKCBPIAH);
		}
		if (ELCNJHBCOJD.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(ELCNJHBCOJD);
		}
		if (FGNBCAKDHEP.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(FGNBCAKDHEP);
		}
		if (GJJIONKAPKO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(GJJIONKAPKO);
		}
		if (BPBEECCKMDE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(BPBEECCKMDE);
		}
		if (IHEJNFHOBFL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(IHEJNFHOBFL);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(CBMGOHJHBKC FAGMGGJEEDO)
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
		if (BANDPFPIJAN != FAGMGGJEEDO.BANDPFPIJAN)
		{
			return false;
		}
		if (MOLMKCBPIAH != FAGMGGJEEDO.MOLMKCBPIAH)
		{
			return false;
		}
		if (ELCNJHBCOJD != FAGMGGJEEDO.ELCNJHBCOJD)
		{
			return false;
		}
		if (FGNBCAKDHEP != FAGMGGJEEDO.FGNBCAKDHEP)
		{
			return false;
		}
		if (GJJIONKAPKO != FAGMGGJEEDO.GJJIONKAPKO)
		{
			return false;
		}
		if (BPBEECCKMDE != FAGMGGJEEDO.BPBEECCKMDE)
		{
			return false;
		}
		if (IHEJNFHOBFL != FAGMGGJEEDO.IHEJNFHOBFL)
		{
			return false;
		}
		return true;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public CBMGOHJHBKC()
	{
	}

	[DebuggerNonUserCode]
	public CBMGOHJHBKC Clone()
	{
		return new CBMGOHJHBKC(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CBMGOHJHBKC);
	}
}
