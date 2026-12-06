using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class KANPPIMFNGK : FNJFJGIKAEC, IMessage<KANPPIMFNGK>, IMessage, IEquatable<KANPPIMFNGK>, IDeepCloneable<KANPPIMFNGK>
{
	private static readonly MessageParser<KANPPIMFNGK> MMNJJHHIGGP = new MessageParser<KANPPIMFNGK>(() => new KANPPIMFNGK());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MINENHPEAEA = 2;

	private uint CBJCEKMGAIJ;

	public const int DCPBEJHBOKP = 3;

	private uint KJOLJOOIPKM;

	public const int ANOIFKFAHCL = 4;

	private long CDPOKOCOBPH;

	public const int LKMFBFFEDAK = 5;

	private uint JIBLHLBHOCC;

	public const int CEDFCIFDKNH = 6;

	private uint HNODNBILEPF;

	public const int KDNDIOKOEIB = 7;

	private uint CCBJIGCMCBH;

	[DebuggerNonUserCode]
	public static MessageParser<KANPPIMFNGK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MultiWaveReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint HADLJHNHFNC
	{
		get
		{
			return CBJCEKMGAIJ;
		}
		set
		{
			CBJCEKMGAIJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MENOJKPEIKI
	{
		get
		{
			return KJOLJOOIPKM;
		}
		set
		{
			KJOLJOOIPKM = value;
		}
	}

	[DebuggerNonUserCode]
	public long AMGOCKEDBDE
	{
		get
		{
			return CDPOKOCOBPH;
		}
		set
		{
			CDPOKOCOBPH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GICFPAGICGE
	{
		get
		{
			return JIBLHLBHOCC;
		}
		set
		{
			JIBLHLBHOCC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LIBLKGEACBI
	{
		get
		{
			return HNODNBILEPF;
		}
		set
		{
			HNODNBILEPF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NLDIEBOKMDP
	{
		get
		{
			return CCBJIGCMCBH;
		}
		set
		{
			CCBJIGCMCBH = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint FCOKPLKDGLF => HADLJHNHFNC;

	public uint GMBJDMJJJJM => MENOJKPEIKI;

	public long EPLGFLLACCI => AMGOCKEDBDE;

	public uint AKLDKDNDKIP => GICFPAGICGE;

	public uint CEOICIIJGNG => LIBLKGEACBI;

	public uint AGIAEBKPEIM => NLDIEBOKMDP;

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KANPPIMFNGK);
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
				HADLJHNHFNC = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				MENOJKPEIKI = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				AMGOCKEDBDE = NJLELAOLJLP.ReadInt64();
				break;
			case 40u:
				GICFPAGICGE = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				LIBLKGEACBI = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				NLDIEBOKMDP = NJLELAOLJLP.ReadUInt32();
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
		if (HADLJHNHFNC != 0)
		{
			num ^= HADLJHNHFNC.GetHashCode();
		}
		if (MENOJKPEIKI != 0)
		{
			num ^= MENOJKPEIKI.GetHashCode();
		}
		if (AMGOCKEDBDE != 0L)
		{
			num ^= AMGOCKEDBDE.GetHashCode();
		}
		if (GICFPAGICGE != 0)
		{
			num ^= GICFPAGICGE.GetHashCode();
		}
		if (LIBLKGEACBI != 0)
		{
			num ^= LIBLKGEACBI.GetHashCode();
		}
		if (NLDIEBOKMDP != 0)
		{
			num ^= NLDIEBOKMDP.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(KANPPIMFNGK FAGMGGJEEDO)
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
		if (HADLJHNHFNC != FAGMGGJEEDO.HADLJHNHFNC)
		{
			return false;
		}
		if (MENOJKPEIKI != FAGMGGJEEDO.MENOJKPEIKI)
		{
			return false;
		}
		if (AMGOCKEDBDE != FAGMGGJEEDO.AMGOCKEDBDE)
		{
			return false;
		}
		if (GICFPAGICGE != FAGMGGJEEDO.GICFPAGICGE)
		{
			return false;
		}
		if (LIBLKGEACBI != FAGMGGJEEDO.LIBLKGEACBI)
		{
			return false;
		}
		if (NLDIEBOKMDP != FAGMGGJEEDO.NLDIEBOKMDP)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (HADLJHNHFNC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(HADLJHNHFNC);
		}
		if (MENOJKPEIKI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(MENOJKPEIKI);
		}
		if (AMGOCKEDBDE != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt64(AMGOCKEDBDE);
		}
		if (GICFPAGICGE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(GICFPAGICGE);
		}
		if (LIBLKGEACBI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(LIBLKGEACBI);
		}
		if (NLDIEBOKMDP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(NLDIEBOKMDP);
		}
	}

	[DebuggerNonUserCode]
	public KANPPIMFNGK(KANPPIMFNGK FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		CBJCEKMGAIJ = FAGMGGJEEDO.CBJCEKMGAIJ;
		KJOLJOOIPKM = FAGMGGJEEDO.KJOLJOOIPKM;
		CDPOKOCOBPH = FAGMGGJEEDO.CDPOKOCOBPH;
		JIBLHLBHOCC = FAGMGGJEEDO.JIBLHLBHOCC;
		HNODNBILEPF = FAGMGGJEEDO.HNODNBILEPF;
		CCBJIGCMCBH = FAGMGGJEEDO.CCBJIGCMCBH;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (HADLJHNHFNC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HADLJHNHFNC);
		}
		if (MENOJKPEIKI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MENOJKPEIKI);
		}
		if (AMGOCKEDBDE != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(AMGOCKEDBDE);
		}
		if (GICFPAGICGE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GICFPAGICGE);
		}
		if (LIBLKGEACBI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LIBLKGEACBI);
		}
		if (NLDIEBOKMDP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLDIEBOKMDP);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public KANPPIMFNGK Clone()
	{
		return new KANPPIMFNGK(this);
	}

	[DebuggerNonUserCode]
	public KANPPIMFNGK()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KANPPIMFNGK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.HADLJHNHFNC != 0)
			{
				HADLJHNHFNC = FAGMGGJEEDO.HADLJHNHFNC;
			}
			if (FAGMGGJEEDO.MENOJKPEIKI != 0)
			{
				MENOJKPEIKI = FAGMGGJEEDO.MENOJKPEIKI;
			}
			if (FAGMGGJEEDO.AMGOCKEDBDE != 0L)
			{
				AMGOCKEDBDE = FAGMGGJEEDO.AMGOCKEDBDE;
			}
			if (FAGMGGJEEDO.GICFPAGICGE != 0)
			{
				GICFPAGICGE = FAGMGGJEEDO.GICFPAGICGE;
			}
			if (FAGMGGJEEDO.LIBLKGEACBI != 0)
			{
				LIBLKGEACBI = FAGMGGJEEDO.LIBLKGEACBI;
			}
			if (FAGMGGJEEDO.NLDIEBOKMDP != 0)
			{
				NLDIEBOKMDP = FAGMGGJEEDO.NLDIEBOKMDP;
			}
		}
	}
}
