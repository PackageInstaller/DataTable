using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class LNAFADIDGAP : FNJFJGIKAEC, IMessage<LNAFADIDGAP>, IMessage, IEquatable<LNAFADIDGAP>, IDeepCloneable<LNAFADIDGAP>
{
	private static readonly MessageParser<LNAFADIDGAP> MMNJJHHIGGP = new MessageParser<LNAFADIDGAP>(() => new LNAFADIDGAP());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int HFNEDOLDPOE = 2;

	private uint JCJCNHJNLHA;

	public const int EACDDIIBBGJ = 3;

	private string ACABCKDOCDN = "";

	public const int LMPKANAJCMO = 4;

	private uint BLBLPGBNNGF;

	public const int GOGMGKPCNCD = 5;

	private uint DDOMFCICOBG;

	public const int GBGFJAPEKJP = 6;

	private uint PAMKNOBBIII;

	[DebuggerNonUserCode]
	public static MessageParser<LNAFADIDGAP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ChessStageCellReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint BJHCINKIEBB
	{
		get
		{
			return JCJCNHJNLHA;
		}
		set
		{
			JCJCNHJNLHA = value;
		}
	}

	[DebuggerNonUserCode]
	public string JMMMHCCHMJP
	{
		get
		{
			return ACABCKDOCDN;
		}
		set
		{
			ACABCKDOCDN = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint ALFNCBELBMB
	{
		get
		{
			return BLBLPGBNNGF;
		}
		set
		{
			BLBLPGBNNGF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GGGNLEPONKH
	{
		get
		{
			return DDOMFCICOBG;
		}
		set
		{
			DDOMFCICOBG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GNGPGLNOPKE
	{
		get
		{
			return PAMKNOBBIII;
		}
		set
		{
			PAMKNOBBIII = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint NLNIODAMACF => BJHCINKIEBB;

	public string HPFIIAAENEO => JMMMHCCHMJP;

	public uint OJBAJGOJJJA => ALFNCBELBMB;

	public uint GAIPDBJLKGI => GGGNLEPONKH;

	public uint AOBDLHPMONO => GNGPGLNOPKE;

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (BJHCINKIEBB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BJHCINKIEBB);
		}
		if (JMMMHCCHMJP.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(JMMMHCCHMJP);
		}
		if (ALFNCBELBMB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(ALFNCBELBMB);
		}
		if (GGGNLEPONKH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(GGGNLEPONKH);
		}
		if (GNGPGLNOPKE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(GNGPGLNOPKE);
		}
	}

	[DebuggerNonUserCode]
	public LNAFADIDGAP(LNAFADIDGAP FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		JCJCNHJNLHA = FAGMGGJEEDO.JCJCNHJNLHA;
		ACABCKDOCDN = FAGMGGJEEDO.ACABCKDOCDN;
		BLBLPGBNNGF = FAGMGGJEEDO.BLBLPGBNNGF;
		DDOMFCICOBG = FAGMGGJEEDO.DDOMFCICOBG;
		PAMKNOBBIII = FAGMGGJEEDO.PAMKNOBBIII;
	}

	[DebuggerNonUserCode]
	public bool Equals(LNAFADIDGAP FAGMGGJEEDO)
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
		if (BJHCINKIEBB != FAGMGGJEEDO.BJHCINKIEBB)
		{
			return false;
		}
		if (JMMMHCCHMJP != FAGMGGJEEDO.JMMMHCCHMJP)
		{
			return false;
		}
		if (ALFNCBELBMB != FAGMGGJEEDO.ALFNCBELBMB)
		{
			return false;
		}
		if (GGGNLEPONKH != FAGMGGJEEDO.GGGNLEPONKH)
		{
			return false;
		}
		if (GNGPGLNOPKE != FAGMGGJEEDO.GNGPGLNOPKE)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public LNAFADIDGAP()
	{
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
		if (BJHCINKIEBB != 0)
		{
			num ^= BJHCINKIEBB.GetHashCode();
		}
		if (JMMMHCCHMJP.Length != 0)
		{
			num ^= JMMMHCCHMJP.GetHashCode();
		}
		if (ALFNCBELBMB != 0)
		{
			num ^= ALFNCBELBMB.GetHashCode();
		}
		if (GGGNLEPONKH != 0)
		{
			num ^= GGGNLEPONKH.GetHashCode();
		}
		if (GNGPGLNOPKE != 0)
		{
			num ^= GNGPGLNOPKE.GetHashCode();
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
		if (BJHCINKIEBB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHCINKIEBB);
		}
		if (JMMMHCCHMJP.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JMMMHCCHMJP);
		}
		if (ALFNCBELBMB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ALFNCBELBMB);
		}
		if (GGGNLEPONKH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GGGNLEPONKH);
		}
		if (GNGPGLNOPKE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GNGPGLNOPKE);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LNAFADIDGAP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.BJHCINKIEBB != 0)
			{
				BJHCINKIEBB = FAGMGGJEEDO.BJHCINKIEBB;
			}
			if (FAGMGGJEEDO.JMMMHCCHMJP.Length != 0)
			{
				JMMMHCCHMJP = FAGMGGJEEDO.JMMMHCCHMJP;
			}
			if (FAGMGGJEEDO.ALFNCBELBMB != 0)
			{
				ALFNCBELBMB = FAGMGGJEEDO.ALFNCBELBMB;
			}
			if (FAGMGGJEEDO.GGGNLEPONKH != 0)
			{
				GGGNLEPONKH = FAGMGGJEEDO.GGGNLEPONKH;
			}
			if (FAGMGGJEEDO.GNGPGLNOPKE != 0)
			{
				GNGPGLNOPKE = FAGMGGJEEDO.GNGPGLNOPKE;
			}
		}
	}

	[DebuggerNonUserCode]
	public LNAFADIDGAP Clone()
	{
		return new LNAFADIDGAP(this);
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
				BJHCINKIEBB = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				JMMMHCCHMJP = NJLELAOLJLP.ReadString();
				break;
			case 32u:
				ALFNCBELBMB = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				GGGNLEPONKH = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				GNGPGLNOPKE = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LNAFADIDGAP);
	}
}
