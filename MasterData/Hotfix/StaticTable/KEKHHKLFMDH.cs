using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class KEKHHKLFMDH : FNJFJGIKAEC, IMessage<KEKHHKLFMDH>, IMessage, IEquatable<KEKHHKLFMDH>, IDeepCloneable<KEKHHKLFMDH>
{
	private static readonly MessageParser<KEKHHKLFMDH> MMNJJHHIGGP = new MessageParser<KEKHHKLFMDH>(() => new KEKHHKLFMDH());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int JJAGDLGEBHH = 2;

	private uint OKOOIMEFOAM;

	public const int GGOECJMOCLC = 3;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int HHLBFLNNBKM = 4;

	private string IBOFCNCFMIH = "";

	public const int HGFJEACOEOB = 5;

	private uint NHADNBLIFLG;

	public const int LPJMNOKHJOA = 6;

	private string KMJCDFLMMBE = "";

	public const int PDANFGIKABL = 7;

	private string HLMDLMBIKKD = "";

	[DebuggerNonUserCode]
	public static MessageParser<KEKHHKLFMDH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ElementAddReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint BONLMMMDDGB
	{
		get
		{
			return OKOOIMEFOAM;
		}
		set
		{
			OKOOIMEFOAM = value;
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
	public string DCABJCFKINM
	{
		get
		{
			return IBOFCNCFMIH;
		}
		set
		{
			IBOFCNCFMIH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint CAGFHBHIOAA
	{
		get
		{
			return NHADNBLIFLG;
		}
		set
		{
			NHADNBLIFLG = value;
		}
	}

	[DebuggerNonUserCode]
	public string GBFOEDMJJNJ
	{
		get
		{
			return KMJCDFLMMBE;
		}
		set
		{
			KMJCDFLMMBE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string DCALAMLOLIN
	{
		get
		{
			return HLMDLMBIKKD;
		}
		set
		{
			HLMDLMBIKKD = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint GFEPJLIAHGC => BONLMMMDDGB;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public string DLFOEOCONCM => DCABJCFKINM;

	public uint NPOEHLGFAHE => CAGFHBHIOAA;

	public string JCOMMPALEBM => GBFOEDMJJNJ;

	public string APPBFAJGPNE => DCALAMLOLIN;

	[DebuggerNonUserCode]
	public KEKHHKLFMDH(KEKHHKLFMDH FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		OKOOIMEFOAM = FAGMGGJEEDO.OKOOIMEFOAM;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		IBOFCNCFMIH = FAGMGGJEEDO.IBOFCNCFMIH;
		NHADNBLIFLG = FAGMGGJEEDO.NHADNBLIFLG;
		KMJCDFLMMBE = FAGMGGJEEDO.KMJCDFLMMBE;
		HLMDLMBIKKD = FAGMGGJEEDO.HLMDLMBIKKD;
	}

	[DebuggerNonUserCode]
	public KEKHHKLFMDH Clone()
	{
		return new KEKHHKLFMDH(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(KEKHHKLFMDH FAGMGGJEEDO)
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
		if (BONLMMMDDGB != FAGMGGJEEDO.BONLMMMDDGB)
		{
			return false;
		}
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (DCABJCFKINM != FAGMGGJEEDO.DCABJCFKINM)
		{
			return false;
		}
		if (CAGFHBHIOAA != FAGMGGJEEDO.CAGFHBHIOAA)
		{
			return false;
		}
		if (GBFOEDMJJNJ != FAGMGGJEEDO.GBFOEDMJJNJ)
		{
			return false;
		}
		if (DCALAMLOLIN != FAGMGGJEEDO.DCALAMLOLIN)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KEKHHKLFMDH);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (BONLMMMDDGB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BONLMMMDDGB);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (DCABJCFKINM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DCABJCFKINM);
		}
		if (CAGFHBHIOAA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CAGFHBHIOAA);
		}
		if (GBFOEDMJJNJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GBFOEDMJJNJ);
		}
		if (DCALAMLOLIN.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DCALAMLOLIN);
		}
		return num;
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
			case 16u:
				BONLMMMDDGB = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 34u:
				DCABJCFKINM = NJLELAOLJLP.ReadString();
				break;
			case 40u:
				CAGFHBHIOAA = NJLELAOLJLP.ReadUInt32();
				break;
			case 50u:
				GBFOEDMJJNJ = NJLELAOLJLP.ReadString();
				break;
			case 58u:
				DCALAMLOLIN = NJLELAOLJLP.ReadString();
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
		if (BONLMMMDDGB != 0)
		{
			num ^= BONLMMMDDGB.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (DCABJCFKINM.Length != 0)
		{
			num ^= DCABJCFKINM.GetHashCode();
		}
		if (CAGFHBHIOAA != 0)
		{
			num ^= CAGFHBHIOAA.GetHashCode();
		}
		if (GBFOEDMJJNJ.Length != 0)
		{
			num ^= GBFOEDMJJNJ.GetHashCode();
		}
		if (DCALAMLOLIN.Length != 0)
		{
			num ^= DCALAMLOLIN.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (BONLMMMDDGB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BONLMMMDDGB);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (DCABJCFKINM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(DCABJCFKINM);
		}
		if (CAGFHBHIOAA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(CAGFHBHIOAA);
		}
		if (GBFOEDMJJNJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(GBFOEDMJJNJ);
		}
		if (DCALAMLOLIN.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(DCALAMLOLIN);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KEKHHKLFMDH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.BONLMMMDDGB != 0)
		{
			BONLMMMDDGB = FAGMGGJEEDO.BONLMMMDDGB;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.DCABJCFKINM.Length != 0)
		{
			DCABJCFKINM = FAGMGGJEEDO.DCABJCFKINM;
		}
		if (FAGMGGJEEDO.CAGFHBHIOAA != 0)
		{
			CAGFHBHIOAA = FAGMGGJEEDO.CAGFHBHIOAA;
		}
		if (FAGMGGJEEDO.GBFOEDMJJNJ.Length != 0)
		{
			GBFOEDMJJNJ = FAGMGGJEEDO.GBFOEDMJJNJ;
		}
		if (FAGMGGJEEDO.DCALAMLOLIN.Length != 0)
		{
			DCALAMLOLIN = FAGMGGJEEDO.DCALAMLOLIN;
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public KEKHHKLFMDH()
	{
	}
}
