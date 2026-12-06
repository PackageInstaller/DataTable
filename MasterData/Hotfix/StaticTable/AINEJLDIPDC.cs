using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class AINEJLDIPDC : FNJFJGIKAEC, IMessage<AINEJLDIPDC>, IMessage, IEquatable<AINEJLDIPDC>, IDeepCloneable<AINEJLDIPDC>
{
	private static readonly MessageParser<AINEJLDIPDC> MMNJJHHIGGP = new MessageParser<AINEJLDIPDC>(() => new AINEJLDIPDC());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int FPKJGMFJIID = 2;

	private uint PJKNLKLMBEO;

	public const int OAAKFPOGJHI = 3;

	private uint MFFLIAICHKO;

	public const int BGOOFFBANPG = 4;

	private uint NIBHLBCHMEJ;

	public const int AAMJJOMEJFG = 5;

	private JPKBLHJDOAI MOEKIDKPNOO;

	[DebuggerNonUserCode]
	public static MessageParser<AINEJLDIPDC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyCookDailyReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint JIPCCPADALL
	{
		get
		{
			return PJKNLKLMBEO;
		}
		set
		{
			PJKNLKLMBEO = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IAOIDHFJDFI
	{
		get
		{
			return MFFLIAICHKO;
		}
		set
		{
			MFFLIAICHKO = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DCPKOHGAGFB
	{
		get
		{
			return NIBHLBCHMEJ;
		}
		set
		{
			NIBHLBCHMEJ = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI PAJCOGMGFAF
	{
		get
		{
			return MOEKIDKPNOO;
		}
		set
		{
			MOEKIDKPNOO = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint NPFIMMGKEMM => JIPCCPADALL;

	public uint JFBIHLDPBLD => IAOIDHFJDFI;

	public uint NLFIDFJFIHP => DCPKOHGAGFB;

	public JPKBLHJDOAI GEKCIAINONG => PAJCOGMGFAF;

	[DebuggerNonUserCode]
	public bool Equals(AINEJLDIPDC FAGMGGJEEDO)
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
		if (JIPCCPADALL != FAGMGGJEEDO.JIPCCPADALL)
		{
			return false;
		}
		if (IAOIDHFJDFI != FAGMGGJEEDO.IAOIDHFJDFI)
		{
			return false;
		}
		if (DCPKOHGAGFB != FAGMGGJEEDO.DCPKOHGAGFB)
		{
			return false;
		}
		if (!object.Equals(PAJCOGMGFAF, FAGMGGJEEDO.PAJCOGMGFAF))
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
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (JIPCCPADALL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JIPCCPADALL);
		}
		if (IAOIDHFJDFI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IAOIDHFJDFI);
		}
		if (DCPKOHGAGFB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DCPKOHGAGFB);
		}
		if (MOEKIDKPNOO != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PAJCOGMGFAF);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public AINEJLDIPDC(AINEJLDIPDC FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		PJKNLKLMBEO = FAGMGGJEEDO.PJKNLKLMBEO;
		MFFLIAICHKO = FAGMGGJEEDO.MFFLIAICHKO;
		NIBHLBCHMEJ = FAGMGGJEEDO.NIBHLBCHMEJ;
		PAJCOGMGFAF = ((FAGMGGJEEDO.MOEKIDKPNOO != null) ? FAGMGGJEEDO.PAJCOGMGFAF.Clone() : null);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AINEJLDIPDC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.JIPCCPADALL != 0)
		{
			JIPCCPADALL = FAGMGGJEEDO.JIPCCPADALL;
		}
		if (FAGMGGJEEDO.IAOIDHFJDFI != 0)
		{
			IAOIDHFJDFI = FAGMGGJEEDO.IAOIDHFJDFI;
		}
		if (FAGMGGJEEDO.DCPKOHGAGFB != 0)
		{
			DCPKOHGAGFB = FAGMGGJEEDO.DCPKOHGAGFB;
		}
		if (FAGMGGJEEDO.MOEKIDKPNOO != null)
		{
			if (MOEKIDKPNOO == null)
			{
				MOEKIDKPNOO = new JPKBLHJDOAI();
			}
			PAJCOGMGFAF.MergeFrom(FAGMGGJEEDO.PAJCOGMGFAF);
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
		if (JIPCCPADALL != 0)
		{
			num ^= JIPCCPADALL.GetHashCode();
		}
		if (IAOIDHFJDFI != 0)
		{
			num ^= IAOIDHFJDFI.GetHashCode();
		}
		if (DCPKOHGAGFB != 0)
		{
			num ^= DCPKOHGAGFB.GetHashCode();
		}
		if (MOEKIDKPNOO != null)
		{
			num ^= PAJCOGMGFAF.GetHashCode();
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
		if (JIPCCPADALL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(JIPCCPADALL);
		}
		if (IAOIDHFJDFI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(IAOIDHFJDFI);
		}
		if (DCPKOHGAGFB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(DCPKOHGAGFB);
		}
		if (MOEKIDKPNOO != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(PAJCOGMGFAF);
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
				JIPCCPADALL = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				IAOIDHFJDFI = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				DCPKOHGAGFB = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				if (MOEKIDKPNOO == null)
				{
					MOEKIDKPNOO = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(MOEKIDKPNOO);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public AINEJLDIPDC Clone()
	{
		return new AINEJLDIPDC(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AINEJLDIPDC);
	}

	[DebuggerNonUserCode]
	public AINEJLDIPDC()
	{
	}
}
