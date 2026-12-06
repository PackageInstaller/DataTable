using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class LMCMNDEGCAB : FNJFJGIKAEC, IMessage<LMCMNDEGCAB>, IMessage, IEquatable<LMCMNDEGCAB>, IDeepCloneable<LMCMNDEGCAB>
{
	private static readonly MessageParser<LMCMNDEGCAB> MMNJJHHIGGP = new MessageParser<LMCMNDEGCAB>(() => new LMCMNDEGCAB());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int PBHEIAHKNJD = 2;

	private string GNLIAMDGJOG = "";

	public const int MKPAPACKILN = 3;

	private int NJJJMMKLFCK;

	[DebuggerNonUserCode]
	public static MessageParser<LMCMNDEGCAB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BattleVideoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string LPKNPCOLKDJ
	{
		get
		{
			return GNLIAMDGJOG;
		}
		set
		{
			GNLIAMDGJOG = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int MMBJPNLJEAN
	{
		get
		{
			return NJJJMMKLFCK;
		}
		set
		{
			NJJJMMKLFCK = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string LJOKKHADJFE => LPKNPCOLKDJ;

	public int IIHOOPNILOB => MMBJPNLJEAN;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (LPKNPCOLKDJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(LPKNPCOLKDJ);
		}
		if (MMBJPNLJEAN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(MMBJPNLJEAN);
		}
	}

	[DebuggerNonUserCode]
	public LMCMNDEGCAB()
	{
	}

	[DebuggerNonUserCode]
	public LMCMNDEGCAB Clone()
	{
		return new LMCMNDEGCAB(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (LPKNPCOLKDJ.Length != 0)
		{
			num ^= LPKNPCOLKDJ.GetHashCode();
		}
		if (MMBJPNLJEAN != 0)
		{
			num ^= MMBJPNLJEAN.GetHashCode();
		}
		return num;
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
				LPKNPCOLKDJ = NJLELAOLJLP.ReadString();
				break;
			case 24u:
				MMBJPNLJEAN = NJLELAOLJLP.ReadInt32();
				break;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LMCMNDEGCAB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.LPKNPCOLKDJ.Length != 0)
			{
				LPKNPCOLKDJ = FAGMGGJEEDO.LPKNPCOLKDJ;
			}
			if (FAGMGGJEEDO.MMBJPNLJEAN != 0)
			{
				MMBJPNLJEAN = FAGMGGJEEDO.MMBJPNLJEAN;
			}
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (LPKNPCOLKDJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LPKNPCOLKDJ);
		}
		if (MMBJPNLJEAN != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MMBJPNLJEAN);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public LMCMNDEGCAB(LMCMNDEGCAB FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GNLIAMDGJOG = FAGMGGJEEDO.GNLIAMDGJOG;
		NJJJMMKLFCK = FAGMGGJEEDO.NJJJMMKLFCK;
	}

	[DebuggerNonUserCode]
	public bool Equals(LMCMNDEGCAB FAGMGGJEEDO)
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
		if (LPKNPCOLKDJ != FAGMGGJEEDO.LPKNPCOLKDJ)
		{
			return false;
		}
		if (MMBJPNLJEAN != FAGMGGJEEDO.MMBJPNLJEAN)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LMCMNDEGCAB);
	}
}
