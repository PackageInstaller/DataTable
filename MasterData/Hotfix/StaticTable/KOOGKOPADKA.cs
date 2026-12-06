using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class KOOGKOPADKA : FNJFJGIKAEC, IMessage<KOOGKOPADKA>, IMessage, IEquatable<KOOGKOPADKA>, IDeepCloneable<KOOGKOPADKA>
{
	private static readonly MessageParser<KOOGKOPADKA> MMNJJHHIGGP = new MessageParser<KOOGKOPADKA>(() => new KOOGKOPADKA());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int MJKOOOBKBDP = 3;

	private JPKBLHJDOAI KCBCLDAGKAK;

	public const int PIFOHCLBJGF = 4;

	private bool MHJJIDKKMGD;

	public const int KODBACAHHNN = 5;

	private uint MMELBPOPIKE;

	public const int AEFLNCGNPNG = 6;

	private uint KFFNMHBEAIC;

	[DebuggerNonUserCode]
	public static MessageParser<KOOGKOPADKA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RichmanMapGridReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI OMIBMHHMEMM
	{
		get
		{
			return KCBCLDAGKAK;
		}
		set
		{
			KCBCLDAGKAK = value;
		}
	}

	[DebuggerNonUserCode]
	public bool AOJLKMGGJCD
	{
		get
		{
			return MHJJIDKKMGD;
		}
		set
		{
			MHJJIDKKMGD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HKNPMDEDDLE
	{
		get
		{
			return MMELBPOPIKE;
		}
		set
		{
			MMELBPOPIKE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DGHHDPMHDAG
	{
		get
		{
			return KFFNMHBEAIC;
		}
		set
		{
			KFFNMHBEAIC = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public JPKBLHJDOAI CKDEHPPKOEB => OMIBMHHMEMM;

	public bool KKPPGNAGBME => AOJLKMGGJCD;

	public uint HFNENAHFCDM => HKNPMDEDDLE;

	public uint NMNEGHKEJHB => DGHHDPMHDAG;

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
		if (KCBCLDAGKAK != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OMIBMHHMEMM);
		}
		if (AOJLKMGGJCD)
		{
			num += 2;
		}
		if (HKNPMDEDDLE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HKNPMDEDDLE);
		}
		if (DGHHDPMHDAG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DGHHDPMHDAG);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public KOOGKOPADKA Clone()
	{
		return new KOOGKOPADKA(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KOOGKOPADKA FAGMGGJEEDO)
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
		if (FAGMGGJEEDO.KCBCLDAGKAK != null)
		{
			if (KCBCLDAGKAK == null)
			{
				KCBCLDAGKAK = new JPKBLHJDOAI();
			}
			OMIBMHHMEMM.MergeFrom(FAGMGGJEEDO.OMIBMHHMEMM);
		}
		if (FAGMGGJEEDO.AOJLKMGGJCD)
		{
			AOJLKMGGJCD = FAGMGGJEEDO.AOJLKMGGJCD;
		}
		if (FAGMGGJEEDO.HKNPMDEDDLE != 0)
		{
			HKNPMDEDDLE = FAGMGGJEEDO.HKNPMDEDDLE;
		}
		if (FAGMGGJEEDO.DGHHDPMHDAG != 0)
		{
			DGHHDPMHDAG = FAGMGGJEEDO.DGHHDPMHDAG;
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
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
		if (KCBCLDAGKAK != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(OMIBMHHMEMM);
		}
		if (AOJLKMGGJCD)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteBool(AOJLKMGGJCD);
		}
		if (HKNPMDEDDLE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(HKNPMDEDDLE);
		}
		if (DGHHDPMHDAG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(DGHHDPMHDAG);
		}
	}

	[DebuggerNonUserCode]
	public KOOGKOPADKA(KOOGKOPADKA FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		OMIBMHHMEMM = ((FAGMGGJEEDO.KCBCLDAGKAK != null) ? FAGMGGJEEDO.OMIBMHHMEMM.Clone() : null);
		MHJJIDKKMGD = FAGMGGJEEDO.MHJJIDKKMGD;
		MMELBPOPIKE = FAGMGGJEEDO.MMELBPOPIKE;
		KFFNMHBEAIC = FAGMGGJEEDO.KFFNMHBEAIC;
	}

	[DebuggerNonUserCode]
	public bool Equals(KOOGKOPADKA FAGMGGJEEDO)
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
		if (!object.Equals(OMIBMHHMEMM, FAGMGGJEEDO.OMIBMHHMEMM))
		{
			return false;
		}
		if (AOJLKMGGJCD != FAGMGGJEEDO.AOJLKMGGJCD)
		{
			return false;
		}
		if (HKNPMDEDDLE != FAGMGGJEEDO.HKNPMDEDDLE)
		{
			return false;
		}
		if (DGHHDPMHDAG != FAGMGGJEEDO.DGHHDPMHDAG)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public KOOGKOPADKA()
	{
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
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (KCBCLDAGKAK != null)
		{
			num ^= OMIBMHHMEMM.GetHashCode();
		}
		if (AOJLKMGGJCD)
		{
			num ^= AOJLKMGGJCD.GetHashCode();
		}
		if (HKNPMDEDDLE != 0)
		{
			num ^= HKNPMDEDDLE.GetHashCode();
		}
		if (DGHHDPMHDAG != 0)
		{
			num ^= DGHHDPMHDAG.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KOOGKOPADKA);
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
				if (KCBCLDAGKAK == null)
				{
					KCBCLDAGKAK = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(KCBCLDAGKAK);
				break;
			case 32u:
				AOJLKMGGJCD = NJLELAOLJLP.ReadBool();
				break;
			case 40u:
				HKNPMDEDDLE = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				DGHHDPMHDAG = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}
}
