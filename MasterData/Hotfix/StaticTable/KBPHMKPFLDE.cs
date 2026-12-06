using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class KBPHMKPFLDE : FNJFJGIKAEC, IMessage<KBPHMKPFLDE>, IMessage, IEquatable<KBPHMKPFLDE>, IDeepCloneable<KBPHMKPFLDE>
{
	private static readonly MessageParser<KBPHMKPFLDE> MMNJJHHIGGP = new MessageParser<KBPHMKPFLDE>(() => new KBPHMKPFLDE());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int HFNEDOLDPOE = 2;

	private uint JCJCNHJNLHA;

	public const int MBPMHKADNLP = 3;

	private uint KKEHMMGGDEB;

	public const int FGFEOLPOEKA = 4;

	private uint BDIFCOGBKMD;

	public const int LGJGEALGIBK = 5;

	private uint JCGGNJMJEHE;

	[DebuggerNonUserCode]
	public static MessageParser<KBPHMKPFLDE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MotorcycleScoreReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint PEKNBPKFMBB
	{
		get
		{
			return KKEHMMGGDEB;
		}
		set
		{
			KKEHMMGGDEB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LFBGOBBCKDE
	{
		get
		{
			return BDIFCOGBKMD;
		}
		set
		{
			BDIFCOGBKMD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OOPCDMFNNIE
	{
		get
		{
			return JCGGNJMJEHE;
		}
		set
		{
			JCGGNJMJEHE = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint NLNIODAMACF => BJHCINKIEBB;

	public uint NMMKKJCOGGB => PEKNBPKFMBB;

	public uint JKGKBGCPPDN => LFBGOBBCKDE;

	public uint CFPDINLKEEA => OOPCDMFNNIE;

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
				BJHCINKIEBB = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				PEKNBPKFMBB = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				LFBGOBBCKDE = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				OOPCDMFNNIE = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KBPHMKPFLDE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.BJHCINKIEBB != 0)
			{
				BJHCINKIEBB = FAGMGGJEEDO.BJHCINKIEBB;
			}
			if (FAGMGGJEEDO.PEKNBPKFMBB != 0)
			{
				PEKNBPKFMBB = FAGMGGJEEDO.PEKNBPKFMBB;
			}
			if (FAGMGGJEEDO.LFBGOBBCKDE != 0)
			{
				LFBGOBBCKDE = FAGMGGJEEDO.LFBGOBBCKDE;
			}
			if (FAGMGGJEEDO.OOPCDMFNNIE != 0)
			{
				OOPCDMFNNIE = FAGMGGJEEDO.OOPCDMFNNIE;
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
		if (BJHCINKIEBB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHCINKIEBB);
		}
		if (PEKNBPKFMBB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PEKNBPKFMBB);
		}
		if (LFBGOBBCKDE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LFBGOBBCKDE);
		}
		if (OOPCDMFNNIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OOPCDMFNNIE);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public KBPHMKPFLDE Clone()
	{
		return new KBPHMKPFLDE(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (BJHCINKIEBB != 0)
		{
			num ^= BJHCINKIEBB.GetHashCode();
		}
		if (PEKNBPKFMBB != 0)
		{
			num ^= PEKNBPKFMBB.GetHashCode();
		}
		if (LFBGOBBCKDE != 0)
		{
			num ^= LFBGOBBCKDE.GetHashCode();
		}
		if (OOPCDMFNNIE != 0)
		{
			num ^= OOPCDMFNNIE.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(KBPHMKPFLDE FAGMGGJEEDO)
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
		if (BJHCINKIEBB != FAGMGGJEEDO.BJHCINKIEBB)
		{
			return false;
		}
		if (PEKNBPKFMBB != FAGMGGJEEDO.PEKNBPKFMBB)
		{
			return false;
		}
		if (LFBGOBBCKDE != FAGMGGJEEDO.LFBGOBBCKDE)
		{
			return false;
		}
		if (OOPCDMFNNIE != FAGMGGJEEDO.OOPCDMFNNIE)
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

	[DebuggerNonUserCode]
	public KBPHMKPFLDE(KBPHMKPFLDE FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		JCJCNHJNLHA = FAGMGGJEEDO.JCJCNHJNLHA;
		KKEHMMGGDEB = FAGMGGJEEDO.KKEHMMGGDEB;
		BDIFCOGBKMD = FAGMGGJEEDO.BDIFCOGBKMD;
		JCGGNJMJEHE = FAGMGGJEEDO.JCGGNJMJEHE;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KBPHMKPFLDE);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (BJHCINKIEBB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BJHCINKIEBB);
		}
		if (PEKNBPKFMBB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(PEKNBPKFMBB);
		}
		if (LFBGOBBCKDE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(LFBGOBBCKDE);
		}
		if (OOPCDMFNNIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(OOPCDMFNNIE);
		}
	}

	[DebuggerNonUserCode]
	public KBPHMKPFLDE()
	{
	}
}
