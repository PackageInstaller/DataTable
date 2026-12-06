using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OJDOEIFFCKK : FNJFJGIKAEC, IMessage<OJDOEIFFCKK>, IMessage, IEquatable<OJDOEIFFCKK>, IDeepCloneable<OJDOEIFFCKK>
{
	private static readonly MessageParser<OJDOEIFFCKK> MMNJJHHIGGP = new MessageParser<OJDOEIFFCKK>(() => new OJDOEIFFCKK());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int BOMFOAOFEKE = 2;

	private uint HGMGEHALFLH;

	public const int HCADNPFCBOA = 3;

	private uint KJHDPMEKIEL;

	public const int ALLFMMKEGPC = 4;

	private uint OLGJPOIBPMM;

	public const int JGJBGCABEIH = 5;

	private static readonly MapField<uint, uint>.Codec CIKGICKHJBF = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 42u);

	private readonly MapField<uint, uint> OGCOLBELDEG = new MapField<uint, uint>();

	public const int EJAFMMMBGFI = 6;

	private uint EJLMEJIPBCL;

	public const int HNABEOHBLKM = 7;

	private uint KAJJICOFJNF;

	public const int LMINDNEKAMN = 8;

	private uint AGLGEDOPJPI;

	public const int KFEAMCBKGEI = 9;

	private string KKKPBKPGJBI = "";

	public const int CALLOGMEJAD = 10;

	private string CJEEPMBNOJK = "";

	public const int FJBNKAOHKNA = 11;

	private string FAHNCEHKIIN = "";

	[DebuggerNonUserCode]
	public static MessageParser<OJDOEIFFCKK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => JigsawPicReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint NLAPGALGOAM
	{
		get
		{
			return HGMGEHALFLH;
		}
		set
		{
			HGMGEHALFLH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NHPBMHOLNIJ
	{
		get
		{
			return KJHDPMEKIEL;
		}
		set
		{
			KJHDPMEKIEL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint INGKKACELNO
	{
		get
		{
			return OLGJPOIBPMM;
		}
		set
		{
			OLGJPOIBPMM = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> EKFFJAKMOHO => OGCOLBELDEG;

	[DebuggerNonUserCode]
	public uint LEFGOJMKILA
	{
		get
		{
			return EJLMEJIPBCL;
		}
		set
		{
			EJLMEJIPBCL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BKGMKBNHMKE
	{
		get
		{
			return KAJJICOFJNF;
		}
		set
		{
			KAJJICOFJNF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JMHOBIINBCB
	{
		get
		{
			return AGLGEDOPJPI;
		}
		set
		{
			AGLGEDOPJPI = value;
		}
	}

	[DebuggerNonUserCode]
	public string PBLCMECIMOO
	{
		get
		{
			return KKKPBKPGJBI;
		}
		set
		{
			KKKPBKPGJBI = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string FJCKNDEFDKB
	{
		get
		{
			return CJEEPMBNOJK;
		}
		set
		{
			CJEEPMBNOJK = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string PKNKELPGNKM
	{
		get
		{
			return FAHNCEHKIIN;
		}
		set
		{
			FAHNCEHKIIN = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint ODENOBCOCCM => NLAPGALGOAM;

	public uint CJNEODFGAGP => NHPBMHOLNIJ;

	public uint PJGLDKEOBNI => INGKKACELNO;

	public MapField<uint, uint> GBDKBBHAJCK => EKFFJAKMOHO;

	public uint LIOMMADOEAB => LEFGOJMKILA;

	public uint CNMFMKGDCLF => BKGMKBNHMKE;

	public uint ODBMMMDMDMH => JMHOBIINBCB;

	public string EDONHPHBIHI => PBLCMECIMOO;

	public string IDJOLHPECMD => FJCKNDEFDKB;

	public string LDHPBAIGAGN => PKNKELPGNKM;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public bool Equals(OJDOEIFFCKK FAGMGGJEEDO)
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
		if (NLAPGALGOAM != FAGMGGJEEDO.NLAPGALGOAM)
		{
			return false;
		}
		if (NHPBMHOLNIJ != FAGMGGJEEDO.NHPBMHOLNIJ)
		{
			return false;
		}
		if (INGKKACELNO != FAGMGGJEEDO.INGKKACELNO)
		{
			return false;
		}
		if (!EKFFJAKMOHO.Equals(FAGMGGJEEDO.EKFFJAKMOHO))
		{
			return false;
		}
		if (LEFGOJMKILA != FAGMGGJEEDO.LEFGOJMKILA)
		{
			return false;
		}
		if (BKGMKBNHMKE != FAGMGGJEEDO.BKGMKBNHMKE)
		{
			return false;
		}
		if (JMHOBIINBCB != FAGMGGJEEDO.JMHOBIINBCB)
		{
			return false;
		}
		if (PBLCMECIMOO != FAGMGGJEEDO.PBLCMECIMOO)
		{
			return false;
		}
		if (FJCKNDEFDKB != FAGMGGJEEDO.FJCKNDEFDKB)
		{
			return false;
		}
		if (PKNKELPGNKM != FAGMGGJEEDO.PKNKELPGNKM)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (NLAPGALGOAM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLAPGALGOAM);
		}
		if (NHPBMHOLNIJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NHPBMHOLNIJ);
		}
		if (INGKKACELNO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(INGKKACELNO);
		}
		num += OGCOLBELDEG.CalculateSize(CIKGICKHJBF);
		if (LEFGOJMKILA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LEFGOJMKILA);
		}
		if (BKGMKBNHMKE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BKGMKBNHMKE);
		}
		if (JMHOBIINBCB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JMHOBIINBCB);
		}
		if (PBLCMECIMOO.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PBLCMECIMOO);
		}
		if (FJCKNDEFDKB.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FJCKNDEFDKB);
		}
		if (PKNKELPGNKM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PKNKELPGNKM);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public OJDOEIFFCKK()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (NLAPGALGOAM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NLAPGALGOAM);
		}
		if (NHPBMHOLNIJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(NHPBMHOLNIJ);
		}
		if (INGKKACELNO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(INGKKACELNO);
		}
		OGCOLBELDEG.WriteTo(PIDKCNDGKEF, CIKGICKHJBF);
		if (LEFGOJMKILA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(LEFGOJMKILA);
		}
		if (BKGMKBNHMKE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(BKGMKBNHMKE);
		}
		if (JMHOBIINBCB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(JMHOBIINBCB);
		}
		if (PBLCMECIMOO.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteString(PBLCMECIMOO);
		}
		if (FJCKNDEFDKB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteString(FJCKNDEFDKB);
		}
		if (PKNKELPGNKM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteString(PKNKELPGNKM);
		}
	}

	[DebuggerNonUserCode]
	public OJDOEIFFCKK(OJDOEIFFCKK FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		HGMGEHALFLH = FAGMGGJEEDO.HGMGEHALFLH;
		KJHDPMEKIEL = FAGMGGJEEDO.KJHDPMEKIEL;
		OLGJPOIBPMM = FAGMGGJEEDO.OLGJPOIBPMM;
		OGCOLBELDEG = FAGMGGJEEDO.OGCOLBELDEG.Clone();
		EJLMEJIPBCL = FAGMGGJEEDO.EJLMEJIPBCL;
		KAJJICOFJNF = FAGMGGJEEDO.KAJJICOFJNF;
		AGLGEDOPJPI = FAGMGGJEEDO.AGLGEDOPJPI;
		KKKPBKPGJBI = FAGMGGJEEDO.KKKPBKPGJBI;
		CJEEPMBNOJK = FAGMGGJEEDO.CJEEPMBNOJK;
		FAHNCEHKIIN = FAGMGGJEEDO.FAHNCEHKIIN;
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
				NLAPGALGOAM = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				NHPBMHOLNIJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				INGKKACELNO = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				OGCOLBELDEG.AddEntriesFrom(NJLELAOLJLP, CIKGICKHJBF);
				break;
			case 48u:
				LEFGOJMKILA = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				BKGMKBNHMKE = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				JMHOBIINBCB = NJLELAOLJLP.ReadUInt32();
				break;
			case 74u:
				PBLCMECIMOO = NJLELAOLJLP.ReadString();
				break;
			case 82u:
				FJCKNDEFDKB = NJLELAOLJLP.ReadString();
				break;
			case 90u:
				PKNKELPGNKM = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public OJDOEIFFCKK Clone()
	{
		return new OJDOEIFFCKK(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OJDOEIFFCKK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.NLAPGALGOAM != 0)
			{
				NLAPGALGOAM = FAGMGGJEEDO.NLAPGALGOAM;
			}
			if (FAGMGGJEEDO.NHPBMHOLNIJ != 0)
			{
				NHPBMHOLNIJ = FAGMGGJEEDO.NHPBMHOLNIJ;
			}
			if (FAGMGGJEEDO.INGKKACELNO != 0)
			{
				INGKKACELNO = FAGMGGJEEDO.INGKKACELNO;
			}
			OGCOLBELDEG.Add(FAGMGGJEEDO.OGCOLBELDEG);
			if (FAGMGGJEEDO.LEFGOJMKILA != 0)
			{
				LEFGOJMKILA = FAGMGGJEEDO.LEFGOJMKILA;
			}
			if (FAGMGGJEEDO.BKGMKBNHMKE != 0)
			{
				BKGMKBNHMKE = FAGMGGJEEDO.BKGMKBNHMKE;
			}
			if (FAGMGGJEEDO.JMHOBIINBCB != 0)
			{
				JMHOBIINBCB = FAGMGGJEEDO.JMHOBIINBCB;
			}
			if (FAGMGGJEEDO.PBLCMECIMOO.Length != 0)
			{
				PBLCMECIMOO = FAGMGGJEEDO.PBLCMECIMOO;
			}
			if (FAGMGGJEEDO.FJCKNDEFDKB.Length != 0)
			{
				FJCKNDEFDKB = FAGMGGJEEDO.FJCKNDEFDKB;
			}
			if (FAGMGGJEEDO.PKNKELPGNKM.Length != 0)
			{
				PKNKELPGNKM = FAGMGGJEEDO.PKNKELPGNKM;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OJDOEIFFCKK);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (NLAPGALGOAM != 0)
		{
			num ^= NLAPGALGOAM.GetHashCode();
		}
		if (NHPBMHOLNIJ != 0)
		{
			num ^= NHPBMHOLNIJ.GetHashCode();
		}
		if (INGKKACELNO != 0)
		{
			num ^= INGKKACELNO.GetHashCode();
		}
		num ^= EKFFJAKMOHO.GetHashCode();
		if (LEFGOJMKILA != 0)
		{
			num ^= LEFGOJMKILA.GetHashCode();
		}
		if (BKGMKBNHMKE != 0)
		{
			num ^= BKGMKBNHMKE.GetHashCode();
		}
		if (JMHOBIINBCB != 0)
		{
			num ^= JMHOBIINBCB.GetHashCode();
		}
		if (PBLCMECIMOO.Length != 0)
		{
			num ^= PBLCMECIMOO.GetHashCode();
		}
		if (FJCKNDEFDKB.Length != 0)
		{
			num ^= FJCKNDEFDKB.GetHashCode();
		}
		if (PKNKELPGNKM.Length != 0)
		{
			num ^= PKNKELPGNKM.GetHashCode();
		}
		return num;
	}
}
