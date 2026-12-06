using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JAILAIGBMAJ : FNJFJGIKAEC, IMessage<JAILAIGBMAJ>, IMessage, IEquatable<JAILAIGBMAJ>, IDeepCloneable<JAILAIGBMAJ>
{
	private static readonly MessageParser<JAILAIGBMAJ> MMNJJHHIGGP = new MessageParser<JAILAIGBMAJ>(() => new JAILAIGBMAJ());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int FDKHLMIMDFN = 2;

	private uint KNMOEHPGIFE;

	public const int DPFKKILLAOM = 3;

	private uint OLFLIANPPMM;

	public const int HEJDNPFJAJD = 4;

	private static readonly MapField<uint, uint>.Codec EKMDINMFCGK = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 34u);

	private readonly MapField<uint, uint> OMGJGEFHFGD = new MapField<uint, uint>();

	public const int FIPGLMMHLAC = 5;

	private static readonly FieldCodec<uint> NBGCKJEPGPM = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> NDHAPAFAHNK = new RepeatedField<uint>();

	public const int CFKBDLLLMPD = 6;

	private uint CGBFIONNMIB;

	[DebuggerNonUserCode]
	public static MessageParser<JAILAIGBMAJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneEthnicRankReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint GFHLCEGJDAH
	{
		get
		{
			return OLFLIANPPMM;
		}
		set
		{
			OLFLIANPPMM = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> BAAFFGEDLBK => OMGJGEFHFGD;

	[DebuggerNonUserCode]
	public RepeatedField<uint> BLJJONPFHJE => NDHAPAFAHNK;

	[DebuggerNonUserCode]
	public uint IGCHPPPHMNE
	{
		get
		{
			return CGBFIONNMIB;
		}
		set
		{
			CGBFIONNMIB = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint KCIPJFKDOHH => NIGNAOPNOIE;

	public uint EPGCFMFACNF => GFHLCEGJDAH;

	public MapField<uint, uint> EMPMEEGDDMO => BAAFFGEDLBK;

	public RepeatedField<uint> KNMCAFCENPC => BLJJONPFHJE;

	public uint CHAJIAMHKEB => IGCHPPPHMNE;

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
				NIGNAOPNOIE = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				GFHLCEGJDAH = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				OMGJGEFHFGD.AddEntriesFrom(NJLELAOLJLP, EKMDINMFCGK);
				break;
			case 40u:
			case 42u:
				NDHAPAFAHNK.AddEntriesFrom(NJLELAOLJLP, NBGCKJEPGPM);
				break;
			case 48u:
				IGCHPPPHMNE = NJLELAOLJLP.ReadUInt32();
				break;
			}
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
		if (NIGNAOPNOIE != 0)
		{
			num ^= NIGNAOPNOIE.GetHashCode();
		}
		if (GFHLCEGJDAH != 0)
		{
			num ^= GFHLCEGJDAH.GetHashCode();
		}
		num ^= BAAFFGEDLBK.GetHashCode();
		num ^= NDHAPAFAHNK.GetHashCode();
		if (IGCHPPPHMNE != 0)
		{
			num ^= IGCHPPPHMNE.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(JAILAIGBMAJ FAGMGGJEEDO)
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
		if (NIGNAOPNOIE != FAGMGGJEEDO.NIGNAOPNOIE)
		{
			return false;
		}
		if (GFHLCEGJDAH != FAGMGGJEEDO.GFHLCEGJDAH)
		{
			return false;
		}
		if (!BAAFFGEDLBK.Equals(FAGMGGJEEDO.BAAFFGEDLBK))
		{
			return false;
		}
		if (!NDHAPAFAHNK.Equals(FAGMGGJEEDO.NDHAPAFAHNK))
		{
			return false;
		}
		if (IGCHPPPHMNE != FAGMGGJEEDO.IGCHPPPHMNE)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public JAILAIGBMAJ()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JAILAIGBMAJ);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (NIGNAOPNOIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NIGNAOPNOIE);
		}
		if (GFHLCEGJDAH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GFHLCEGJDAH);
		}
		num += OMGJGEFHFGD.CalculateSize(EKMDINMFCGK);
		num += NDHAPAFAHNK.CalculateSize(NBGCKJEPGPM);
		if (IGCHPPPHMNE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IGCHPPPHMNE);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public JAILAIGBMAJ Clone()
	{
		return new JAILAIGBMAJ(this);
	}

	[DebuggerNonUserCode]
	public JAILAIGBMAJ(JAILAIGBMAJ FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		KNMOEHPGIFE = FAGMGGJEEDO.KNMOEHPGIFE;
		OLFLIANPPMM = FAGMGGJEEDO.OLFLIANPPMM;
		OMGJGEFHFGD = FAGMGGJEEDO.OMGJGEFHFGD.Clone();
		NDHAPAFAHNK = FAGMGGJEEDO.NDHAPAFAHNK.Clone();
		CGBFIONNMIB = FAGMGGJEEDO.CGBFIONNMIB;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JAILAIGBMAJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.NIGNAOPNOIE != 0)
			{
				NIGNAOPNOIE = FAGMGGJEEDO.NIGNAOPNOIE;
			}
			if (FAGMGGJEEDO.GFHLCEGJDAH != 0)
			{
				GFHLCEGJDAH = FAGMGGJEEDO.GFHLCEGJDAH;
			}
			OMGJGEFHFGD.Add(FAGMGGJEEDO.OMGJGEFHFGD);
			NDHAPAFAHNK.Add(FAGMGGJEEDO.NDHAPAFAHNK);
			if (FAGMGGJEEDO.IGCHPPPHMNE != 0)
			{
				IGCHPPPHMNE = FAGMGGJEEDO.IGCHPPPHMNE;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (NIGNAOPNOIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NIGNAOPNOIE);
		}
		if (GFHLCEGJDAH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(GFHLCEGJDAH);
		}
		OMGJGEFHFGD.WriteTo(PIDKCNDGKEF, EKMDINMFCGK);
		NDHAPAFAHNK.WriteTo(PIDKCNDGKEF, NBGCKJEPGPM);
		if (IGCHPPPHMNE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(IGCHPPPHMNE);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
