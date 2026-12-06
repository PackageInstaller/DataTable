using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class PEOLMPPNEDF : FNJFJGIKAEC, IMessage<PEOLMPPNEDF>, IMessage, IEquatable<PEOLMPPNEDF>, IDeepCloneable<PEOLMPPNEDF>
{
	private static readonly MessageParser<PEOLMPPNEDF> MMNJJHHIGGP = new MessageParser<PEOLMPPNEDF>(() => new PEOLMPPNEDF());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int OKCEFEFAJHM = 2;

	private uint HJIJHLMCOFG;

	public const int NDMAPHBNAKC = 3;

	private string NFJPHMMFGJO = "";

	[DebuggerNonUserCode]
	public static MessageParser<PEOLMPPNEDF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PriceRangeReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint HGBCGAFFGLN
	{
		get
		{
			return HJIJHLMCOFG;
		}
		set
		{
			HJIJHLMCOFG = value;
		}
	}

	[DebuggerNonUserCode]
	public string PIEDMOCPBIA
	{
		get
		{
			return NFJPHMMFGJO;
		}
		set
		{
			NFJPHMMFGJO = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint IAFBGHFNOMM => HGBCGAFFGLN;

	public string HKPAHFPAMPI => PIEDMOCPBIA;

	[DebuggerNonUserCode]
	public PEOLMPPNEDF()
	{
	}

	[DebuggerNonUserCode]
	public PEOLMPPNEDF Clone()
	{
		return new PEOLMPPNEDF(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (HGBCGAFFGLN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HGBCGAFFGLN);
		}
		if (PIEDMOCPBIA.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PIEDMOCPBIA);
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public PEOLMPPNEDF(PEOLMPPNEDF FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		HJIJHLMCOFG = FAGMGGJEEDO.HJIJHLMCOFG;
		NFJPHMMFGJO = FAGMGGJEEDO.NFJPHMMFGJO;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (HGBCGAFFGLN != 0)
		{
			num ^= HGBCGAFFGLN.GetHashCode();
		}
		if (PIEDMOCPBIA.Length != 0)
		{
			num ^= PIEDMOCPBIA.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(PEOLMPPNEDF FAGMGGJEEDO)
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
		if (HGBCGAFFGLN != FAGMGGJEEDO.HGBCGAFFGLN)
		{
			return false;
		}
		if (PIEDMOCPBIA != FAGMGGJEEDO.PIEDMOCPBIA)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PEOLMPPNEDF);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (HGBCGAFFGLN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(HGBCGAFFGLN);
		}
		if (PIEDMOCPBIA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(PIEDMOCPBIA);
		}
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
				HGBCGAFFGLN = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				PIEDMOCPBIA = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PEOLMPPNEDF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.HGBCGAFFGLN != 0)
			{
				HGBCGAFFGLN = FAGMGGJEEDO.HGBCGAFFGLN;
			}
			if (FAGMGGJEEDO.PIEDMOCPBIA.Length != 0)
			{
				PIEDMOCPBIA = FAGMGGJEEDO.PIEDMOCPBIA;
			}
		}
	}
}
