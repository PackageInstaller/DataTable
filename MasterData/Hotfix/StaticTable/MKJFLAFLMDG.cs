using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MKJFLAFLMDG : FNJFJGIKAEC, IMessage<MKJFLAFLMDG>, IMessage, IEquatable<MKJFLAFLMDG>, IDeepCloneable<MKJFLAFLMDG>
{
	private static readonly MessageParser<MKJFLAFLMDG> MMNJJHHIGGP = new MessageParser<MKJFLAFLMDG>(() => new MKJFLAFLMDG());

	public const int HFNIOBIKDAG = 1;

	private uint HBPNAOHECIL;

	public const int JJBNMGBKPPG = 2;

	private double FAKHBMDEAPO;

	public const int PCPKKNPJAAJ = 3;

	private double FOEIJIBIHDJ;

	public const int PJLBHOHEPDJ = 4;

	private double DNMDOJMCCOG;

	public const int IEPAOHENPGL = 5;

	private uint BBGEIHKJANG;

	public const int ALNLEBDLFJP = 6;

	private uint ABKDMGNOOEK;

	public const int HFNOFBFLFKH = 7;

	private uint HBDCJBFJEML;

	public const int MLAFBJANFGN = 8;

	private static readonly FieldCodec<uint> MMCKGMEMJHN = FieldCodec.ForUInt32(66u);

	private readonly RepeatedField<uint> BGMIIMJNOIK = new RepeatedField<uint>();

	public const int GLGLDJFDFAA = 9;

	private uint GBFMNAEPFMG;

	public const int NPCKANECKKL = 10;

	private static readonly FieldCodec<uint> KNELILEFLCC = FieldCodec.ForUInt32(82u);

	private readonly RepeatedField<uint> BMEGAIFJLHF = new RepeatedField<uint>();

	public const int NNAGFKIIJEO = 11;

	private uint PHHHAJODFPA;

	public const int HBDCABHMOBL = 12;

	private static readonly FieldCodec<uint> ENJGNHOMEKF = FieldCodec.ForUInt32(98u);

	private readonly RepeatedField<uint> OAJBCNCBEKK = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<MKJFLAFLMDG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ActivityChessConfigReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint LBJAMMAJCLN
	{
		get
		{
			return HBPNAOHECIL;
		}
		set
		{
			HBPNAOHECIL = value;
		}
	}

	[DebuggerNonUserCode]
	public double BJJMFPLELLP
	{
		get
		{
			return FAKHBMDEAPO;
		}
		set
		{
			FAKHBMDEAPO = value;
		}
	}

	[DebuggerNonUserCode]
	public double NGGJIAKIMDJ
	{
		get
		{
			return FOEIJIBIHDJ;
		}
		set
		{
			FOEIJIBIHDJ = value;
		}
	}

	[DebuggerNonUserCode]
	public double MNIODEPMOLF
	{
		get
		{
			return DNMDOJMCCOG;
		}
		set
		{
			DNMDOJMCCOG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KJLLPIOILPH
	{
		get
		{
			return BBGEIHKJANG;
		}
		set
		{
			BBGEIHKJANG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KOEFLNJDHKB
	{
		get
		{
			return ABKDMGNOOEK;
		}
		set
		{
			ABKDMGNOOEK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint EANMECGEGAE
	{
		get
		{
			return HBDCJBFJEML;
		}
		set
		{
			HBDCJBFJEML = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> CFGPHBBOIJH => BGMIIMJNOIK;

	[DebuggerNonUserCode]
	public uint LBCBCFACACE
	{
		get
		{
			return GBFMNAEPFMG;
		}
		set
		{
			GBFMNAEPFMG = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> KIMAIGBMALL => BMEGAIFJLHF;

	[DebuggerNonUserCode]
	public uint PHDCHKKHPIB
	{
		get
		{
			return PHHHAJODFPA;
		}
		set
		{
			PHHHAJODFPA = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BDMFLEFJDJF => OAJBCNCBEKK;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (LBJAMMAJCLN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(LBJAMMAJCLN);
		}
		if (BJJMFPLELLP != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(17);
			PIDKCNDGKEF.WriteDouble(BJJMFPLELLP);
		}
		if (NGGJIAKIMDJ != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(25);
			PIDKCNDGKEF.WriteDouble(NGGJIAKIMDJ);
		}
		if (MNIODEPMOLF != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(33);
			PIDKCNDGKEF.WriteDouble(MNIODEPMOLF);
		}
		if (KJLLPIOILPH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(KJLLPIOILPH);
		}
		if (KOEFLNJDHKB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(KOEFLNJDHKB);
		}
		if (EANMECGEGAE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(EANMECGEGAE);
		}
		BGMIIMJNOIK.WriteTo(PIDKCNDGKEF, MMCKGMEMJHN);
		if (LBCBCFACACE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(LBCBCFACACE);
		}
		BMEGAIFJLHF.WriteTo(PIDKCNDGKEF, KNELILEFLCC);
		if (PHDCHKKHPIB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(PHDCHKKHPIB);
		}
		OAJBCNCBEKK.WriteTo(PIDKCNDGKEF, ENJGNHOMEKF);
	}

	[DebuggerNonUserCode]
	public MKJFLAFLMDG()
	{
	}

	[DebuggerNonUserCode]
	public MKJFLAFLMDG Clone()
	{
		return new MKJFLAFLMDG(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MKJFLAFLMDG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.LBJAMMAJCLN != 0)
			{
				LBJAMMAJCLN = FAGMGGJEEDO.LBJAMMAJCLN;
			}
			if (FAGMGGJEEDO.BJJMFPLELLP != 0.0)
			{
				BJJMFPLELLP = FAGMGGJEEDO.BJJMFPLELLP;
			}
			if (FAGMGGJEEDO.NGGJIAKIMDJ != 0.0)
			{
				NGGJIAKIMDJ = FAGMGGJEEDO.NGGJIAKIMDJ;
			}
			if (FAGMGGJEEDO.MNIODEPMOLF != 0.0)
			{
				MNIODEPMOLF = FAGMGGJEEDO.MNIODEPMOLF;
			}
			if (FAGMGGJEEDO.KJLLPIOILPH != 0)
			{
				KJLLPIOILPH = FAGMGGJEEDO.KJLLPIOILPH;
			}
			if (FAGMGGJEEDO.KOEFLNJDHKB != 0)
			{
				KOEFLNJDHKB = FAGMGGJEEDO.KOEFLNJDHKB;
			}
			if (FAGMGGJEEDO.EANMECGEGAE != 0)
			{
				EANMECGEGAE = FAGMGGJEEDO.EANMECGEGAE;
			}
			BGMIIMJNOIK.Add(FAGMGGJEEDO.BGMIIMJNOIK);
			if (FAGMGGJEEDO.LBCBCFACACE != 0)
			{
				LBCBCFACACE = FAGMGGJEEDO.LBCBCFACACE;
			}
			BMEGAIFJLHF.Add(FAGMGGJEEDO.BMEGAIFJLHF);
			if (FAGMGGJEEDO.PHDCHKKHPIB != 0)
			{
				PHDCHKKHPIB = FAGMGGJEEDO.PHDCHKKHPIB;
			}
			OAJBCNCBEKK.Add(FAGMGGJEEDO.OAJBCNCBEKK);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MKJFLAFLMDG);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override long GetID()
	{
		return 0L;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (LBJAMMAJCLN != 0)
		{
			num ^= LBJAMMAJCLN.GetHashCode();
		}
		if (BJJMFPLELLP != 0.0)
		{
			num ^= BJJMFPLELLP.GetHashCode();
		}
		if (NGGJIAKIMDJ != 0.0)
		{
			num ^= NGGJIAKIMDJ.GetHashCode();
		}
		if (MNIODEPMOLF != 0.0)
		{
			num ^= MNIODEPMOLF.GetHashCode();
		}
		if (KJLLPIOILPH != 0)
		{
			num ^= KJLLPIOILPH.GetHashCode();
		}
		if (KOEFLNJDHKB != 0)
		{
			num ^= KOEFLNJDHKB.GetHashCode();
		}
		if (EANMECGEGAE != 0)
		{
			num ^= EANMECGEGAE.GetHashCode();
		}
		num ^= BGMIIMJNOIK.GetHashCode();
		if (LBCBCFACACE != 0)
		{
			num ^= LBCBCFACACE.GetHashCode();
		}
		num ^= BMEGAIFJLHF.GetHashCode();
		if (PHDCHKKHPIB != 0)
		{
			num ^= PHDCHKKHPIB.GetHashCode();
		}
		return num ^ OAJBCNCBEKK.GetHashCode();
	}

	[DebuggerNonUserCode]
	public bool Equals(MKJFLAFLMDG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (LBJAMMAJCLN != FAGMGGJEEDO.LBJAMMAJCLN)
		{
			return false;
		}
		if (BJJMFPLELLP != FAGMGGJEEDO.BJJMFPLELLP)
		{
			return false;
		}
		if (NGGJIAKIMDJ != FAGMGGJEEDO.NGGJIAKIMDJ)
		{
			return false;
		}
		if (MNIODEPMOLF != FAGMGGJEEDO.MNIODEPMOLF)
		{
			return false;
		}
		if (KJLLPIOILPH != FAGMGGJEEDO.KJLLPIOILPH)
		{
			return false;
		}
		if (KOEFLNJDHKB != FAGMGGJEEDO.KOEFLNJDHKB)
		{
			return false;
		}
		if (EANMECGEGAE != FAGMGGJEEDO.EANMECGEGAE)
		{
			return false;
		}
		if (!BGMIIMJNOIK.Equals(FAGMGGJEEDO.BGMIIMJNOIK))
		{
			return false;
		}
		if (LBCBCFACACE != FAGMGGJEEDO.LBCBCFACACE)
		{
			return false;
		}
		if (!BMEGAIFJLHF.Equals(FAGMGGJEEDO.BMEGAIFJLHF))
		{
			return false;
		}
		if (PHDCHKKHPIB != FAGMGGJEEDO.PHDCHKKHPIB)
		{
			return false;
		}
		if (!OAJBCNCBEKK.Equals(FAGMGGJEEDO.OAJBCNCBEKK))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public MKJFLAFLMDG(MKJFLAFLMDG FAGMGGJEEDO)
		: this()
	{
		HBPNAOHECIL = FAGMGGJEEDO.HBPNAOHECIL;
		FAKHBMDEAPO = FAGMGGJEEDO.FAKHBMDEAPO;
		FOEIJIBIHDJ = FAGMGGJEEDO.FOEIJIBIHDJ;
		DNMDOJMCCOG = FAGMGGJEEDO.DNMDOJMCCOG;
		BBGEIHKJANG = FAGMGGJEEDO.BBGEIHKJANG;
		ABKDMGNOOEK = FAGMGGJEEDO.ABKDMGNOOEK;
		HBDCJBFJEML = FAGMGGJEEDO.HBDCJBFJEML;
		BGMIIMJNOIK = FAGMGGJEEDO.BGMIIMJNOIK.Clone();
		GBFMNAEPFMG = FAGMGGJEEDO.GBFMNAEPFMG;
		BMEGAIFJLHF = FAGMGGJEEDO.BMEGAIFJLHF.Clone();
		PHHHAJODFPA = FAGMGGJEEDO.PHHHAJODFPA;
		OAJBCNCBEKK = FAGMGGJEEDO.OAJBCNCBEKK.Clone();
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
				LBJAMMAJCLN = NJLELAOLJLP.ReadUInt32();
				break;
			case 17u:
				BJJMFPLELLP = NJLELAOLJLP.ReadDouble();
				break;
			case 25u:
				NGGJIAKIMDJ = NJLELAOLJLP.ReadDouble();
				break;
			case 33u:
				MNIODEPMOLF = NJLELAOLJLP.ReadDouble();
				break;
			case 40u:
				KJLLPIOILPH = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				KOEFLNJDHKB = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				EANMECGEGAE = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
			case 66u:
				BGMIIMJNOIK.AddEntriesFrom(NJLELAOLJLP, MMCKGMEMJHN);
				break;
			case 72u:
				LBCBCFACACE = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
			case 82u:
				BMEGAIFJLHF.AddEntriesFrom(NJLELAOLJLP, KNELILEFLCC);
				break;
			case 88u:
				PHDCHKKHPIB = NJLELAOLJLP.ReadUInt32();
				break;
			case 96u:
			case 98u:
				OAJBCNCBEKK.AddEntriesFrom(NJLELAOLJLP, ENJGNHOMEKF);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (LBJAMMAJCLN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LBJAMMAJCLN);
		}
		if (BJJMFPLELLP != 0.0)
		{
			num += 9;
		}
		if (NGGJIAKIMDJ != 0.0)
		{
			num += 9;
		}
		if (MNIODEPMOLF != 0.0)
		{
			num += 9;
		}
		if (KJLLPIOILPH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KJLLPIOILPH);
		}
		if (KOEFLNJDHKB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KOEFLNJDHKB);
		}
		if (EANMECGEGAE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EANMECGEGAE);
		}
		num += BGMIIMJNOIK.CalculateSize(MMCKGMEMJHN);
		if (LBCBCFACACE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LBCBCFACACE);
		}
		num += BMEGAIFJLHF.CalculateSize(KNELILEFLCC);
		if (PHDCHKKHPIB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PHDCHKKHPIB);
		}
		return num + OAJBCNCBEKK.CalculateSize(ENJGNHOMEKF);
	}
}
