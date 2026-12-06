using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class AJAIODNOLND : FNJFJGIKAEC, IMessage<AJAIODNOLND>, IMessage, IEquatable<AJAIODNOLND>, IDeepCloneable<AJAIODNOLND>
{
	private static readonly MessageParser<AJAIODNOLND> MMNJJHHIGGP = new MessageParser<AJAIODNOLND>(() => new AJAIODNOLND());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int LNFFOBLIOFI = 2;

	private string LGFNIOEKJJP = "";

	public const int MNCLCJOKDOK = 3;

	private JPKBLHJDOAI GGEHHDNDIOC;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string GGKLEHPKANL => JKNELBKIHDI;

	public JPKBLHJDOAI AMBNIINFELC => DINEAOLCLKK;

	[DebuggerNonUserCode]
	public static MessageParser<AJAIODNOLND> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsBulletTypeReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string JKNELBKIHDI
	{
		get
		{
			return LGFNIOEKJJP;
		}
		set
		{
			LGFNIOEKJJP = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI DINEAOLCLKK
	{
		get
		{
			return GGEHHDNDIOC;
		}
		set
		{
			GGEHHDNDIOC = value;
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
		if (JKNELBKIHDI.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JKNELBKIHDI);
		}
		if (GGEHHDNDIOC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DINEAOLCLKK);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public AJAIODNOLND()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AJAIODNOLND);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public bool Equals(AJAIODNOLND FAGMGGJEEDO)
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
		if (JKNELBKIHDI != FAGMGGJEEDO.JKNELBKIHDI)
		{
			return false;
		}
		if (!object.Equals(DINEAOLCLKK, FAGMGGJEEDO.DINEAOLCLKK))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public AJAIODNOLND Clone()
	{
		return new AJAIODNOLND(this);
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
				JKNELBKIHDI = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				if (GGEHHDNDIOC == null)
				{
					GGEHHDNDIOC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(GGEHHDNDIOC);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AJAIODNOLND FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.JKNELBKIHDI.Length != 0)
		{
			JKNELBKIHDI = FAGMGGJEEDO.JKNELBKIHDI;
		}
		if (FAGMGGJEEDO.GGEHHDNDIOC != null)
		{
			if (GGEHHDNDIOC == null)
			{
				GGEHHDNDIOC = new JPKBLHJDOAI();
			}
			DINEAOLCLKK.MergeFrom(FAGMGGJEEDO.DINEAOLCLKK);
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
		if (JKNELBKIHDI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(JKNELBKIHDI);
		}
		if (GGEHHDNDIOC != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(DINEAOLCLKK);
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
		if (JKNELBKIHDI.Length != 0)
		{
			num ^= JKNELBKIHDI.GetHashCode();
		}
		if (GGEHHDNDIOC != null)
		{
			num ^= DINEAOLCLKK.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public AJAIODNOLND(AJAIODNOLND FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		LGFNIOEKJJP = FAGMGGJEEDO.LGFNIOEKJJP;
		DINEAOLCLKK = ((FAGMGGJEEDO.GGEHHDNDIOC != null) ? FAGMGGJEEDO.DINEAOLCLKK.Clone() : null);
	}
}
