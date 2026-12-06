using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CHFHICGOMJD : FNJFJGIKAEC, IMessage<CHFHICGOMJD>, IMessage, IEquatable<CHFHICGOMJD>, IDeepCloneable<CHFHICGOMJD>
{
	private static readonly MessageParser<CHFHICGOMJD> MMNJJHHIGGP = new MessageParser<CHFHICGOMJD>(() => new CHFHICGOMJD());

	public const int MIEOHHEGMIH = 1;

	private int NAJBBPEDLOM;

	public const int ENKEAJJFBOI = 2;

	private string LMEHGECIPPP = "";

	public const int JKJNOBACNCC = 3;

	private int DHBEAPJBBCH;

	public const int DGAIFOJKMDD = 4;

	private static readonly FieldCodec<string> IIMPNNBPJLP = FieldCodec.ForString(34u);

	private readonly RepeatedField<string> AGPMNGICLLH = new RepeatedField<string>();

	public const int CDEACDJJEPM = 5;

	private string PHJPHPHGALE = "";

	public const int KEIKMOLJBIH = 6;

	private string DEKCGOBKGFH = "";

	public const int IGPNOJPDLKO = 7;

	private string OBNCCOOBHAI = "";

	public const int OOINFAKMJJH = 8;

	private string CAHEIGFPHOL = "";

	public const int DFFMJBILMLD = 9;

	private string MMJELPDMNBH = "";

	public const int POEHEIADFKL = 10;

	private int EAOJMAAMDBI;

	public const int MAMPPKLFONC = 11;

	private int ICADPCABCLM;

	public const int MHMKHLLBLAG = 12;

	private int BBFMEGMPIEK;

	public const int OIINGBCLLLP = 13;

	private uint OFICHLKAIDL;

	public const int FFFFCGNCPPF = 14;

	private static readonly FieldCodec<uint> BAEBEMKOGJD = FieldCodec.ForUInt32(114u);

	private readonly RepeatedField<uint> GNLDBOBBHFM = new RepeatedField<uint>();

	public const int HCMEDFLNDBA = 15;

	private static readonly FieldCodec<int> NBGMKOGPCDP = FieldCodec.ForInt32(122u);

	private readonly RepeatedField<int> PLEOLMFPHML = new RepeatedField<int>();

	public const int BJLNJAKMFLB = 16;

	private static readonly FieldCodec<int> DJPBABMPFGM = FieldCodec.ForInt32(130u);

	private readonly RepeatedField<int> OEKGELIBAIE = new RepeatedField<int>();

	public const int BBHMEGIIJOH = 17;

	private static readonly MapField<uint, int>.Codec AGLGJCLHHDJ = new MapField<uint, int>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForInt32(16u), 138u);

	private readonly MapField<uint, int> MDLEGCCBEEB = new MapField<uint, int>();

	[DebuggerNonUserCode]
	public static MessageParser<CHFHICGOMJD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StspProjectileReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public int BJHIGAPDGBP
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
	public string LFGKLDPELDJ
	{
		get
		{
			return LMEHGECIPPP;
		}
		set
		{
			LMEHGECIPPP = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int FIHGENMLNIJ
	{
		get
		{
			return DHBEAPJBBCH;
		}
		set
		{
			DHBEAPJBBCH = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<string> EPLNKDOKDOD => AGPMNGICLLH;

	[DebuggerNonUserCode]
	public string LIOHHNLEKFF
	{
		get
		{
			return PHJPHPHGALE;
		}
		set
		{
			PHJPHPHGALE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string IMHBNKDKDFL
	{
		get
		{
			return DEKCGOBKGFH;
		}
		set
		{
			DEKCGOBKGFH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string JGEOOKPEFDN
	{
		get
		{
			return OBNCCOOBHAI;
		}
		set
		{
			OBNCCOOBHAI = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string PAADNBGEJIA
	{
		get
		{
			return CAHEIGFPHOL;
		}
		set
		{
			CAHEIGFPHOL = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string OFEDGGAGLHO
	{
		get
		{
			return MMJELPDMNBH;
		}
		set
		{
			MMJELPDMNBH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int JIGEFNHJBBE
	{
		get
		{
			return EAOJMAAMDBI;
		}
		set
		{
			EAOJMAAMDBI = value;
		}
	}

	[DebuggerNonUserCode]
	public int DPNHICMDKBI
	{
		get
		{
			return ICADPCABCLM;
		}
		set
		{
			ICADPCABCLM = value;
		}
	}

	[DebuggerNonUserCode]
	public int KKGEHCPMFDC
	{
		get
		{
			return BBFMEGMPIEK;
		}
		set
		{
			BBFMEGMPIEK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JOGBMKFGKOE
	{
		get
		{
			return OFICHLKAIDL;
		}
		set
		{
			OFICHLKAIDL = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> OMMBBHCEIFH => GNLDBOBBHFM;

	[DebuggerNonUserCode]
	public RepeatedField<int> HLKCPLKNOEF => PLEOLMFPHML;

	[DebuggerNonUserCode]
	public RepeatedField<int> JMFPMMNNKHE => OEKGELIBAIE;

	[DebuggerNonUserCode]
	public MapField<uint, int> OKMIFCNKGBL => MDLEGCCBEEB;

	public int IHCHOJFOAAJ => BJHIGAPDGBP;

	public string BFMLOLHOLPC => LFGKLDPELDJ;

	public int NCOOHGAJDLF => FIHGENMLNIJ;

	public RepeatedField<string> BAOGIEDOBKP => EPLNKDOKDOD;

	public string CAPPBKDANJN => LIOHHNLEKFF;

	public string HIKEFEFCJAK => IMHBNKDKDFL;

	public string HBGKNBBBFOG => JGEOOKPEFDN;

	public string PKHFDGMMNAH => PAADNBGEJIA;

	public string EDHKANKADJJ => OFEDGGAGLHO;

	public int FEJNILNCPEL => JIGEFNHJBBE;

	public int PBEKLIGIABA => DPNHICMDKBI;

	public int IEELGIJIDAL => KKGEHCPMFDC;

	public uint ADPJPBJNAOB => JOGBMKFGKOE;

	public RepeatedField<uint> NANJCPFMICD => OMMBBHCEIFH;

	public RepeatedField<int> OIEHKKKMKKO => HLKCPLKNOEF;

	public RepeatedField<int> JNMAHIKGJLN => JMFPMMNNKHE;

	public MapField<uint, int> DDLONPIGEID => OKMIFCNKGBL;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (LFGKLDPELDJ.Length != 0)
		{
			num ^= LFGKLDPELDJ.GetHashCode();
		}
		if (FIHGENMLNIJ != 0)
		{
			num ^= FIHGENMLNIJ.GetHashCode();
		}
		num ^= AGPMNGICLLH.GetHashCode();
		if (LIOHHNLEKFF.Length != 0)
		{
			num ^= LIOHHNLEKFF.GetHashCode();
		}
		if (IMHBNKDKDFL.Length != 0)
		{
			num ^= IMHBNKDKDFL.GetHashCode();
		}
		if (JGEOOKPEFDN.Length != 0)
		{
			num ^= JGEOOKPEFDN.GetHashCode();
		}
		if (PAADNBGEJIA.Length != 0)
		{
			num ^= PAADNBGEJIA.GetHashCode();
		}
		if (OFEDGGAGLHO.Length != 0)
		{
			num ^= OFEDGGAGLHO.GetHashCode();
		}
		if (JIGEFNHJBBE != 0)
		{
			num ^= JIGEFNHJBBE.GetHashCode();
		}
		if (DPNHICMDKBI != 0)
		{
			num ^= DPNHICMDKBI.GetHashCode();
		}
		if (KKGEHCPMFDC != 0)
		{
			num ^= KKGEHCPMFDC.GetHashCode();
		}
		if (JOGBMKFGKOE != 0)
		{
			num ^= JOGBMKFGKOE.GetHashCode();
		}
		num ^= GNLDBOBBHFM.GetHashCode();
		num ^= PLEOLMFPHML.GetHashCode();
		num ^= OEKGELIBAIE.GetHashCode();
		return num ^ OKMIFCNKGBL.GetHashCode();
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadInt32();
				break;
			case 18u:
				LFGKLDPELDJ = NJLELAOLJLP.ReadString();
				break;
			case 24u:
				FIHGENMLNIJ = NJLELAOLJLP.ReadInt32();
				break;
			case 34u:
				AGPMNGICLLH.AddEntriesFrom(NJLELAOLJLP, IIMPNNBPJLP);
				break;
			case 42u:
				LIOHHNLEKFF = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				IMHBNKDKDFL = NJLELAOLJLP.ReadString();
				break;
			case 58u:
				JGEOOKPEFDN = NJLELAOLJLP.ReadString();
				break;
			case 66u:
				PAADNBGEJIA = NJLELAOLJLP.ReadString();
				break;
			case 74u:
				OFEDGGAGLHO = NJLELAOLJLP.ReadString();
				break;
			case 80u:
				JIGEFNHJBBE = NJLELAOLJLP.ReadInt32();
				break;
			case 88u:
				DPNHICMDKBI = NJLELAOLJLP.ReadInt32();
				break;
			case 96u:
				KKGEHCPMFDC = NJLELAOLJLP.ReadInt32();
				break;
			case 104u:
				JOGBMKFGKOE = NJLELAOLJLP.ReadUInt32();
				break;
			case 112u:
			case 114u:
				GNLDBOBBHFM.AddEntriesFrom(NJLELAOLJLP, BAEBEMKOGJD);
				break;
			case 120u:
			case 122u:
				PLEOLMFPHML.AddEntriesFrom(NJLELAOLJLP, NBGMKOGPCDP);
				break;
			case 128u:
			case 130u:
				OEKGELIBAIE.AddEntriesFrom(NJLELAOLJLP, DJPBABMPFGM);
				break;
			case 138u:
				MDLEGCCBEEB.AddEntriesFrom(NJLELAOLJLP, AGLGJCLHHDJ);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(CHFHICGOMJD FAGMGGJEEDO)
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
		if (LFGKLDPELDJ != FAGMGGJEEDO.LFGKLDPELDJ)
		{
			return false;
		}
		if (FIHGENMLNIJ != FAGMGGJEEDO.FIHGENMLNIJ)
		{
			return false;
		}
		if (!AGPMNGICLLH.Equals(FAGMGGJEEDO.AGPMNGICLLH))
		{
			return false;
		}
		if (LIOHHNLEKFF != FAGMGGJEEDO.LIOHHNLEKFF)
		{
			return false;
		}
		if (IMHBNKDKDFL != FAGMGGJEEDO.IMHBNKDKDFL)
		{
			return false;
		}
		if (JGEOOKPEFDN != FAGMGGJEEDO.JGEOOKPEFDN)
		{
			return false;
		}
		if (PAADNBGEJIA != FAGMGGJEEDO.PAADNBGEJIA)
		{
			return false;
		}
		if (OFEDGGAGLHO != FAGMGGJEEDO.OFEDGGAGLHO)
		{
			return false;
		}
		if (JIGEFNHJBBE != FAGMGGJEEDO.JIGEFNHJBBE)
		{
			return false;
		}
		if (DPNHICMDKBI != FAGMGGJEEDO.DPNHICMDKBI)
		{
			return false;
		}
		if (KKGEHCPMFDC != FAGMGGJEEDO.KKGEHCPMFDC)
		{
			return false;
		}
		if (JOGBMKFGKOE != FAGMGGJEEDO.JOGBMKFGKOE)
		{
			return false;
		}
		if (!GNLDBOBBHFM.Equals(FAGMGGJEEDO.GNLDBOBBHFM))
		{
			return false;
		}
		if (!PLEOLMFPHML.Equals(FAGMGGJEEDO.PLEOLMFPHML))
		{
			return false;
		}
		if (!OEKGELIBAIE.Equals(FAGMGGJEEDO.OEKGELIBAIE))
		{
			return false;
		}
		if (!OKMIFCNKGBL.Equals(FAGMGGJEEDO.OKMIFCNKGBL))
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
	public void MergeFrom(CHFHICGOMJD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.LFGKLDPELDJ.Length != 0)
			{
				LFGKLDPELDJ = FAGMGGJEEDO.LFGKLDPELDJ;
			}
			if (FAGMGGJEEDO.FIHGENMLNIJ != 0)
			{
				FIHGENMLNIJ = FAGMGGJEEDO.FIHGENMLNIJ;
			}
			AGPMNGICLLH.Add(FAGMGGJEEDO.AGPMNGICLLH);
			if (FAGMGGJEEDO.LIOHHNLEKFF.Length != 0)
			{
				LIOHHNLEKFF = FAGMGGJEEDO.LIOHHNLEKFF;
			}
			if (FAGMGGJEEDO.IMHBNKDKDFL.Length != 0)
			{
				IMHBNKDKDFL = FAGMGGJEEDO.IMHBNKDKDFL;
			}
			if (FAGMGGJEEDO.JGEOOKPEFDN.Length != 0)
			{
				JGEOOKPEFDN = FAGMGGJEEDO.JGEOOKPEFDN;
			}
			if (FAGMGGJEEDO.PAADNBGEJIA.Length != 0)
			{
				PAADNBGEJIA = FAGMGGJEEDO.PAADNBGEJIA;
			}
			if (FAGMGGJEEDO.OFEDGGAGLHO.Length != 0)
			{
				OFEDGGAGLHO = FAGMGGJEEDO.OFEDGGAGLHO;
			}
			if (FAGMGGJEEDO.JIGEFNHJBBE != 0)
			{
				JIGEFNHJBBE = FAGMGGJEEDO.JIGEFNHJBBE;
			}
			if (FAGMGGJEEDO.DPNHICMDKBI != 0)
			{
				DPNHICMDKBI = FAGMGGJEEDO.DPNHICMDKBI;
			}
			if (FAGMGGJEEDO.KKGEHCPMFDC != 0)
			{
				KKGEHCPMFDC = FAGMGGJEEDO.KKGEHCPMFDC;
			}
			if (FAGMGGJEEDO.JOGBMKFGKOE != 0)
			{
				JOGBMKFGKOE = FAGMGGJEEDO.JOGBMKFGKOE;
			}
			GNLDBOBBHFM.Add(FAGMGGJEEDO.GNLDBOBBHFM);
			PLEOLMFPHML.Add(FAGMGGJEEDO.PLEOLMFPHML);
			OEKGELIBAIE.Add(FAGMGGJEEDO.OEKGELIBAIE);
			MDLEGCCBEEB.Add(FAGMGGJEEDO.MDLEGCCBEEB);
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public CHFHICGOMJD Clone()
	{
		return new CHFHICGOMJD(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BJHIGAPDGBP);
		}
		if (LFGKLDPELDJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LFGKLDPELDJ);
		}
		if (FIHGENMLNIJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FIHGENMLNIJ);
		}
		num += AGPMNGICLLH.CalculateSize(IIMPNNBPJLP);
		if (LIOHHNLEKFF.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LIOHHNLEKFF);
		}
		if (IMHBNKDKDFL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(IMHBNKDKDFL);
		}
		if (JGEOOKPEFDN.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JGEOOKPEFDN);
		}
		if (PAADNBGEJIA.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PAADNBGEJIA);
		}
		if (OFEDGGAGLHO.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OFEDGGAGLHO);
		}
		if (JIGEFNHJBBE != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(JIGEFNHJBBE);
		}
		if (DPNHICMDKBI != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DPNHICMDKBI);
		}
		if (KKGEHCPMFDC != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(KKGEHCPMFDC);
		}
		if (JOGBMKFGKOE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JOGBMKFGKOE);
		}
		num += GNLDBOBBHFM.CalculateSize(BAEBEMKOGJD);
		num += PLEOLMFPHML.CalculateSize(NBGMKOGPCDP);
		num += OEKGELIBAIE.CalculateSize(DJPBABMPFGM);
		return num + MDLEGCCBEEB.CalculateSize(AGLGJCLHHDJ);
	}

	[DebuggerNonUserCode]
	public CHFHICGOMJD()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CHFHICGOMJD);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt32(BJHIGAPDGBP);
		}
		if (LFGKLDPELDJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(LFGKLDPELDJ);
		}
		if (FIHGENMLNIJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(FIHGENMLNIJ);
		}
		AGPMNGICLLH.WriteTo(PIDKCNDGKEF, IIMPNNBPJLP);
		if (LIOHHNLEKFF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(LIOHHNLEKFF);
		}
		if (IMHBNKDKDFL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(IMHBNKDKDFL);
		}
		if (JGEOOKPEFDN.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(JGEOOKPEFDN);
		}
		if (PAADNBGEJIA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(PAADNBGEJIA);
		}
		if (OFEDGGAGLHO.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteString(OFEDGGAGLHO);
		}
		if (JIGEFNHJBBE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteInt32(JIGEFNHJBBE);
		}
		if (DPNHICMDKBI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteInt32(DPNHICMDKBI);
		}
		if (KKGEHCPMFDC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteInt32(KKGEHCPMFDC);
		}
		if (JOGBMKFGKOE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt32(JOGBMKFGKOE);
		}
		GNLDBOBBHFM.WriteTo(PIDKCNDGKEF, BAEBEMKOGJD);
		PLEOLMFPHML.WriteTo(PIDKCNDGKEF, NBGMKOGPCDP);
		OEKGELIBAIE.WriteTo(PIDKCNDGKEF, DJPBABMPFGM);
		MDLEGCCBEEB.WriteTo(PIDKCNDGKEF, AGLGJCLHHDJ);
	}

	[DebuggerNonUserCode]
	public CHFHICGOMJD(CHFHICGOMJD FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		LMEHGECIPPP = FAGMGGJEEDO.LMEHGECIPPP;
		DHBEAPJBBCH = FAGMGGJEEDO.DHBEAPJBBCH;
		AGPMNGICLLH = FAGMGGJEEDO.AGPMNGICLLH.Clone();
		PHJPHPHGALE = FAGMGGJEEDO.PHJPHPHGALE;
		DEKCGOBKGFH = FAGMGGJEEDO.DEKCGOBKGFH;
		OBNCCOOBHAI = FAGMGGJEEDO.OBNCCOOBHAI;
		CAHEIGFPHOL = FAGMGGJEEDO.CAHEIGFPHOL;
		MMJELPDMNBH = FAGMGGJEEDO.MMJELPDMNBH;
		EAOJMAAMDBI = FAGMGGJEEDO.EAOJMAAMDBI;
		ICADPCABCLM = FAGMGGJEEDO.ICADPCABCLM;
		BBFMEGMPIEK = FAGMGGJEEDO.BBFMEGMPIEK;
		OFICHLKAIDL = FAGMGGJEEDO.OFICHLKAIDL;
		GNLDBOBBHFM = FAGMGGJEEDO.GNLDBOBBHFM.Clone();
		PLEOLMFPHML = FAGMGGJEEDO.PLEOLMFPHML.Clone();
		OEKGELIBAIE = FAGMGGJEEDO.OEKGELIBAIE.Clone();
		MDLEGCCBEEB = FAGMGGJEEDO.MDLEGCCBEEB.Clone();
	}
}
