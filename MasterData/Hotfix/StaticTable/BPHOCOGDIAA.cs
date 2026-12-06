using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class BPHOCOGDIAA : FNJFJGIKAEC, IMessage<BPHOCOGDIAA>, IMessage, IEquatable<BPHOCOGDIAA>, IDeepCloneable<BPHOCOGDIAA>
{
	private static readonly MessageParser<BPHOCOGDIAA> MMNJJHHIGGP = new MessageParser<BPHOCOGDIAA>(() => new BPHOCOGDIAA());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int BNKKNAFEJLO = 2;

	private uint ICFBKCJAPOK;

	public const int MMKHEEHAJCI = 3;

	private int EKALFHABLPK;

	public const int GGOECJMOCLC = 4;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int BAHHKLEJHJF = 5;

	private uint GGPPNOAHPBE;

	public const int BLNEPNIIIMH = 6;

	private int MFLIJOJDIPG;

	public const int IBPMAEHHEDA = 7;

	private int NFOPLGJICOM;

	[DebuggerNonUserCode]
	public static MessageParser<BPHOCOGDIAA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsMapNameReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int HODOGMMDILM
	{
		get
		{
			return EKALFHABLPK;
		}
		set
		{
			EKALFHABLPK = value;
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
	public uint JMDOGCNAFMP
	{
		get
		{
			return GGPPNOAHPBE;
		}
		set
		{
			GGPPNOAHPBE = value;
		}
	}

	[DebuggerNonUserCode]
	public int CMGDJDCOBPC
	{
		get
		{
			return MFLIJOJDIPG;
		}
		set
		{
			MFLIJOJDIPG = value;
		}
	}

	[DebuggerNonUserCode]
	public int CHOFOKAMPCI
	{
		get
		{
			return NFOPLGJICOM;
		}
		set
		{
			NFOPLGJICOM = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint CGBPBKEOHLI => KJCIKGFCDEP;

	public int OELKMIBIDOC => HODOGMMDILM;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public uint KJAIKHFBKEL => JMDOGCNAFMP;

	public int LKOLGAHOHMA => CMGDJDCOBPC;

	public int EAPGNOIPHGE => CHOFOKAMPCI;

	[DebuggerNonUserCode]
	public void MergeFrom(BPHOCOGDIAA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.KJCIKGFCDEP != 0)
		{
			KJCIKGFCDEP = FAGMGGJEEDO.KJCIKGFCDEP;
		}
		if (FAGMGGJEEDO.HODOGMMDILM != 0)
		{
			HODOGMMDILM = FAGMGGJEEDO.HODOGMMDILM;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.JMDOGCNAFMP != 0)
		{
			JMDOGCNAFMP = FAGMGGJEEDO.JMDOGCNAFMP;
		}
		if (FAGMGGJEEDO.CMGDJDCOBPC != 0)
		{
			CMGDJDCOBPC = FAGMGGJEEDO.CMGDJDCOBPC;
		}
		if (FAGMGGJEEDO.CHOFOKAMPCI != 0)
		{
			CHOFOKAMPCI = FAGMGGJEEDO.CHOFOKAMPCI;
		}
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
				KJCIKGFCDEP = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				HODOGMMDILM = NJLELAOLJLP.ReadInt32();
				break;
			case 34u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 40u:
				JMDOGCNAFMP = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				CMGDJDCOBPC = NJLELAOLJLP.ReadInt32();
				break;
			case 56u:
				CHOFOKAMPCI = NJLELAOLJLP.ReadInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public BPHOCOGDIAA Clone()
	{
		return new BPHOCOGDIAA(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(BPHOCOGDIAA FAGMGGJEEDO)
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
		if (KJCIKGFCDEP != FAGMGGJEEDO.KJCIKGFCDEP)
		{
			return false;
		}
		if (HODOGMMDILM != FAGMGGJEEDO.HODOGMMDILM)
		{
			return false;
		}
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (JMDOGCNAFMP != FAGMGGJEEDO.JMDOGCNAFMP)
		{
			return false;
		}
		if (CMGDJDCOBPC != FAGMGGJEEDO.CMGDJDCOBPC)
		{
			return false;
		}
		if (CHOFOKAMPCI != FAGMGGJEEDO.CHOFOKAMPCI)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public BPHOCOGDIAA()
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
		if (KJCIKGFCDEP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KJCIKGFCDEP);
		}
		if (HODOGMMDILM != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HODOGMMDILM);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (JMDOGCNAFMP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JMDOGCNAFMP);
		}
		if (CMGDJDCOBPC != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CMGDJDCOBPC);
		}
		if (CHOFOKAMPCI != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CHOFOKAMPCI);
		}
		return num;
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
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (KJCIKGFCDEP != 0)
		{
			num ^= KJCIKGFCDEP.GetHashCode();
		}
		if (HODOGMMDILM != 0)
		{
			num ^= HODOGMMDILM.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (JMDOGCNAFMP != 0)
		{
			num ^= JMDOGCNAFMP.GetHashCode();
		}
		if (CMGDJDCOBPC != 0)
		{
			num ^= CMGDJDCOBPC.GetHashCode();
		}
		if (CHOFOKAMPCI != 0)
		{
			num ^= CHOFOKAMPCI.GetHashCode();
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
		if (KJCIKGFCDEP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(KJCIKGFCDEP);
		}
		if (HODOGMMDILM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(HODOGMMDILM);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (JMDOGCNAFMP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(JMDOGCNAFMP);
		}
		if (CMGDJDCOBPC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteInt32(CMGDJDCOBPC);
		}
		if (CHOFOKAMPCI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteInt32(CHOFOKAMPCI);
		}
	}

	[DebuggerNonUserCode]
	public BPHOCOGDIAA(BPHOCOGDIAA FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		ICFBKCJAPOK = FAGMGGJEEDO.ICFBKCJAPOK;
		EKALFHABLPK = FAGMGGJEEDO.EKALFHABLPK;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		GGPPNOAHPBE = FAGMGGJEEDO.GGPPNOAHPBE;
		MFLIJOJDIPG = FAGMGGJEEDO.MFLIJOJDIPG;
		NFOPLGJICOM = FAGMGGJEEDO.NFOPLGJICOM;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BPHOCOGDIAA);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}
}
