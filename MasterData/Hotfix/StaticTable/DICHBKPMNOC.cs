using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class DICHBKPMNOC : FNJFJGIKAEC, IMessage<DICHBKPMNOC>, IMessage, IEquatable<DICHBKPMNOC>, IDeepCloneable<DICHBKPMNOC>
{
	private static readonly MessageParser<DICHBKPMNOC> MMNJJHHIGGP = new MessageParser<DICHBKPMNOC>(() => new DICHBKPMNOC());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int FFOCCEGHLCB = 2;

	private uint KAPJLKLAOFJ;

	public const int MMIFKHEDEMN = 3;

	private uint ANDJEOKFLIM;

	public const int FJBOMKBLEMJ = 4;

	private double HJMBINFFLAC;

	[DebuggerNonUserCode]
	public static MessageParser<DICHBKPMNOC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => CardflipMainReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint MBGCGHNLCCB
	{
		get
		{
			return KAPJLKLAOFJ;
		}
		set
		{
			KAPJLKLAOFJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CIFOEEDKKJG
	{
		get
		{
			return ANDJEOKFLIM;
		}
		set
		{
			ANDJEOKFLIM = value;
		}
	}

	[DebuggerNonUserCode]
	public double FDFNMPCNEHC
	{
		get
		{
			return HJMBINFFLAC;
		}
		set
		{
			HJMBINFFLAC = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint OJKIBICLLHK => MBGCGHNLCCB;

	public uint AFBCAAPGAIL => CIFOEEDKKJG;

	public double GJKMLANHGDD => FDFNMPCNEHC;

	[DebuggerNonUserCode]
	public DICHBKPMNOC()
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
		if (MBGCGHNLCCB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(MBGCGHNLCCB);
		}
		if (CIFOEEDKKJG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(CIFOEEDKKJG);
		}
		if (FDFNMPCNEHC != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(33);
			PIDKCNDGKEF.WriteDouble(FDFNMPCNEHC);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DICHBKPMNOC);
	}

	[DebuggerNonUserCode]
	public DICHBKPMNOC(DICHBKPMNOC FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		KAPJLKLAOFJ = FAGMGGJEEDO.KAPJLKLAOFJ;
		ANDJEOKFLIM = FAGMGGJEEDO.ANDJEOKFLIM;
		HJMBINFFLAC = FAGMGGJEEDO.HJMBINFFLAC;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (MBGCGHNLCCB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MBGCGHNLCCB);
		}
		if (CIFOEEDKKJG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CIFOEEDKKJG);
		}
		if (FDFNMPCNEHC != 0.0)
		{
			num += 9;
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (MBGCGHNLCCB != 0)
		{
			num ^= MBGCGHNLCCB.GetHashCode();
		}
		if (CIFOEEDKKJG != 0)
		{
			num ^= CIFOEEDKKJG.GetHashCode();
		}
		if (FDFNMPCNEHC != 0.0)
		{
			num ^= FDFNMPCNEHC.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DICHBKPMNOC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.MBGCGHNLCCB != 0)
			{
				MBGCGHNLCCB = FAGMGGJEEDO.MBGCGHNLCCB;
			}
			if (FAGMGGJEEDO.CIFOEEDKKJG != 0)
			{
				CIFOEEDKKJG = FAGMGGJEEDO.CIFOEEDKKJG;
			}
			if (FAGMGGJEEDO.FDFNMPCNEHC != 0.0)
			{
				FDFNMPCNEHC = FAGMGGJEEDO.FDFNMPCNEHC;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public DICHBKPMNOC Clone()
	{
		return new DICHBKPMNOC(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(DICHBKPMNOC FAGMGGJEEDO)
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
		if (MBGCGHNLCCB != FAGMGGJEEDO.MBGCGHNLCCB)
		{
			return false;
		}
		if (CIFOEEDKKJG != FAGMGGJEEDO.CIFOEEDKKJG)
		{
			return false;
		}
		if (FDFNMPCNEHC != FAGMGGJEEDO.FDFNMPCNEHC)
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
				MBGCGHNLCCB = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				CIFOEEDKKJG = NJLELAOLJLP.ReadUInt32();
				break;
			case 33u:
				FDFNMPCNEHC = NJLELAOLJLP.ReadDouble();
				break;
			}
		}
	}
}
