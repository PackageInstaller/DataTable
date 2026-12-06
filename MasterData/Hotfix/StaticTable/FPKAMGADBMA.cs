using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FPKAMGADBMA : FNJFJGIKAEC, IMessage<FPKAMGADBMA>, IMessage, IEquatable<FPKAMGADBMA>, IDeepCloneable<FPKAMGADBMA>
{
	private static readonly MessageParser<FPKAMGADBMA> MMNJJHHIGGP = new MessageParser<FPKAMGADBMA>(() => new FPKAMGADBMA());

	public const int POGOBKEAPLG = 1;

	private uint GICCFMKHEJI;

	public const int GPOIAFDGLJD = 2;

	private uint DNFKLIGAFPD;

	public const int GBMDGIJKEPF = 3;

	private uint HCCDLMKMHGB;

	public const int GINJBJPKANM = 4;

	private uint GAEJNKADOJK;

	public const int AGELKCLILCN = 5;

	private uint CHANKNDNDIK;

	public const int CDMPDABKKAB = 6;

	private uint DHCOOCGNDPK;

	public const int MOIOCEAKHDC = 7;

	private uint NDDHFNNFHMJ;

	public const int AFNGKFLAKLC = 8;

	private uint GFMJMKFHGGM;

	public const int NNCMPEOMIIB = 9;

	private static readonly MapField<uint, uint>.Codec DBHELHCKFOO = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 74u);

	private readonly MapField<uint, uint> CFAEHDCLAAG = new MapField<uint, uint>();

	public const int EKBFDGGLMHO = 10;

	private uint BEBPMMBKGGN;

	public const int IOAABKHHLPP = 11;

	private uint NGECEBLEMBD;

	[DebuggerNonUserCode]
	public static MessageParser<FPKAMGADBMA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildChatConfigReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint FHENMOIINNK
	{
		get
		{
			return GICCFMKHEJI;
		}
		set
		{
			GICCFMKHEJI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LHBJHIBJGGD
	{
		get
		{
			return DNFKLIGAFPD;
		}
		set
		{
			DNFKLIGAFPD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NOPLNEHAOCO
	{
		get
		{
			return HCCDLMKMHGB;
		}
		set
		{
			HCCDLMKMHGB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CCDIKGPNBJO
	{
		get
		{
			return GAEJNKADOJK;
		}
		set
		{
			GAEJNKADOJK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GPOIEEEJNBE
	{
		get
		{
			return CHANKNDNDIK;
		}
		set
		{
			CHANKNDNDIK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NKIIHGBLCLK
	{
		get
		{
			return DHCOOCGNDPK;
		}
		set
		{
			DHCOOCGNDPK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KBMODNGIMEB
	{
		get
		{
			return NDDHFNNFHMJ;
		}
		set
		{
			NDDHFNNFHMJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IPHMMFPNGAE
	{
		get
		{
			return GFMJMKFHGGM;
		}
		set
		{
			GFMJMKFHGGM = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> EIDBJEFCDGJ => CFAEHDCLAAG;

	[DebuggerNonUserCode]
	public uint HEBKEJJGFMK
	{
		get
		{
			return BEBPMMBKGGN;
		}
		set
		{
			BEBPMMBKGGN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint EEPMMEJFHPB
	{
		get
		{
			return NGECEBLEMBD;
		}
		set
		{
			NGECEBLEMBD = value;
		}
	}

	[DebuggerNonUserCode]
	public FPKAMGADBMA()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(FPKAMGADBMA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (FHENMOIINNK != FAGMGGJEEDO.FHENMOIINNK)
		{
			return false;
		}
		if (LHBJHIBJGGD != FAGMGGJEEDO.LHBJHIBJGGD)
		{
			return false;
		}
		if (NOPLNEHAOCO != FAGMGGJEEDO.NOPLNEHAOCO)
		{
			return false;
		}
		if (CCDIKGPNBJO != FAGMGGJEEDO.CCDIKGPNBJO)
		{
			return false;
		}
		if (GPOIEEEJNBE != FAGMGGJEEDO.GPOIEEEJNBE)
		{
			return false;
		}
		if (NKIIHGBLCLK != FAGMGGJEEDO.NKIIHGBLCLK)
		{
			return false;
		}
		if (KBMODNGIMEB != FAGMGGJEEDO.KBMODNGIMEB)
		{
			return false;
		}
		if (IPHMMFPNGAE != FAGMGGJEEDO.IPHMMFPNGAE)
		{
			return false;
		}
		if (!EIDBJEFCDGJ.Equals(FAGMGGJEEDO.EIDBJEFCDGJ))
		{
			return false;
		}
		if (HEBKEJJGFMK != FAGMGGJEEDO.HEBKEJJGFMK)
		{
			return false;
		}
		if (EEPMMEJFHPB != FAGMGGJEEDO.EEPMMEJFHPB)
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

	[DebuggerNonUserCode]
	public void MergeFrom(FPKAMGADBMA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.FHENMOIINNK != 0)
			{
				FHENMOIINNK = FAGMGGJEEDO.FHENMOIINNK;
			}
			if (FAGMGGJEEDO.LHBJHIBJGGD != 0)
			{
				LHBJHIBJGGD = FAGMGGJEEDO.LHBJHIBJGGD;
			}
			if (FAGMGGJEEDO.NOPLNEHAOCO != 0)
			{
				NOPLNEHAOCO = FAGMGGJEEDO.NOPLNEHAOCO;
			}
			if (FAGMGGJEEDO.CCDIKGPNBJO != 0)
			{
				CCDIKGPNBJO = FAGMGGJEEDO.CCDIKGPNBJO;
			}
			if (FAGMGGJEEDO.GPOIEEEJNBE != 0)
			{
				GPOIEEEJNBE = FAGMGGJEEDO.GPOIEEEJNBE;
			}
			if (FAGMGGJEEDO.NKIIHGBLCLK != 0)
			{
				NKIIHGBLCLK = FAGMGGJEEDO.NKIIHGBLCLK;
			}
			if (FAGMGGJEEDO.KBMODNGIMEB != 0)
			{
				KBMODNGIMEB = FAGMGGJEEDO.KBMODNGIMEB;
			}
			if (FAGMGGJEEDO.IPHMMFPNGAE != 0)
			{
				IPHMMFPNGAE = FAGMGGJEEDO.IPHMMFPNGAE;
			}
			CFAEHDCLAAG.Add(FAGMGGJEEDO.CFAEHDCLAAG);
			if (FAGMGGJEEDO.HEBKEJJGFMK != 0)
			{
				HEBKEJJGFMK = FAGMGGJEEDO.HEBKEJJGFMK;
			}
			if (FAGMGGJEEDO.EEPMMEJFHPB != 0)
			{
				EEPMMEJFHPB = FAGMGGJEEDO.EEPMMEJFHPB;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (FHENMOIINNK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(FHENMOIINNK);
		}
		if (LHBJHIBJGGD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(LHBJHIBJGGD);
		}
		if (NOPLNEHAOCO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(NOPLNEHAOCO);
		}
		if (CCDIKGPNBJO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(CCDIKGPNBJO);
		}
		if (GPOIEEEJNBE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(GPOIEEEJNBE);
		}
		if (NKIIHGBLCLK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(NKIIHGBLCLK);
		}
		if (KBMODNGIMEB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(KBMODNGIMEB);
		}
		if (IPHMMFPNGAE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(IPHMMFPNGAE);
		}
		CFAEHDCLAAG.WriteTo(PIDKCNDGKEF, DBHELHCKFOO);
		if (HEBKEJJGFMK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(HEBKEJJGFMK);
		}
		if (EEPMMEJFHPB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(EEPMMEJFHPB);
		}
	}

	public override long GetID()
	{
		return 0L;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FPKAMGADBMA);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (FHENMOIINNK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FHENMOIINNK);
		}
		if (LHBJHIBJGGD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LHBJHIBJGGD);
		}
		if (NOPLNEHAOCO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NOPLNEHAOCO);
		}
		if (CCDIKGPNBJO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CCDIKGPNBJO);
		}
		if (GPOIEEEJNBE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GPOIEEEJNBE);
		}
		if (NKIIHGBLCLK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NKIIHGBLCLK);
		}
		if (KBMODNGIMEB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KBMODNGIMEB);
		}
		if (IPHMMFPNGAE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IPHMMFPNGAE);
		}
		num += CFAEHDCLAAG.CalculateSize(DBHELHCKFOO);
		if (HEBKEJJGFMK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HEBKEJJGFMK);
		}
		if (EEPMMEJFHPB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EEPMMEJFHPB);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (FHENMOIINNK != 0)
		{
			num ^= FHENMOIINNK.GetHashCode();
		}
		if (LHBJHIBJGGD != 0)
		{
			num ^= LHBJHIBJGGD.GetHashCode();
		}
		if (NOPLNEHAOCO != 0)
		{
			num ^= NOPLNEHAOCO.GetHashCode();
		}
		if (CCDIKGPNBJO != 0)
		{
			num ^= CCDIKGPNBJO.GetHashCode();
		}
		if (GPOIEEEJNBE != 0)
		{
			num ^= GPOIEEEJNBE.GetHashCode();
		}
		if (NKIIHGBLCLK != 0)
		{
			num ^= NKIIHGBLCLK.GetHashCode();
		}
		if (KBMODNGIMEB != 0)
		{
			num ^= KBMODNGIMEB.GetHashCode();
		}
		if (IPHMMFPNGAE != 0)
		{
			num ^= IPHMMFPNGAE.GetHashCode();
		}
		num ^= EIDBJEFCDGJ.GetHashCode();
		if (HEBKEJJGFMK != 0)
		{
			num ^= HEBKEJJGFMK.GetHashCode();
		}
		if (EEPMMEJFHPB != 0)
		{
			num ^= EEPMMEJFHPB.GetHashCode();
		}
		return num;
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
				FHENMOIINNK = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				LHBJHIBJGGD = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				NOPLNEHAOCO = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				CCDIKGPNBJO = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				GPOIEEEJNBE = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				NKIIHGBLCLK = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				KBMODNGIMEB = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				IPHMMFPNGAE = NJLELAOLJLP.ReadUInt32();
				break;
			case 74u:
				CFAEHDCLAAG.AddEntriesFrom(NJLELAOLJLP, DBHELHCKFOO);
				break;
			case 80u:
				HEBKEJJGFMK = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
				EEPMMEJFHPB = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public FPKAMGADBMA Clone()
	{
		return new FPKAMGADBMA(this);
	}

	[DebuggerNonUserCode]
	public FPKAMGADBMA(FPKAMGADBMA FAGMGGJEEDO)
		: this()
	{
		GICCFMKHEJI = FAGMGGJEEDO.GICCFMKHEJI;
		DNFKLIGAFPD = FAGMGGJEEDO.DNFKLIGAFPD;
		HCCDLMKMHGB = FAGMGGJEEDO.HCCDLMKMHGB;
		GAEJNKADOJK = FAGMGGJEEDO.GAEJNKADOJK;
		CHANKNDNDIK = FAGMGGJEEDO.CHANKNDNDIK;
		DHCOOCGNDPK = FAGMGGJEEDO.DHCOOCGNDPK;
		NDDHFNNFHMJ = FAGMGGJEEDO.NDDHFNNFHMJ;
		GFMJMKFHGGM = FAGMGGJEEDO.GFMJMKFHGGM;
		CFAEHDCLAAG = FAGMGGJEEDO.CFAEHDCLAAG.Clone();
		BEBPMMBKGGN = FAGMGGJEEDO.BEBPMMBKGGN;
		NGECEBLEMBD = FAGMGGJEEDO.NGECEBLEMBD;
	}
}
