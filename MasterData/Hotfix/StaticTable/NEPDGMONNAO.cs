using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class NEPDGMONNAO : FNJFJGIKAEC, IMessage<NEPDGMONNAO>, IMessage, IEquatable<NEPDGMONNAO>, IDeepCloneable<NEPDGMONNAO>
{
	private static readonly MessageParser<NEPDGMONNAO> MMNJJHHIGGP = new MessageParser<NEPDGMONNAO>(() => new NEPDGMONNAO());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int HOHNPMEEPCI = 2;

	private uint LLHICHBEACF;

	public const int LKMFBFFEDAK = 3;

	private uint JIBLHLBHOCC;

	public const int IBHAIMNPIDD = 4;

	private string LEHBFOIFNDA = "";

	public const int AGIPADHJOJB = 5;

	private string DLFFAMEGPMD = "";

	public const int CJAJHDCJEGI = 6;

	private string PLEHFDHEKIJ = "";

	[DebuggerNonUserCode]
	public static MessageParser<NEPDGMONNAO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Rouge2BattlePoolReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint PAFCOOAMNJC
	{
		get
		{
			return LLHICHBEACF;
		}
		set
		{
			LLHICHBEACF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GICFPAGICGE
	{
		get
		{
			return JIBLHLBHOCC;
		}
		set
		{
			JIBLHLBHOCC = value;
		}
	}

	[DebuggerNonUserCode]
	public string HCPDJJPAONE
	{
		get
		{
			return LEHBFOIFNDA;
		}
		set
		{
			LEHBFOIFNDA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string ACBADPHIJFI
	{
		get
		{
			return DLFFAMEGPMD;
		}
		set
		{
			DLFFAMEGPMD = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string IJCLHNDCDJJ
	{
		get
		{
			return PLEHFDHEKIJ;
		}
		set
		{
			PLEHFDHEKIJ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint KFCIDDNGOFM => PAFCOOAMNJC;

	public uint AKLDKDNDKIP => GICFPAGICGE;

	public string GDIJFKJKOPG => HCPDJJPAONE;

	public string BMOGPBDKOGI => ACBADPHIJFI;

	public string FEDCFKGPLOJ => IJCLHNDCDJJ;

	[DebuggerNonUserCode]
	public bool Equals(NEPDGMONNAO FAGMGGJEEDO)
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
		if (PAFCOOAMNJC != FAGMGGJEEDO.PAFCOOAMNJC)
		{
			return false;
		}
		if (GICFPAGICGE != FAGMGGJEEDO.GICFPAGICGE)
		{
			return false;
		}
		if (HCPDJJPAONE != FAGMGGJEEDO.HCPDJJPAONE)
		{
			return false;
		}
		if (ACBADPHIJFI != FAGMGGJEEDO.ACBADPHIJFI)
		{
			return false;
		}
		if (IJCLHNDCDJJ != FAGMGGJEEDO.IJCLHNDCDJJ)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (PAFCOOAMNJC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PAFCOOAMNJC);
		}
		if (GICFPAGICGE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GICFPAGICGE);
		}
		if (HCPDJJPAONE.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HCPDJJPAONE);
		}
		if (ACBADPHIJFI.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ACBADPHIJFI);
		}
		if (IJCLHNDCDJJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(IJCLHNDCDJJ);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public NEPDGMONNAO()
	{
	}

	[DebuggerNonUserCode]
	public NEPDGMONNAO(NEPDGMONNAO FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		LLHICHBEACF = FAGMGGJEEDO.LLHICHBEACF;
		JIBLHLBHOCC = FAGMGGJEEDO.JIBLHLBHOCC;
		LEHBFOIFNDA = FAGMGGJEEDO.LEHBFOIFNDA;
		DLFFAMEGPMD = FAGMGGJEEDO.DLFFAMEGPMD;
		PLEHFDHEKIJ = FAGMGGJEEDO.PLEHFDHEKIJ;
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
				PAFCOOAMNJC = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				GICFPAGICGE = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				HCPDJJPAONE = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				ACBADPHIJFI = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				IJCLHNDCDJJ = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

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
		if (PAFCOOAMNJC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(PAFCOOAMNJC);
		}
		if (GICFPAGICGE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(GICFPAGICGE);
		}
		if (HCPDJJPAONE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(HCPDJJPAONE);
		}
		if (ACBADPHIJFI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(ACBADPHIJFI);
		}
		if (IJCLHNDCDJJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(IJCLHNDCDJJ);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NEPDGMONNAO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.PAFCOOAMNJC != 0)
			{
				PAFCOOAMNJC = FAGMGGJEEDO.PAFCOOAMNJC;
			}
			if (FAGMGGJEEDO.GICFPAGICGE != 0)
			{
				GICFPAGICGE = FAGMGGJEEDO.GICFPAGICGE;
			}
			if (FAGMGGJEEDO.HCPDJJPAONE.Length != 0)
			{
				HCPDJJPAONE = FAGMGGJEEDO.HCPDJJPAONE;
			}
			if (FAGMGGJEEDO.ACBADPHIJFI.Length != 0)
			{
				ACBADPHIJFI = FAGMGGJEEDO.ACBADPHIJFI;
			}
			if (FAGMGGJEEDO.IJCLHNDCDJJ.Length != 0)
			{
				IJCLHNDCDJJ = FAGMGGJEEDO.IJCLHNDCDJJ;
			}
		}
	}

	[DebuggerNonUserCode]
	public NEPDGMONNAO Clone()
	{
		return new NEPDGMONNAO(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NEPDGMONNAO);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (PAFCOOAMNJC != 0)
		{
			num ^= PAFCOOAMNJC.GetHashCode();
		}
		if (GICFPAGICGE != 0)
		{
			num ^= GICFPAGICGE.GetHashCode();
		}
		if (HCPDJJPAONE.Length != 0)
		{
			num ^= HCPDJJPAONE.GetHashCode();
		}
		if (ACBADPHIJFI.Length != 0)
		{
			num ^= ACBADPHIJFI.GetHashCode();
		}
		if (IJCLHNDCDJJ.Length != 0)
		{
			num ^= IJCLHNDCDJJ.GetHashCode();
		}
		return num;
	}
}
