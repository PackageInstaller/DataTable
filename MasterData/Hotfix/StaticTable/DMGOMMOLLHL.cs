using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class DMGOMMOLLHL : FNJFJGIKAEC, IMessage<DMGOMMOLLHL>, IMessage, IEquatable<DMGOMMOLLHL>, IDeepCloneable<DMGOMMOLLHL>
{
	private static readonly MessageParser<DMGOMMOLLHL> MMNJJHHIGGP = new MessageParser<DMGOMMOLLHL>(() => new DMGOMMOLLHL());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int HPPFJBPGPAB = 2;

	private uint BEHHFNLHDMC;

	[DebuggerNonUserCode]
	public static MessageParser<DMGOMMOLLHL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsAisysDinergateCommonReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint BMMFCNALDGM
	{
		get
		{
			return BEHHFNLHDMC;
		}
		set
		{
			BEHHFNLHDMC = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint JDIPBLFEOGD => BMMFCNALDGM;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (BMMFCNALDGM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BMMFCNALDGM);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DMGOMMOLLHL);
	}

	[DebuggerNonUserCode]
	public DMGOMMOLLHL(DMGOMMOLLHL FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		BEHHFNLHDMC = FAGMGGJEEDO.BEHHFNLHDMC;
	}

	[DebuggerNonUserCode]
	public DMGOMMOLLHL Clone()
	{
		return new DMGOMMOLLHL(this);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DMGOMMOLLHL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.BMMFCNALDGM != 0)
			{
				BMMFCNALDGM = FAGMGGJEEDO.BMMFCNALDGM;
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
		if (BMMFCNALDGM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BMMFCNALDGM);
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
		if (BMMFCNALDGM != 0)
		{
			num ^= BMMFCNALDGM.GetHashCode();
		}
		return num;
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
				BMMFCNALDGM = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public DMGOMMOLLHL()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(DMGOMMOLLHL FAGMGGJEEDO)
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
		if (BMMFCNALDGM != FAGMGGJEEDO.BMMFCNALDGM)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
