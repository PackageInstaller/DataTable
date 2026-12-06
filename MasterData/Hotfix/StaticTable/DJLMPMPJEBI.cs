using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class DJLMPMPJEBI : FNJFJGIKAEC, IMessage<DJLMPMPJEBI>, IMessage, IEquatable<DJLMPMPJEBI>, IDeepCloneable<DJLMPMPJEBI>
{
	private static readonly MessageParser<DJLMPMPJEBI> MMNJJHHIGGP = new MessageParser<DJLMPMPJEBI>(() => new DJLMPMPJEBI());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int KHEMIOKOCDO = 2;

	private uint DKDBIFLIGAH;

	public const int KABMLCBBEMG = 3;

	private uint FLKLKIFGNNH;

	public const int HFNEDOLDPOE = 4;

	private uint JCJCNHJNLHA;

	public const int IFDGBIKAIDP = 5;

	private uint ECGNGHNHPJI;

	public const int IBBIHMDJMON = 6;

	private uint PCFPMIJGFPO;

	public const int OHJCEDFAAIJ = 7;

	private uint IADBOGIJAJB;

	[DebuggerNonUserCode]
	public static MessageParser<DJLMPMPJEBI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SupportChipCoreChipBreakReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint EFAPDNEDEAF
	{
		get
		{
			return DKDBIFLIGAH;
		}
		set
		{
			DKDBIFLIGAH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HLDPNDHMGMO
	{
		get
		{
			return FLKLKIFGNNH;
		}
		set
		{
			FLKLKIFGNNH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BJHCINKIEBB
	{
		get
		{
			return JCJCNHJNLHA;
		}
		set
		{
			JCJCNHJNLHA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BOEJKPDMCBH
	{
		get
		{
			return ECGNGHNHPJI;
		}
		set
		{
			ECGNGHNHPJI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NJAPFKJDJBP
	{
		get
		{
			return PCFPMIJGFPO;
		}
		set
		{
			PCFPMIJGFPO = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FEBKFAOHGBJ
	{
		get
		{
			return IADBOGIJAJB;
		}
		set
		{
			IADBOGIJAJB = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint ICKKJHKKLPF => EFAPDNEDEAF;

	public uint GFIJHLCFOMD => HLDPNDHMGMO;

	public uint NLNIODAMACF => BJHCINKIEBB;

	public uint EOCGNKMMAPK => BOEJKPDMCBH;

	public uint FOFDDIEMHCJ => NJAPFKJDJBP;

	public uint MBDKEGPEIFG => FEBKFAOHGBJ;

	[DebuggerNonUserCode]
	public void MergeFrom(DJLMPMPJEBI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.EFAPDNEDEAF != 0)
			{
				EFAPDNEDEAF = FAGMGGJEEDO.EFAPDNEDEAF;
			}
			if (FAGMGGJEEDO.HLDPNDHMGMO != 0)
			{
				HLDPNDHMGMO = FAGMGGJEEDO.HLDPNDHMGMO;
			}
			if (FAGMGGJEEDO.BJHCINKIEBB != 0)
			{
				BJHCINKIEBB = FAGMGGJEEDO.BJHCINKIEBB;
			}
			if (FAGMGGJEEDO.BOEJKPDMCBH != 0)
			{
				BOEJKPDMCBH = FAGMGGJEEDO.BOEJKPDMCBH;
			}
			if (FAGMGGJEEDO.NJAPFKJDJBP != 0)
			{
				NJAPFKJDJBP = FAGMGGJEEDO.NJAPFKJDJBP;
			}
			if (FAGMGGJEEDO.FEBKFAOHGBJ != 0)
			{
				FEBKFAOHGBJ = FAGMGGJEEDO.FEBKFAOHGBJ;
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
				EFAPDNEDEAF = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				HLDPNDHMGMO = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				BJHCINKIEBB = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				BOEJKPDMCBH = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				NJAPFKJDJBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				FEBKFAOHGBJ = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public DJLMPMPJEBI()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (EFAPDNEDEAF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(EFAPDNEDEAF);
		}
		if (HLDPNDHMGMO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(HLDPNDHMGMO);
		}
		if (BJHCINKIEBB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(BJHCINKIEBB);
		}
		if (BOEJKPDMCBH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(BOEJKPDMCBH);
		}
		if (NJAPFKJDJBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(NJAPFKJDJBP);
		}
		if (FEBKFAOHGBJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(FEBKFAOHGBJ);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(DJLMPMPJEBI FAGMGGJEEDO)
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
		if (EFAPDNEDEAF != FAGMGGJEEDO.EFAPDNEDEAF)
		{
			return false;
		}
		if (HLDPNDHMGMO != FAGMGGJEEDO.HLDPNDHMGMO)
		{
			return false;
		}
		if (BJHCINKIEBB != FAGMGGJEEDO.BJHCINKIEBB)
		{
			return false;
		}
		if (BOEJKPDMCBH != FAGMGGJEEDO.BOEJKPDMCBH)
		{
			return false;
		}
		if (NJAPFKJDJBP != FAGMGGJEEDO.NJAPFKJDJBP)
		{
			return false;
		}
		if (FEBKFAOHGBJ != FAGMGGJEEDO.FEBKFAOHGBJ)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public DJLMPMPJEBI(DJLMPMPJEBI FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		DKDBIFLIGAH = FAGMGGJEEDO.DKDBIFLIGAH;
		FLKLKIFGNNH = FAGMGGJEEDO.FLKLKIFGNNH;
		JCJCNHJNLHA = FAGMGGJEEDO.JCJCNHJNLHA;
		ECGNGHNHPJI = FAGMGGJEEDO.ECGNGHNHPJI;
		PCFPMIJGFPO = FAGMGGJEEDO.PCFPMIJGFPO;
		IADBOGIJAJB = FAGMGGJEEDO.IADBOGIJAJB;
	}

	[DebuggerNonUserCode]
	public DJLMPMPJEBI Clone()
	{
		return new DJLMPMPJEBI(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (EFAPDNEDEAF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EFAPDNEDEAF);
		}
		if (HLDPNDHMGMO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HLDPNDHMGMO);
		}
		if (BJHCINKIEBB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHCINKIEBB);
		}
		if (BOEJKPDMCBH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BOEJKPDMCBH);
		}
		if (NJAPFKJDJBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NJAPFKJDJBP);
		}
		if (FEBKFAOHGBJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FEBKFAOHGBJ);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DJLMPMPJEBI);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
		if (EFAPDNEDEAF != 0)
		{
			num ^= EFAPDNEDEAF.GetHashCode();
		}
		if (HLDPNDHMGMO != 0)
		{
			num ^= HLDPNDHMGMO.GetHashCode();
		}
		if (BJHCINKIEBB != 0)
		{
			num ^= BJHCINKIEBB.GetHashCode();
		}
		if (BOEJKPDMCBH != 0)
		{
			num ^= BOEJKPDMCBH.GetHashCode();
		}
		if (NJAPFKJDJBP != 0)
		{
			num ^= NJAPFKJDJBP.GetHashCode();
		}
		if (FEBKFAOHGBJ != 0)
		{
			num ^= FEBKFAOHGBJ.GetHashCode();
		}
		return num;
	}
}
