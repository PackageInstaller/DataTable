using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class IPEDGPPILMM : FNJFJGIKAEC, IMessage<IPEDGPPILMM>, IMessage, IEquatable<IPEDGPPILMM>, IDeepCloneable<IPEDGPPILMM>
{
	private static readonly MessageParser<IPEDGPPILMM> MMNJJHHIGGP = new MessageParser<IPEDGPPILMM>(() => new IPEDGPPILMM());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int HIBKJHLILPE = 2;

	private uint GMHKEPJKMIJ;

	public const int FIPPJLNGBLK = 3;

	private int GOFLCMHHJFJ;

	[DebuggerNonUserCode]
	public static MessageParser<IPEDGPPILMM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovAttrConfigReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint AHJPDMPGKDO
	{
		get
		{
			return GMHKEPJKMIJ;
		}
		set
		{
			GMHKEPJKMIJ = value;
		}
	}

	[DebuggerNonUserCode]
	public int KCMMMOBEFAA
	{
		get
		{
			return GOFLCMHHJFJ;
		}
		set
		{
			GOFLCMHHJFJ = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint OJJCJLIKPDE => AHJPDMPGKDO;

	public int ELPJJKIHGKB => KCMMMOBEFAA;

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
		if (AHJPDMPGKDO != 0)
		{
			num ^= AHJPDMPGKDO.GetHashCode();
		}
		if (KCMMMOBEFAA != 0)
		{
			num ^= KCMMMOBEFAA.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IPEDGPPILMM);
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
				AHJPDMPGKDO = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				KCMMMOBEFAA = NJLELAOLJLP.ReadInt32();
				break;
			}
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
		if (AHJPDMPGKDO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AHJPDMPGKDO);
		}
		if (KCMMMOBEFAA != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(KCMMMOBEFAA);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IPEDGPPILMM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.AHJPDMPGKDO != 0)
			{
				AHJPDMPGKDO = FAGMGGJEEDO.AHJPDMPGKDO;
			}
			if (FAGMGGJEEDO.KCMMMOBEFAA != 0)
			{
				KCMMMOBEFAA = FAGMGGJEEDO.KCMMMOBEFAA;
			}
		}
	}

	[DebuggerNonUserCode]
	public IPEDGPPILMM Clone()
	{
		return new IPEDGPPILMM(this);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public IPEDGPPILMM()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(IPEDGPPILMM FAGMGGJEEDO)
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
		if (AHJPDMPGKDO != FAGMGGJEEDO.AHJPDMPGKDO)
		{
			return false;
		}
		if (KCMMMOBEFAA != FAGMGGJEEDO.KCMMMOBEFAA)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public IPEDGPPILMM(IPEDGPPILMM FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GMHKEPJKMIJ = FAGMGGJEEDO.GMHKEPJKMIJ;
		GOFLCMHHJFJ = FAGMGGJEEDO.GOFLCMHHJFJ;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (AHJPDMPGKDO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(AHJPDMPGKDO);
		}
		if (KCMMMOBEFAA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(KCMMMOBEFAA);
		}
	}
}
