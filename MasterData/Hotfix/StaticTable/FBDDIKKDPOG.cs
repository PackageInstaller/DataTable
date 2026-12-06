using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class FBDDIKKDPOG : FNJFJGIKAEC, IMessage<FBDDIKKDPOG>, IMessage, IEquatable<FBDDIKKDPOG>, IDeepCloneable<FBDDIKKDPOG>
{
	private static readonly MessageParser<FBDDIKKDPOG> MMNJJHHIGGP = new MessageParser<FBDDIKKDPOG>(() => new FBDDIKKDPOG());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int CCBNAFCODNB = 2;

	private uint EAGHOAJIIFB;

	public const int ENKEAJJFBOI = 3;

	private JPKBLHJDOAI LMEHGECIPPP;

	public const int OKMLHDAHKMB = 4;

	private string NGCHFKAFNBN = "";

	public const int NGMDNOPHODH = 5;

	private uint CNEFFCAOPGF;

	[DebuggerNonUserCode]
	public static MessageParser<FBDDIKKDPOG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => TpsshootTaskReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint ACHCCCDNPPM
	{
		get
		{
			return EAGHOAJIIFB;
		}
		set
		{
			EAGHOAJIIFB = value;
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
	public string CDLGLPAMBLK
	{
		get
		{
			return NGCHFKAFNBN;
		}
		set
		{
			NGCHFKAFNBN = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint HEMDPCHAABF
	{
		get
		{
			return CNEFFCAOPGF;
		}
		set
		{
			CNEFFCAOPGF = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint OLJNLKIMMFB => ACHCCCDNPPM;

	public JPKBLHJDOAI BFMLOLHOLPC => LFGKLDPELDJ;

	public string MJBEIBBKNIN => CDLGLPAMBLK;

	public uint JBNHCMFEPCG => HEMDPCHAABF;

	[DebuggerNonUserCode]
	public bool Equals(FBDDIKKDPOG FAGMGGJEEDO)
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
		if (ACHCCCDNPPM != FAGMGGJEEDO.ACHCCCDNPPM)
		{
			return false;
		}
		if (!object.Equals(LFGKLDPELDJ, FAGMGGJEEDO.LFGKLDPELDJ))
		{
			return false;
		}
		if (CDLGLPAMBLK != FAGMGGJEEDO.CDLGLPAMBLK)
		{
			return false;
		}
		if (HEMDPCHAABF != FAGMGGJEEDO.HEMDPCHAABF)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public FBDDIKKDPOG()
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
				ACHCCCDNPPM = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				if (LMEHGECIPPP == null)
				{
					LMEHGECIPPP = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(LMEHGECIPPP);
				break;
			case 34u:
				CDLGLPAMBLK = NJLELAOLJLP.ReadString();
				break;
			case 40u:
				HEMDPCHAABF = NJLELAOLJLP.ReadUInt32();
				break;
			}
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
		if (ACHCCCDNPPM != 0)
		{
			num ^= ACHCCCDNPPM.GetHashCode();
		}
		if (LMEHGECIPPP != null)
		{
			num ^= LFGKLDPELDJ.GetHashCode();
		}
		if (CDLGLPAMBLK.Length != 0)
		{
			num ^= CDLGLPAMBLK.GetHashCode();
		}
		if (HEMDPCHAABF != 0)
		{
			num ^= HEMDPCHAABF.GetHashCode();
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
		if (ACHCCCDNPPM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(ACHCCCDNPPM);
		}
		if (LMEHGECIPPP != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(LFGKLDPELDJ);
		}
		if (CDLGLPAMBLK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(CDLGLPAMBLK);
		}
		if (HEMDPCHAABF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(HEMDPCHAABF);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FBDDIKKDPOG);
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
		if (ACHCCCDNPPM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ACHCCCDNPPM);
		}
		if (LMEHGECIPPP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LFGKLDPELDJ);
		}
		if (CDLGLPAMBLK.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CDLGLPAMBLK);
		}
		if (HEMDPCHAABF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HEMDPCHAABF);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public FBDDIKKDPOG Clone()
	{
		return new FBDDIKKDPOG(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FBDDIKKDPOG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.ACHCCCDNPPM != 0)
		{
			ACHCCCDNPPM = FAGMGGJEEDO.ACHCCCDNPPM;
		}
		if (FAGMGGJEEDO.LMEHGECIPPP != null)
		{
			if (LMEHGECIPPP == null)
			{
				LMEHGECIPPP = new JPKBLHJDOAI();
			}
			LFGKLDPELDJ.MergeFrom(FAGMGGJEEDO.LFGKLDPELDJ);
		}
		if (FAGMGGJEEDO.CDLGLPAMBLK.Length != 0)
		{
			CDLGLPAMBLK = FAGMGGJEEDO.CDLGLPAMBLK;
		}
		if (FAGMGGJEEDO.HEMDPCHAABF != 0)
		{
			HEMDPCHAABF = FAGMGGJEEDO.HEMDPCHAABF;
		}
	}

	[DebuggerNonUserCode]
	public FBDDIKKDPOG(FBDDIKKDPOG FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		EAGHOAJIIFB = FAGMGGJEEDO.EAGHOAJIIFB;
		LFGKLDPELDJ = ((FAGMGGJEEDO.LMEHGECIPPP != null) ? FAGMGGJEEDO.LFGKLDPELDJ.Clone() : null);
		NGCHFKAFNBN = FAGMGGJEEDO.NGCHFKAFNBN;
		CNEFFCAOPGF = FAGMGGJEEDO.CNEFFCAOPGF;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}
}
