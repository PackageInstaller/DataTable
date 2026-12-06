using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class AOPONOIBMIH : FNJFJGIKAEC, IMessage<AOPONOIBMIH>, IMessage, IEquatable<AOPONOIBMIH>, IDeepCloneable<AOPONOIBMIH>
{
	private static readonly MessageParser<AOPONOIBMIH> MMNJJHHIGGP = new MessageParser<AOPONOIBMIH>(() => new AOPONOIBMIH());

	public const int LKMFBFFEDAK = 1;

	private uint JIBLHLBHOCC;

	public const int PGDLIJDNDLH = 2;

	private uint NEBIKDFLBLC;

	public const int FDKHLMIMDFN = 3;

	private uint KNMOEHPGIFE;

	public const int DACPKBFJEJK = 4;

	private uint BFPKBMJMIMO;

	public const int JHNEEPFEBEH = 5;

	private static readonly FieldCodec<uint> KIGLBPCICON = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> NOPCOPDJKBI = new RepeatedField<uint>();

	public const int OBIJNEEFBCA = 6;

	private uint JOOMKMPGJND;

	public const int PPBGEAJIHPI = 7;

	private static readonly FieldCodec<uint> MDJBKOKPOLP = FieldCodec.ForUInt32(58u);

	private readonly RepeatedField<uint> AGAAMJFANEK = new RepeatedField<uint>();

	public const int CIHHEBMIMAN = 8;

	private uint MOPLCCJGFIO;

	public const int JECGMLODOON = 9;

	private string IELLGLNBKIM = "";

	[DebuggerNonUserCode]
	public static MessageParser<AOPONOIBMIH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => CardflipStageReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint GICFPAGICGE
	{
		get
		{
			return JIBLHLBHOCC;
		}
		set
		{
			JIBLHLBHOCC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LOJILHMOOMC
	{
		get
		{
			return NEBIKDFLBLC;
		}
		set
		{
			NEBIKDFLBLC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NIGNAOPNOIE
	{
		get
		{
			return KNMOEHPGIFE;
		}
		set
		{
			KNMOEHPGIFE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JOFKANPGNHN
	{
		get
		{
			return BFPKBMJMIMO;
		}
		set
		{
			BFPKBMJMIMO = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> IIPBDGIAMOG => NOPCOPDJKBI;

	[DebuggerNonUserCode]
	public uint EAFGFACGJOP
	{
		get
		{
			return JOOMKMPGJND;
		}
		set
		{
			JOOMKMPGJND = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> PLIAKHMANGH => AGAAMJFANEK;

	[DebuggerNonUserCode]
	public uint LONGGHLNLAA
	{
		get
		{
			return MOPLCCJGFIO;
		}
		set
		{
			MOPLCCJGFIO = value;
		}
	}

	[DebuggerNonUserCode]
	public string NHNNHGGCOIP
	{
		get
		{
			return IELLGLNBKIM;
		}
		set
		{
			IELLGLNBKIM = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint AKLDKDNDKIP => GICFPAGICGE;

	public uint ONHBCDADION => LOJILHMOOMC;

	public uint KCIPJFKDOHH => NIGNAOPNOIE;

	public uint BHOIKAIOJIH => JOFKANPGNHN;

	public RepeatedField<uint> AOHGLEPINPF => IIPBDGIAMOG;

	public uint AONOBFFFPFK => EAFGFACGJOP;

	public RepeatedField<uint> IDECMBCPBOA => PLIAKHMANGH;

	public uint KHBGCNEHCKJ => LONGGHLNLAA;

	public string PLPDBPGKNLH => NHNNHGGCOIP;

	[DebuggerNonUserCode]
	public void MergeFrom(AOPONOIBMIH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.GICFPAGICGE != 0)
			{
				GICFPAGICGE = FAGMGGJEEDO.GICFPAGICGE;
			}
			if (FAGMGGJEEDO.LOJILHMOOMC != 0)
			{
				LOJILHMOOMC = FAGMGGJEEDO.LOJILHMOOMC;
			}
			if (FAGMGGJEEDO.NIGNAOPNOIE != 0)
			{
				NIGNAOPNOIE = FAGMGGJEEDO.NIGNAOPNOIE;
			}
			if (FAGMGGJEEDO.JOFKANPGNHN != 0)
			{
				JOFKANPGNHN = FAGMGGJEEDO.JOFKANPGNHN;
			}
			NOPCOPDJKBI.Add(FAGMGGJEEDO.NOPCOPDJKBI);
			if (FAGMGGJEEDO.EAFGFACGJOP != 0)
			{
				EAFGFACGJOP = FAGMGGJEEDO.EAFGFACGJOP;
			}
			AGAAMJFANEK.Add(FAGMGGJEEDO.AGAAMJFANEK);
			if (FAGMGGJEEDO.LONGGHLNLAA != 0)
			{
				LONGGHLNLAA = FAGMGGJEEDO.LONGGHLNLAA;
			}
			if (FAGMGGJEEDO.NHNNHGGCOIP.Length != 0)
			{
				NHNNHGGCOIP = FAGMGGJEEDO.NHNNHGGCOIP;
			}
		}
	}

	[DebuggerNonUserCode]
	public AOPONOIBMIH Clone()
	{
		return new AOPONOIBMIH(this);
	}

	[DebuggerNonUserCode]
	public AOPONOIBMIH(AOPONOIBMIH FAGMGGJEEDO)
		: this()
	{
		JIBLHLBHOCC = FAGMGGJEEDO.JIBLHLBHOCC;
		NEBIKDFLBLC = FAGMGGJEEDO.NEBIKDFLBLC;
		KNMOEHPGIFE = FAGMGGJEEDO.KNMOEHPGIFE;
		BFPKBMJMIMO = FAGMGGJEEDO.BFPKBMJMIMO;
		NOPCOPDJKBI = FAGMGGJEEDO.NOPCOPDJKBI.Clone();
		JOOMKMPGJND = FAGMGGJEEDO.JOOMKMPGJND;
		AGAAMJFANEK = FAGMGGJEEDO.AGAAMJFANEK.Clone();
		MOPLCCJGFIO = FAGMGGJEEDO.MOPLCCJGFIO;
		IELLGLNBKIM = FAGMGGJEEDO.IELLGLNBKIM;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AOPONOIBMIH);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override long GetID()
	{
		return GICFPAGICGE;
	}

	[DebuggerNonUserCode]
	public bool Equals(AOPONOIBMIH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (GICFPAGICGE != FAGMGGJEEDO.GICFPAGICGE)
		{
			return false;
		}
		if (LOJILHMOOMC != FAGMGGJEEDO.LOJILHMOOMC)
		{
			return false;
		}
		if (NIGNAOPNOIE != FAGMGGJEEDO.NIGNAOPNOIE)
		{
			return false;
		}
		if (JOFKANPGNHN != FAGMGGJEEDO.JOFKANPGNHN)
		{
			return false;
		}
		if (!NOPCOPDJKBI.Equals(FAGMGGJEEDO.NOPCOPDJKBI))
		{
			return false;
		}
		if (EAFGFACGJOP != FAGMGGJEEDO.EAFGFACGJOP)
		{
			return false;
		}
		if (!AGAAMJFANEK.Equals(FAGMGGJEEDO.AGAAMJFANEK))
		{
			return false;
		}
		if (LONGGHLNLAA != FAGMGGJEEDO.LONGGHLNLAA)
		{
			return false;
		}
		if (NHNNHGGCOIP != FAGMGGJEEDO.NHNNHGGCOIP)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (GICFPAGICGE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GICFPAGICGE);
		}
		if (LOJILHMOOMC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LOJILHMOOMC);
		}
		if (NIGNAOPNOIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NIGNAOPNOIE);
		}
		if (JOFKANPGNHN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JOFKANPGNHN);
		}
		num += NOPCOPDJKBI.CalculateSize(KIGLBPCICON);
		if (EAFGFACGJOP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EAFGFACGJOP);
		}
		num += AGAAMJFANEK.CalculateSize(MDJBKOKPOLP);
		if (LONGGHLNLAA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LONGGHLNLAA);
		}
		if (NHNNHGGCOIP.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NHNNHGGCOIP);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (GICFPAGICGE != 0)
		{
			num ^= GICFPAGICGE.GetHashCode();
		}
		if (LOJILHMOOMC != 0)
		{
			num ^= LOJILHMOOMC.GetHashCode();
		}
		if (NIGNAOPNOIE != 0)
		{
			num ^= NIGNAOPNOIE.GetHashCode();
		}
		if (JOFKANPGNHN != 0)
		{
			num ^= JOFKANPGNHN.GetHashCode();
		}
		num ^= NOPCOPDJKBI.GetHashCode();
		if (EAFGFACGJOP != 0)
		{
			num ^= EAFGFACGJOP.GetHashCode();
		}
		num ^= AGAAMJFANEK.GetHashCode();
		if (LONGGHLNLAA != 0)
		{
			num ^= LONGGHLNLAA.GetHashCode();
		}
		if (NHNNHGGCOIP.Length != 0)
		{
			num ^= NHNNHGGCOIP.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public AOPONOIBMIH()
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
				GICFPAGICGE = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				LOJILHMOOMC = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				NIGNAOPNOIE = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				JOFKANPGNHN = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
			case 42u:
				NOPCOPDJKBI.AddEntriesFrom(NJLELAOLJLP, KIGLBPCICON);
				break;
			case 48u:
				EAFGFACGJOP = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
			case 58u:
				AGAAMJFANEK.AddEntriesFrom(NJLELAOLJLP, MDJBKOKPOLP);
				break;
			case 64u:
				LONGGHLNLAA = NJLELAOLJLP.ReadUInt32();
				break;
			case 74u:
				NHNNHGGCOIP = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (GICFPAGICGE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(GICFPAGICGE);
		}
		if (LOJILHMOOMC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(LOJILHMOOMC);
		}
		if (NIGNAOPNOIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(NIGNAOPNOIE);
		}
		if (JOFKANPGNHN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(JOFKANPGNHN);
		}
		NOPCOPDJKBI.WriteTo(PIDKCNDGKEF, KIGLBPCICON);
		if (EAFGFACGJOP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(EAFGFACGJOP);
		}
		AGAAMJFANEK.WriteTo(PIDKCNDGKEF, MDJBKOKPOLP);
		if (LONGGHLNLAA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(LONGGHLNLAA);
		}
		if (NHNNHGGCOIP.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteString(NHNNHGGCOIP);
		}
	}
}
