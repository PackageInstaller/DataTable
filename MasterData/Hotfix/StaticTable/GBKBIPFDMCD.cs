using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class GBKBIPFDMCD : FNJFJGIKAEC, IMessage<GBKBIPFDMCD>, IMessage, IEquatable<GBKBIPFDMCD>, IDeepCloneable<GBKBIPFDMCD>
{
	private static readonly MessageParser<GBKBIPFDMCD> MMNJJHHIGGP = new MessageParser<GBKBIPFDMCD>(() => new GBKBIPFDMCD());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int NCPNFIPGNKH = 2;

	private uint GBOPPIAIPMP;

	public const int MJKOOOBKBDP = 3;

	private JPKBLHJDOAI KCBCLDAGKAK;

	public const int FHADOHDFLLJ = 4;

	private uint KKPJEOEJGCA;

	public const int BKPHLGDFPCH = 5;

	private uint MJJOHABAGBH;

	[DebuggerNonUserCode]
	public static MessageParser<GBKBIPFDMCD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SupportSlotReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint JBIKOJNGKIP
	{
		get
		{
			return GBOPPIAIPMP;
		}
		set
		{
			GBOPPIAIPMP = value;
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
	public uint DPJOKHHKHBO
	{
		get
		{
			return KKPJEOEJGCA;
		}
		set
		{
			KKPJEOEJGCA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LBMALCOBPLO
	{
		get
		{
			return MJJOHABAGBH;
		}
		set
		{
			MJJOHABAGBH = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint CJKKIJMKKHP => JBIKOJNGKIP;

	public JPKBLHJDOAI CKDEHPPKOEB => OMIBMHHMEMM;

	public uint OJGDDMOBBKI => DPJOKHHKHBO;

	public uint DOOMPPCCIDO => LBMALCOBPLO;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (JBIKOJNGKIP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JBIKOJNGKIP);
		}
		if (KCBCLDAGKAK != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OMIBMHHMEMM);
		}
		if (DPJOKHHKHBO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DPJOKHHKHBO);
		}
		if (LBMALCOBPLO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LBMALCOBPLO);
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
			case 16u:
				JBIKOJNGKIP = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				if (KCBCLDAGKAK == null)
				{
					KCBCLDAGKAK = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(KCBCLDAGKAK);
				break;
			case 32u:
				DPJOKHHKHBO = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				LBMALCOBPLO = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public GBKBIPFDMCD(GBKBIPFDMCD FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GBOPPIAIPMP = FAGMGGJEEDO.GBOPPIAIPMP;
		OMIBMHHMEMM = ((FAGMGGJEEDO.KCBCLDAGKAK != null) ? FAGMGGJEEDO.OMIBMHHMEMM.Clone() : null);
		KKPJEOEJGCA = FAGMGGJEEDO.KKPJEOEJGCA;
		MJJOHABAGBH = FAGMGGJEEDO.MJJOHABAGBH;
	}

	[DebuggerNonUserCode]
	public GBKBIPFDMCD()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GBKBIPFDMCD);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (JBIKOJNGKIP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(JBIKOJNGKIP);
		}
		if (KCBCLDAGKAK != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(OMIBMHHMEMM);
		}
		if (DPJOKHHKHBO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(DPJOKHHKHBO);
		}
		if (LBMALCOBPLO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(LBMALCOBPLO);
		}
	}

	[DebuggerNonUserCode]
	public GBKBIPFDMCD Clone()
	{
		return new GBKBIPFDMCD(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (JBIKOJNGKIP != 0)
		{
			num ^= JBIKOJNGKIP.GetHashCode();
		}
		if (KCBCLDAGKAK != null)
		{
			num ^= OMIBMHHMEMM.GetHashCode();
		}
		if (DPJOKHHKHBO != 0)
		{
			num ^= DPJOKHHKHBO.GetHashCode();
		}
		if (LBMALCOBPLO != 0)
		{
			num ^= LBMALCOBPLO.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GBKBIPFDMCD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.JBIKOJNGKIP != 0)
		{
			JBIKOJNGKIP = FAGMGGJEEDO.JBIKOJNGKIP;
		}
		if (FAGMGGJEEDO.KCBCLDAGKAK != null)
		{
			if (KCBCLDAGKAK == null)
			{
				KCBCLDAGKAK = new JPKBLHJDOAI();
			}
			OMIBMHHMEMM.MergeFrom(FAGMGGJEEDO.OMIBMHHMEMM);
		}
		if (FAGMGGJEEDO.DPJOKHHKHBO != 0)
		{
			DPJOKHHKHBO = FAGMGGJEEDO.DPJOKHHKHBO;
		}
		if (FAGMGGJEEDO.LBMALCOBPLO != 0)
		{
			LBMALCOBPLO = FAGMGGJEEDO.LBMALCOBPLO;
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public bool Equals(GBKBIPFDMCD FAGMGGJEEDO)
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
		if (JBIKOJNGKIP != FAGMGGJEEDO.JBIKOJNGKIP)
		{
			return false;
		}
		if (!object.Equals(OMIBMHHMEMM, FAGMGGJEEDO.OMIBMHHMEMM))
		{
			return false;
		}
		if (DPJOKHHKHBO != FAGMGGJEEDO.DPJOKHHKHBO)
		{
			return false;
		}
		if (LBMALCOBPLO != FAGMGGJEEDO.LBMALCOBPLO)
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
}
