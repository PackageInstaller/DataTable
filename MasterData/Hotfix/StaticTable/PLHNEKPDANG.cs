using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class PLHNEKPDANG : FNJFJGIKAEC, IMessage<PLHNEKPDANG>, IMessage, IEquatable<PLHNEKPDANG>, IDeepCloneable<PLHNEKPDANG>
{
	private static readonly MessageParser<PLHNEKPDANG> MMNJJHHIGGP = new MessageParser<PLHNEKPDANG>(() => new PLHNEKPDANG());

	public const int KICAGGHHEDH = 1;

	private uint DDONIJOMODB;

	public const int ILEJJIMPNBD = 2;

	private uint KOBNEJAJKBI;

	public const int HACPFBHNCCD = 3;

	private uint KDMPBCGLGGC;

	public const int JDLADPFHODG = 4;

	private uint HJKDPODOJAO;

	public const int CJLGNNABDCC = 5;

	private uint AOJMFDNEOJJ;

	[DebuggerNonUserCode]
	public static MessageParser<PLHNEKPDANG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AffixPlanIdReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint PEPKONJCFGG
	{
		get
		{
			return DDONIJOMODB;
		}
		set
		{
			DDONIJOMODB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MCEJGJDFHEJ
	{
		get
		{
			return KOBNEJAJKBI;
		}
		set
		{
			KOBNEJAJKBI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint AMPEFCNGBGC
	{
		get
		{
			return KDMPBCGLGGC;
		}
		set
		{
			KDMPBCGLGGC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CMMAGECMFKA
	{
		get
		{
			return HJKDPODOJAO;
		}
		set
		{
			HJKDPODOJAO = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LLNDAMNENJO
	{
		get
		{
			return AOJMFDNEOJJ;
		}
		set
		{
			AOJMFDNEOJJ = value;
		}
	}

	public uint HBIJCDPMOOK => PEPKONJCFGG;

	public uint CALLIMIHOFG => MCEJGJDFHEJ;

	public uint PODCDMKNBKP => AMPEFCNGBGC;

	public uint CMGGGKLHBCD => CMMAGECMFKA;

	public uint JKEPMEDOOHA => LLNDAMNENJO;

	[DebuggerNonUserCode]
	public bool Equals(PLHNEKPDANG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (PEPKONJCFGG != FAGMGGJEEDO.PEPKONJCFGG)
		{
			return false;
		}
		if (MCEJGJDFHEJ != FAGMGGJEEDO.MCEJGJDFHEJ)
		{
			return false;
		}
		if (AMPEFCNGBGC != FAGMGGJEEDO.AMPEFCNGBGC)
		{
			return false;
		}
		if (CMMAGECMFKA != FAGMGGJEEDO.CMMAGECMFKA)
		{
			return false;
		}
		if (LLNDAMNENJO != FAGMGGJEEDO.LLNDAMNENJO)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (PEPKONJCFGG != 0)
		{
			num ^= PEPKONJCFGG.GetHashCode();
		}
		if (MCEJGJDFHEJ != 0)
		{
			num ^= MCEJGJDFHEJ.GetHashCode();
		}
		if (AMPEFCNGBGC != 0)
		{
			num ^= AMPEFCNGBGC.GetHashCode();
		}
		if (CMMAGECMFKA != 0)
		{
			num ^= CMMAGECMFKA.GetHashCode();
		}
		if (LLNDAMNENJO != 0)
		{
			num ^= LLNDAMNENJO.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (PEPKONJCFGG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(PEPKONJCFGG);
		}
		if (MCEJGJDFHEJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(MCEJGJDFHEJ);
		}
		if (AMPEFCNGBGC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(AMPEFCNGBGC);
		}
		if (CMMAGECMFKA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(CMMAGECMFKA);
		}
		if (LLNDAMNENJO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(LLNDAMNENJO);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PLHNEKPDANG);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (PEPKONJCFGG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PEPKONJCFGG);
		}
		if (MCEJGJDFHEJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MCEJGJDFHEJ);
		}
		if (AMPEFCNGBGC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AMPEFCNGBGC);
		}
		if (CMMAGECMFKA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CMMAGECMFKA);
		}
		if (LLNDAMNENJO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LLNDAMNENJO);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public PLHNEKPDANG()
	{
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
				PEPKONJCFGG = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				MCEJGJDFHEJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				AMPEFCNGBGC = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				CMMAGECMFKA = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				LLNDAMNENJO = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public PLHNEKPDANG(PLHNEKPDANG FAGMGGJEEDO)
		: this()
	{
		DDONIJOMODB = FAGMGGJEEDO.DDONIJOMODB;
		KOBNEJAJKBI = FAGMGGJEEDO.KOBNEJAJKBI;
		KDMPBCGLGGC = FAGMGGJEEDO.KDMPBCGLGGC;
		HJKDPODOJAO = FAGMGGJEEDO.HJKDPODOJAO;
		AOJMFDNEOJJ = FAGMGGJEEDO.AOJMFDNEOJJ;
	}

	public override long GetID()
	{
		return PEPKONJCFGG;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PLHNEKPDANG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.PEPKONJCFGG != 0)
			{
				PEPKONJCFGG = FAGMGGJEEDO.PEPKONJCFGG;
			}
			if (FAGMGGJEEDO.MCEJGJDFHEJ != 0)
			{
				MCEJGJDFHEJ = FAGMGGJEEDO.MCEJGJDFHEJ;
			}
			if (FAGMGGJEEDO.AMPEFCNGBGC != 0)
			{
				AMPEFCNGBGC = FAGMGGJEEDO.AMPEFCNGBGC;
			}
			if (FAGMGGJEEDO.CMMAGECMFKA != 0)
			{
				CMMAGECMFKA = FAGMGGJEEDO.CMMAGECMFKA;
			}
			if (FAGMGGJEEDO.LLNDAMNENJO != 0)
			{
				LLNDAMNENJO = FAGMGGJEEDO.LLNDAMNENJO;
			}
		}
	}

	[DebuggerNonUserCode]
	public PLHNEKPDANG Clone()
	{
		return new PLHNEKPDANG(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
