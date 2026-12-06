using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class GINEKLPODFE : FNJFJGIKAEC, IMessage<GINEKLPODFE>, IMessage, IEquatable<GINEKLPODFE>, IDeepCloneable<GINEKLPODFE>
{
	private static readonly MessageParser<GINEKLPODFE> MMNJJHHIGGP = new MessageParser<GINEKLPODFE>(() => new GINEKLPODFE());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GMMANDMOCDD = 2;

	private uint EPDBNDEMHFI;

	public const int GNNAMBPMCIL = 3;

	private uint JEPPCKFIIBP;

	[DebuggerNonUserCode]
	public static MessageParser<GINEKLPODFE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ModPolarityPlanReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint MAGMOPEBMJG
	{
		get
		{
			return EPDBNDEMHFI;
		}
		set
		{
			EPDBNDEMHFI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JEDIJJMKOEK
	{
		get
		{
			return JEPPCKFIIBP;
		}
		set
		{
			JEPPCKFIIBP = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint KDOLKOLMIDE => MAGMOPEBMJG;

	public uint HEOCPCPJNIE => JEDIJJMKOEK;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (MAGMOPEBMJG != 0)
		{
			num ^= MAGMOPEBMJG.GetHashCode();
		}
		if (JEDIJJMKOEK != 0)
		{
			num ^= JEDIJJMKOEK.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (MAGMOPEBMJG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MAGMOPEBMJG);
		}
		if (JEDIJJMKOEK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JEDIJJMKOEK);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public GINEKLPODFE(GINEKLPODFE FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		EPDBNDEMHFI = FAGMGGJEEDO.EPDBNDEMHFI;
		JEPPCKFIIBP = FAGMGGJEEDO.JEPPCKFIIBP;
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
				MAGMOPEBMJG = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				JEDIJJMKOEK = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(GINEKLPODFE FAGMGGJEEDO)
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
		if (MAGMOPEBMJG != FAGMGGJEEDO.MAGMOPEBMJG)
		{
			return false;
		}
		if (JEDIJJMKOEK != FAGMGGJEEDO.JEDIJJMKOEK)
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
		if (MAGMOPEBMJG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(MAGMOPEBMJG);
		}
		if (JEDIJJMKOEK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(JEDIJJMKOEK);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GINEKLPODFE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.MAGMOPEBMJG != 0)
			{
				MAGMOPEBMJG = FAGMGGJEEDO.MAGMOPEBMJG;
			}
			if (FAGMGGJEEDO.JEDIJJMKOEK != 0)
			{
				JEDIJJMKOEK = FAGMGGJEEDO.JEDIJJMKOEK;
			}
		}
	}

	[DebuggerNonUserCode]
	public GINEKLPODFE Clone()
	{
		return new GINEKLPODFE(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GINEKLPODFE);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public GINEKLPODFE()
	{
	}
}
