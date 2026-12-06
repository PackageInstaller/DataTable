using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class LEHCMJDBEJD : FNJFJGIKAEC, IMessage<LEHCMJDBEJD>, IMessage, IEquatable<LEHCMJDBEJD>, IDeepCloneable<LEHCMJDBEJD>
{
	private static readonly MessageParser<LEHCMJDBEJD> MMNJJHHIGGP = new MessageParser<LEHCMJDBEJD>(() => new LEHCMJDBEJD());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int OEBECDEMOHO = 2;

	private JPKBLHJDOAI HIEKANEAKDD;

	public const int IIKELDLOOFM = 3;

	private uint IHHBEMMENOH;

	public const int AELPFEMGFCM = 4;

	private string IFPCJIMBKGC = "";

	[DebuggerNonUserCode]
	public static MessageParser<LEHCMJDBEJD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RecreationEntranceReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI KKOEHKINBAI
	{
		get
		{
			return HIEKANEAKDD;
		}
		set
		{
			HIEKANEAKDD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IDHNKHMOEHN
	{
		get
		{
			return IHHBEMMENOH;
		}
		set
		{
			IHHBEMMENOH = value;
		}
	}

	[DebuggerNonUserCode]
	public string PCNHEIGICDH
	{
		get
		{
			return IFPCJIMBKGC;
		}
		set
		{
			IFPCJIMBKGC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI LPBFGEOKOHK => KKOEHKINBAI;

	public uint AKJFLNJEBCF => IDHNKHMOEHN;

	public string OCMLFNKPGIA => PCNHEIGICDH;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (HIEKANEAKDD != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(KKOEHKINBAI);
		}
		if (IDHNKHMOEHN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(IDHNKHMOEHN);
		}
		if (PCNHEIGICDH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(PCNHEIGICDH);
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (HIEKANEAKDD != null)
		{
			num ^= KKOEHKINBAI.GetHashCode();
		}
		if (IDHNKHMOEHN != 0)
		{
			num ^= IDHNKHMOEHN.GetHashCode();
		}
		if (PCNHEIGICDH.Length != 0)
		{
			num ^= PCNHEIGICDH.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LEHCMJDBEJD);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (HIEKANEAKDD != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(KKOEHKINBAI);
		}
		if (IDHNKHMOEHN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IDHNKHMOEHN);
		}
		if (PCNHEIGICDH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PCNHEIGICDH);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(LEHCMJDBEJD FAGMGGJEEDO)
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
		if (!object.Equals(KKOEHKINBAI, FAGMGGJEEDO.KKOEHKINBAI))
		{
			return false;
		}
		if (IDHNKHMOEHN != FAGMGGJEEDO.IDHNKHMOEHN)
		{
			return false;
		}
		if (PCNHEIGICDH != FAGMGGJEEDO.PCNHEIGICDH)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public LEHCMJDBEJD(LEHCMJDBEJD FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		KKOEHKINBAI = ((FAGMGGJEEDO.HIEKANEAKDD != null) ? FAGMGGJEEDO.KKOEHKINBAI.Clone() : null);
		IHHBEMMENOH = FAGMGGJEEDO.IHHBEMMENOH;
		IFPCJIMBKGC = FAGMGGJEEDO.IFPCJIMBKGC;
	}

	[DebuggerNonUserCode]
	public LEHCMJDBEJD()
	{
	}

	[DebuggerNonUserCode]
	public LEHCMJDBEJD Clone()
	{
		return new LEHCMJDBEJD(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LEHCMJDBEJD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.HIEKANEAKDD != null)
		{
			if (HIEKANEAKDD == null)
			{
				HIEKANEAKDD = new JPKBLHJDOAI();
			}
			KKOEHKINBAI.MergeFrom(FAGMGGJEEDO.KKOEHKINBAI);
		}
		if (FAGMGGJEEDO.IDHNKHMOEHN != 0)
		{
			IDHNKHMOEHN = FAGMGGJEEDO.IDHNKHMOEHN;
		}
		if (FAGMGGJEEDO.PCNHEIGICDH.Length != 0)
		{
			PCNHEIGICDH = FAGMGGJEEDO.PCNHEIGICDH;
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
			case 18u:
				if (HIEKANEAKDD == null)
				{
					HIEKANEAKDD = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(HIEKANEAKDD);
				break;
			case 24u:
				IDHNKHMOEHN = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				PCNHEIGICDH = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}
}
