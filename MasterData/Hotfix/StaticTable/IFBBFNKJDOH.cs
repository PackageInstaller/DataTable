using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class IFBBFNKJDOH : FNJFJGIKAEC, IMessage<IFBBFNKJDOH>, IMessage, IEquatable<IFBBFNKJDOH>, IDeepCloneable<IFBBFNKJDOH>
{
	private static readonly MessageParser<IFBBFNKJDOH> MMNJJHHIGGP = new MessageParser<IFBBFNKJDOH>(() => new IFBBFNKJDOH());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int OCGHPKAEPFL = 2;

	private int AADOIBGMNHK;

	public const int JOCBNPJBOPJ = 3;

	private int NGIANHJNBID;

	[DebuggerNonUserCode]
	public static MessageParser<IFBBFNKJDOH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneLevelReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int DNKINNAGKKE
	{
		get
		{
			return AADOIBGMNHK;
		}
		set
		{
			AADOIBGMNHK = value;
		}
	}

	[DebuggerNonUserCode]
	public int CBIALCJNPJB
	{
		get
		{
			return NGIANHJNBID;
		}
		set
		{
			NGIANHJNBID = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public int IMBDBDFDNLH => DNKINNAGKKE;

	public int MFLKKHFFIOC => CBIALCJNPJB;

	[DebuggerNonUserCode]
	public IFBBFNKJDOH()
	{
	}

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
				DNKINNAGKKE = NJLELAOLJLP.ReadInt32();
				break;
			case 24u:
				CBIALCJNPJB = NJLELAOLJLP.ReadInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public IFBBFNKJDOH Clone()
	{
		return new IFBBFNKJDOH(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (DNKINNAGKKE != 0)
		{
			num ^= DNKINNAGKKE.GetHashCode();
		}
		if (CBIALCJNPJB != 0)
		{
			num ^= CBIALCJNPJB.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IFBBFNKJDOH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.DNKINNAGKKE != 0)
			{
				DNKINNAGKKE = FAGMGGJEEDO.DNKINNAGKKE;
			}
			if (FAGMGGJEEDO.CBIALCJNPJB != 0)
			{
				CBIALCJNPJB = FAGMGGJEEDO.CBIALCJNPJB;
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
		if (DNKINNAGKKE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(DNKINNAGKKE);
		}
		if (CBIALCJNPJB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(CBIALCJNPJB);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IFBBFNKJDOH);
	}

	[DebuggerNonUserCode]
	public bool Equals(IFBBFNKJDOH FAGMGGJEEDO)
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
		if (DNKINNAGKKE != FAGMGGJEEDO.DNKINNAGKKE)
		{
			return false;
		}
		if (CBIALCJNPJB != FAGMGGJEEDO.CBIALCJNPJB)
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
		if (DNKINNAGKKE != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DNKINNAGKKE);
		}
		if (CBIALCJNPJB != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CBIALCJNPJB);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public IFBBFNKJDOH(IFBBFNKJDOH FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		AADOIBGMNHK = FAGMGGJEEDO.AADOIBGMNHK;
		NGIANHJNBID = FAGMGGJEEDO.NGIANHJNBID;
	}
}
