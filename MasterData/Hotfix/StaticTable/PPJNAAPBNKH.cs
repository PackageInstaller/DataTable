using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PPJNAAPBNKH : FNJFJGIKAEC, IMessage<PPJNAAPBNKH>, IMessage, IEquatable<PPJNAAPBNKH>, IDeepCloneable<PPJNAAPBNKH>
{
	private static readonly MessageParser<PPJNAAPBNKH> MMNJJHHIGGP = new MessageParser<PPJNAAPBNKH>(() => new PPJNAAPBNKH());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int PNLKACKHHDF = 2;

	private uint AMKLAKCKKBB;

	public const int GDCGJAJHNEG = 3;

	private static readonly FieldCodec<uint> GMAEHDGFPFF = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> OAIFEOPOHMB = new RepeatedField<uint>();

	public const int NKNCIFNELJI = 4;

	private int OACKAMCCCBM;

	public const int CJMEIGJEBID = 5;

	private int MLGOLFPDPJO;

	public const int KMCDFKMKAON = 6;

	private int JDMIKDIEEBG;

	public const int DNMMOOKCHMO = 7;

	private int EAFJDBEKIDD;

	public const int EAKKIMCACEJ = 8;

	private int GJONGDDHEJB;

	public const int HMDEGIGOBIP = 9;

	private int ICFFOIBHHHG;

	public const int ODGAGCJMFGL = 10;

	private static readonly MapField<uint, int>.Codec LHKPLAJMBEI = new MapField<uint, int>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForInt32(16u), 82u);

	private readonly MapField<uint, int> ADAFJOLNKPM = new MapField<uint, int>();

	public const int PEIPGGBGBIG = 11;

	private JPKBLHJDOAI PPAPHABJIJL;

	public const int PDIOHJPAEPH = 12;

	private JPKBLHJDOAI KKHOEKAKDPJ;

	public const int COKEFKMAEED = 13;

	private string INHKHJHLFGH = "";

	[DebuggerNonUserCode]
	public static MessageParser<PPJNAAPBNKH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ActivityCarTalentReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint GJPJADKILHJ
	{
		get
		{
			return AMKLAKCKKBB;
		}
		set
		{
			AMKLAKCKKBB = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BCHAIJGALBO => OAIFEOPOHMB;

	[DebuggerNonUserCode]
	public int BPONECJHLBM
	{
		get
		{
			return OACKAMCCCBM;
		}
		set
		{
			OACKAMCCCBM = value;
		}
	}

	[DebuggerNonUserCode]
	public int HKEAMNJKPDD
	{
		get
		{
			return MLGOLFPDPJO;
		}
		set
		{
			MLGOLFPDPJO = value;
		}
	}

	[DebuggerNonUserCode]
	public int FCGBNFEGDMB
	{
		get
		{
			return JDMIKDIEEBG;
		}
		set
		{
			JDMIKDIEEBG = value;
		}
	}

	[DebuggerNonUserCode]
	public int PNGFCMLDDBE
	{
		get
		{
			return EAFJDBEKIDD;
		}
		set
		{
			EAFJDBEKIDD = value;
		}
	}

	[DebuggerNonUserCode]
	public int GBKDANKDBPA
	{
		get
		{
			return GJONGDDHEJB;
		}
		set
		{
			GJONGDDHEJB = value;
		}
	}

	[DebuggerNonUserCode]
	public int LHLJJGGJJFI
	{
		get
		{
			return ICFFOIBHHHG;
		}
		set
		{
			ICFFOIBHHHG = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, int> PFFHMNHLDIG => ADAFJOLNKPM;

	[DebuggerNonUserCode]
	public JPKBLHJDOAI FFADPDLCOCH
	{
		get
		{
			return PPAPHABJIJL;
		}
		set
		{
			PPAPHABJIJL = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI BDHCGOJKEEE
	{
		get
		{
			return KKHOEKAKDPJ;
		}
		set
		{
			KKHOEKAKDPJ = value;
		}
	}

	[DebuggerNonUserCode]
	public string EKKGFNKMKEH
	{
		get
		{
			return INHKHJHLFGH;
		}
		set
		{
			INHKHJHLFGH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint BGBEDIHHILC => GJPJADKILHJ;

	public RepeatedField<uint> DCCMOCLOECB => BCHAIJGALBO;

	public int POOMJHILHME => BPONECJHLBM;

	public int MNEJPDELIJG => HKEAMNJKPDD;

	public int BIMIJFIFGFM => FCGBNFEGDMB;

	public int OAHFAAOIDKI => PNGFCMLDDBE;

	public int AIMBIBEFDNC => GBKDANKDBPA;

	public int DFECEFAINMN => LHLJJGGJJFI;

	public MapField<uint, int> DCGEKPBGILO => PFFHMNHLDIG;

	public JPKBLHJDOAI NEPIAEBJNJE => FFADPDLCOCH;

	public JPKBLHJDOAI HKOPECDCAHK => BDHCGOJKEEE;

	public string AEBKKCMDGII => EKKGFNKMKEH;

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
				GJPJADKILHJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
			case 26u:
				OAIFEOPOHMB.AddEntriesFrom(NJLELAOLJLP, GMAEHDGFPFF);
				break;
			case 32u:
				BPONECJHLBM = NJLELAOLJLP.ReadInt32();
				break;
			case 40u:
				HKEAMNJKPDD = NJLELAOLJLP.ReadInt32();
				break;
			case 48u:
				FCGBNFEGDMB = NJLELAOLJLP.ReadInt32();
				break;
			case 56u:
				PNGFCMLDDBE = NJLELAOLJLP.ReadInt32();
				break;
			case 64u:
				GBKDANKDBPA = NJLELAOLJLP.ReadInt32();
				break;
			case 72u:
				LHLJJGGJJFI = NJLELAOLJLP.ReadInt32();
				break;
			case 82u:
				ADAFJOLNKPM.AddEntriesFrom(NJLELAOLJLP, LHKPLAJMBEI);
				break;
			case 90u:
				if (PPAPHABJIJL == null)
				{
					PPAPHABJIJL = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(PPAPHABJIJL);
				break;
			case 98u:
				if (KKHOEKAKDPJ == null)
				{
					KKHOEKAKDPJ = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(KKHOEKAKDPJ);
				break;
			case 106u:
				EKKGFNKMKEH = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PPJNAAPBNKH);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PPJNAAPBNKH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.GJPJADKILHJ != 0)
		{
			GJPJADKILHJ = FAGMGGJEEDO.GJPJADKILHJ;
		}
		OAIFEOPOHMB.Add(FAGMGGJEEDO.OAIFEOPOHMB);
		if (FAGMGGJEEDO.BPONECJHLBM != 0)
		{
			BPONECJHLBM = FAGMGGJEEDO.BPONECJHLBM;
		}
		if (FAGMGGJEEDO.HKEAMNJKPDD != 0)
		{
			HKEAMNJKPDD = FAGMGGJEEDO.HKEAMNJKPDD;
		}
		if (FAGMGGJEEDO.FCGBNFEGDMB != 0)
		{
			FCGBNFEGDMB = FAGMGGJEEDO.FCGBNFEGDMB;
		}
		if (FAGMGGJEEDO.PNGFCMLDDBE != 0)
		{
			PNGFCMLDDBE = FAGMGGJEEDO.PNGFCMLDDBE;
		}
		if (FAGMGGJEEDO.GBKDANKDBPA != 0)
		{
			GBKDANKDBPA = FAGMGGJEEDO.GBKDANKDBPA;
		}
		if (FAGMGGJEEDO.LHLJJGGJJFI != 0)
		{
			LHLJJGGJJFI = FAGMGGJEEDO.LHLJJGGJJFI;
		}
		ADAFJOLNKPM.Add(FAGMGGJEEDO.ADAFJOLNKPM);
		if (FAGMGGJEEDO.PPAPHABJIJL != null)
		{
			if (PPAPHABJIJL == null)
			{
				PPAPHABJIJL = new JPKBLHJDOAI();
			}
			FFADPDLCOCH.MergeFrom(FAGMGGJEEDO.FFADPDLCOCH);
		}
		if (FAGMGGJEEDO.KKHOEKAKDPJ != null)
		{
			if (KKHOEKAKDPJ == null)
			{
				KKHOEKAKDPJ = new JPKBLHJDOAI();
			}
			BDHCGOJKEEE.MergeFrom(FAGMGGJEEDO.BDHCGOJKEEE);
		}
		if (FAGMGGJEEDO.EKKGFNKMKEH.Length != 0)
		{
			EKKGFNKMKEH = FAGMGGJEEDO.EKKGFNKMKEH;
		}
	}

	[DebuggerNonUserCode]
	public PPJNAAPBNKH(PPJNAAPBNKH FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		AMKLAKCKKBB = FAGMGGJEEDO.AMKLAKCKKBB;
		OAIFEOPOHMB = FAGMGGJEEDO.OAIFEOPOHMB.Clone();
		OACKAMCCCBM = FAGMGGJEEDO.OACKAMCCCBM;
		MLGOLFPDPJO = FAGMGGJEEDO.MLGOLFPDPJO;
		JDMIKDIEEBG = FAGMGGJEEDO.JDMIKDIEEBG;
		EAFJDBEKIDD = FAGMGGJEEDO.EAFJDBEKIDD;
		GJONGDDHEJB = FAGMGGJEEDO.GJONGDDHEJB;
		ICFFOIBHHHG = FAGMGGJEEDO.ICFFOIBHHHG;
		ADAFJOLNKPM = FAGMGGJEEDO.ADAFJOLNKPM.Clone();
		FFADPDLCOCH = ((FAGMGGJEEDO.PPAPHABJIJL != null) ? FAGMGGJEEDO.FFADPDLCOCH.Clone() : null);
		BDHCGOJKEEE = ((FAGMGGJEEDO.KKHOEKAKDPJ != null) ? FAGMGGJEEDO.BDHCGOJKEEE.Clone() : null);
		INHKHJHLFGH = FAGMGGJEEDO.INHKHJHLFGH;
	}

	[DebuggerNonUserCode]
	public bool Equals(PPJNAAPBNKH FAGMGGJEEDO)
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
		if (GJPJADKILHJ != FAGMGGJEEDO.GJPJADKILHJ)
		{
			return false;
		}
		if (!OAIFEOPOHMB.Equals(FAGMGGJEEDO.OAIFEOPOHMB))
		{
			return false;
		}
		if (BPONECJHLBM != FAGMGGJEEDO.BPONECJHLBM)
		{
			return false;
		}
		if (HKEAMNJKPDD != FAGMGGJEEDO.HKEAMNJKPDD)
		{
			return false;
		}
		if (FCGBNFEGDMB != FAGMGGJEEDO.FCGBNFEGDMB)
		{
			return false;
		}
		if (PNGFCMLDDBE != FAGMGGJEEDO.PNGFCMLDDBE)
		{
			return false;
		}
		if (GBKDANKDBPA != FAGMGGJEEDO.GBKDANKDBPA)
		{
			return false;
		}
		if (LHLJJGGJJFI != FAGMGGJEEDO.LHLJJGGJJFI)
		{
			return false;
		}
		if (!PFFHMNHLDIG.Equals(FAGMGGJEEDO.PFFHMNHLDIG))
		{
			return false;
		}
		if (!object.Equals(FFADPDLCOCH, FAGMGGJEEDO.FFADPDLCOCH))
		{
			return false;
		}
		if (!object.Equals(BDHCGOJKEEE, FAGMGGJEEDO.BDHCGOJKEEE))
		{
			return false;
		}
		if (EKKGFNKMKEH != FAGMGGJEEDO.EKKGFNKMKEH)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (GJPJADKILHJ != 0)
		{
			num ^= GJPJADKILHJ.GetHashCode();
		}
		num ^= OAIFEOPOHMB.GetHashCode();
		if (BPONECJHLBM != 0)
		{
			num ^= BPONECJHLBM.GetHashCode();
		}
		if (HKEAMNJKPDD != 0)
		{
			num ^= HKEAMNJKPDD.GetHashCode();
		}
		if (FCGBNFEGDMB != 0)
		{
			num ^= FCGBNFEGDMB.GetHashCode();
		}
		if (PNGFCMLDDBE != 0)
		{
			num ^= PNGFCMLDDBE.GetHashCode();
		}
		if (GBKDANKDBPA != 0)
		{
			num ^= GBKDANKDBPA.GetHashCode();
		}
		if (LHLJJGGJJFI != 0)
		{
			num ^= LHLJJGGJJFI.GetHashCode();
		}
		num ^= PFFHMNHLDIG.GetHashCode();
		if (PPAPHABJIJL != null)
		{
			num ^= FFADPDLCOCH.GetHashCode();
		}
		if (KKHOEKAKDPJ != null)
		{
			num ^= BDHCGOJKEEE.GetHashCode();
		}
		if (EKKGFNKMKEH.Length != 0)
		{
			num ^= EKKGFNKMKEH.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public PPJNAAPBNKH()
	{
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public PPJNAAPBNKH Clone()
	{
		return new PPJNAAPBNKH(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (GJPJADKILHJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(GJPJADKILHJ);
		}
		OAIFEOPOHMB.WriteTo(PIDKCNDGKEF, GMAEHDGFPFF);
		if (BPONECJHLBM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt32(BPONECJHLBM);
		}
		if (HKEAMNJKPDD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteInt32(HKEAMNJKPDD);
		}
		if (FCGBNFEGDMB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteInt32(FCGBNFEGDMB);
		}
		if (PNGFCMLDDBE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteInt32(PNGFCMLDDBE);
		}
		if (GBKDANKDBPA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteInt32(GBKDANKDBPA);
		}
		if (LHLJJGGJJFI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteInt32(LHLJJGGJJFI);
		}
		ADAFJOLNKPM.WriteTo(PIDKCNDGKEF, LHKPLAJMBEI);
		if (PPAPHABJIJL != null)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteMessage(FFADPDLCOCH);
		}
		if (KKHOEKAKDPJ != null)
		{
			PIDKCNDGKEF.WriteRawTag(98);
			PIDKCNDGKEF.WriteMessage(BDHCGOJKEEE);
		}
		if (EKKGFNKMKEH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(106);
			PIDKCNDGKEF.WriteString(EKKGFNKMKEH);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (GJPJADKILHJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GJPJADKILHJ);
		}
		num += OAIFEOPOHMB.CalculateSize(GMAEHDGFPFF);
		if (BPONECJHLBM != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BPONECJHLBM);
		}
		if (HKEAMNJKPDD != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HKEAMNJKPDD);
		}
		if (FCGBNFEGDMB != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FCGBNFEGDMB);
		}
		if (PNGFCMLDDBE != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PNGFCMLDDBE);
		}
		if (GBKDANKDBPA != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GBKDANKDBPA);
		}
		if (LHLJJGGJJFI != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LHLJJGGJJFI);
		}
		num += ADAFJOLNKPM.CalculateSize(LHKPLAJMBEI);
		if (PPAPHABJIJL != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FFADPDLCOCH);
		}
		if (KKHOEKAKDPJ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BDHCGOJKEEE);
		}
		if (EKKGFNKMKEH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EKKGFNKMKEH);
		}
		return num;
	}
}
