using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class DGKGGJCCNMH : FNJFJGIKAEC, IMessage<DGKGGJCCNMH>, IMessage, IEquatable<DGKGGJCCNMH>, IDeepCloneable<DGKGGJCCNMH>
{
	private static readonly MessageParser<DGKGGJCCNMH> MMNJJHHIGGP = new MessageParser<DGKGGJCCNMH>(() => new DGKGGJCCNMH());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int KIIIAAMDCMC = 2;

	private uint KKILNIHBFCD;

	public const int CDCIICGFHAC = 3;

	private uint FLKBLCADFFD;

	public const int IBBIHMDJMON = 4;

	private uint PCFPMIJGFPO;

	[DebuggerNonUserCode]
	public static MessageParser<DGKGGJCCNMH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => TalentBonusReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint JNAALIDOJDA
	{
		get
		{
			return KKILNIHBFCD;
		}
		set
		{
			KKILNIHBFCD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint ACCKFBHMHNN
	{
		get
		{
			return FLKBLCADFFD;
		}
		set
		{
			FLKBLCADFFD = value;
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

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint JIMCJLJGFLK => JNAALIDOJDA;

	public uint OLAFMNFHOMM => ACCKFBHMHNN;

	public uint FOFDDIEMHCJ => NJAPFKJDJBP;

	[DebuggerNonUserCode]
	public DGKGGJCCNMH()
	{
	}

	[DebuggerNonUserCode]
	public DGKGGJCCNMH Clone()
	{
		return new DGKGGJCCNMH(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DGKGGJCCNMH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.JNAALIDOJDA != 0)
			{
				JNAALIDOJDA = FAGMGGJEEDO.JNAALIDOJDA;
			}
			if (FAGMGGJEEDO.ACCKFBHMHNN != 0)
			{
				ACCKFBHMHNN = FAGMGGJEEDO.ACCKFBHMHNN;
			}
			if (FAGMGGJEEDO.NJAPFKJDJBP != 0)
			{
				NJAPFKJDJBP = FAGMGGJEEDO.NJAPFKJDJBP;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DGKGGJCCNMH);
	}

	[DebuggerNonUserCode]
	public bool Equals(DGKGGJCCNMH FAGMGGJEEDO)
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
		if (JNAALIDOJDA != FAGMGGJEEDO.JNAALIDOJDA)
		{
			return false;
		}
		if (ACCKFBHMHNN != FAGMGGJEEDO.ACCKFBHMHNN)
		{
			return false;
		}
		if (NJAPFKJDJBP != FAGMGGJEEDO.NJAPFKJDJBP)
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
		if (JNAALIDOJDA != 0)
		{
			num ^= JNAALIDOJDA.GetHashCode();
		}
		if (ACCKFBHMHNN != 0)
		{
			num ^= ACCKFBHMHNN.GetHashCode();
		}
		if (NJAPFKJDJBP != 0)
		{
			num ^= NJAPFKJDJBP.GetHashCode();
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
		if (JNAALIDOJDA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(JNAALIDOJDA);
		}
		if (ACCKFBHMHNN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(ACCKFBHMHNN);
		}
		if (NJAPFKJDJBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(NJAPFKJDJBP);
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
				JNAALIDOJDA = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				ACCKFBHMHNN = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				NJAPFKJDJBP = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public DGKGGJCCNMH(DGKGGJCCNMH FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		KKILNIHBFCD = FAGMGGJEEDO.KKILNIHBFCD;
		FLKBLCADFFD = FAGMGGJEEDO.FLKBLCADFFD;
		PCFPMIJGFPO = FAGMGGJEEDO.PCFPMIJGFPO;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (JNAALIDOJDA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JNAALIDOJDA);
		}
		if (ACCKFBHMHNN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ACCKFBHMHNN);
		}
		if (NJAPFKJDJBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NJAPFKJDJBP);
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
