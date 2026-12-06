using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class IHFHCENLHCO : FNJFJGIKAEC, IMessage<IHFHCENLHCO>, IMessage, IEquatable<IHFHCENLHCO>, IDeepCloneable<IHFHCENLHCO>
{
	private static readonly MessageParser<IHFHCENLHCO> MMNJJHHIGGP = new MessageParser<IHFHCENLHCO>(() => new IHFHCENLHCO());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int BKJENNJDMGE = 2;

	private uint INFKIHNDNEH;

	public const int CHEDCOPBKIJ = 3;

	private uint HKPADGPHPEB;

	public const int FPAIJNKKEJC = 4;

	private uint BFOJLHDAAAH;

	[DebuggerNonUserCode]
	public static MessageParser<IHFHCENLHCO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DungeonCharReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint ABCDILNIIID
	{
		get
		{
			return INFKIHNDNEH;
		}
		set
		{
			INFKIHNDNEH = value;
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
	public uint PIHGLFHJMDP
	{
		get
		{
			return BFOJLHDAAAH;
		}
		set
		{
			BFOJLHDAAAH = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint ENDBPGBOKFL => ABCDILNIIID;

	public uint LKPOPAFLPIP => ADBLDOCDPHE;

	public uint HIDCBDEPNCM => PIHGLFHJMDP;

	[DebuggerNonUserCode]
	public bool Equals(IHFHCENLHCO FAGMGGJEEDO)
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
		if (ABCDILNIIID != FAGMGGJEEDO.ABCDILNIIID)
		{
			return false;
		}
		if (ADBLDOCDPHE != FAGMGGJEEDO.ADBLDOCDPHE)
		{
			return false;
		}
		if (PIHGLFHJMDP != FAGMGGJEEDO.PIHGLFHJMDP)
		{
			return false;
		}
		return true;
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
				ABCDILNIIID = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				ADBLDOCDPHE = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				PIHGLFHJMDP = NJLELAOLJLP.ReadUInt32();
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
		if (ABCDILNIIID != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ABCDILNIIID);
		}
		if (ADBLDOCDPHE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ADBLDOCDPHE);
		}
		if (PIHGLFHJMDP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PIHGLFHJMDP);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IHFHCENLHCO);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IHFHCENLHCO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.ABCDILNIIID != 0)
			{
				ABCDILNIIID = FAGMGGJEEDO.ABCDILNIIID;
			}
			if (FAGMGGJEEDO.ADBLDOCDPHE != 0)
			{
				ADBLDOCDPHE = FAGMGGJEEDO.ADBLDOCDPHE;
			}
			if (FAGMGGJEEDO.PIHGLFHJMDP != 0)
			{
				PIHGLFHJMDP = FAGMGGJEEDO.PIHGLFHJMDP;
			}
		}
	}

	[DebuggerNonUserCode]
	public IHFHCENLHCO(IHFHCENLHCO FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		INFKIHNDNEH = FAGMGGJEEDO.INFKIHNDNEH;
		HKPADGPHPEB = FAGMGGJEEDO.HKPADGPHPEB;
		BFOJLHDAAAH = FAGMGGJEEDO.BFOJLHDAAAH;
	}

	[DebuggerNonUserCode]
	public IHFHCENLHCO Clone()
	{
		return new IHFHCENLHCO(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (ABCDILNIIID != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(ABCDILNIIID);
		}
		if (ADBLDOCDPHE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(ADBLDOCDPHE);
		}
		if (PIHGLFHJMDP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(PIHGLFHJMDP);
		}
	}

	[DebuggerNonUserCode]
	public IHFHCENLHCO()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (ABCDILNIIID != 0)
		{
			num ^= ABCDILNIIID.GetHashCode();
		}
		if (ADBLDOCDPHE != 0)
		{
			num ^= ADBLDOCDPHE.GetHashCode();
		}
		if (PIHGLFHJMDP != 0)
		{
			num ^= PIHGLFHJMDP.GetHashCode();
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
