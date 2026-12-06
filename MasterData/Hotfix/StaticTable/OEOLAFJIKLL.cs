using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OEOLAFJIKLL : FNJFJGIKAEC, IMessage<OEOLAFJIKLL>, IMessage, IEquatable<OEOLAFJIKLL>, IDeepCloneable<OEOLAFJIKLL>
{
	private static readonly MessageParser<OEOLAFJIKLL> MMNJJHHIGGP = new MessageParser<OEOLAFJIKLL>(() => new OEOLAFJIKLL());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int OFJJDDOEBAP = 2;

	private uint HJPHIGGLCOB;

	public const int GGOECJMOCLC = 3;

	private string BIEBIKNGKIC = "";

	public const int AFIPHKHNJBE = 4;

	private string JGDDGLHPLED = "";

	public const int NKJJKMIDCIH = 5;

	private string LCNFBFOCBIE = "";

	public const int NCINFPFKICI = 6;

	private static readonly FieldCodec<double> IPCOLLPEHEB = FieldCodec.ForDouble(50u);

	private readonly RepeatedField<double> JIOBJNKOKNA = new RepeatedField<double>();

	public const int BGKOLIOFAJK = 7;

	private static readonly FieldCodec<double> MFKDFKPNECJ = FieldCodec.ForDouble(58u);

	private readonly RepeatedField<double> LFNJFGIMFHM = new RepeatedField<double>();

	public const int LKJBOHBJDDL = 8;

	private static readonly FieldCodec<uint> KPIPBIJNLNA = FieldCodec.ForUInt32(66u);

	private readonly RepeatedField<uint> KPCIJCJDFAF = new RepeatedField<uint>();

	public const int MLCGFAJFNIB = 9;

	private static readonly FieldCodec<uint> LGLMMDHMOCA = FieldCodec.ForUInt32(74u);

	private readonly RepeatedField<uint> BLKPFODIJDC = new RepeatedField<uint>();

	public const int KCPKKFPMFJL = 10;

	private uint LJCCHEBFLLM;

	public const int NONFAGHJLDF = 11;

	private uint HCANEECPFOH;

	public const int LGHKONJDBJI = 12;

	private uint CHAMIIKJOOM;

	public const int DJKLOCFOHEN = 13;

	private static readonly FieldCodec<uint> LMJDAAMJGCC = FieldCodec.ForUInt32(106u);

	private readonly RepeatedField<uint> KBOKDBGNEOB = new RepeatedField<uint>();

	public const int IIEEKDDHHAB = 14;

	private static readonly FieldCodec<uint> KIDPBKHHNEP = FieldCodec.ForUInt32(114u);

	private readonly RepeatedField<uint> ALJKPILKHHJ = new RepeatedField<uint>();

	public const int MFGMELJNJIA = 15;

	private static readonly FieldCodec<uint> GLHFJILFOKF = FieldCodec.ForUInt32(122u);

	private readonly RepeatedField<uint> FPAAHCKBBBI = new RepeatedField<uint>();

	public const int PFEOLANIEIO = 16;

	private static readonly FieldCodec<uint> DFCLDLOKEMK = FieldCodec.ForUInt32(130u);

	private readonly RepeatedField<uint> OLIPKAMPHLN = new RepeatedField<uint>();

	public const int GGDFNEOEFDD = 17;

	private uint IGDGMDHAOKE;

	public const int KODPJJEPFAD = 18;

	private uint HKCOBFLGPMC;

	[DebuggerNonUserCode]
	public static MessageParser<OEOLAFJIKLL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DormMainstateReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint BANDPFPIJAN
	{
		get
		{
			return HJPHIGGLCOB;
		}
		set
		{
			HJPHIGGLCOB = value;
		}
	}

	[DebuggerNonUserCode]
	public string MOLMKCBPIAH
	{
		get
		{
			return BIEBIKNGKIC;
		}
		set
		{
			BIEBIKNGKIC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string FEMGDONPGOF
	{
		get
		{
			return JGDDGLHPLED;
		}
		set
		{
			JGDDGLHPLED = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string BOGOFIIEEFL
	{
		get
		{
			return LCNFBFOCBIE;
		}
		set
		{
			LCNFBFOCBIE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<double> BMPKMJAHGJB => JIOBJNKOKNA;

	[DebuggerNonUserCode]
	public RepeatedField<double> MBBACMGANGM => LFNJFGIMFHM;

	[DebuggerNonUserCode]
	public RepeatedField<uint> MGABEAPAFGK => KPCIJCJDFAF;

	[DebuggerNonUserCode]
	public RepeatedField<uint> FIFMOIOMPAH => BLKPFODIJDC;

	[DebuggerNonUserCode]
	public uint HAHLOENHEBP
	{
		get
		{
			return LJCCHEBFLLM;
		}
		set
		{
			LJCCHEBFLLM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KKFLAKIHCOI
	{
		get
		{
			return HCANEECPFOH;
		}
		set
		{
			HCANEECPFOH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NKFHFODFBEO
	{
		get
		{
			return CHAMIIKJOOM;
		}
		set
		{
			CHAMIIKJOOM = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> AGMECELLAMC => KBOKDBGNEOB;

	[DebuggerNonUserCode]
	public RepeatedField<uint> OAEJIPFLDNH => ALJKPILKHHJ;

	[DebuggerNonUserCode]
	public RepeatedField<uint> KFCKMCPBCKH => FPAAHCKBBBI;

	[DebuggerNonUserCode]
	public RepeatedField<uint> ACKKEJFBADC => OLIPKAMPHLN;

	[DebuggerNonUserCode]
	public uint CLEIGDMNNAF
	{
		get
		{
			return IGDGMDHAOKE;
		}
		set
		{
			IGDGMDHAOKE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IGANCIMPHNK
	{
		get
		{
			return HKCOBFLGPMC;
		}
		set
		{
			HKCOBFLGPMC = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint HDBIFGGEIDB => BANDPFPIJAN;

	public string LOFOELMBDBM => MOLMKCBPIAH;

	public string NILAEBDCFIH => FEMGDONPGOF;

	public string EDNFJAMAKLC => BOGOFIIEEFL;

	public RepeatedField<double> OPADFCOKLIM => BMPKMJAHGJB;

	public RepeatedField<double> LLKOLAIIBDB => MBBACMGANGM;

	public RepeatedField<uint> JMMBENJGPIG => MGABEAPAFGK;

	public RepeatedField<uint> NIKOKHEJKPD => FIFMOIOMPAH;

	public uint PLOGCIKLLKL => HAHLOENHEBP;

	public uint OIJFNHBDBHH => KKFLAKIHCOI;

	public uint LPPEHCCKDJN => NKFHFODFBEO;

	public RepeatedField<uint> GAOPENHECKG => AGMECELLAMC;

	public RepeatedField<uint> EKBNNNFBKLC => OAEJIPFLDNH;

	public RepeatedField<uint> JBKICBOLGGA => KFCKMCPBCKH;

	public RepeatedField<uint> JFNDJMMLDHM => ACKKEJFBADC;

	public uint CGEFOBDPMJJ => CLEIGDMNNAF;

	public uint FHPEIBHNCNJ => IGANCIMPHNK;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OEOLAFJIKLL);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (BANDPFPIJAN != 0)
		{
			num ^= BANDPFPIJAN.GetHashCode();
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (FEMGDONPGOF.Length != 0)
		{
			num ^= FEMGDONPGOF.GetHashCode();
		}
		if (BOGOFIIEEFL.Length != 0)
		{
			num ^= BOGOFIIEEFL.GetHashCode();
		}
		num ^= JIOBJNKOKNA.GetHashCode();
		num ^= LFNJFGIMFHM.GetHashCode();
		num ^= KPCIJCJDFAF.GetHashCode();
		num ^= BLKPFODIJDC.GetHashCode();
		if (HAHLOENHEBP != 0)
		{
			num ^= HAHLOENHEBP.GetHashCode();
		}
		if (KKFLAKIHCOI != 0)
		{
			num ^= KKFLAKIHCOI.GetHashCode();
		}
		if (NKFHFODFBEO != 0)
		{
			num ^= NKFHFODFBEO.GetHashCode();
		}
		num ^= KBOKDBGNEOB.GetHashCode();
		num ^= ALJKPILKHHJ.GetHashCode();
		num ^= FPAAHCKBBBI.GetHashCode();
		num ^= OLIPKAMPHLN.GetHashCode();
		if (CLEIGDMNNAF != 0)
		{
			num ^= CLEIGDMNNAF.GetHashCode();
		}
		if (IGANCIMPHNK != 0)
		{
			num ^= IGANCIMPHNK.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(OEOLAFJIKLL FAGMGGJEEDO)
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
		if (BANDPFPIJAN != FAGMGGJEEDO.BANDPFPIJAN)
		{
			return false;
		}
		if (MOLMKCBPIAH != FAGMGGJEEDO.MOLMKCBPIAH)
		{
			return false;
		}
		if (FEMGDONPGOF != FAGMGGJEEDO.FEMGDONPGOF)
		{
			return false;
		}
		if (BOGOFIIEEFL != FAGMGGJEEDO.BOGOFIIEEFL)
		{
			return false;
		}
		if (!JIOBJNKOKNA.Equals(FAGMGGJEEDO.JIOBJNKOKNA))
		{
			return false;
		}
		if (!LFNJFGIMFHM.Equals(FAGMGGJEEDO.LFNJFGIMFHM))
		{
			return false;
		}
		if (!KPCIJCJDFAF.Equals(FAGMGGJEEDO.KPCIJCJDFAF))
		{
			return false;
		}
		if (!BLKPFODIJDC.Equals(FAGMGGJEEDO.BLKPFODIJDC))
		{
			return false;
		}
		if (HAHLOENHEBP != FAGMGGJEEDO.HAHLOENHEBP)
		{
			return false;
		}
		if (KKFLAKIHCOI != FAGMGGJEEDO.KKFLAKIHCOI)
		{
			return false;
		}
		if (NKFHFODFBEO != FAGMGGJEEDO.NKFHFODFBEO)
		{
			return false;
		}
		if (!KBOKDBGNEOB.Equals(FAGMGGJEEDO.KBOKDBGNEOB))
		{
			return false;
		}
		if (!ALJKPILKHHJ.Equals(FAGMGGJEEDO.ALJKPILKHHJ))
		{
			return false;
		}
		if (!FPAAHCKBBBI.Equals(FAGMGGJEEDO.FPAAHCKBBBI))
		{
			return false;
		}
		if (!OLIPKAMPHLN.Equals(FAGMGGJEEDO.OLIPKAMPHLN))
		{
			return false;
		}
		if (CLEIGDMNNAF != FAGMGGJEEDO.CLEIGDMNNAF)
		{
			return false;
		}
		if (IGANCIMPHNK != FAGMGGJEEDO.IGANCIMPHNK)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public OEOLAFJIKLL Clone()
	{
		return new OEOLAFJIKLL(this);
	}

	[DebuggerNonUserCode]
	public OEOLAFJIKLL()
	{
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OEOLAFJIKLL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.BANDPFPIJAN != 0)
			{
				BANDPFPIJAN = FAGMGGJEEDO.BANDPFPIJAN;
			}
			if (FAGMGGJEEDO.MOLMKCBPIAH.Length != 0)
			{
				MOLMKCBPIAH = FAGMGGJEEDO.MOLMKCBPIAH;
			}
			if (FAGMGGJEEDO.FEMGDONPGOF.Length != 0)
			{
				FEMGDONPGOF = FAGMGGJEEDO.FEMGDONPGOF;
			}
			if (FAGMGGJEEDO.BOGOFIIEEFL.Length != 0)
			{
				BOGOFIIEEFL = FAGMGGJEEDO.BOGOFIIEEFL;
			}
			JIOBJNKOKNA.Add(FAGMGGJEEDO.JIOBJNKOKNA);
			LFNJFGIMFHM.Add(FAGMGGJEEDO.LFNJFGIMFHM);
			KPCIJCJDFAF.Add(FAGMGGJEEDO.KPCIJCJDFAF);
			BLKPFODIJDC.Add(FAGMGGJEEDO.BLKPFODIJDC);
			if (FAGMGGJEEDO.HAHLOENHEBP != 0)
			{
				HAHLOENHEBP = FAGMGGJEEDO.HAHLOENHEBP;
			}
			if (FAGMGGJEEDO.KKFLAKIHCOI != 0)
			{
				KKFLAKIHCOI = FAGMGGJEEDO.KKFLAKIHCOI;
			}
			if (FAGMGGJEEDO.NKFHFODFBEO != 0)
			{
				NKFHFODFBEO = FAGMGGJEEDO.NKFHFODFBEO;
			}
			KBOKDBGNEOB.Add(FAGMGGJEEDO.KBOKDBGNEOB);
			ALJKPILKHHJ.Add(FAGMGGJEEDO.ALJKPILKHHJ);
			FPAAHCKBBBI.Add(FAGMGGJEEDO.FPAAHCKBBBI);
			OLIPKAMPHLN.Add(FAGMGGJEEDO.OLIPKAMPHLN);
			if (FAGMGGJEEDO.CLEIGDMNNAF != 0)
			{
				CLEIGDMNNAF = FAGMGGJEEDO.CLEIGDMNNAF;
			}
			if (FAGMGGJEEDO.IGANCIMPHNK != 0)
			{
				IGANCIMPHNK = FAGMGGJEEDO.IGANCIMPHNK;
			}
		}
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
				BANDPFPIJAN = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				MOLMKCBPIAH = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				FEMGDONPGOF = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				BOGOFIIEEFL = NJLELAOLJLP.ReadString();
				break;
			case 49u:
			case 50u:
				JIOBJNKOKNA.AddEntriesFrom(NJLELAOLJLP, IPCOLLPEHEB);
				break;
			case 57u:
			case 58u:
				LFNJFGIMFHM.AddEntriesFrom(NJLELAOLJLP, MFKDFKPNECJ);
				break;
			case 64u:
			case 66u:
				KPCIJCJDFAF.AddEntriesFrom(NJLELAOLJLP, KPIPBIJNLNA);
				break;
			case 72u:
			case 74u:
				BLKPFODIJDC.AddEntriesFrom(NJLELAOLJLP, LGLMMDHMOCA);
				break;
			case 80u:
				HAHLOENHEBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
				KKFLAKIHCOI = NJLELAOLJLP.ReadUInt32();
				break;
			case 96u:
				NKFHFODFBEO = NJLELAOLJLP.ReadUInt32();
				break;
			case 104u:
			case 106u:
				KBOKDBGNEOB.AddEntriesFrom(NJLELAOLJLP, LMJDAAMJGCC);
				break;
			case 112u:
			case 114u:
				ALJKPILKHHJ.AddEntriesFrom(NJLELAOLJLP, KIDPBKHHNEP);
				break;
			case 120u:
			case 122u:
				FPAAHCKBBBI.AddEntriesFrom(NJLELAOLJLP, GLHFJILFOKF);
				break;
			case 128u:
			case 130u:
				OLIPKAMPHLN.AddEntriesFrom(NJLELAOLJLP, DFCLDLOKEMK);
				break;
			case 136u:
				CLEIGDMNNAF = NJLELAOLJLP.ReadUInt32();
				break;
			case 144u:
				IGANCIMPHNK = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public OEOLAFJIKLL(OEOLAFJIKLL FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		HJPHIGGLCOB = FAGMGGJEEDO.HJPHIGGLCOB;
		BIEBIKNGKIC = FAGMGGJEEDO.BIEBIKNGKIC;
		JGDDGLHPLED = FAGMGGJEEDO.JGDDGLHPLED;
		LCNFBFOCBIE = FAGMGGJEEDO.LCNFBFOCBIE;
		JIOBJNKOKNA = FAGMGGJEEDO.JIOBJNKOKNA.Clone();
		LFNJFGIMFHM = FAGMGGJEEDO.LFNJFGIMFHM.Clone();
		KPCIJCJDFAF = FAGMGGJEEDO.KPCIJCJDFAF.Clone();
		BLKPFODIJDC = FAGMGGJEEDO.BLKPFODIJDC.Clone();
		LJCCHEBFLLM = FAGMGGJEEDO.LJCCHEBFLLM;
		HCANEECPFOH = FAGMGGJEEDO.HCANEECPFOH;
		CHAMIIKJOOM = FAGMGGJEEDO.CHAMIIKJOOM;
		KBOKDBGNEOB = FAGMGGJEEDO.KBOKDBGNEOB.Clone();
		ALJKPILKHHJ = FAGMGGJEEDO.ALJKPILKHHJ.Clone();
		FPAAHCKBBBI = FAGMGGJEEDO.FPAAHCKBBBI.Clone();
		OLIPKAMPHLN = FAGMGGJEEDO.OLIPKAMPHLN.Clone();
		IGDGMDHAOKE = FAGMGGJEEDO.IGDGMDHAOKE;
		HKCOBFLGPMC = FAGMGGJEEDO.HKCOBFLGPMC;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (BANDPFPIJAN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BANDPFPIJAN);
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(MOLMKCBPIAH);
		}
		if (FEMGDONPGOF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(FEMGDONPGOF);
		}
		if (BOGOFIIEEFL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(BOGOFIIEEFL);
		}
		JIOBJNKOKNA.WriteTo(PIDKCNDGKEF, IPCOLLPEHEB);
		LFNJFGIMFHM.WriteTo(PIDKCNDGKEF, MFKDFKPNECJ);
		KPCIJCJDFAF.WriteTo(PIDKCNDGKEF, KPIPBIJNLNA);
		BLKPFODIJDC.WriteTo(PIDKCNDGKEF, LGLMMDHMOCA);
		if (HAHLOENHEBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(HAHLOENHEBP);
		}
		if (KKFLAKIHCOI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(KKFLAKIHCOI);
		}
		if (NKFHFODFBEO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(NKFHFODFBEO);
		}
		KBOKDBGNEOB.WriteTo(PIDKCNDGKEF, LMJDAAMJGCC);
		ALJKPILKHHJ.WriteTo(PIDKCNDGKEF, KIDPBKHHNEP);
		FPAAHCKBBBI.WriteTo(PIDKCNDGKEF, GLHFJILFOKF);
		OLIPKAMPHLN.WriteTo(PIDKCNDGKEF, DFCLDLOKEMK);
		if (CLEIGDMNNAF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(136, 1);
			PIDKCNDGKEF.WriteUInt32(CLEIGDMNNAF);
		}
		if (IGANCIMPHNK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(144, 1);
			PIDKCNDGKEF.WriteUInt32(IGANCIMPHNK);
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
		if (BANDPFPIJAN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BANDPFPIJAN);
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MOLMKCBPIAH);
		}
		if (FEMGDONPGOF.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FEMGDONPGOF);
		}
		if (BOGOFIIEEFL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BOGOFIIEEFL);
		}
		num += JIOBJNKOKNA.CalculateSize(IPCOLLPEHEB);
		num += LFNJFGIMFHM.CalculateSize(MFKDFKPNECJ);
		num += KPCIJCJDFAF.CalculateSize(KPIPBIJNLNA);
		num += BLKPFODIJDC.CalculateSize(LGLMMDHMOCA);
		if (HAHLOENHEBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HAHLOENHEBP);
		}
		if (KKFLAKIHCOI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KKFLAKIHCOI);
		}
		if (NKFHFODFBEO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NKFHFODFBEO);
		}
		num += KBOKDBGNEOB.CalculateSize(LMJDAAMJGCC);
		num += ALJKPILKHHJ.CalculateSize(KIDPBKHHNEP);
		num += FPAAHCKBBBI.CalculateSize(GLHFJILFOKF);
		num += OLIPKAMPHLN.CalculateSize(DFCLDLOKEMK);
		if (CLEIGDMNNAF != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(CLEIGDMNNAF);
		}
		if (IGANCIMPHNK != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(IGANCIMPHNK);
		}
		return num;
	}
}
