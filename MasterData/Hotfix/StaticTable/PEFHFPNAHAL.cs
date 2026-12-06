using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class PEFHFPNAHAL : FNJFJGIKAEC, IMessage<PEFHFPNAHAL>, IMessage, IEquatable<PEFHFPNAHAL>, IDeepCloneable<PEFHFPNAHAL>
{
	private static readonly MessageParser<PEFHFPNAHAL> MMNJJHHIGGP = new MessageParser<PEFHFPNAHAL>(() => new PEFHFPNAHAL());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int EOBIONJBEKH = 2;

	private uint GOCJKEIGAMF;

	public const int FGFEOLPOEKA = 3;

	private int BDIFCOGBKMD;

	public const int KOGPJNLPIAP = 4;

	private int BCPDAICIHKG;

	public const int IIDHFBEMBFH = 5;

	private uint KKLOEGMIPPA;

	public const int HKKKCBGPEBO = 6;

	private uint FEJJBALAEIF;

	public const int FKLHDLLEHPG = 7;

	private uint PGDKFNONDOL;

	[DebuggerNonUserCode]
	public static MessageParser<PEFHFPNAHAL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneCameraMouldReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint BHKOIFOOOLB
	{
		get
		{
			return GOCJKEIGAMF;
		}
		set
		{
			GOCJKEIGAMF = value;
		}
	}

	[DebuggerNonUserCode]
	public int LFBGOBBCKDE
	{
		get
		{
			return BDIFCOGBKMD;
		}
		set
		{
			BDIFCOGBKMD = value;
		}
	}

	[DebuggerNonUserCode]
	public int IOGPPMLPBDE
	{
		get
		{
			return BCPDAICIHKG;
		}
		set
		{
			BCPDAICIHKG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint EEHHHEGCGAC
	{
		get
		{
			return KKLOEGMIPPA;
		}
		set
		{
			KKLOEGMIPPA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GMMDDKGEFAI
	{
		get
		{
			return FEJJBALAEIF;
		}
		set
		{
			FEJJBALAEIF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OLDBKKCBFCE
	{
		get
		{
			return PGDKFNONDOL;
		}
		set
		{
			PGDKFNONDOL = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint FACMABGMPMI => BHKOIFOOOLB;

	public int JKGKBGCPPDN => LFBGOBBCKDE;

	public int FMDDONDECMJ => IOGPPMLPBDE;

	public uint OAEKOHMPPFP => EEHHHEGCGAC;

	public uint OFEAMDIDEMG => GMMDDKGEFAI;

	public uint FNOCOEMHNBG => OLDBKKCBFCE;

	[DebuggerNonUserCode]
	public bool Equals(PEFHFPNAHAL FAGMGGJEEDO)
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
		if (BHKOIFOOOLB != FAGMGGJEEDO.BHKOIFOOOLB)
		{
			return false;
		}
		if (LFBGOBBCKDE != FAGMGGJEEDO.LFBGOBBCKDE)
		{
			return false;
		}
		if (IOGPPMLPBDE != FAGMGGJEEDO.IOGPPMLPBDE)
		{
			return false;
		}
		if (EEHHHEGCGAC != FAGMGGJEEDO.EEHHHEGCGAC)
		{
			return false;
		}
		if (GMMDDKGEFAI != FAGMGGJEEDO.GMMDDKGEFAI)
		{
			return false;
		}
		if (OLDBKKCBFCE != FAGMGGJEEDO.OLDBKKCBFCE)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PEFHFPNAHAL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.BHKOIFOOOLB != 0)
			{
				BHKOIFOOOLB = FAGMGGJEEDO.BHKOIFOOOLB;
			}
			if (FAGMGGJEEDO.LFBGOBBCKDE != 0)
			{
				LFBGOBBCKDE = FAGMGGJEEDO.LFBGOBBCKDE;
			}
			if (FAGMGGJEEDO.IOGPPMLPBDE != 0)
			{
				IOGPPMLPBDE = FAGMGGJEEDO.IOGPPMLPBDE;
			}
			if (FAGMGGJEEDO.EEHHHEGCGAC != 0)
			{
				EEHHHEGCGAC = FAGMGGJEEDO.EEHHHEGCGAC;
			}
			if (FAGMGGJEEDO.GMMDDKGEFAI != 0)
			{
				GMMDDKGEFAI = FAGMGGJEEDO.GMMDDKGEFAI;
			}
			if (FAGMGGJEEDO.OLDBKKCBFCE != 0)
			{
				OLDBKKCBFCE = FAGMGGJEEDO.OLDBKKCBFCE;
			}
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
				BHKOIFOOOLB = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				LFBGOBBCKDE = NJLELAOLJLP.ReadInt32();
				break;
			case 32u:
				IOGPPMLPBDE = NJLELAOLJLP.ReadInt32();
				break;
			case 40u:
				EEHHHEGCGAC = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				GMMDDKGEFAI = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				OLDBKKCBFCE = NJLELAOLJLP.ReadUInt32();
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
		if (BHKOIFOOOLB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BHKOIFOOOLB);
		}
		if (LFBGOBBCKDE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(LFBGOBBCKDE);
		}
		if (IOGPPMLPBDE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt32(IOGPPMLPBDE);
		}
		if (EEHHHEGCGAC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(EEHHHEGCGAC);
		}
		if (GMMDDKGEFAI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(GMMDDKGEFAI);
		}
		if (OLDBKKCBFCE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(OLDBKKCBFCE);
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public PEFHFPNAHAL(PEFHFPNAHAL FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GOCJKEIGAMF = FAGMGGJEEDO.GOCJKEIGAMF;
		BDIFCOGBKMD = FAGMGGJEEDO.BDIFCOGBKMD;
		BCPDAICIHKG = FAGMGGJEEDO.BCPDAICIHKG;
		KKLOEGMIPPA = FAGMGGJEEDO.KKLOEGMIPPA;
		FEJJBALAEIF = FAGMGGJEEDO.FEJJBALAEIF;
		PGDKFNONDOL = FAGMGGJEEDO.PGDKFNONDOL;
	}

	[DebuggerNonUserCode]
	public PEFHFPNAHAL Clone()
	{
		return new PEFHFPNAHAL(this);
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
		if (BHKOIFOOOLB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BHKOIFOOOLB);
		}
		if (LFBGOBBCKDE != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LFBGOBBCKDE);
		}
		if (IOGPPMLPBDE != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IOGPPMLPBDE);
		}
		if (EEHHHEGCGAC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EEHHHEGCGAC);
		}
		if (GMMDDKGEFAI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GMMDDKGEFAI);
		}
		if (OLDBKKCBFCE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OLDBKKCBFCE);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (BHKOIFOOOLB != 0)
		{
			num ^= BHKOIFOOOLB.GetHashCode();
		}
		if (LFBGOBBCKDE != 0)
		{
			num ^= LFBGOBBCKDE.GetHashCode();
		}
		if (IOGPPMLPBDE != 0)
		{
			num ^= IOGPPMLPBDE.GetHashCode();
		}
		if (EEHHHEGCGAC != 0)
		{
			num ^= EEHHHEGCGAC.GetHashCode();
		}
		if (GMMDDKGEFAI != 0)
		{
			num ^= GMMDDKGEFAI.GetHashCode();
		}
		if (OLDBKKCBFCE != 0)
		{
			num ^= OLDBKKCBFCE.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PEFHFPNAHAL);
	}

	[DebuggerNonUserCode]
	public PEFHFPNAHAL()
	{
	}
}
