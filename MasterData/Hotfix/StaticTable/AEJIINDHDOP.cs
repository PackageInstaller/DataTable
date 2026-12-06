using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class AEJIINDHDOP : FNJFJGIKAEC, IMessage<AEJIINDHDOP>, IMessage, IEquatable<AEJIINDHDOP>, IDeepCloneable<AEJIINDHDOP>
{
	private static readonly MessageParser<AEJIINDHDOP> MMNJJHHIGGP = new MessageParser<AEJIINDHDOP>(() => new AEJIINDHDOP());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int HNABEOHBLKM = 2;

	private uint KAJJICOFJNF;

	public const int FMACANBENDG = 3;

	private uint OHAGPKPOBDL;

	public const int ACBMIMBCMPC = 4;

	private uint CHBJDCMCDBL;

	[DebuggerNonUserCode]
	public static MessageParser<AEJIINDHDOP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => JigsawFragReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint BKGMKBNHMKE
	{
		get
		{
			return KAJJICOFJNF;
		}
		set
		{
			KAJJICOFJNF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IMHJKPOAJAN
	{
		get
		{
			return OHAGPKPOBDL;
		}
		set
		{
			OHAGPKPOBDL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HLADJHLODFB
	{
		get
		{
			return CHBJDCMCDBL;
		}
		set
		{
			CHBJDCMCDBL = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint CNMFMKGDCLF => BKGMKBNHMKE;

	public uint JEDCFEJFHAK => IMHJKPOAJAN;

	public uint DOCDCNHPKDD => HLADJHLODFB;

	[DebuggerNonUserCode]
	public AEJIINDHDOP Clone()
	{
		return new AEJIINDHDOP(this);
	}

	[DebuggerNonUserCode]
	public AEJIINDHDOP(AEJIINDHDOP FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		KAJJICOFJNF = FAGMGGJEEDO.KAJJICOFJNF;
		OHAGPKPOBDL = FAGMGGJEEDO.OHAGPKPOBDL;
		CHBJDCMCDBL = FAGMGGJEEDO.CHBJDCMCDBL;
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
				BKGMKBNHMKE = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				IMHJKPOAJAN = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				HLADJHLODFB = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AEJIINDHDOP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.BKGMKBNHMKE != 0)
			{
				BKGMKBNHMKE = FAGMGGJEEDO.BKGMKBNHMKE;
			}
			if (FAGMGGJEEDO.IMHJKPOAJAN != 0)
			{
				IMHJKPOAJAN = FAGMGGJEEDO.IMHJKPOAJAN;
			}
			if (FAGMGGJEEDO.HLADJHLODFB != 0)
			{
				HLADJHLODFB = FAGMGGJEEDO.HLADJHLODFB;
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
		if (BKGMKBNHMKE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BKGMKBNHMKE);
		}
		if (IMHJKPOAJAN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IMHJKPOAJAN);
		}
		if (HLADJHLODFB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HLADJHLODFB);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AEJIINDHDOP);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(AEJIINDHDOP FAGMGGJEEDO)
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
		if (BKGMKBNHMKE != FAGMGGJEEDO.BKGMKBNHMKE)
		{
			return false;
		}
		if (IMHJKPOAJAN != FAGMGGJEEDO.IMHJKPOAJAN)
		{
			return false;
		}
		if (HLADJHLODFB != FAGMGGJEEDO.HLADJHLODFB)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (BKGMKBNHMKE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BKGMKBNHMKE);
		}
		if (IMHJKPOAJAN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(IMHJKPOAJAN);
		}
		if (HLADJHLODFB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(HLADJHLODFB);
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
		if (BKGMKBNHMKE != 0)
		{
			num ^= BKGMKBNHMKE.GetHashCode();
		}
		if (IMHJKPOAJAN != 0)
		{
			num ^= IMHJKPOAJAN.GetHashCode();
		}
		if (HLADJHLODFB != 0)
		{
			num ^= HLADJHLODFB.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public AEJIINDHDOP()
	{
	}
}
