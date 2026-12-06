using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IHPHEHGDGIB : FNJFJGIKAEC, IMessage<IHPHEHGDGIB>, IMessage, IEquatable<IHPHEHGDGIB>, IDeepCloneable<IHPHEHGDGIB>
{
	private static readonly MessageParser<IHPHEHGDGIB> MMNJJHHIGGP = new MessageParser<IHPHEHGDGIB>(() => new IHPHEHGDGIB());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int BGJINIHOLAH = 2;

	private uint LMAPOFNBLNM;

	public const int FFHJPJLBBJE = 3;

	private static readonly FieldCodec<uint> KEPCIPDDHMI = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> IAIDKPFHFCP = new RepeatedField<uint>();

	public const int CCBNAFCODNB = 4;

	private uint EAGHOAJIIFB;

	public const int ABFCMNEBFBD = 5;

	private static readonly MapField<uint, uint>.Codec NMIMLFFPBAO = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 42u);

	private readonly MapField<uint, uint> LEBEIGLGKLA = new MapField<uint, uint>();

	public const int IIKELDLOOFM = 6;

	private uint IHHBEMMENOH;

	public const int GGOECJMOCLC = 7;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int GDEKFNDHDKD = 8;

	private JHCFGJPMEPJ PFJOBBAFMBB;

	public const int OKGBILOJLJD = 9;

	private uint CEPEFONGNHI;

	[DebuggerNonUserCode]
	public static MessageParser<IHPHEHGDGIB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneMainNewReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint DHACAOLMDJO
	{
		get
		{
			return LMAPOFNBLNM;
		}
		set
		{
			LMAPOFNBLNM = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> KCJGFLMKDJP => IAIDKPFHFCP;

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
	public MapField<uint, uint> FKPPNGABKOK => LEBEIGLGKLA;

	[DebuggerNonUserCode]
	public uint IDHNKHMOEHN
	{
		get
		{
			return IHHBEMMENOH;
		}
		set
		{
			IHHBEMMENOH = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI MOLMKCBPIAH
	{
		get
		{
			return BIEBIKNGKIC;
		}
		set
		{
			BIEBIKNGKIC = value;
		}
	}

	[DebuggerNonUserCode]
	public JHCFGJPMEPJ DELKGKHCIFJ
	{
		get
		{
			return PFJOBBAFMBB;
		}
		set
		{
			PFJOBBAFMBB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HHNJNPGCLKK
	{
		get
		{
			return CEPEFONGNHI;
		}
		set
		{
			CEPEFONGNHI = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint GAAMDLMPNJA => DHACAOLMDJO;

	public RepeatedField<uint> CMKKMLNGLIA => KCJGFLMKDJP;

	public uint OLJNLKIMMFB => ACHCCCDNPPM;

	public MapField<uint, uint> KONGOGKNNGB => FKPPNGABKOK;

	public uint AKJFLNJEBCF => IDHNKHMOEHN;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public JHCFGJPMEPJ FOOJNEKHDOO => DELKGKHCIFJ;

	public uint GBIOCGHHLKC => HHNJNPGCLKK;

	[DebuggerNonUserCode]
	public IHPHEHGDGIB(IHPHEHGDGIB FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		LMAPOFNBLNM = FAGMGGJEEDO.LMAPOFNBLNM;
		IAIDKPFHFCP = FAGMGGJEEDO.IAIDKPFHFCP.Clone();
		EAGHOAJIIFB = FAGMGGJEEDO.EAGHOAJIIFB;
		LEBEIGLGKLA = FAGMGGJEEDO.LEBEIGLGKLA.Clone();
		IHHBEMMENOH = FAGMGGJEEDO.IHHBEMMENOH;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		DELKGKHCIFJ = ((FAGMGGJEEDO.PFJOBBAFMBB != null) ? FAGMGGJEEDO.DELKGKHCIFJ.Clone() : null);
		CEPEFONGNHI = FAGMGGJEEDO.CEPEFONGNHI;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IHPHEHGDGIB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.DHACAOLMDJO != 0)
		{
			DHACAOLMDJO = FAGMGGJEEDO.DHACAOLMDJO;
		}
		IAIDKPFHFCP.Add(FAGMGGJEEDO.IAIDKPFHFCP);
		if (FAGMGGJEEDO.ACHCCCDNPPM != 0)
		{
			ACHCCCDNPPM = FAGMGGJEEDO.ACHCCCDNPPM;
		}
		LEBEIGLGKLA.Add(FAGMGGJEEDO.LEBEIGLGKLA);
		if (FAGMGGJEEDO.IDHNKHMOEHN != 0)
		{
			IDHNKHMOEHN = FAGMGGJEEDO.IDHNKHMOEHN;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.PFJOBBAFMBB != null)
		{
			if (PFJOBBAFMBB == null)
			{
				PFJOBBAFMBB = new JHCFGJPMEPJ();
			}
			DELKGKHCIFJ.MergeFrom(FAGMGGJEEDO.DELKGKHCIFJ);
		}
		if (FAGMGGJEEDO.HHNJNPGCLKK != 0)
		{
			HHNJNPGCLKK = FAGMGGJEEDO.HHNJNPGCLKK;
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public bool Equals(IHPHEHGDGIB FAGMGGJEEDO)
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
		if (DHACAOLMDJO != FAGMGGJEEDO.DHACAOLMDJO)
		{
			return false;
		}
		if (!IAIDKPFHFCP.Equals(FAGMGGJEEDO.IAIDKPFHFCP))
		{
			return false;
		}
		if (ACHCCCDNPPM != FAGMGGJEEDO.ACHCCCDNPPM)
		{
			return false;
		}
		if (!FKPPNGABKOK.Equals(FAGMGGJEEDO.FKPPNGABKOK))
		{
			return false;
		}
		if (IDHNKHMOEHN != FAGMGGJEEDO.IDHNKHMOEHN)
		{
			return false;
		}
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (!object.Equals(DELKGKHCIFJ, FAGMGGJEEDO.DELKGKHCIFJ))
		{
			return false;
		}
		if (HHNJNPGCLKK != FAGMGGJEEDO.HHNJNPGCLKK)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IHPHEHGDGIB);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (DHACAOLMDJO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(DHACAOLMDJO);
		}
		IAIDKPFHFCP.WriteTo(PIDKCNDGKEF, KEPCIPDDHMI);
		if (ACHCCCDNPPM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(ACHCCCDNPPM);
		}
		LEBEIGLGKLA.WriteTo(PIDKCNDGKEF, NMIMLFFPBAO);
		if (IDHNKHMOEHN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(IDHNKHMOEHN);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (PFJOBBAFMBB != null)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteMessage(DELKGKHCIFJ);
		}
		if (HHNJNPGCLKK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(HHNJNPGCLKK);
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
		if (DHACAOLMDJO != 0)
		{
			num ^= DHACAOLMDJO.GetHashCode();
		}
		num ^= IAIDKPFHFCP.GetHashCode();
		if (ACHCCCDNPPM != 0)
		{
			num ^= ACHCCCDNPPM.GetHashCode();
		}
		num ^= FKPPNGABKOK.GetHashCode();
		if (IDHNKHMOEHN != 0)
		{
			num ^= IDHNKHMOEHN.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (PFJOBBAFMBB != null)
		{
			num ^= DELKGKHCIFJ.GetHashCode();
		}
		if (HHNJNPGCLKK != 0)
		{
			num ^= HHNJNPGCLKK.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public IHPHEHGDGIB()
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
				DHACAOLMDJO = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
			case 26u:
				IAIDKPFHFCP.AddEntriesFrom(NJLELAOLJLP, KEPCIPDDHMI);
				break;
			case 32u:
				ACHCCCDNPPM = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				LEBEIGLGKLA.AddEntriesFrom(NJLELAOLJLP, NMIMLFFPBAO);
				break;
			case 48u:
				IDHNKHMOEHN = NJLELAOLJLP.ReadUInt32();
				break;
			case 58u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 66u:
				if (PFJOBBAFMBB == null)
				{
					PFJOBBAFMBB = new JHCFGJPMEPJ();
				}
				NJLELAOLJLP.ReadMessage(PFJOBBAFMBB);
				break;
			case 72u:
				HHNJNPGCLKK = NJLELAOLJLP.ReadUInt32();
				break;
			}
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
		if (DHACAOLMDJO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DHACAOLMDJO);
		}
		num += IAIDKPFHFCP.CalculateSize(KEPCIPDDHMI);
		if (ACHCCCDNPPM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ACHCCCDNPPM);
		}
		num += LEBEIGLGKLA.CalculateSize(NMIMLFFPBAO);
		if (IDHNKHMOEHN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IDHNKHMOEHN);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (PFJOBBAFMBB != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DELKGKHCIFJ);
		}
		if (HHNJNPGCLKK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HHNJNPGCLKK);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public IHPHEHGDGIB Clone()
	{
		return new IHPHEHGDGIB(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
