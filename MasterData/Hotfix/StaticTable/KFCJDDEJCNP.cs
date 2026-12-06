using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class KFCJDDEJCNP : FNJFJGIKAEC, IMessage<KFCJDDEJCNP>, IMessage, IEquatable<KFCJDDEJCNP>, IDeepCloneable<KFCJDDEJCNP>
{
	private static readonly MessageParser<KFCJDDEJCNP> MMNJJHHIGGP = new MessageParser<KFCJDDEJCNP>(() => new KFCJDDEJCNP());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int BMNMJGCPLLD = 2;

	private uint JICHCEHPBBN;

	[DebuggerNonUserCode]
	public static MessageParser<KFCJDDEJCNP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneRewardPoolChestReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint BDHJCNLOHKE
	{
		get
		{
			return JICHCEHPBBN;
		}
		set
		{
			JICHCEHPBBN = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint FLJJLKNIEMC => BDHJCNLOHKE;

	[DebuggerNonUserCode]
	public void MergeFrom(KFCJDDEJCNP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.BDHJCNLOHKE != 0)
			{
				BDHJCNLOHKE = FAGMGGJEEDO.BDHJCNLOHKE;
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
		if (BDHJCNLOHKE != 0)
		{
			num ^= BDHJCNLOHKE.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KFCJDDEJCNP);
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
				BDHJCNLOHKE = NJLELAOLJLP.ReadUInt32();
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
		if (BDHJCNLOHKE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BDHJCNLOHKE);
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
		if (BDHJCNLOHKE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BDHJCNLOHKE);
		}
	}

	[DebuggerNonUserCode]
	public KFCJDDEJCNP()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public KFCJDDEJCNP Clone()
	{
		return new KFCJDDEJCNP(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(KFCJDDEJCNP FAGMGGJEEDO)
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
		if (BDHJCNLOHKE != FAGMGGJEEDO.BDHJCNLOHKE)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public KFCJDDEJCNP(KFCJDDEJCNP FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		JICHCEHPBBN = FAGMGGJEEDO.JICHCEHPBBN;
	}
}
