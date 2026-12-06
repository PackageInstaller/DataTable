using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class EOGNKJGOLKP : FNJFJGIKAEC, IMessage<EOGNKJGOLKP>, IMessage, IEquatable<EOGNKJGOLKP>, IDeepCloneable<EOGNKJGOLKP>
{
	private static readonly MessageParser<EOGNKJGOLKP> MMNJJHHIGGP = new MessageParser<EOGNKJGOLKP>(() => new EOGNKJGOLKP());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int IHNECAPJAMM = 2;

	private uint BKCBPDGAIAF;

	public const int MBKDANLEPDK = 3;

	private uint GCMIOPOCHGH;

	public const int GGOECJMOCLC = 4;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int ENKEAJJFBOI = 5;

	private JPKBLHJDOAI LMEHGECIPPP;

	public const int KLMBHFGGBGL = 6;

	private uint ILMJGEDPJPN;

	public const int HEJDNPFJAJD = 7;

	private static readonly MapField<uint, uint>.Codec EKMDINMFCGK = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 58u);

	private readonly MapField<uint, uint> OMGJGEFHFGD = new MapField<uint, uint>();

	public const int MDCFIHIILLO = 8;

	private string LJKNFLPAMMN = "";

	[DebuggerNonUserCode]
	public static MessageParser<EOGNKJGOLKP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BackBpTaskGoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint FKIOEOAJBEB
	{
		get
		{
			return BKCBPDGAIAF;
		}
		set
		{
			BKCBPDGAIAF = value;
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
	public MapField<uint, uint> BAAFFGEDLBK => OMGJGEFHFGD;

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

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint FKPGHKAGIDK => FKIOEOAJBEB;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public JPKBLHJDOAI BFMLOLHOLPC => LFGKLDPELDJ;

	public uint HBKAGACFDJP => JANBCAGKDBA;

	public MapField<uint, uint> EMPMEEGDDMO => BAAFFGEDLBK;

	public string HDJGHIGNODI => CGLOBFDDGLJ;

	[DebuggerNonUserCode]
	public EOGNKJGOLKP Clone()
	{
		return new EOGNKJGOLKP(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
				FKIOEOAJBEB = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 42u:
				if (LMEHGECIPPP == null)
				{
					LMEHGECIPPP = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(LMEHGECIPPP);
				break;
			case 48u:
				JANBCAGKDBA = NJLELAOLJLP.ReadUInt32();
				break;
			case 58u:
				OMGJGEFHFGD.AddEntriesFrom(NJLELAOLJLP, EKMDINMFCGK);
				break;
			case 66u:
				CGLOBFDDGLJ = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public EOGNKJGOLKP(EOGNKJGOLKP FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		BKCBPDGAIAF = FAGMGGJEEDO.BKCBPDGAIAF;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		LFGKLDPELDJ = ((FAGMGGJEEDO.LMEHGECIPPP != null) ? FAGMGGJEEDO.LFGKLDPELDJ.Clone() : null);
		ILMJGEDPJPN = FAGMGGJEEDO.ILMJGEDPJPN;
		OMGJGEFHFGD = FAGMGGJEEDO.OMGJGEFHFGD.Clone();
		LJKNFLPAMMN = FAGMGGJEEDO.LJKNFLPAMMN;
	}

	[DebuggerNonUserCode]
	public EOGNKJGOLKP()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (FKIOEOAJBEB != 0)
		{
			num ^= FKIOEOAJBEB.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (LMEHGECIPPP != null)
		{
			num ^= LFGKLDPELDJ.GetHashCode();
		}
		if (JANBCAGKDBA != 0)
		{
			num ^= JANBCAGKDBA.GetHashCode();
		}
		num ^= BAAFFGEDLBK.GetHashCode();
		if (CGLOBFDDGLJ.Length != 0)
		{
			num ^= CGLOBFDDGLJ.GetHashCode();
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EOGNKJGOLKP);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (FKIOEOAJBEB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FKIOEOAJBEB);
		}
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (LMEHGECIPPP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LFGKLDPELDJ);
		}
		if (JANBCAGKDBA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JANBCAGKDBA);
		}
		num += OMGJGEFHFGD.CalculateSize(EKMDINMFCGK);
		if (CGLOBFDDGLJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CGLOBFDDGLJ);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EOGNKJGOLKP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.FKIOEOAJBEB != 0)
		{
			FKIOEOAJBEB = FAGMGGJEEDO.FKIOEOAJBEB;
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
		if (FAGMGGJEEDO.LMEHGECIPPP != null)
		{
			if (LMEHGECIPPP == null)
			{
				LMEHGECIPPP = new JPKBLHJDOAI();
			}
			LFGKLDPELDJ.MergeFrom(FAGMGGJEEDO.LFGKLDPELDJ);
		}
		if (FAGMGGJEEDO.JANBCAGKDBA != 0)
		{
			JANBCAGKDBA = FAGMGGJEEDO.JANBCAGKDBA;
		}
		OMGJGEFHFGD.Add(FAGMGGJEEDO.OMGJGEFHFGD);
		if (FAGMGGJEEDO.CGLOBFDDGLJ.Length != 0)
		{
			CGLOBFDDGLJ = FAGMGGJEEDO.CGLOBFDDGLJ;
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
		if (FKIOEOAJBEB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(FKIOEOAJBEB);
		}
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (LMEHGECIPPP != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(LFGKLDPELDJ);
		}
		if (JANBCAGKDBA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(JANBCAGKDBA);
		}
		OMGJGEFHFGD.WriteTo(PIDKCNDGKEF, EKMDINMFCGK);
		if (CGLOBFDDGLJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(CGLOBFDDGLJ);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(EOGNKJGOLKP FAGMGGJEEDO)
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
		if (FKIOEOAJBEB != FAGMGGJEEDO.FKIOEOAJBEB)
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
		if (!object.Equals(LFGKLDPELDJ, FAGMGGJEEDO.LFGKLDPELDJ))
		{
			return false;
		}
		if (JANBCAGKDBA != FAGMGGJEEDO.JANBCAGKDBA)
		{
			return false;
		}
		if (!BAAFFGEDLBK.Equals(FAGMGGJEEDO.BAAFFGEDLBK))
		{
			return false;
		}
		if (CGLOBFDDGLJ != FAGMGGJEEDO.CGLOBFDDGLJ)
		{
			return false;
		}
		return true;
	}
}
