using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class ODPMLOPLCLO : FNJFJGIKAEC, IMessage<ODPMLOPLCLO>, IMessage, IEquatable<ODPMLOPLCLO>, IDeepCloneable<ODPMLOPLCLO>
{
	private static readonly MessageParser<ODPMLOPLCLO> MMNJJHHIGGP = new MessageParser<ODPMLOPLCLO>(() => new ODPMLOPLCLO());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int JCCKIGLCPCG = 2;

	private bool LNJLKGDFGCB;

	public const int MGGGANKLOIF = 3;

	private uint EKOMPHPGDKP;

	[DebuggerNonUserCode]
	public static MessageParser<ODPMLOPLCLO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => InitItemCsReflection.Descriptor.MessageTypes.get_Item(0);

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
	public bool BILEPBLCJLB
	{
		get
		{
			return LNJLKGDFGCB;
		}
		set
		{
			LNJLKGDFGCB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GIGDENHOILM
	{
		get
		{
			return EKOMPHPGDKP;
		}
		set
		{
			EKOMPHPGDKP = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public bool EMHADKDEAKD => BILEPBLCJLB;

	public uint LFDNCLDHJIK => GIGDENHOILM;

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
				BILEPBLCJLB = NJLELAOLJLP.ReadBool();
				break;
			case 24u:
				GIGDENHOILM = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(ODPMLOPLCLO FAGMGGJEEDO)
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
		if (BILEPBLCJLB != FAGMGGJEEDO.BILEPBLCJLB)
		{
			return false;
		}
		if (GIGDENHOILM != FAGMGGJEEDO.GIGDENHOILM)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public ODPMLOPLCLO Clone()
	{
		return new ODPMLOPLCLO(this);
	}

	[DebuggerNonUserCode]
	public ODPMLOPLCLO()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (BILEPBLCJLB)
		{
			num ^= BILEPBLCJLB.GetHashCode();
		}
		if (GIGDENHOILM != 0)
		{
			num ^= GIGDENHOILM.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ODPMLOPLCLO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.BILEPBLCJLB)
			{
				BILEPBLCJLB = FAGMGGJEEDO.BILEPBLCJLB;
			}
			if (FAGMGGJEEDO.GIGDENHOILM != 0)
			{
				GIGDENHOILM = FAGMGGJEEDO.GIGDENHOILM;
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
		if (BILEPBLCJLB)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteBool(BILEPBLCJLB);
		}
		if (GIGDENHOILM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(GIGDENHOILM);
		}
	}

	[DebuggerNonUserCode]
	public ODPMLOPLCLO(ODPMLOPLCLO FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		LNJLKGDFGCB = FAGMGGJEEDO.LNJLKGDFGCB;
		EKOMPHPGDKP = FAGMGGJEEDO.EKOMPHPGDKP;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ODPMLOPLCLO);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (BILEPBLCJLB)
		{
			num += 2;
		}
		if (GIGDENHOILM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GIGDENHOILM);
		}
		return num;
	}
}
