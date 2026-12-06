using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ODOGLAAOEFG : FNJFJGIKAEC, IMessage<ODOGLAAOEFG>, IMessage, IEquatable<ODOGLAAOEFG>, IDeepCloneable<ODOGLAAOEFG>
{
	private static readonly MessageParser<ODOGLAAOEFG> MMNJJHHIGGP = new MessageParser<ODOGLAAOEFG>(() => new ODOGLAAOEFG());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int LGGHMEGCALN = 2;

	private uint MJLALMLBKDN;

	public const int DPFHIFBOMON = 3;

	private uint MPDGFGNCCCF;

	public const int JFCLHAGKOHO = 4;

	private static readonly FieldCodec<uint> HNFNELNADJE = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> FAENGHCGCLN = new RepeatedField<uint>();

	public const int MDCFIHIILLO = 5;

	private static readonly FieldCodec<uint> EHBNNCHMMIE = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> LJKNFLPAMMN = new RepeatedField<uint>();

	public const int MDLGBJKNMMK = 6;

	private string COJCBFKACCD = "";

	public const int CEKPILKHDJK = 7;

	private static readonly MapField<uint, uint>.Codec MEFGPNJFNFD = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 58u);

	private readonly MapField<uint, uint> FLCJEPPDDHC = new MapField<uint, uint>();

	public const int AAFLMJLEHCK = 8;

	private uint OPNNHCGJNBJ;

	public const int OHNDKJLAFDJ = 9;

	private static readonly FieldCodec<uint> NPHPPHIIALG = FieldCodec.ForUInt32(74u);

	private readonly RepeatedField<uint> CMKBFAMGDBM = new RepeatedField<uint>();

	public const int FJJECEILAEO = 10;

	private uint OBJAPJKMNMB;

	public const int CBBEEBHBBCH = 11;

	private static readonly FieldCodec<int> JGACKFJEOKN = FieldCodec.ForInt32(90u);

	private readonly RepeatedField<int> NDGGOEOLFLB = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<ODOGLAAOEFG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildwarMapReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint OBABGIKACIM
	{
		get
		{
			return MJLALMLBKDN;
		}
		set
		{
			MJLALMLBKDN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NDOJOCLFNJM
	{
		get
		{
			return MPDGFGNCCCF;
		}
		set
		{
			MPDGFGNCCCF = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BFKJCKPIBHO => FAENGHCGCLN;

	[DebuggerNonUserCode]
	public RepeatedField<uint> CGLOBFDDGLJ => LJKNFLPAMMN;

	[DebuggerNonUserCode]
	public string AFCKCGOPEPP
	{
		get
		{
			return COJCBFKACCD;
		}
		set
		{
			COJCBFKACCD = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> MEBLGLFHFNB => FLCJEPPDDHC;

	[DebuggerNonUserCode]
	public uint DPDJOFEMJFE
	{
		get
		{
			return OPNNHCGJNBJ;
		}
		set
		{
			OPNNHCGJNBJ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> ILDMKHGEDIP => CMKBFAMGDBM;

	[DebuggerNonUserCode]
	public uint HGEOJOPJINH
	{
		get
		{
			return OBJAPJKMNMB;
		}
		set
		{
			OBJAPJKMNMB = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> BPLFCAODOLH => NDGGOEOLFLB;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint DPDJMCJOHHP => OBABGIKACIM;

	public uint ALHBKKJKIEO => NDOJOCLFNJM;

	public RepeatedField<uint> MGIPHCKGNJM => BFKJCKPIBHO;

	public RepeatedField<uint> HDJGHIGNODI => CGLOBFDDGLJ;

	public string AFIBIPACKNA => AFCKCGOPEPP;

	public MapField<uint, uint> JAPFEPLEMLG => MEBLGLFHFNB;

	public uint MEEEPLDGHBJ => DPDJOFEMJFE;

	public RepeatedField<uint> AMMBHBAMEGN => ILDMKHGEDIP;

	public uint AMPJNCOHCBG => HGEOJOPJINH;

	public RepeatedField<int> MFPAHBIJNHJ => BPLFCAODOLH;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (OBABGIKACIM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OBABGIKACIM);
		}
		if (NDOJOCLFNJM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NDOJOCLFNJM);
		}
		num += FAENGHCGCLN.CalculateSize(HNFNELNADJE);
		num += LJKNFLPAMMN.CalculateSize(EHBNNCHMMIE);
		if (AFCKCGOPEPP.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AFCKCGOPEPP);
		}
		num += FLCJEPPDDHC.CalculateSize(MEFGPNJFNFD);
		if (DPDJOFEMJFE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DPDJOFEMJFE);
		}
		num += CMKBFAMGDBM.CalculateSize(NPHPPHIIALG);
		if (HGEOJOPJINH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HGEOJOPJINH);
		}
		return num + NDGGOEOLFLB.CalculateSize(JGACKFJEOKN);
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
				OBABGIKACIM = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				NDOJOCLFNJM = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
			case 34u:
				FAENGHCGCLN.AddEntriesFrom(NJLELAOLJLP, HNFNELNADJE);
				break;
			case 40u:
			case 42u:
				LJKNFLPAMMN.AddEntriesFrom(NJLELAOLJLP, EHBNNCHMMIE);
				break;
			case 50u:
				AFCKCGOPEPP = NJLELAOLJLP.ReadString();
				break;
			case 58u:
				FLCJEPPDDHC.AddEntriesFrom(NJLELAOLJLP, MEFGPNJFNFD);
				break;
			case 64u:
				DPDJOFEMJFE = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
			case 74u:
				CMKBFAMGDBM.AddEntriesFrom(NJLELAOLJLP, NPHPPHIIALG);
				break;
			case 80u:
				HGEOJOPJINH = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
			case 90u:
				NDGGOEOLFLB.AddEntriesFrom(NJLELAOLJLP, JGACKFJEOKN);
				break;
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
		if (OBABGIKACIM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(OBABGIKACIM);
		}
		if (NDOJOCLFNJM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(NDOJOCLFNJM);
		}
		FAENGHCGCLN.WriteTo(PIDKCNDGKEF, HNFNELNADJE);
		LJKNFLPAMMN.WriteTo(PIDKCNDGKEF, EHBNNCHMMIE);
		if (AFCKCGOPEPP.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(AFCKCGOPEPP);
		}
		FLCJEPPDDHC.WriteTo(PIDKCNDGKEF, MEFGPNJFNFD);
		if (DPDJOFEMJFE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(DPDJOFEMJFE);
		}
		CMKBFAMGDBM.WriteTo(PIDKCNDGKEF, NPHPPHIIALG);
		if (HGEOJOPJINH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(HGEOJOPJINH);
		}
		NDGGOEOLFLB.WriteTo(PIDKCNDGKEF, JGACKFJEOKN);
	}

	[DebuggerNonUserCode]
	public ODOGLAAOEFG()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ODOGLAAOEFG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.OBABGIKACIM != 0)
			{
				OBABGIKACIM = FAGMGGJEEDO.OBABGIKACIM;
			}
			if (FAGMGGJEEDO.NDOJOCLFNJM != 0)
			{
				NDOJOCLFNJM = FAGMGGJEEDO.NDOJOCLFNJM;
			}
			FAENGHCGCLN.Add(FAGMGGJEEDO.FAENGHCGCLN);
			LJKNFLPAMMN.Add(FAGMGGJEEDO.LJKNFLPAMMN);
			if (FAGMGGJEEDO.AFCKCGOPEPP.Length != 0)
			{
				AFCKCGOPEPP = FAGMGGJEEDO.AFCKCGOPEPP;
			}
			FLCJEPPDDHC.Add(FAGMGGJEEDO.FLCJEPPDDHC);
			if (FAGMGGJEEDO.DPDJOFEMJFE != 0)
			{
				DPDJOFEMJFE = FAGMGGJEEDO.DPDJOFEMJFE;
			}
			CMKBFAMGDBM.Add(FAGMGGJEEDO.CMKBFAMGDBM);
			if (FAGMGGJEEDO.HGEOJOPJINH != 0)
			{
				HGEOJOPJINH = FAGMGGJEEDO.HGEOJOPJINH;
			}
			NDGGOEOLFLB.Add(FAGMGGJEEDO.NDGGOEOLFLB);
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	public uint JNAHLJEKCJK()
	{
		uint result = 0u;
		string[] array = AFIBIPACKNA.Split(':');
		if (array.Length != 0)
		{
			uint.TryParse(array[0], out result);
		}
		return result;
	}

	public (uint, uint) BFKONDJMJNL()
	{
		uint result = 0u;
		uint result2 = 0u;
		string[] array = AFIBIPACKNA.Split(':');
		if (array.Length != 0)
		{
			uint.TryParse(array[0], out result);
		}
		if (array.Length > 1)
		{
			uint.TryParse(array[1], out result2);
		}
		return (result, result2);
	}

	[DebuggerNonUserCode]
	public bool Equals(ODOGLAAOEFG FAGMGGJEEDO)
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
		if (OBABGIKACIM != FAGMGGJEEDO.OBABGIKACIM)
		{
			return false;
		}
		if (NDOJOCLFNJM != FAGMGGJEEDO.NDOJOCLFNJM)
		{
			return false;
		}
		if (!FAENGHCGCLN.Equals(FAGMGGJEEDO.FAENGHCGCLN))
		{
			return false;
		}
		if (!LJKNFLPAMMN.Equals(FAGMGGJEEDO.LJKNFLPAMMN))
		{
			return false;
		}
		if (AFCKCGOPEPP != FAGMGGJEEDO.AFCKCGOPEPP)
		{
			return false;
		}
		if (!MEBLGLFHFNB.Equals(FAGMGGJEEDO.MEBLGLFHFNB))
		{
			return false;
		}
		if (DPDJOFEMJFE != FAGMGGJEEDO.DPDJOFEMJFE)
		{
			return false;
		}
		if (!CMKBFAMGDBM.Equals(FAGMGGJEEDO.CMKBFAMGDBM))
		{
			return false;
		}
		if (HGEOJOPJINH != FAGMGGJEEDO.HGEOJOPJINH)
		{
			return false;
		}
		if (!NDGGOEOLFLB.Equals(FAGMGGJEEDO.NDGGOEOLFLB))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ODOGLAAOEFG);
	}

	[DebuggerNonUserCode]
	public ODOGLAAOEFG Clone()
	{
		return new ODOGLAAOEFG(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public ODOGLAAOEFG(ODOGLAAOEFG FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MJLALMLBKDN = FAGMGGJEEDO.MJLALMLBKDN;
		MPDGFGNCCCF = FAGMGGJEEDO.MPDGFGNCCCF;
		FAENGHCGCLN = FAGMGGJEEDO.FAENGHCGCLN.Clone();
		LJKNFLPAMMN = FAGMGGJEEDO.LJKNFLPAMMN.Clone();
		COJCBFKACCD = FAGMGGJEEDO.COJCBFKACCD;
		FLCJEPPDDHC = FAGMGGJEEDO.FLCJEPPDDHC.Clone();
		OPNNHCGJNBJ = FAGMGGJEEDO.OPNNHCGJNBJ;
		CMKBFAMGDBM = FAGMGGJEEDO.CMKBFAMGDBM.Clone();
		OBJAPJKMNMB = FAGMGGJEEDO.OBJAPJKMNMB;
		NDGGOEOLFLB = FAGMGGJEEDO.NDGGOEOLFLB.Clone();
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (OBABGIKACIM != 0)
		{
			num ^= OBABGIKACIM.GetHashCode();
		}
		if (NDOJOCLFNJM != 0)
		{
			num ^= NDOJOCLFNJM.GetHashCode();
		}
		num ^= FAENGHCGCLN.GetHashCode();
		num ^= LJKNFLPAMMN.GetHashCode();
		if (AFCKCGOPEPP.Length != 0)
		{
			num ^= AFCKCGOPEPP.GetHashCode();
		}
		num ^= MEBLGLFHFNB.GetHashCode();
		if (DPDJOFEMJFE != 0)
		{
			num ^= DPDJOFEMJFE.GetHashCode();
		}
		num ^= CMKBFAMGDBM.GetHashCode();
		if (HGEOJOPJINH != 0)
		{
			num ^= HGEOJOPJINH.GetHashCode();
		}
		return num ^ NDGGOEOLFLB.GetHashCode();
	}
}
