using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class KCFIEHFBFDE : FNJFJGIKAEC, IMessage<KCFIEHFBFDE>, IMessage, IEquatable<KCFIEHFBFDE>, IDeepCloneable<KCFIEHFBFDE>
{
	private static readonly MessageParser<KCFIEHFBFDE> MMNJJHHIGGP = new MessageParser<KCFIEHFBFDE>(() => new KCFIEHFBFDE());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int INDKMAADMAF = 2;

	private string DOKADKJLIEI = "";

	public const int LDOBILLEHOG = 3;

	private string LKIAOABOHBJ = "";

	[DebuggerNonUserCode]
	public static MessageParser<KCFIEHFBFDE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MotorcycleBuffTargetReflection.Descriptor.MessageTypes.get_Item(0);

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

	public string DLNLNDIBMAN => CBKLPGCFDGN;

	[DebuggerNonUserCode]
	public KCFIEHFBFDE Clone()
	{
		return new KCFIEHFBFDE(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public KCFIEHFBFDE(KCFIEHFBFDE FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		DOKADKJLIEI = FAGMGGJEEDO.DOKADKJLIEI;
		LKIAOABOHBJ = FAGMGGJEEDO.LKIAOABOHBJ;
	}

	[DebuggerNonUserCode]
	public bool Equals(KCFIEHFBFDE FAGMGGJEEDO)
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
		if (CBKLPGCFDGN != FAGMGGJEEDO.CBKLPGCFDGN)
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
			case 18u:
				BNDNGALMDAB = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				CBKLPGCFDGN = NJLELAOLJLP.ReadString();
				break;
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
		if (BNDNGALMDAB.Length != 0)
		{
			num ^= BNDNGALMDAB.GetHashCode();
		}
		if (CBKLPGCFDGN.Length != 0)
		{
			num ^= CBKLPGCFDGN.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public KCFIEHFBFDE()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KCFIEHFBFDE FAGMGGJEEDO)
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
			if (FAGMGGJEEDO.CBKLPGCFDGN.Length != 0)
			{
				CBKLPGCFDGN = FAGMGGJEEDO.CBKLPGCFDGN;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KCFIEHFBFDE);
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
		if (CBKLPGCFDGN.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CBKLPGCFDGN);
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
		if (BNDNGALMDAB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(BNDNGALMDAB);
		}
		if (CBKLPGCFDGN.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(CBKLPGCFDGN);
		}
	}
}
