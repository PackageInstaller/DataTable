using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class MNHGHJKGFCC : FNJFJGIKAEC, IMessage<MNHGHJKGFCC>, IMessage, IEquatable<MNHGHJKGFCC>, IDeepCloneable<MNHGHJKGFCC>
{
	private static readonly MessageParser<MNHGHJKGFCC> MMNJJHHIGGP = new MessageParser<MNHGHJKGFCC>(() => new MNHGHJKGFCC());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int FHBEEMLBPNG = 2;

	private uint POMAHLCINJL;

	public const int CHEDCOPBKIJ = 3;

	private uint HKPADGPHPEB;

	public const int PLPHHLANONE = 4;

	private uint HHGPMCPFEOL;

	public const int OODCHGCGOLB = 5;

	private uint DCEIDFAOBHG;

	[DebuggerNonUserCode]
	public static MessageParser<MNHGHJKGFCC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DungeonBuffCharReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint ODMDPNKDPKP
	{
		get
		{
			return POMAHLCINJL;
		}
		set
		{
			POMAHLCINJL = value;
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
	public uint NFFKJPBFJEF
	{
		get
		{
			return HHGPMCPFEOL;
		}
		set
		{
			HHGPMCPFEOL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LNNKDBJPAPJ
	{
		get
		{
			return DCEIDFAOBHG;
		}
		set
		{
			DCEIDFAOBHG = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint MNMIAJJFJOP => ODMDPNKDPKP;

	public uint LKPOPAFLPIP => ADBLDOCDPHE;

	public uint NPHIFIMDPEA => NFFKJPBFJEF;

	public uint MJBGOAHCLND => LNNKDBJPAPJ;

	[DebuggerNonUserCode]
	public MNHGHJKGFCC Clone()
	{
		return new MNHGHJKGFCC(this);
	}

	[DebuggerNonUserCode]
	public MNHGHJKGFCC(MNHGHJKGFCC FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		POMAHLCINJL = FAGMGGJEEDO.POMAHLCINJL;
		HKPADGPHPEB = FAGMGGJEEDO.HKPADGPHPEB;
		HHGPMCPFEOL = FAGMGGJEEDO.HHGPMCPFEOL;
		DCEIDFAOBHG = FAGMGGJEEDO.DCEIDFAOBHG;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (ODMDPNKDPKP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ODMDPNKDPKP);
		}
		if (ADBLDOCDPHE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ADBLDOCDPHE);
		}
		if (NFFKJPBFJEF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NFFKJPBFJEF);
		}
		if (LNNKDBJPAPJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LNNKDBJPAPJ);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MNHGHJKGFCC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.ODMDPNKDPKP != 0)
			{
				ODMDPNKDPKP = FAGMGGJEEDO.ODMDPNKDPKP;
			}
			if (FAGMGGJEEDO.ADBLDOCDPHE != 0)
			{
				ADBLDOCDPHE = FAGMGGJEEDO.ADBLDOCDPHE;
			}
			if (FAGMGGJEEDO.NFFKJPBFJEF != 0)
			{
				NFFKJPBFJEF = FAGMGGJEEDO.NFFKJPBFJEF;
			}
			if (FAGMGGJEEDO.LNNKDBJPAPJ != 0)
			{
				LNNKDBJPAPJ = FAGMGGJEEDO.LNNKDBJPAPJ;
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
		if (ODMDPNKDPKP != 0)
		{
			num ^= ODMDPNKDPKP.GetHashCode();
		}
		if (ADBLDOCDPHE != 0)
		{
			num ^= ADBLDOCDPHE.GetHashCode();
		}
		if (NFFKJPBFJEF != 0)
		{
			num ^= NFFKJPBFJEF.GetHashCode();
		}
		if (LNNKDBJPAPJ != 0)
		{
			num ^= LNNKDBJPAPJ.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MNHGHJKGFCC);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (ODMDPNKDPKP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(ODMDPNKDPKP);
		}
		if (ADBLDOCDPHE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(ADBLDOCDPHE);
		}
		if (NFFKJPBFJEF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(NFFKJPBFJEF);
		}
		if (LNNKDBJPAPJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(LNNKDBJPAPJ);
		}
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
				ODMDPNKDPKP = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				ADBLDOCDPHE = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				NFFKJPBFJEF = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				LNNKDBJPAPJ = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(MNHGHJKGFCC FAGMGGJEEDO)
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
		if (ODMDPNKDPKP != FAGMGGJEEDO.ODMDPNKDPKP)
		{
			return false;
		}
		if (ADBLDOCDPHE != FAGMGGJEEDO.ADBLDOCDPHE)
		{
			return false;
		}
		if (NFFKJPBFJEF != FAGMGGJEEDO.NFFKJPBFJEF)
		{
			return false;
		}
		if (LNNKDBJPAPJ != FAGMGGJEEDO.LNNKDBJPAPJ)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public MNHGHJKGFCC()
	{
	}
}
