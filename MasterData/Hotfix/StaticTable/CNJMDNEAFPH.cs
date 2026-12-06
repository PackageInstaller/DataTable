using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class CNJMDNEAFPH : FNJFJGIKAEC, IMessage<CNJMDNEAFPH>, IMessage, IEquatable<CNJMDNEAFPH>, IDeepCloneable<CNJMDNEAFPH>
{
	private static readonly MessageParser<CNJMDNEAFPH> MMNJJHHIGGP = new MessageParser<CNJMDNEAFPH>(() => new CNJMDNEAFPH());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int OBOKMIDMNPG = 2;

	private uint FJLGPGPDEOK;

	public const int CHEDCOPBKIJ = 3;

	private uint HKPADGPHPEB;

	public const int HGDPAEDOMCG = 4;

	private uint NPLJLMHKGDE;

	[DebuggerNonUserCode]
	public static MessageParser<CNJMDNEAFPH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RougeGunPoolReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint NKIOECJDMFF
	{
		get
		{
			return FJLGPGPDEOK;
		}
		set
		{
			FJLGPGPDEOK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint ADBLDOCDPHE
	{
		get
		{
			return HKPADGPHPEB;
		}
		set
		{
			HKPADGPHPEB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OIHOGHDOJED
	{
		get
		{
			return NPLJLMHKGDE;
		}
		set
		{
			NPLJLMHKGDE = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint OBKGDHPJEOC => NKIOECJDMFF;

	public uint LKPOPAFLPIP => ADBLDOCDPHE;

	public uint HKBKMKOIBMD => OIHOGHDOJED;

	[DebuggerNonUserCode]
	public void MergeFrom(CNJMDNEAFPH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.NKIOECJDMFF != 0)
			{
				NKIOECJDMFF = FAGMGGJEEDO.NKIOECJDMFF;
			}
			if (FAGMGGJEEDO.ADBLDOCDPHE != 0)
			{
				ADBLDOCDPHE = FAGMGGJEEDO.ADBLDOCDPHE;
			}
			if (FAGMGGJEEDO.OIHOGHDOJED != 0)
			{
				OIHOGHDOJED = FAGMGGJEEDO.OIHOGHDOJED;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CNJMDNEAFPH);
	}

	[DebuggerNonUserCode]
	public CNJMDNEAFPH(CNJMDNEAFPH FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		FJLGPGPDEOK = FAGMGGJEEDO.FJLGPGPDEOK;
		HKPADGPHPEB = FAGMGGJEEDO.HKPADGPHPEB;
		NPLJLMHKGDE = FAGMGGJEEDO.NPLJLMHKGDE;
	}

	[DebuggerNonUserCode]
	public CNJMDNEAFPH()
	{
	}

	[DebuggerNonUserCode]
	public CNJMDNEAFPH Clone()
	{
		return new CNJMDNEAFPH(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(CNJMDNEAFPH FAGMGGJEEDO)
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
		if (NKIOECJDMFF != FAGMGGJEEDO.NKIOECJDMFF)
		{
			return false;
		}
		if (ADBLDOCDPHE != FAGMGGJEEDO.ADBLDOCDPHE)
		{
			return false;
		}
		if (OIHOGHDOJED != FAGMGGJEEDO.OIHOGHDOJED)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (NKIOECJDMFF != 0)
		{
			num ^= NKIOECJDMFF.GetHashCode();
		}
		if (ADBLDOCDPHE != 0)
		{
			num ^= ADBLDOCDPHE.GetHashCode();
		}
		if (OIHOGHDOJED != 0)
		{
			num ^= OIHOGHDOJED.GetHashCode();
		}
		return num;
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
		if (NKIOECJDMFF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NKIOECJDMFF);
		}
		if (ADBLDOCDPHE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(ADBLDOCDPHE);
		}
		if (OIHOGHDOJED != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(OIHOGHDOJED);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (NKIOECJDMFF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NKIOECJDMFF);
		}
		if (ADBLDOCDPHE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ADBLDOCDPHE);
		}
		if (OIHOGHDOJED != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OIHOGHDOJED);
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
				NKIOECJDMFF = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				ADBLDOCDPHE = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				OIHOGHDOJED = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}
}
