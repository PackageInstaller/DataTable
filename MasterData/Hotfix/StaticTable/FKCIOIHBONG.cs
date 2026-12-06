using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class FKCIOIHBONG : FNJFJGIKAEC, IMessage<FKCIOIHBONG>, IMessage, IEquatable<FKCIOIHBONG>, IDeepCloneable<FKCIOIHBONG>
{
	private static readonly MessageParser<FKCIOIHBONG> MMNJJHHIGGP = new MessageParser<FKCIOIHBONG>(() => new FKCIOIHBONG());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int IIKELDLOOFM = 2;

	private uint IHHBEMMENOH;

	public const int EDINHJOACPK = 3;

	private uint EBDAKHLBOCJ;

	public const int NAFHDFKOOKI = 4;

	private uint EAEEJHJEING;

	public const int AHNILDDFOBB = 5;

	private string JGNCJIKMJNF = "";

	public const int ENKEAJJFBOI = 6;

	private JPKBLHJDOAI LMEHGECIPPP;

	[DebuggerNonUserCode]
	public static MessageParser<FKCIOIHBONG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneContractReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint CNHNFJHFNBG
	{
		get
		{
			return EBDAKHLBOCJ;
		}
		set
		{
			EBDAKHLBOCJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DMBKLALGHNG
	{
		get
		{
			return EAEEJHJEING;
		}
		set
		{
			EAEEJHJEING = value;
		}
	}

	[DebuggerNonUserCode]
	public string OOBBOHNBMHJ
	{
		get
		{
			return JGNCJIKMJNF;
		}
		set
		{
			JGNCJIKMJNF = ProtoPreconditions.CheckNotNull(value, "value");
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

	public uint AKJFLNJEBCF => IDHNKHMOEHN;

	public uint MJEKIMJAODN => CNHNFJHFNBG;

	public uint IFMMPGKNKKH => DMBKLALGHNG;

	public string DLCIFIMODHK => OOBBOHNBMHJ;

	public JPKBLHJDOAI BFMLOLHOLPC => LFGKLDPELDJ;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (IDHNKHMOEHN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(IDHNKHMOEHN);
		}
		if (CNHNFJHFNBG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(CNHNFJHFNBG);
		}
		if (DMBKLALGHNG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(DMBKLALGHNG);
		}
		if (OOBBOHNBMHJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(OOBBOHNBMHJ);
		}
		if (LMEHGECIPPP != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(LFGKLDPELDJ);
		}
	}

	[DebuggerNonUserCode]
	public FKCIOIHBONG()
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
		if (IDHNKHMOEHN != 0)
		{
			num ^= IDHNKHMOEHN.GetHashCode();
		}
		if (CNHNFJHFNBG != 0)
		{
			num ^= CNHNFJHFNBG.GetHashCode();
		}
		if (DMBKLALGHNG != 0)
		{
			num ^= DMBKLALGHNG.GetHashCode();
		}
		if (OOBBOHNBMHJ.Length != 0)
		{
			num ^= OOBBOHNBMHJ.GetHashCode();
		}
		if (LMEHGECIPPP != null)
		{
			num ^= LFGKLDPELDJ.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(FKCIOIHBONG FAGMGGJEEDO)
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
		if (IDHNKHMOEHN != FAGMGGJEEDO.IDHNKHMOEHN)
		{
			return false;
		}
		if (CNHNFJHFNBG != FAGMGGJEEDO.CNHNFJHFNBG)
		{
			return false;
		}
		if (DMBKLALGHNG != FAGMGGJEEDO.DMBKLALGHNG)
		{
			return false;
		}
		if (OOBBOHNBMHJ != FAGMGGJEEDO.OOBBOHNBMHJ)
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
				IDHNKHMOEHN = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				CNHNFJHFNBG = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				DMBKLALGHNG = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				OOBBOHNBMHJ = NJLELAOLJLP.ReadString();
				break;
			case 50u:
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
	public FKCIOIHBONG(FKCIOIHBONG FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		IHHBEMMENOH = FAGMGGJEEDO.IHHBEMMENOH;
		EBDAKHLBOCJ = FAGMGGJEEDO.EBDAKHLBOCJ;
		EAEEJHJEING = FAGMGGJEEDO.EAEEJHJEING;
		JGNCJIKMJNF = FAGMGGJEEDO.JGNCJIKMJNF;
		LFGKLDPELDJ = ((FAGMGGJEEDO.LMEHGECIPPP != null) ? FAGMGGJEEDO.LFGKLDPELDJ.Clone() : null);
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

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (IDHNKHMOEHN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IDHNKHMOEHN);
		}
		if (CNHNFJHFNBG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CNHNFJHFNBG);
		}
		if (DMBKLALGHNG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DMBKLALGHNG);
		}
		if (OOBBOHNBMHJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OOBBOHNBMHJ);
		}
		if (LMEHGECIPPP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LFGKLDPELDJ);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FKCIOIHBONG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.IDHNKHMOEHN != 0)
		{
			IDHNKHMOEHN = FAGMGGJEEDO.IDHNKHMOEHN;
		}
		if (FAGMGGJEEDO.CNHNFJHFNBG != 0)
		{
			CNHNFJHFNBG = FAGMGGJEEDO.CNHNFJHFNBG;
		}
		if (FAGMGGJEEDO.DMBKLALGHNG != 0)
		{
			DMBKLALGHNG = FAGMGGJEEDO.DMBKLALGHNG;
		}
		if (FAGMGGJEEDO.OOBBOHNBMHJ.Length != 0)
		{
			OOBBOHNBMHJ = FAGMGGJEEDO.OOBBOHNBMHJ;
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FKCIOIHBONG);
	}

	[DebuggerNonUserCode]
	public FKCIOIHBONG Clone()
	{
		return new FKCIOIHBONG(this);
	}
}
