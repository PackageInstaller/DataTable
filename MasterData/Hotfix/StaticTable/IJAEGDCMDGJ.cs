using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IJAEGDCMDGJ : FNJFJGIKAEC, IMessage<IJAEGDCMDGJ>, IMessage, IEquatable<IJAEGDCMDGJ>, IDeepCloneable<IJAEGDCMDGJ>
{
	private static readonly MessageParser<IJAEGDCMDGJ> MMNJJHHIGGP = new MessageParser<IJAEGDCMDGJ>(() => new IJAEGDCMDGJ());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MBKDANLEPDK = 2;

	private uint GCMIOPOCHGH;

	public const int GGOECJMOCLC = 3;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int DPFDPANKCPK = 4;

	private static readonly MapField<uint, uint>.Codec KKELMGNGGEG = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 34u);

	private readonly MapField<uint, uint> HJBDMFEPMLA = new MapField<uint, uint>();

	public const int BBDJJICJJPA = 5;

	private uint NEMJJPOCKBM;

	public const int KLMBHFGGBGL = 6;

	private uint ILMJGEDPJPN;

	public const int MDCFIHIILLO = 7;

	private string LJKNFLPAMMN = "";

	public const int EOGCCDOKFDP = 8;

	private JHCFGJPMEPJ JKCAHNKBMDO;

	[DebuggerNonUserCode]
	public static MessageParser<IJAEGDCMDGJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BingoTaskReflection.Descriptor.MessageTypes.get_Item(0);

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
	public MapField<uint, uint> IEJMHKIGCLA => HJBDMFEPMLA;

	[DebuggerNonUserCode]
	public uint CIBOJMJBJNJ
	{
		get
		{
			return NEMJJPOCKBM;
		}
		set
		{
			NEMJJPOCKBM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JANBCAGKDBA
	{
		get
		{
			return ILMJGEDPJPN;
		}
		set
		{
			ILMJGEDPJPN = value;
		}
	}

	[DebuggerNonUserCode]
	public string CGLOBFDDGLJ
	{
		get
		{
			return LJKNFLPAMMN;
		}
		set
		{
			LJKNFLPAMMN = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public JHCFGJPMEPJ GFMFPKBJIGC
	{
		get
		{
			return JKCAHNKBMDO;
		}
		set
		{
			JKCAHNKBMDO = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public MapField<uint, uint> INKFIDIJJPN => IEJMHKIGCLA;

	public uint KBHJLPGODFN => CIBOJMJBJNJ;

	public uint HBKAGACFDJP => JANBCAGKDBA;

	public string HDJGHIGNODI => CGLOBFDDGLJ;

	public JHCFGJPMEPJ ENAKDCGHBOB => GFMFPKBJIGC;

	[DebuggerNonUserCode]
	public bool Equals(IJAEGDCMDGJ FAGMGGJEEDO)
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
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (!IEJMHKIGCLA.Equals(FAGMGGJEEDO.IEJMHKIGCLA))
		{
			return false;
		}
		if (CIBOJMJBJNJ != FAGMGGJEEDO.CIBOJMJBJNJ)
		{
			return false;
		}
		if (JANBCAGKDBA != FAGMGGJEEDO.JANBCAGKDBA)
		{
			return false;
		}
		if (CGLOBFDDGLJ != FAGMGGJEEDO.CGLOBFDDGLJ)
		{
			return false;
		}
		if (!object.Equals(GFMFPKBJIGC, FAGMGGJEEDO.GFMFPKBJIGC))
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
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		num += HJBDMFEPMLA.CalculateSize(KKELMGNGGEG);
		if (CIBOJMJBJNJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CIBOJMJBJNJ);
		}
		if (JANBCAGKDBA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JANBCAGKDBA);
		}
		if (CGLOBFDDGLJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CGLOBFDDGLJ);
		}
		if (JKCAHNKBMDO != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GFMFPKBJIGC);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IJAEGDCMDGJ);
	}

	[DebuggerNonUserCode]
	public IJAEGDCMDGJ Clone()
	{
		return new IJAEGDCMDGJ(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		num ^= IEJMHKIGCLA.GetHashCode();
		if (CIBOJMJBJNJ != 0)
		{
			num ^= CIBOJMJBJNJ.GetHashCode();
		}
		if (JANBCAGKDBA != 0)
		{
			num ^= JANBCAGKDBA.GetHashCode();
		}
		if (CGLOBFDDGLJ.Length != 0)
		{
			num ^= CGLOBFDDGLJ.GetHashCode();
		}
		if (JKCAHNKBMDO != null)
		{
			num ^= GFMFPKBJIGC.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IJAEGDCMDGJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
		{
			NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		HJBDMFEPMLA.Add(FAGMGGJEEDO.HJBDMFEPMLA);
		if (FAGMGGJEEDO.CIBOJMJBJNJ != 0)
		{
			CIBOJMJBJNJ = FAGMGGJEEDO.CIBOJMJBJNJ;
		}
		if (FAGMGGJEEDO.JANBCAGKDBA != 0)
		{
			JANBCAGKDBA = FAGMGGJEEDO.JANBCAGKDBA;
		}
		if (FAGMGGJEEDO.CGLOBFDDGLJ.Length != 0)
		{
			CGLOBFDDGLJ = FAGMGGJEEDO.CGLOBFDDGLJ;
		}
		if (FAGMGGJEEDO.JKCAHNKBMDO != null)
		{
			if (JKCAHNKBMDO == null)
			{
				JKCAHNKBMDO = new JHCFGJPMEPJ();
			}
			GFMFPKBJIGC.MergeFrom(FAGMGGJEEDO.GFMFPKBJIGC);
		}
	}

	[DebuggerNonUserCode]
	public IJAEGDCMDGJ()
	{
	}

	[DebuggerNonUserCode]
	public IJAEGDCMDGJ(IJAEGDCMDGJ FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		HJBDMFEPMLA = FAGMGGJEEDO.HJBDMFEPMLA.Clone();
		NEMJJPOCKBM = FAGMGGJEEDO.NEMJJPOCKBM;
		ILMJGEDPJPN = FAGMGGJEEDO.ILMJGEDPJPN;
		LJKNFLPAMMN = FAGMGGJEEDO.LJKNFLPAMMN;
		GFMFPKBJIGC = ((FAGMGGJEEDO.JKCAHNKBMDO != null) ? FAGMGGJEEDO.GFMFPKBJIGC.Clone() : null);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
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
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 34u:
				HJBDMFEPMLA.AddEntriesFrom(NJLELAOLJLP, KKELMGNGGEG);
				break;
			case 40u:
				CIBOJMJBJNJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				JANBCAGKDBA = NJLELAOLJLP.ReadUInt32();
				break;
			case 58u:
				CGLOBFDDGLJ = NJLELAOLJLP.ReadString();
				break;
			case 66u:
				if (JKCAHNKBMDO == null)
				{
					JKCAHNKBMDO = new JHCFGJPMEPJ();
				}
				NJLELAOLJLP.ReadMessage(JKCAHNKBMDO);
				break;
			}
		}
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
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		HJBDMFEPMLA.WriteTo(PIDKCNDGKEF, KKELMGNGGEG);
		if (CIBOJMJBJNJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(CIBOJMJBJNJ);
		}
		if (JANBCAGKDBA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(JANBCAGKDBA);
		}
		if (CGLOBFDDGLJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(CGLOBFDDGLJ);
		}
		if (JKCAHNKBMDO != null)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteMessage(GFMFPKBJIGC);
		}
	}
}
