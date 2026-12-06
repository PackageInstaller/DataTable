using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class AMOPPCKGGOC : FNJFJGIKAEC, IMessage<AMOPPCKGGOC>, IMessage, IEquatable<AMOPPCKGGOC>, IDeepCloneable<AMOPPCKGGOC>
{
	private static readonly MessageParser<AMOPPCKGGOC> MMNJJHHIGGP = new MessageParser<AMOPPCKGGOC>(() => new AMOPPCKGGOC());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int EHILEFIOOFC = 2;

	private uint HHLFKAKMDLI;

	public const int OGMOJNNENIC = 3;

	private uint FFBJOPNKOIH;

	public const int PBEEBGBHLOC = 4;

	private uint DEOBMKHIPBJ;

	[DebuggerNonUserCode]
	public static MessageParser<AMOPPCKGGOC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => CostReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint APDDFDFGLEA
	{
		get
		{
			return HHLFKAKMDLI;
		}
		set
		{
			HHLFKAKMDLI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MFLGAMGFFAL
	{
		get
		{
			return FFBJOPNKOIH;
		}
		set
		{
			FFBJOPNKOIH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KGIIMEAIFIN
	{
		get
		{
			return DEOBMKHIPBJ;
		}
		set
		{
			DEOBMKHIPBJ = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint PMCMFBIBCEI => APDDFDFGLEA;

	public uint IMEAODHGMCO => MFLGAMGFFAL;

	public uint BJEOODHBBFC => KGIIMEAIFIN;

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
				APDDFDFGLEA = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				MFLGAMGFFAL = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				KGIIMEAIFIN = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(AMOPPCKGGOC FAGMGGJEEDO)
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
		if (APDDFDFGLEA != FAGMGGJEEDO.APDDFDFGLEA)
		{
			return false;
		}
		if (MFLGAMGFFAL != FAGMGGJEEDO.MFLGAMGFFAL)
		{
			return false;
		}
		if (KGIIMEAIFIN != FAGMGGJEEDO.KGIIMEAIFIN)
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
		if (APDDFDFGLEA != 0)
		{
			num ^= APDDFDFGLEA.GetHashCode();
		}
		if (MFLGAMGFFAL != 0)
		{
			num ^= MFLGAMGFFAL.GetHashCode();
		}
		if (KGIIMEAIFIN != 0)
		{
			num ^= KGIIMEAIFIN.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AMOPPCKGGOC);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AMOPPCKGGOC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.APDDFDFGLEA != 0)
			{
				APDDFDFGLEA = FAGMGGJEEDO.APDDFDFGLEA;
			}
			if (FAGMGGJEEDO.MFLGAMGFFAL != 0)
			{
				MFLGAMGFFAL = FAGMGGJEEDO.MFLGAMGFFAL;
			}
			if (FAGMGGJEEDO.KGIIMEAIFIN != 0)
			{
				KGIIMEAIFIN = FAGMGGJEEDO.KGIIMEAIFIN;
			}
		}
	}

	[DebuggerNonUserCode]
	public AMOPPCKGGOC Clone()
	{
		return new AMOPPCKGGOC(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (APDDFDFGLEA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(APDDFDFGLEA);
		}
		if (MFLGAMGFFAL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(MFLGAMGFFAL);
		}
		if (KGIIMEAIFIN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(KGIIMEAIFIN);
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
		if (APDDFDFGLEA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(APDDFDFGLEA);
		}
		if (MFLGAMGFFAL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MFLGAMGFFAL);
		}
		if (KGIIMEAIFIN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KGIIMEAIFIN);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public AMOPPCKGGOC()
	{
	}

	[DebuggerNonUserCode]
	public AMOPPCKGGOC(AMOPPCKGGOC FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		HHLFKAKMDLI = FAGMGGJEEDO.HHLFKAKMDLI;
		FFBJOPNKOIH = FAGMGGJEEDO.FFBJOPNKOIH;
		DEOBMKHIPBJ = FAGMGGJEEDO.DEOBMKHIPBJ;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}
}
