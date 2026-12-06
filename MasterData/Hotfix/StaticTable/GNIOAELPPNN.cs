using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class GNIOAELPPNN : FNJFJGIKAEC, IMessage<GNIOAELPPNN>, IMessage, IEquatable<GNIOAELPPNN>, IDeepCloneable<GNIOAELPPNN>
{
	private static readonly MessageParser<GNIOAELPPNN> MMNJJHHIGGP = new MessageParser<GNIOAELPPNN>(() => new GNIOAELPPNN());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int CCBOBJKIHAN = 2;

	private uint HMELEGPDAPJ;

	[DebuggerNonUserCode]
	public static MessageParser<GNIOAELPPNN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EventWorldbossGunListAvailableReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint PGFBCNEONGP
	{
		get
		{
			return HMELEGPDAPJ;
		}
		set
		{
			HMELEGPDAPJ = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint BDOACHPHOKE => PGFBCNEONGP;

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (PGFBCNEONGP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(PGFBCNEONGP);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public GNIOAELPPNN(GNIOAELPPNN FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		HMELEGPDAPJ = FAGMGGJEEDO.HMELEGPDAPJ;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (PGFBCNEONGP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PGFBCNEONGP);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public GNIOAELPPNN Clone()
	{
		return new GNIOAELPPNN(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GNIOAELPPNN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.PGFBCNEONGP != 0)
			{
				PGFBCNEONGP = FAGMGGJEEDO.PGFBCNEONGP;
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
		if (PGFBCNEONGP != 0)
		{
			num ^= PGFBCNEONGP.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GNIOAELPPNN);
	}

	[DebuggerNonUserCode]
	public GNIOAELPPNN()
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				PGFBCNEONGP = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(GNIOAELPPNN FAGMGGJEEDO)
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
		if (PGFBCNEONGP != FAGMGGJEEDO.PGFBCNEONGP)
		{
			return false;
		}
		return true;
	}
}
