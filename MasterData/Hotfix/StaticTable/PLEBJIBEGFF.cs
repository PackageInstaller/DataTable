using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class PLEBJIBEGFF : FNJFJGIKAEC, IMessage<PLEBJIBEGFF>, IMessage, IEquatable<PLEBJIBEGFF>, IDeepCloneable<PLEBJIBEGFF>
{
	private static readonly MessageParser<PLEBJIBEGFF> MMNJJHHIGGP = new MessageParser<PLEBJIBEGFF>(() => new PLEBJIBEGFF());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int HOLLIEJJPHJ = 2;

	private uint LFLLCEKBLLC;

	[DebuggerNonUserCode]
	public static MessageParser<PLEBJIBEGFF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsSeasonWeeklyBaseReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint IPMNOKPPNDM
	{
		get
		{
			return LFLLCEKBLLC;
		}
		set
		{
			LFLLCEKBLLC = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint CNKCOOFDOBM => IPMNOKPPNDM;

	[DebuggerNonUserCode]
	public PLEBJIBEGFF Clone()
	{
		return new PLEBJIBEGFF(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (IPMNOKPPNDM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(IPMNOKPPNDM);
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
		if (IPMNOKPPNDM != 0)
		{
			num ^= IPMNOKPPNDM.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
				IPMNOKPPNDM = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(PLEBJIBEGFF FAGMGGJEEDO)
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
		if (IPMNOKPPNDM != FAGMGGJEEDO.IPMNOKPPNDM)
		{
			return false;
		}
		return true;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PLEBJIBEGFF);
	}

	[DebuggerNonUserCode]
	public PLEBJIBEGFF()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PLEBJIBEGFF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.IPMNOKPPNDM != 0)
			{
				IPMNOKPPNDM = FAGMGGJEEDO.IPMNOKPPNDM;
			}
		}
	}

	[DebuggerNonUserCode]
	public PLEBJIBEGFF(PLEBJIBEGFF FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		LFLLCEKBLLC = FAGMGGJEEDO.LFLLCEKBLLC;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (IPMNOKPPNDM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IPMNOKPPNDM);
		}
		return num;
	}
}
