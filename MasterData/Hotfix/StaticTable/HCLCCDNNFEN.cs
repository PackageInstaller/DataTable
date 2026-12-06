using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class HCLCCDNNFEN : FNJFJGIKAEC, IMessage<HCLCCDNNFEN>, IMessage, IEquatable<HCLCCDNNFEN>, IDeepCloneable<HCLCCDNNFEN>
{
	private static readonly MessageParser<HCLCCDNNFEN> MMNJJHHIGGP = new MessageParser<HCLCCDNNFEN>(() => new HCLCCDNNFEN());

	public const int MIEOHHEGMIH = 1;

	private int NAJBBPEDLOM;

	public const int ENKEAJJFBOI = 2;

	private JPKBLHJDOAI LMEHGECIPPP;

	public const int LKNGJLAKNJE = 3;

	private int CJGINBHEKFH;

	public const int OCGHPKAEPFL = 4;

	private string AADOIBGMNHK = "";

	[DebuggerNonUserCode]
	public static MessageParser<HCLCCDNNFEN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ChessAttrResultReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public int BJHIGAPDGBP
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
	public JPKBLHJDOAI LFGKLDPELDJ
	{
		get
		{
			return LMEHGECIPPP;
		}
		set
		{
			LMEHGECIPPP = value;
		}
	}

	[DebuggerNonUserCode]
	public int MJDDGDBELJG
	{
		get
		{
			return CJGINBHEKFH;
		}
		set
		{
			CJGINBHEKFH = value;
		}
	}

	[DebuggerNonUserCode]
	public string DNKINNAGKKE
	{
		get
		{
			return AADOIBGMNHK;
		}
		set
		{
			AADOIBGMNHK = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public int IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI BFMLOLHOLPC => LFGKLDPELDJ;

	public int BAEFPGKDNNO => MJDDGDBELJG;

	public string IMBDBDFDNLH => DNKINNAGKKE;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HCLCCDNNFEN);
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadInt32();
				break;
			case 18u:
				if (LMEHGECIPPP == null)
				{
					LMEHGECIPPP = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(LMEHGECIPPP);
				break;
			case 24u:
				MJDDGDBELJG = NJLELAOLJLP.ReadInt32();
				break;
			case 34u:
				DNKINNAGKKE = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public HCLCCDNNFEN Clone()
	{
		return new HCLCCDNNFEN(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(HCLCCDNNFEN FAGMGGJEEDO)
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
		if (!object.Equals(LFGKLDPELDJ, FAGMGGJEEDO.LFGKLDPELDJ))
		{
			return false;
		}
		if (MJDDGDBELJG != FAGMGGJEEDO.MJDDGDBELJG)
		{
			return false;
		}
		if (DNKINNAGKKE != FAGMGGJEEDO.DNKINNAGKKE)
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
			num += 1 + CodedOutputStream.ComputeInt32Size(BJHIGAPDGBP);
		}
		if (LMEHGECIPPP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LFGKLDPELDJ);
		}
		if (MJDDGDBELJG != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MJDDGDBELJG);
		}
		if (DNKINNAGKKE.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DNKINNAGKKE);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public HCLCCDNNFEN(HCLCCDNNFEN FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		LFGKLDPELDJ = ((FAGMGGJEEDO.LMEHGECIPPP != null) ? FAGMGGJEEDO.LFGKLDPELDJ.Clone() : null);
		CJGINBHEKFH = FAGMGGJEEDO.CJGINBHEKFH;
		AADOIBGMNHK = FAGMGGJEEDO.AADOIBGMNHK;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt32(BJHIGAPDGBP);
		}
		if (LMEHGECIPPP != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(LFGKLDPELDJ);
		}
		if (MJDDGDBELJG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(MJDDGDBELJG);
		}
		if (DNKINNAGKKE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(DNKINNAGKKE);
		}
	}

	[DebuggerNonUserCode]
	public HCLCCDNNFEN()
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
		if (LMEHGECIPPP != null)
		{
			num ^= LFGKLDPELDJ.GetHashCode();
		}
		if (MJDDGDBELJG != 0)
		{
			num ^= MJDDGDBELJG.GetHashCode();
		}
		if (DNKINNAGKKE.Length != 0)
		{
			num ^= DNKINNAGKKE.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HCLCCDNNFEN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.LMEHGECIPPP != null)
		{
			if (LMEHGECIPPP == null)
			{
				LMEHGECIPPP = new JPKBLHJDOAI();
			}
			LFGKLDPELDJ.MergeFrom(FAGMGGJEEDO.LFGKLDPELDJ);
		}
		if (FAGMGGJEEDO.MJDDGDBELJG != 0)
		{
			MJDDGDBELJG = FAGMGGJEEDO.MJDDGDBELJG;
		}
		if (FAGMGGJEEDO.DNKINNAGKKE.Length != 0)
		{
			DNKINNAGKKE = FAGMGGJEEDO.DNKINNAGKKE;
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
