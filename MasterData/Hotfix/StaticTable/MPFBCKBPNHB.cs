using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class MPFBCKBPNHB : FNJFJGIKAEC, IMessage<MPFBCKBPNHB>, IMessage, IEquatable<MPFBCKBPNHB>, IDeepCloneable<MPFBCKBPNHB>
{
	private static readonly MessageParser<MPFBCKBPNHB> MMNJJHHIGGP = new MessageParser<MPFBCKBPNHB>(() => new MPFBCKBPNHB());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int NHMABELFPJO = 2;

	private JPKBLHJDOAI IGJDDNBNKLN;

	public const int ICAKMBDNMDC = 3;

	private int CLGDMHEMBDF;

	[DebuggerNonUserCode]
	public static MessageParser<MPFBCKBPNHB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsEnemyLevelShowReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int MPFFJJJMIIB
	{
		get
		{
			return CLGDMHEMBDF;
		}
		set
		{
			CLGDMHEMBDF = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI EOMLLKAFFJM => KBLHIALEANI;

	public int MBJGKGONOEP => MPFFJJJMIIB;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(MPFBCKBPNHB FAGMGGJEEDO)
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
		if (!object.Equals(KBLHIALEANI, FAGMGGJEEDO.KBLHIALEANI))
		{
			return false;
		}
		if (MPFFJJJMIIB != FAGMGGJEEDO.MPFFJJJMIIB)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public MPFBCKBPNHB(MPFBCKBPNHB FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		KBLHIALEANI = ((FAGMGGJEEDO.IGJDDNBNKLN != null) ? FAGMGGJEEDO.KBLHIALEANI.Clone() : null);
		CLGDMHEMBDF = FAGMGGJEEDO.CLGDMHEMBDF;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MPFBCKBPNHB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.IGJDDNBNKLN != null)
		{
			if (IGJDDNBNKLN == null)
			{
				IGJDDNBNKLN = new JPKBLHJDOAI();
			}
			KBLHIALEANI.MergeFrom(FAGMGGJEEDO.KBLHIALEANI);
		}
		if (FAGMGGJEEDO.MPFFJJJMIIB != 0)
		{
			MPFFJJJMIIB = FAGMGGJEEDO.MPFFJJJMIIB;
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (IGJDDNBNKLN != null)
		{
			num ^= KBLHIALEANI.GetHashCode();
		}
		if (MPFFJJJMIIB != 0)
		{
			num ^= MPFFJJJMIIB.GetHashCode();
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
		if (IGJDDNBNKLN != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(KBLHIALEANI);
		}
		if (MPFFJJJMIIB != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MPFFJJJMIIB);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MPFBCKBPNHB);
	}

	[DebuggerNonUserCode]
	public MPFBCKBPNHB Clone()
	{
		return new MPFBCKBPNHB(this);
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
				if (IGJDDNBNKLN == null)
				{
					IGJDDNBNKLN = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(IGJDDNBNKLN);
				break;
			case 24u:
				MPFFJJJMIIB = NJLELAOLJLP.ReadInt32();
				break;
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
		if (IGJDDNBNKLN != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(KBLHIALEANI);
		}
		if (MPFFJJJMIIB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(MPFFJJJMIIB);
		}
	}

	[DebuggerNonUserCode]
	public MPFBCKBPNHB()
	{
	}
}
