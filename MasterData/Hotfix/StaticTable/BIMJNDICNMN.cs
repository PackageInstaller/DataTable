using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class BIMJNDICNMN : FNJFJGIKAEC, IMessage<BIMJNDICNMN>, IMessage, IEquatable<BIMJNDICNMN>, IDeepCloneable<BIMJNDICNMN>
{
	private static readonly MessageParser<BIMJNDICNMN> MMNJJHHIGGP = new MessageParser<BIMJNDICNMN>(() => new BIMJNDICNMN());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int INDKMAADMAF = 2;

	private string DOKADKJLIEI = "";

	public const int MJKOOOBKBDP = 3;

	private string KCBCLDAGKAK = "";

	public const int LDOBILLEHOG = 4;

	private string LKIAOABOHBJ = "";

	[DebuggerNonUserCode]
	public static MessageParser<BIMJNDICNMN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MotorcycleSkillTargetReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string BNDNGALMDAB
	{
		get
		{
			return DOKADKJLIEI;
		}
		set
		{
			DOKADKJLIEI = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string OMIBMHHMEMM
	{
		get
		{
			return KCBCLDAGKAK;
		}
		set
		{
			KCBCLDAGKAK = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string CBKLPGCFDGN
	{
		get
		{
			return LKIAOABOHBJ;
		}
		set
		{
			LKIAOABOHBJ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string PDJBJHIDAON => BNDNGALMDAB;

	public string CKDEHPPKOEB => OMIBMHHMEMM;

	public string DLNLNDIBMAN => CBKLPGCFDGN;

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
			case 18u:
				BNDNGALMDAB = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				OMIBMHHMEMM = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				CBKLPGCFDGN = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (BNDNGALMDAB.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BNDNGALMDAB);
		}
		if (OMIBMHHMEMM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OMIBMHHMEMM);
		}
		if (CBKLPGCFDGN.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CBKLPGCFDGN);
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
		if (BNDNGALMDAB.Length != 0)
		{
			num ^= BNDNGALMDAB.GetHashCode();
		}
		if (OMIBMHHMEMM.Length != 0)
		{
			num ^= OMIBMHHMEMM.GetHashCode();
		}
		if (CBKLPGCFDGN.Length != 0)
		{
			num ^= CBKLPGCFDGN.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BIMJNDICNMN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.BNDNGALMDAB.Length != 0)
			{
				BNDNGALMDAB = FAGMGGJEEDO.BNDNGALMDAB;
			}
			if (FAGMGGJEEDO.OMIBMHHMEMM.Length != 0)
			{
				OMIBMHHMEMM = FAGMGGJEEDO.OMIBMHHMEMM;
			}
			if (FAGMGGJEEDO.CBKLPGCFDGN.Length != 0)
			{
				CBKLPGCFDGN = FAGMGGJEEDO.CBKLPGCFDGN;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(BIMJNDICNMN FAGMGGJEEDO)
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
		if (BNDNGALMDAB != FAGMGGJEEDO.BNDNGALMDAB)
		{
			return false;
		}
		if (OMIBMHHMEMM != FAGMGGJEEDO.OMIBMHHMEMM)
		{
			return false;
		}
		if (CBKLPGCFDGN != FAGMGGJEEDO.CBKLPGCFDGN)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public BIMJNDICNMN Clone()
	{
		return new BIMJNDICNMN(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (BNDNGALMDAB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(BNDNGALMDAB);
		}
		if (OMIBMHHMEMM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(OMIBMHHMEMM);
		}
		if (CBKLPGCFDGN.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(CBKLPGCFDGN);
		}
	}

	[DebuggerNonUserCode]
	public BIMJNDICNMN()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BIMJNDICNMN);
	}

	[DebuggerNonUserCode]
	public BIMJNDICNMN(BIMJNDICNMN FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		DOKADKJLIEI = FAGMGGJEEDO.DOKADKJLIEI;
		KCBCLDAGKAK = FAGMGGJEEDO.KCBCLDAGKAK;
		LKIAOABOHBJ = FAGMGGJEEDO.LKIAOABOHBJ;
	}
}
