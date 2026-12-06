using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class BLJKHMOBPJA : FNJFJGIKAEC, IMessage<BLJKHMOBPJA>, IMessage, IEquatable<BLJKHMOBPJA>, IDeepCloneable<BLJKHMOBPJA>
{
	private static readonly MessageParser<BLJKHMOBPJA> MMNJJHHIGGP = new MessageParser<BLJKHMOBPJA>(() => new BLJKHMOBPJA());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int KHGMAOHNJBP = 2;

	private uint NLGFIEKOBPJ;

	public const int LCJEOFCKFDE = 3;

	private uint OGBHADLJKLH;

	public const int JLNAPKEHHOM = 4;

	private uint KGNPIBACJHB;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint FFCKJDNJJJE => IMCEAAIMCFL;

	public uint LDAKCNODIBK => ADLFGPNMCDA;

	public uint GCLFNNJJEKJ => HFOPLEMPMBA;

	[DebuggerNonUserCode]
	public static MessageParser<BLJKHMOBPJA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SkipConfigReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint IMCEAAIMCFL
	{
		get
		{
			return NLGFIEKOBPJ;
		}
		set
		{
			NLGFIEKOBPJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint ADLFGPNMCDA
	{
		get
		{
			return OGBHADLJKLH;
		}
		set
		{
			OGBHADLJKLH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HFOPLEMPMBA
	{
		get
		{
			return KGNPIBACJHB;
		}
		set
		{
			KGNPIBACJHB = value;
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public BLJKHMOBPJA Clone()
	{
		return new BLJKHMOBPJA(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BLJKHMOBPJA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.IMCEAAIMCFL != 0)
			{
				IMCEAAIMCFL = FAGMGGJEEDO.IMCEAAIMCFL;
			}
			if (FAGMGGJEEDO.ADLFGPNMCDA != 0)
			{
				ADLFGPNMCDA = FAGMGGJEEDO.ADLFGPNMCDA;
			}
			if (FAGMGGJEEDO.HFOPLEMPMBA != 0)
			{
				HFOPLEMPMBA = FAGMGGJEEDO.HFOPLEMPMBA;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BLJKHMOBPJA);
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
				IMCEAAIMCFL = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				ADLFGPNMCDA = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				HFOPLEMPMBA = NJLELAOLJLP.ReadUInt32();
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
		if (IMCEAAIMCFL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(IMCEAAIMCFL);
		}
		if (ADLFGPNMCDA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(ADLFGPNMCDA);
		}
		if (HFOPLEMPMBA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(HFOPLEMPMBA);
		}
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
		if (IMCEAAIMCFL != 0)
		{
			num ^= IMCEAAIMCFL.GetHashCode();
		}
		if (ADLFGPNMCDA != 0)
		{
			num ^= ADLFGPNMCDA.GetHashCode();
		}
		if (HFOPLEMPMBA != 0)
		{
			num ^= HFOPLEMPMBA.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(BLJKHMOBPJA FAGMGGJEEDO)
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
		if (IMCEAAIMCFL != FAGMGGJEEDO.IMCEAAIMCFL)
		{
			return false;
		}
		if (ADLFGPNMCDA != FAGMGGJEEDO.ADLFGPNMCDA)
		{
			return false;
		}
		if (HFOPLEMPMBA != FAGMGGJEEDO.HFOPLEMPMBA)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public BLJKHMOBPJA()
	{
	}

	[DebuggerNonUserCode]
	public BLJKHMOBPJA(BLJKHMOBPJA FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		NLGFIEKOBPJ = FAGMGGJEEDO.NLGFIEKOBPJ;
		OGBHADLJKLH = FAGMGGJEEDO.OGBHADLJKLH;
		KGNPIBACJHB = FAGMGGJEEDO.KGNPIBACJHB;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (IMCEAAIMCFL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IMCEAAIMCFL);
		}
		if (ADLFGPNMCDA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ADLFGPNMCDA);
		}
		if (HFOPLEMPMBA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HFOPLEMPMBA);
		}
		return num;
	}
}
