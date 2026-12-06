using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class MIFHJEBKHPA : FNJFJGIKAEC, IMessage<MIFHJEBKHPA>, IMessage, IEquatable<MIFHJEBKHPA>, IDeepCloneable<MIFHJEBKHPA>
{
	private static readonly MessageParser<MIFHJEBKHPA> MMNJJHHIGGP = new MessageParser<MIFHJEBKHPA>(() => new MIFHJEBKHPA());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int IEAHLCIAPEL = 2;

	private uint KAFIPENOOAF;

	public const int JMMPGMLPPBG = 3;

	private uint LLEAOKNJPKL;

	public const int HPPMMHNKKDK = 4;

	private uint EPPACEHCNCG;

	public const int ABAFNKLDHBA = 5;

	private uint NOINJAEKDNP;

	public const int FGNAMOKLEKF = 6;

	private JPKBLHJDOAI HHHNCHIKJKO;

	public const int ABIHAFHIJFP = 7;

	private JPKBLHJDOAI GDKIEEEIBNG;

	[DebuggerNonUserCode]
	public static MessageParser<MIFHJEBKHPA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneNpcParameterReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint OIOGIAAKIGN
	{
		get
		{
			return KAFIPENOOAF;
		}
		set
		{
			KAFIPENOOAF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NFFLFNBGKKK
	{
		get
		{
			return LLEAOKNJPKL;
		}
		set
		{
			LLEAOKNJPKL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IOCIOLHHDMB
	{
		get
		{
			return EPPACEHCNCG;
		}
		set
		{
			EPPACEHCNCG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LIHAIAPLGMA
	{
		get
		{
			return NOINJAEKDNP;
		}
		set
		{
			NOINJAEKDNP = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI KMFMJKOGOLJ
	{
		get
		{
			return HHHNCHIKJKO;
		}
		set
		{
			HHHNCHIKJKO = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI CJHPADLDOCH
	{
		get
		{
			return GDKIEEEIBNG;
		}
		set
		{
			GDKIEEEIBNG = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint CEIHHNFIKJP => OIOGIAAKIGN;

	public uint HAFOBHGCHKB => NFFLFNBGKKK;

	public uint GBBOJFAJNDF => IOCIOLHHDMB;

	public uint DLDPNDMADOL => LIHAIAPLGMA;

	public JPKBLHJDOAI LNNEGIFALNF => KMFMJKOGOLJ;

	public JPKBLHJDOAI KHPNLIOKIMD => CJHPADLDOCH;

	[DebuggerNonUserCode]
	public MIFHJEBKHPA(MIFHJEBKHPA FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		KAFIPENOOAF = FAGMGGJEEDO.KAFIPENOOAF;
		LLEAOKNJPKL = FAGMGGJEEDO.LLEAOKNJPKL;
		EPPACEHCNCG = FAGMGGJEEDO.EPPACEHCNCG;
		NOINJAEKDNP = FAGMGGJEEDO.NOINJAEKDNP;
		KMFMJKOGOLJ = ((FAGMGGJEEDO.HHHNCHIKJKO != null) ? FAGMGGJEEDO.KMFMJKOGOLJ.Clone() : null);
		CJHPADLDOCH = ((FAGMGGJEEDO.GDKIEEEIBNG != null) ? FAGMGGJEEDO.CJHPADLDOCH.Clone() : null);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MIFHJEBKHPA);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (OIOGIAAKIGN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OIOGIAAKIGN);
		}
		if (NFFLFNBGKKK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NFFLFNBGKKK);
		}
		if (IOCIOLHHDMB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IOCIOLHHDMB);
		}
		if (LIHAIAPLGMA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LIHAIAPLGMA);
		}
		if (HHHNCHIKJKO != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(KMFMJKOGOLJ);
		}
		if (GDKIEEEIBNG != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CJHPADLDOCH);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (OIOGIAAKIGN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(OIOGIAAKIGN);
		}
		if (NFFLFNBGKKK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(NFFLFNBGKKK);
		}
		if (IOCIOLHHDMB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(IOCIOLHHDMB);
		}
		if (LIHAIAPLGMA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(LIHAIAPLGMA);
		}
		if (HHHNCHIKJKO != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(KMFMJKOGOLJ);
		}
		if (GDKIEEEIBNG != null)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(CJHPADLDOCH);
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public MIFHJEBKHPA()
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
				OIOGIAAKIGN = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				NFFLFNBGKKK = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				IOCIOLHHDMB = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				LIHAIAPLGMA = NJLELAOLJLP.ReadUInt32();
				break;
			case 50u:
				if (HHHNCHIKJKO == null)
				{
					HHHNCHIKJKO = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(HHHNCHIKJKO);
				break;
			case 58u:
				if (GDKIEEEIBNG == null)
				{
					GDKIEEEIBNG = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(GDKIEEEIBNG);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(MIFHJEBKHPA FAGMGGJEEDO)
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
		if (OIOGIAAKIGN != FAGMGGJEEDO.OIOGIAAKIGN)
		{
			return false;
		}
		if (NFFLFNBGKKK != FAGMGGJEEDO.NFFLFNBGKKK)
		{
			return false;
		}
		if (IOCIOLHHDMB != FAGMGGJEEDO.IOCIOLHHDMB)
		{
			return false;
		}
		if (LIHAIAPLGMA != FAGMGGJEEDO.LIHAIAPLGMA)
		{
			return false;
		}
		if (!object.Equals(KMFMJKOGOLJ, FAGMGGJEEDO.KMFMJKOGOLJ))
		{
			return false;
		}
		if (!object.Equals(CJHPADLDOCH, FAGMGGJEEDO.CJHPADLDOCH))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MIFHJEBKHPA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.OIOGIAAKIGN != 0)
		{
			OIOGIAAKIGN = FAGMGGJEEDO.OIOGIAAKIGN;
		}
		if (FAGMGGJEEDO.NFFLFNBGKKK != 0)
		{
			NFFLFNBGKKK = FAGMGGJEEDO.NFFLFNBGKKK;
		}
		if (FAGMGGJEEDO.IOCIOLHHDMB != 0)
		{
			IOCIOLHHDMB = FAGMGGJEEDO.IOCIOLHHDMB;
		}
		if (FAGMGGJEEDO.LIHAIAPLGMA != 0)
		{
			LIHAIAPLGMA = FAGMGGJEEDO.LIHAIAPLGMA;
		}
		if (FAGMGGJEEDO.HHHNCHIKJKO != null)
		{
			if (HHHNCHIKJKO == null)
			{
				HHHNCHIKJKO = new JPKBLHJDOAI();
			}
			KMFMJKOGOLJ.MergeFrom(FAGMGGJEEDO.KMFMJKOGOLJ);
		}
		if (FAGMGGJEEDO.GDKIEEEIBNG != null)
		{
			if (GDKIEEEIBNG == null)
			{
				GDKIEEEIBNG = new JPKBLHJDOAI();
			}
			CJHPADLDOCH.MergeFrom(FAGMGGJEEDO.CJHPADLDOCH);
		}
	}

	[DebuggerNonUserCode]
	public MIFHJEBKHPA Clone()
	{
		return new MIFHJEBKHPA(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (OIOGIAAKIGN != 0)
		{
			num ^= OIOGIAAKIGN.GetHashCode();
		}
		if (NFFLFNBGKKK != 0)
		{
			num ^= NFFLFNBGKKK.GetHashCode();
		}
		if (IOCIOLHHDMB != 0)
		{
			num ^= IOCIOLHHDMB.GetHashCode();
		}
		if (LIHAIAPLGMA != 0)
		{
			num ^= LIHAIAPLGMA.GetHashCode();
		}
		if (HHHNCHIKJKO != null)
		{
			num ^= KMFMJKOGOLJ.GetHashCode();
		}
		if (GDKIEEEIBNG != null)
		{
			num ^= CJHPADLDOCH.GetHashCode();
		}
		return num;
	}
}
