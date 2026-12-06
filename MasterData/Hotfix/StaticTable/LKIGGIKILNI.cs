using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class LKIGGIKILNI : FNJFJGIKAEC, IMessage<LKIGGIKILNI>, IMessage, IEquatable<LKIGGIKILNI>, IDeepCloneable<LKIGGIKILNI>
{
	private static readonly MessageParser<LKIGGIKILNI> MMNJJHHIGGP = new MessageParser<LKIGGIKILNI>(() => new LKIGGIKILNI());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GFFABINJJOO = 2;

	private uint PLBFDACJKHP;

	public const int KONLBBJILLL = 3;

	private uint NOFGHPGMGED;

	public const int NBCKJHGINMB = 4;

	private uint CIJIKJCGCOP;

	public const int NMIGFHFBGPK = 5;

	private uint GPHLIBKCINF;

	public const int LHCAIOIMFOA = 6;

	private string AIFFFOMENLI = "";

	public const int HKDGNBECHNH = 7;

	private string IPGPGKOAEGM = "";

	public const int HGDPAEDOMCG = 8;

	private uint NPLJLMHKGDE;

	public const int JBLEAFFOAIK = 9;

	private double MBKKFPGMLAL;

	[DebuggerNonUserCode]
	public static MessageParser<LKIGGIKILNI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Kittycafe2CustomerReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint DIEHIJGCDJD
	{
		get
		{
			return PLBFDACJKHP;
		}
		set
		{
			PLBFDACJKHP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OMAPAFHFMIK
	{
		get
		{
			return NOFGHPGMGED;
		}
		set
		{
			NOFGHPGMGED = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GNBLFFDJBCG
	{
		get
		{
			return CIJIKJCGCOP;
		}
		set
		{
			CIJIKJCGCOP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KKIKIHKOEBG
	{
		get
		{
			return GPHLIBKCINF;
		}
		set
		{
			GPHLIBKCINF = value;
		}
	}

	[DebuggerNonUserCode]
	public string GGEPGFMGEBP
	{
		get
		{
			return AIFFFOMENLI;
		}
		set
		{
			AIFFFOMENLI = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string LGCMLGGFHCJ
	{
		get
		{
			return IPGPGKOAEGM;
		}
		set
		{
			IPGPGKOAEGM = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint OIHOGHDOJED
	{
		get
		{
			return NPLJLMHKGDE;
		}
		set
		{
			NPLJLMHKGDE = value;
		}
	}

	[DebuggerNonUserCode]
	public double NHMAGPAFFNP
	{
		get
		{
			return MBKKFPGMLAL;
		}
		set
		{
			MBKKFPGMLAL = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint LNOPKIOKCKE => DIEHIJGCDJD;

	public uint OBLCBPDOBOI => OMAPAFHFMIK;

	public uint OFHENGCDFGM => GNBLFFDJBCG;

	public uint HILBHGCCCFF => KKIKIHKOEBG;

	public string EMGKDHAHJFM => GGEPGFMGEBP;

	public string NJEHPNJMFCE => LGCMLGGFHCJ;

	public uint HKBKMKOIBMD => OIHOGHDOJED;

	public double KJIHNMJKODH => NHMAGPAFFNP;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (DIEHIJGCDJD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DIEHIJGCDJD);
		}
		if (OMAPAFHFMIK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMAPAFHFMIK);
		}
		if (GNBLFFDJBCG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GNBLFFDJBCG);
		}
		if (KKIKIHKOEBG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KKIKIHKOEBG);
		}
		if (GGEPGFMGEBP.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GGEPGFMGEBP);
		}
		if (LGCMLGGFHCJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LGCMLGGFHCJ);
		}
		if (OIHOGHDOJED != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OIHOGHDOJED);
		}
		if (NHMAGPAFFNP != 0.0)
		{
			num += 9;
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(LKIGGIKILNI FAGMGGJEEDO)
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
		if (DIEHIJGCDJD != FAGMGGJEEDO.DIEHIJGCDJD)
		{
			return false;
		}
		if (OMAPAFHFMIK != FAGMGGJEEDO.OMAPAFHFMIK)
		{
			return false;
		}
		if (GNBLFFDJBCG != FAGMGGJEEDO.GNBLFFDJBCG)
		{
			return false;
		}
		if (KKIKIHKOEBG != FAGMGGJEEDO.KKIKIHKOEBG)
		{
			return false;
		}
		if (GGEPGFMGEBP != FAGMGGJEEDO.GGEPGFMGEBP)
		{
			return false;
		}
		if (LGCMLGGFHCJ != FAGMGGJEEDO.LGCMLGGFHCJ)
		{
			return false;
		}
		if (OIHOGHDOJED != FAGMGGJEEDO.OIHOGHDOJED)
		{
			return false;
		}
		if (NHMAGPAFFNP != FAGMGGJEEDO.NHMAGPAFFNP)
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
				DIEHIJGCDJD = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				OMAPAFHFMIK = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				GNBLFFDJBCG = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				KKIKIHKOEBG = NJLELAOLJLP.ReadUInt32();
				break;
			case 50u:
				GGEPGFMGEBP = NJLELAOLJLP.ReadString();
				break;
			case 58u:
				LGCMLGGFHCJ = NJLELAOLJLP.ReadString();
				break;
			case 64u:
				OIHOGHDOJED = NJLELAOLJLP.ReadUInt32();
				break;
			case 73u:
				NHMAGPAFFNP = NJLELAOLJLP.ReadDouble();
				break;
			}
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
		if (DIEHIJGCDJD != 0)
		{
			num ^= DIEHIJGCDJD.GetHashCode();
		}
		if (OMAPAFHFMIK != 0)
		{
			num ^= OMAPAFHFMIK.GetHashCode();
		}
		if (GNBLFFDJBCG != 0)
		{
			num ^= GNBLFFDJBCG.GetHashCode();
		}
		if (KKIKIHKOEBG != 0)
		{
			num ^= KKIKIHKOEBG.GetHashCode();
		}
		if (GGEPGFMGEBP.Length != 0)
		{
			num ^= GGEPGFMGEBP.GetHashCode();
		}
		if (LGCMLGGFHCJ.Length != 0)
		{
			num ^= LGCMLGGFHCJ.GetHashCode();
		}
		if (OIHOGHDOJED != 0)
		{
			num ^= OIHOGHDOJED.GetHashCode();
		}
		if (NHMAGPAFFNP != 0.0)
		{
			num ^= NHMAGPAFFNP.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public LKIGGIKILNI()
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
		return Equals(FAGMGGJEEDO as LKIGGIKILNI);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (DIEHIJGCDJD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(DIEHIJGCDJD);
		}
		if (OMAPAFHFMIK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(OMAPAFHFMIK);
		}
		if (GNBLFFDJBCG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(GNBLFFDJBCG);
		}
		if (KKIKIHKOEBG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(KKIKIHKOEBG);
		}
		if (GGEPGFMGEBP.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(GGEPGFMGEBP);
		}
		if (LGCMLGGFHCJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(LGCMLGGFHCJ);
		}
		if (OIHOGHDOJED != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(OIHOGHDOJED);
		}
		if (NHMAGPAFFNP != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(73);
			PIDKCNDGKEF.WriteDouble(NHMAGPAFFNP);
		}
	}

	[DebuggerNonUserCode]
	public LKIGGIKILNI(LKIGGIKILNI FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		PLBFDACJKHP = FAGMGGJEEDO.PLBFDACJKHP;
		NOFGHPGMGED = FAGMGGJEEDO.NOFGHPGMGED;
		CIJIKJCGCOP = FAGMGGJEEDO.CIJIKJCGCOP;
		GPHLIBKCINF = FAGMGGJEEDO.GPHLIBKCINF;
		AIFFFOMENLI = FAGMGGJEEDO.AIFFFOMENLI;
		IPGPGKOAEGM = FAGMGGJEEDO.IPGPGKOAEGM;
		NPLJLMHKGDE = FAGMGGJEEDO.NPLJLMHKGDE;
		MBKKFPGMLAL = FAGMGGJEEDO.MBKKFPGMLAL;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LKIGGIKILNI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.DIEHIJGCDJD != 0)
			{
				DIEHIJGCDJD = FAGMGGJEEDO.DIEHIJGCDJD;
			}
			if (FAGMGGJEEDO.OMAPAFHFMIK != 0)
			{
				OMAPAFHFMIK = FAGMGGJEEDO.OMAPAFHFMIK;
			}
			if (FAGMGGJEEDO.GNBLFFDJBCG != 0)
			{
				GNBLFFDJBCG = FAGMGGJEEDO.GNBLFFDJBCG;
			}
			if (FAGMGGJEEDO.KKIKIHKOEBG != 0)
			{
				KKIKIHKOEBG = FAGMGGJEEDO.KKIKIHKOEBG;
			}
			if (FAGMGGJEEDO.GGEPGFMGEBP.Length != 0)
			{
				GGEPGFMGEBP = FAGMGGJEEDO.GGEPGFMGEBP;
			}
			if (FAGMGGJEEDO.LGCMLGGFHCJ.Length != 0)
			{
				LGCMLGGFHCJ = FAGMGGJEEDO.LGCMLGGFHCJ;
			}
			if (FAGMGGJEEDO.OIHOGHDOJED != 0)
			{
				OIHOGHDOJED = FAGMGGJEEDO.OIHOGHDOJED;
			}
			if (FAGMGGJEEDO.NHMAGPAFFNP != 0.0)
			{
				NHMAGPAFFNP = FAGMGGJEEDO.NHMAGPAFFNP;
			}
		}
	}

	[DebuggerNonUserCode]
	public LKIGGIKILNI Clone()
	{
		return new LKIGGIKILNI(this);
	}
}
