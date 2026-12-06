using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class APBFLAHCNOJ : FNJFJGIKAEC, IMessage<APBFLAHCNOJ>, IMessage, IEquatable<APBFLAHCNOJ>, IDeepCloneable<APBFLAHCNOJ>
{
	private static readonly MessageParser<APBFLAHCNOJ> MMNJJHHIGGP = new MessageParser<APBFLAHCNOJ>(() => new APBFLAHCNOJ());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MJKOOOBKBDP = 2;

	private JPKBLHJDOAI KCBCLDAGKAK;

	public const int NPCOJIHOKLE = 3;

	private bool FEHHDMBCKJJ;

	public const int KHJLDEGMBPK = 4;

	private uint NONADLJIBJH;

	public const int DONMNAHAPEF = 5;

	private uint KIADFIHEBOA;

	[DebuggerNonUserCode]
	public static MessageParser<APBFLAHCNOJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsTechEffectReflection.Descriptor.MessageTypes.get_Item(0);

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
	public bool KOACLLMLLDM
	{
		get
		{
			return FEHHDMBCKJJ;
		}
		set
		{
			FEHHDMBCKJJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IEHIOEDNFAH
	{
		get
		{
			return NONADLJIBJH;
		}
		set
		{
			NONADLJIBJH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint EAJIPAJNGOG
	{
		get
		{
			return KIADFIHEBOA;
		}
		set
		{
			KIADFIHEBOA = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI CKDEHPPKOEB => OMIBMHHMEMM;

	public bool KDFGAJJNBGD => KOACLLMLLDM;

	public uint HDLBLNMJEIF => IEHIOEDNFAH;

	public uint EMOKBDNACKN => EAJIPAJNGOG;

	[DebuggerNonUserCode]
	public APBFLAHCNOJ Clone()
	{
		return new APBFLAHCNOJ(this);
	}

	[DebuggerNonUserCode]
	public APBFLAHCNOJ(APBFLAHCNOJ FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		OMIBMHHMEMM = ((FAGMGGJEEDO.KCBCLDAGKAK != null) ? FAGMGGJEEDO.OMIBMHHMEMM.Clone() : null);
		FEHHDMBCKJJ = FAGMGGJEEDO.FEHHDMBCKJJ;
		NONADLJIBJH = FAGMGGJEEDO.NONADLJIBJH;
		KIADFIHEBOA = FAGMGGJEEDO.KIADFIHEBOA;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as APBFLAHCNOJ);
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
		if (KCBCLDAGKAK != null)
		{
			num ^= OMIBMHHMEMM.GetHashCode();
		}
		if (KOACLLMLLDM)
		{
			num ^= KOACLLMLLDM.GetHashCode();
		}
		if (IEHIOEDNFAH != 0)
		{
			num ^= IEHIOEDNFAH.GetHashCode();
		}
		if (EAJIPAJNGOG != 0)
		{
			num ^= EAJIPAJNGOG.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public APBFLAHCNOJ()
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
		if (KCBCLDAGKAK != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(OMIBMHHMEMM);
		}
		if (KOACLLMLLDM)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteBool(KOACLLMLLDM);
		}
		if (IEHIOEDNFAH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(IEHIOEDNFAH);
		}
		if (EAJIPAJNGOG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(EAJIPAJNGOG);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(APBFLAHCNOJ FAGMGGJEEDO)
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
		if (!object.Equals(OMIBMHHMEMM, FAGMGGJEEDO.OMIBMHHMEMM))
		{
			return false;
		}
		if (KOACLLMLLDM != FAGMGGJEEDO.KOACLLMLLDM)
		{
			return false;
		}
		if (IEHIOEDNFAH != FAGMGGJEEDO.IEHIOEDNFAH)
		{
			return false;
		}
		if (EAJIPAJNGOG != FAGMGGJEEDO.EAJIPAJNGOG)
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
				if (KCBCLDAGKAK == null)
				{
					KCBCLDAGKAK = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(KCBCLDAGKAK);
				break;
			case 24u:
				KOACLLMLLDM = NJLELAOLJLP.ReadBool();
				break;
			case 32u:
				IEHIOEDNFAH = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				EAJIPAJNGOG = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(APBFLAHCNOJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.KCBCLDAGKAK != null)
		{
			if (KCBCLDAGKAK == null)
			{
				KCBCLDAGKAK = new JPKBLHJDOAI();
			}
			OMIBMHHMEMM.MergeFrom(FAGMGGJEEDO.OMIBMHHMEMM);
		}
		if (FAGMGGJEEDO.KOACLLMLLDM)
		{
			KOACLLMLLDM = FAGMGGJEEDO.KOACLLMLLDM;
		}
		if (FAGMGGJEEDO.IEHIOEDNFAH != 0)
		{
			IEHIOEDNFAH = FAGMGGJEEDO.IEHIOEDNFAH;
		}
		if (FAGMGGJEEDO.EAJIPAJNGOG != 0)
		{
			EAJIPAJNGOG = FAGMGGJEEDO.EAJIPAJNGOG;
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
		if (KCBCLDAGKAK != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OMIBMHHMEMM);
		}
		if (KOACLLMLLDM)
		{
			num += 2;
		}
		if (IEHIOEDNFAH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IEHIOEDNFAH);
		}
		if (EAJIPAJNGOG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EAJIPAJNGOG);
		}
		return num;
	}
}
