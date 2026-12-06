using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class AICIAJGHLKO : FNJFJGIKAEC, IMessage<AICIAJGHLKO>, IMessage, IEquatable<AICIAJGHLKO>, IDeepCloneable<AICIAJGHLKO>
{
	private static readonly MessageParser<AICIAJGHLKO> MMNJJHHIGGP = new MessageParser<AICIAJGHLKO>(() => new AICIAJGHLKO());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int ENKEAJJFBOI = 3;

	private JPKBLHJDOAI LMEHGECIPPP;

	public const int MBKDANLEPDK = 4;

	private uint GCMIOPOCHGH;

	public const int JGBKCDDACBN = 5;

	private static readonly FieldCodec<uint> MNOKOLELKJI = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> IABHDFGEIKK = new RepeatedField<uint>();

	public const int DKGGGKGOLPG = 6;

	private JPKBLHJDOAI HMFJOBCOOIC;

	public const int MAONMALAEJK = 7;

	private uint BMBGDIADPBO;

	public const int HGDPAEDOMCG = 8;

	private static readonly MapField<uint, uint>.Codec GCENLMMAANC = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 66u);

	private readonly MapField<uint, uint> NPLJLMHKGDE = new MapField<uint, uint>();

	public const int LEJNHLLHEHO = 9;

	private static readonly MapField<uint, uint>.Codec HIHPHLMNDMC = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 74u);

	private readonly MapField<uint, uint> FGOHIAMDCGG = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	public static MessageParser<AICIAJGHLKO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneWishReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI LFGKLDPELDJ
	{
		get
		{
			return LMEHGECIPPP;
		}
		set
		{
			LMEHGECIPPP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NLCEOGLCJCH
	{
		get
		{
			return GCMIOPOCHGH;
		}
		set
		{
			GCMIOPOCHGH = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> OJCCLPHJJGB => IABHDFGEIKK;

	[DebuggerNonUserCode]
	public JPKBLHJDOAI NDIEJGGFPHD
	{
		get
		{
			return HMFJOBCOOIC;
		}
		set
		{
			HMFJOBCOOIC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KJBFFGBKBEC
	{
		get
		{
			return BMBGDIADPBO;
		}
		set
		{
			BMBGDIADPBO = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> OIHOGHDOJED => NPLJLMHKGDE;

	[DebuggerNonUserCode]
	public MapField<uint, uint> JDKLEILLINF => FGOHIAMDCGG;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public JPKBLHJDOAI BFMLOLHOLPC => LFGKLDPELDJ;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public RepeatedField<uint> ICMBLMOGINJ => OJCCLPHJJGB;

	public JPKBLHJDOAI EFDCDHKGHAO => NDIEJGGFPHD;

	public uint CBFFFELGHFN => KJBFFGBKBEC;

	public MapField<uint, uint> HKBKMKOIBMD => OIHOGHDOJED;

	public MapField<uint, uint> GBPOCPDINCA => JDKLEILLINF;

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
			case 18u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 26u:
				if (LMEHGECIPPP == null)
				{
					LMEHGECIPPP = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(LMEHGECIPPP);
				break;
			case 32u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
			case 42u:
				IABHDFGEIKK.AddEntriesFrom(NJLELAOLJLP, MNOKOLELKJI);
				break;
			case 50u:
				if (HMFJOBCOOIC == null)
				{
					HMFJOBCOOIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(HMFJOBCOOIC);
				break;
			case 56u:
				KJBFFGBKBEC = NJLELAOLJLP.ReadUInt32();
				break;
			case 66u:
				NPLJLMHKGDE.AddEntriesFrom(NJLELAOLJLP, GCENLMMAANC);
				break;
			case 74u:
				FGOHIAMDCGG.AddEntriesFrom(NJLELAOLJLP, HIHPHLMNDMC);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public AICIAJGHLKO()
	{
	}

	[DebuggerNonUserCode]
	public AICIAJGHLKO(AICIAJGHLKO FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		LFGKLDPELDJ = ((FAGMGGJEEDO.LMEHGECIPPP != null) ? FAGMGGJEEDO.LFGKLDPELDJ.Clone() : null);
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		IABHDFGEIKK = FAGMGGJEEDO.IABHDFGEIKK.Clone();
		NDIEJGGFPHD = ((FAGMGGJEEDO.HMFJOBCOOIC != null) ? FAGMGGJEEDO.NDIEJGGFPHD.Clone() : null);
		BMBGDIADPBO = FAGMGGJEEDO.BMBGDIADPBO;
		NPLJLMHKGDE = FAGMGGJEEDO.NPLJLMHKGDE.Clone();
		FGOHIAMDCGG = FAGMGGJEEDO.FGOHIAMDCGG.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(AICIAJGHLKO FAGMGGJEEDO)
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
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (!object.Equals(LFGKLDPELDJ, FAGMGGJEEDO.LFGKLDPELDJ))
		{
			return false;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (!IABHDFGEIKK.Equals(FAGMGGJEEDO.IABHDFGEIKK))
		{
			return false;
		}
		if (!object.Equals(NDIEJGGFPHD, FAGMGGJEEDO.NDIEJGGFPHD))
		{
			return false;
		}
		if (KJBFFGBKBEC != FAGMGGJEEDO.KJBFFGBKBEC)
		{
			return false;
		}
		if (!OIHOGHDOJED.Equals(FAGMGGJEEDO.OIHOGHDOJED))
		{
			return false;
		}
		if (!JDKLEILLINF.Equals(FAGMGGJEEDO.JDKLEILLINF))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AICIAJGHLKO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.LMEHGECIPPP != null)
		{
			if (LMEHGECIPPP == null)
			{
				LMEHGECIPPP = new JPKBLHJDOAI();
			}
			LFGKLDPELDJ.MergeFrom(FAGMGGJEEDO.LFGKLDPELDJ);
		}
		if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
		{
			NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
		}
		IABHDFGEIKK.Add(FAGMGGJEEDO.IABHDFGEIKK);
		if (FAGMGGJEEDO.HMFJOBCOOIC != null)
		{
			if (HMFJOBCOOIC == null)
			{
				HMFJOBCOOIC = new JPKBLHJDOAI();
			}
			NDIEJGGFPHD.MergeFrom(FAGMGGJEEDO.NDIEJGGFPHD);
		}
		if (FAGMGGJEEDO.KJBFFGBKBEC != 0)
		{
			KJBFFGBKBEC = FAGMGGJEEDO.KJBFFGBKBEC;
		}
		NPLJLMHKGDE.Add(FAGMGGJEEDO.NPLJLMHKGDE);
		FGOHIAMDCGG.Add(FAGMGGJEEDO.FGOHIAMDCGG);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (LMEHGECIPPP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LFGKLDPELDJ);
		}
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		num += IABHDFGEIKK.CalculateSize(MNOKOLELKJI);
		if (HMFJOBCOOIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NDIEJGGFPHD);
		}
		if (KJBFFGBKBEC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KJBFFGBKBEC);
		}
		num += NPLJLMHKGDE.CalculateSize(GCENLMMAANC);
		return num + FGOHIAMDCGG.CalculateSize(HIHPHLMNDMC);
	}

	[DebuggerNonUserCode]
	public AICIAJGHLKO Clone()
	{
		return new AICIAJGHLKO(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AICIAJGHLKO);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (LMEHGECIPPP != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(LFGKLDPELDJ);
		}
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		IABHDFGEIKK.WriteTo(PIDKCNDGKEF, MNOKOLELKJI);
		if (HMFJOBCOOIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(NDIEJGGFPHD);
		}
		if (KJBFFGBKBEC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(KJBFFGBKBEC);
		}
		NPLJLMHKGDE.WriteTo(PIDKCNDGKEF, GCENLMMAANC);
		FGOHIAMDCGG.WriteTo(PIDKCNDGKEF, HIHPHLMNDMC);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (LMEHGECIPPP != null)
		{
			num ^= LFGKLDPELDJ.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		num ^= IABHDFGEIKK.GetHashCode();
		if (HMFJOBCOOIC != null)
		{
			num ^= NDIEJGGFPHD.GetHashCode();
		}
		if (KJBFFGBKBEC != 0)
		{
			num ^= KJBFFGBKBEC.GetHashCode();
		}
		num ^= OIHOGHDOJED.GetHashCode();
		return num ^ JDKLEILLINF.GetHashCode();
	}
}
