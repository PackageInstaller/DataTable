using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class LEDGKOHOBNM : FNJFJGIKAEC, IMessage<LEDGKOHOBNM>, IMessage, IEquatable<LEDGKOHOBNM>, IDeepCloneable<LEDGKOHOBNM>
{
	private static readonly MessageParser<LEDGKOHOBNM> MMNJJHHIGGP = new MessageParser<LEDGKOHOBNM>(() => new LEDGKOHOBNM());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int KFFMBDJNKKP = 2;

	private uint EACCAJKCJAG;

	public const int HFNNGJHKBGA = 3;

	private uint OJOPFCGMGIM;

	public const int OAGMJJIGLHF = 4;

	private uint EMPOALIKOMG;

	public const int NHMABELFPJO = 5;

	private JPKBLHJDOAI IGJDDNBNKLN;

	public const int HOGMEJJAIEP = 6;

	private JPKBLHJDOAI KNEBLNABDHN;

	[DebuggerNonUserCode]
	public static MessageParser<LEDGKOHOBNM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EventWorldbossGunBuffReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint NEHAAJCANMG
	{
		get
		{
			return EACCAJKCJAG;
		}
		set
		{
			EACCAJKCJAG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IKFEJIEOGIP
	{
		get
		{
			return OJOPFCGMGIM;
		}
		set
		{
			OJOPFCGMGIM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MCECGOJNAPA
	{
		get
		{
			return EMPOALIKOMG;
		}
		set
		{
			EMPOALIKOMG = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI KBLHIALEANI
	{
		get
		{
			return IGJDDNBNKLN;
		}
		set
		{
			IGJDDNBNKLN = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI NAHBKGBIAMO
	{
		get
		{
			return KNEBLNABDHN;
		}
		set
		{
			KNEBLNABDHN = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint DJGPNFNMKKD => NEHAAJCANMG;

	public uint BGFEOLEEFFE => IKFEJIEOGIP;

	public uint MOELFJNGPDD => MCECGOJNAPA;

	public JPKBLHJDOAI EOMLLKAFFJM => KBLHIALEANI;

	public JPKBLHJDOAI FLEDMCFELLE => NAHBKGBIAMO;

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (NEHAAJCANMG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NEHAAJCANMG);
		}
		if (IKFEJIEOGIP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IKFEJIEOGIP);
		}
		if (MCECGOJNAPA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MCECGOJNAPA);
		}
		if (IGJDDNBNKLN != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(KBLHIALEANI);
		}
		if (KNEBLNABDHN != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NAHBKGBIAMO);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public LEDGKOHOBNM Clone()
	{
		return new LEDGKOHOBNM(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (NEHAAJCANMG != 0)
		{
			num ^= NEHAAJCANMG.GetHashCode();
		}
		if (IKFEJIEOGIP != 0)
		{
			num ^= IKFEJIEOGIP.GetHashCode();
		}
		if (MCECGOJNAPA != 0)
		{
			num ^= MCECGOJNAPA.GetHashCode();
		}
		if (IGJDDNBNKLN != null)
		{
			num ^= KBLHIALEANI.GetHashCode();
		}
		if (KNEBLNABDHN != null)
		{
			num ^= NAHBKGBIAMO.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LEDGKOHOBNM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.NEHAAJCANMG != 0)
		{
			NEHAAJCANMG = FAGMGGJEEDO.NEHAAJCANMG;
		}
		if (FAGMGGJEEDO.IKFEJIEOGIP != 0)
		{
			IKFEJIEOGIP = FAGMGGJEEDO.IKFEJIEOGIP;
		}
		if (FAGMGGJEEDO.MCECGOJNAPA != 0)
		{
			MCECGOJNAPA = FAGMGGJEEDO.MCECGOJNAPA;
		}
		if (FAGMGGJEEDO.IGJDDNBNKLN != null)
		{
			if (IGJDDNBNKLN == null)
			{
				IGJDDNBNKLN = new JPKBLHJDOAI();
			}
			KBLHIALEANI.MergeFrom(FAGMGGJEEDO.KBLHIALEANI);
		}
		if (FAGMGGJEEDO.KNEBLNABDHN != null)
		{
			if (KNEBLNABDHN == null)
			{
				KNEBLNABDHN = new JPKBLHJDOAI();
			}
			NAHBKGBIAMO.MergeFrom(FAGMGGJEEDO.NAHBKGBIAMO);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LEDGKOHOBNM);
	}

	[DebuggerNonUserCode]
	public LEDGKOHOBNM(LEDGKOHOBNM FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		EACCAJKCJAG = FAGMGGJEEDO.EACCAJKCJAG;
		OJOPFCGMGIM = FAGMGGJEEDO.OJOPFCGMGIM;
		EMPOALIKOMG = FAGMGGJEEDO.EMPOALIKOMG;
		KBLHIALEANI = ((FAGMGGJEEDO.IGJDDNBNKLN != null) ? FAGMGGJEEDO.KBLHIALEANI.Clone() : null);
		NAHBKGBIAMO = ((FAGMGGJEEDO.KNEBLNABDHN != null) ? FAGMGGJEEDO.NAHBKGBIAMO.Clone() : null);
	}

	[DebuggerNonUserCode]
	public bool Equals(LEDGKOHOBNM FAGMGGJEEDO)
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
		if (NEHAAJCANMG != FAGMGGJEEDO.NEHAAJCANMG)
		{
			return false;
		}
		if (IKFEJIEOGIP != FAGMGGJEEDO.IKFEJIEOGIP)
		{
			return false;
		}
		if (MCECGOJNAPA != FAGMGGJEEDO.MCECGOJNAPA)
		{
			return false;
		}
		if (!object.Equals(KBLHIALEANI, FAGMGGJEEDO.KBLHIALEANI))
		{
			return false;
		}
		if (!object.Equals(NAHBKGBIAMO, FAGMGGJEEDO.NAHBKGBIAMO))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public LEDGKOHOBNM()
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
		if (NEHAAJCANMG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NEHAAJCANMG);
		}
		if (IKFEJIEOGIP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(IKFEJIEOGIP);
		}
		if (MCECGOJNAPA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(MCECGOJNAPA);
		}
		if (IGJDDNBNKLN != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(KBLHIALEANI);
		}
		if (KNEBLNABDHN != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(NAHBKGBIAMO);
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
				NEHAAJCANMG = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				IKFEJIEOGIP = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				MCECGOJNAPA = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				if (IGJDDNBNKLN == null)
				{
					IGJDDNBNKLN = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(IGJDDNBNKLN);
				break;
			case 50u:
				if (KNEBLNABDHN == null)
				{
					KNEBLNABDHN = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(KNEBLNABDHN);
				break;
			}
		}
	}
}
