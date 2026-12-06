using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class JNKJFKJGFFF : FNJFJGIKAEC, IMessage<JNKJFKJGFFF>, IMessage, IEquatable<JNKJFKJGFFF>, IDeepCloneable<JNKJFKJGFFF>
{
	private static readonly MessageParser<JNKJFKJGFFF> MMNJJHHIGGP = new MessageParser<JNKJFKJGFFF>(() => new JNKJFKJGFFF());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int CNKDNPBFEDC = 2;

	private JPKBLHJDOAI KBLJPPONFCG;

	public const int FHIMGHPEIJG = 3;

	private string IDGFBAPNFKP = "";

	public const int ENKEAJJFBOI = 4;

	private JPKBLHJDOAI LMEHGECIPPP;

	[DebuggerNonUserCode]
	public static MessageParser<JNKJFKJGFFF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsMapLegendReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI ACJCLECNEBA
	{
		get
		{
			return KBLJPPONFCG;
		}
		set
		{
			KBLJPPONFCG = value;
		}
	}

	[DebuggerNonUserCode]
	public string HDHIEMJPJFN
	{
		get
		{
			return IDGFBAPNFKP;
		}
		set
		{
			IDGFBAPNFKP = ProtoPreconditions.CheckNotNull(value, "value");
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

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI IFHPLMLJNGE => ACJCLECNEBA;

	public string BKDNOAABAGI => HDHIEMJPJFN;

	public JPKBLHJDOAI BFMLOLHOLPC => LFGKLDPELDJ;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (KBLJPPONFCG != null)
		{
			num ^= ACJCLECNEBA.GetHashCode();
		}
		if (HDHIEMJPJFN.Length != 0)
		{
			num ^= HDHIEMJPJFN.GetHashCode();
		}
		if (LMEHGECIPPP != null)
		{
			num ^= LFGKLDPELDJ.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (KBLJPPONFCG != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ACJCLECNEBA);
		}
		if (HDHIEMJPJFN.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HDHIEMJPJFN);
		}
		if (LMEHGECIPPP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LFGKLDPELDJ);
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
		if (KBLJPPONFCG != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(ACJCLECNEBA);
		}
		if (HDHIEMJPJFN.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(HDHIEMJPJFN);
		}
		if (LMEHGECIPPP != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(LFGKLDPELDJ);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JNKJFKJGFFF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.KBLJPPONFCG != null)
		{
			if (KBLJPPONFCG == null)
			{
				KBLJPPONFCG = new JPKBLHJDOAI();
			}
			ACJCLECNEBA.MergeFrom(FAGMGGJEEDO.ACJCLECNEBA);
		}
		if (FAGMGGJEEDO.HDHIEMJPJFN.Length != 0)
		{
			HDHIEMJPJFN = FAGMGGJEEDO.HDHIEMJPJFN;
		}
		if (FAGMGGJEEDO.LMEHGECIPPP != null)
		{
			if (LMEHGECIPPP == null)
			{
				LMEHGECIPPP = new JPKBLHJDOAI();
			}
			LFGKLDPELDJ.MergeFrom(FAGMGGJEEDO.LFGKLDPELDJ);
		}
	}

	[DebuggerNonUserCode]
	public JNKJFKJGFFF(JNKJFKJGFFF FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		ACJCLECNEBA = ((FAGMGGJEEDO.KBLJPPONFCG != null) ? FAGMGGJEEDO.ACJCLECNEBA.Clone() : null);
		IDGFBAPNFKP = FAGMGGJEEDO.IDGFBAPNFKP;
		LFGKLDPELDJ = ((FAGMGGJEEDO.LMEHGECIPPP != null) ? FAGMGGJEEDO.LFGKLDPELDJ.Clone() : null);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public JNKJFKJGFFF()
	{
	}

	[DebuggerNonUserCode]
	public JNKJFKJGFFF Clone()
	{
		return new JNKJFKJGFFF(this);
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
				if (KBLJPPONFCG == null)
				{
					KBLJPPONFCG = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(KBLJPPONFCG);
				break;
			case 26u:
				HDHIEMJPJFN = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				if (LMEHGECIPPP == null)
				{
					LMEHGECIPPP = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(LMEHGECIPPP);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JNKJFKJGFFF);
	}

	[DebuggerNonUserCode]
	public bool Equals(JNKJFKJGFFF FAGMGGJEEDO)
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
		if (!object.Equals(ACJCLECNEBA, FAGMGGJEEDO.ACJCLECNEBA))
		{
			return false;
		}
		if (HDHIEMJPJFN != FAGMGGJEEDO.HDHIEMJPJFN)
		{
			return false;
		}
		if (!object.Equals(LFGKLDPELDJ, FAGMGGJEEDO.LFGKLDPELDJ))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
