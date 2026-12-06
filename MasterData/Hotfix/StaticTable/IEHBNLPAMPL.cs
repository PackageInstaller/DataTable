using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class IEHBNLPAMPL : FNJFJGIKAEC, IMessage<IEHBNLPAMPL>, IMessage, IEquatable<IEHBNLPAMPL>, IDeepCloneable<IEHBNLPAMPL>
{
	private static readonly MessageParser<IEHBNLPAMPL> MMNJJHHIGGP = new MessageParser<IEHBNLPAMPL>(() => new IEHBNLPAMPL());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int HOHNPMEEPCI = 2;

	private uint LLHICHBEACF;

	public const int PMIFLPNHNAL = 3;

	private uint JHAGPLAPHHM;

	public const int JKENDMDCJCN = 4;

	private int AKPNCIJDKPC;

	public const int HNONNOLIHJP = 5;

	private uint JHCCDBIKEPF;

	[DebuggerNonUserCode]
	public static MessageParser<IEHBNLPAMPL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GachaCheckReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint KIMCHJMHHJP
	{
		get
		{
			return JHAGPLAPHHM;
		}
		set
		{
			JHAGPLAPHHM = value;
		}
	}

	[DebuggerNonUserCode]
	public int KKFOOOLGPIL
	{
		get
		{
			return AKPNCIJDKPC;
		}
		set
		{
			AKPNCIJDKPC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OBNGPDFHLDO
	{
		get
		{
			return JHCCDBIKEPF;
		}
		set
		{
			JHCCDBIKEPF = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint KFCIDDNGOFM => PAFCOOAMNJC;

	public uint GDBHPCCCFEC => KIMCHJMHHJP;

	public int JOMCPKJJPJF => KKFOOOLGPIL;

	public uint IEGOIPBFDCL => OBNGPDFHLDO;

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
		if (KIMCHJMHHJP != 0)
		{
			num ^= KIMCHJMHHJP.GetHashCode();
		}
		if (KKFOOOLGPIL != 0)
		{
			num ^= KKFOOOLGPIL.GetHashCode();
		}
		if (OBNGPDFHLDO != 0)
		{
			num ^= OBNGPDFHLDO.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(IEHBNLPAMPL FAGMGGJEEDO)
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
		if (KIMCHJMHHJP != FAGMGGJEEDO.KIMCHJMHHJP)
		{
			return false;
		}
		if (KKFOOOLGPIL != FAGMGGJEEDO.KKFOOOLGPIL)
		{
			return false;
		}
		if (OBNGPDFHLDO != FAGMGGJEEDO.OBNGPDFHLDO)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public IEHBNLPAMPL()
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
				PAFCOOAMNJC = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				KIMCHJMHHJP = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				KKFOOOLGPIL = NJLELAOLJLP.ReadInt32();
				break;
			case 40u:
				OBNGPDFHLDO = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public IEHBNLPAMPL(IEHBNLPAMPL FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		LLHICHBEACF = FAGMGGJEEDO.LLHICHBEACF;
		JHAGPLAPHHM = FAGMGGJEEDO.JHAGPLAPHHM;
		AKPNCIJDKPC = FAGMGGJEEDO.AKPNCIJDKPC;
		JHCCDBIKEPF = FAGMGGJEEDO.JHCCDBIKEPF;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IEHBNLPAMPL);
	}

	[DebuggerNonUserCode]
	public IEHBNLPAMPL Clone()
	{
		return new IEHBNLPAMPL(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IEHBNLPAMPL FAGMGGJEEDO)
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
			if (FAGMGGJEEDO.KIMCHJMHHJP != 0)
			{
				KIMCHJMHHJP = FAGMGGJEEDO.KIMCHJMHHJP;
			}
			if (FAGMGGJEEDO.KKFOOOLGPIL != 0)
			{
				KKFOOOLGPIL = FAGMGGJEEDO.KKFOOOLGPIL;
			}
			if (FAGMGGJEEDO.OBNGPDFHLDO != 0)
			{
				OBNGPDFHLDO = FAGMGGJEEDO.OBNGPDFHLDO;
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
		if (PAFCOOAMNJC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PAFCOOAMNJC);
		}
		if (KIMCHJMHHJP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KIMCHJMHHJP);
		}
		if (KKFOOOLGPIL != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(KKFOOOLGPIL);
		}
		if (OBNGPDFHLDO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OBNGPDFHLDO);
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
		if (PAFCOOAMNJC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(PAFCOOAMNJC);
		}
		if (KIMCHJMHHJP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(KIMCHJMHHJP);
		}
		if (KKFOOOLGPIL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt32(KKFOOOLGPIL);
		}
		if (OBNGPDFHLDO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(OBNGPDFHLDO);
		}
	}
}
