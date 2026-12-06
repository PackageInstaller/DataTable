using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GAFMNKPDBBB : FNJFJGIKAEC, IMessage<GAFMNKPDBBB>, IMessage, IEquatable<GAFMNKPDBBB>, IDeepCloneable<GAFMNKPDBBB>
{
	private static readonly MessageParser<GAFMNKPDBBB> MMNJJHHIGGP = new MessageParser<GAFMNKPDBBB>(() => new GAFMNKPDBBB());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int LLDIDDBBCLA = 2;

	private uint LKLOGHHDFAN;

	public const int LPDMKABEHLJ = 3;

	private uint PPEKMLDDNND;

	public const int DANMLEJBOGI = 4;

	private JPKBLHJDOAI KCJLDBFDJPP;

	public const int AHHMGAABPJE = 5;

	private uint HGLEFMEILDE;

	public const int MEJHPGODFNP = 6;

	private static readonly FieldCodec<double> DOJOIBDKLLJ = FieldCodec.ForDouble(50u);

	private readonly RepeatedField<double> MGHJDJEFNCE = new RepeatedField<double>();

	public const int EKHJLHBAPNG = 7;

	private static readonly FieldCodec<double> ENFFHIMDABP = FieldCodec.ForDouble(58u);

	private readonly RepeatedField<double> KIMOLDNOIDK = new RepeatedField<double>();

	public const int KFCBBOCPLLD = 8;

	private uint IGAALPPHGNL;

	public const int ODOLINAMFIA = 9;

	private static readonly MapField<uint, uint>.Codec GMCDIEEBPNH = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 74u);

	private readonly MapField<uint, uint> KLFBOGNEFBM = new MapField<uint, uint>();

	public const int OKMLHDAHKMB = 10;

	private static readonly MapField<uint, uint>.Codec JEHNMJICHEL = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 82u);

	private readonly MapField<uint, uint> NGCHFKAFNBN = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	public static MessageParser<GAFMNKPDBBB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyGunStoryReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint IPKNKCEBCBH
	{
		get
		{
			return LKLOGHHDFAN;
		}
		set
		{
			LKLOGHHDFAN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OMPKIALFHKL
	{
		get
		{
			return PPEKMLDDNND;
		}
		set
		{
			PPEKMLDDNND = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI MABCCOIFKFN
	{
		get
		{
			return KCJLDBFDJPP;
		}
		set
		{
			KCJLDBFDJPP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OONNNPCGPIO
	{
		get
		{
			return HGLEFMEILDE;
		}
		set
		{
			HGLEFMEILDE = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<double> HLNJFOONABA => MGHJDJEFNCE;

	[DebuggerNonUserCode]
	public RepeatedField<double> HALJEEBHEHK => KIMOLDNOIDK;

	[DebuggerNonUserCode]
	public uint NJFFAJKCGPF
	{
		get
		{
			return IGAALPPHGNL;
		}
		set
		{
			IGAALPPHGNL = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> NJOJPMADGME => KLFBOGNEFBM;

	[DebuggerNonUserCode]
	public MapField<uint, uint> CDLGLPAMBLK => NGCHFKAFNBN;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint GDMDMCICIJE => IPKNKCEBCBH;

	public uint KOPEKKOAHAD => OMPKIALFHKL;

	public JPKBLHJDOAI CNKMHFKCNMJ => MABCCOIFKFN;

	public uint JLJNBKNNDJF => OONNNPCGPIO;

	public RepeatedField<double> PAPLMJCIAEJ => HLNJFOONABA;

	public RepeatedField<double> KEGHJBDHOCF => HALJEEBHEHK;

	public uint GOPNHDMGGFL => NJFFAJKCGPF;

	public MapField<uint, uint> FNCPCBDIIOM => NJOJPMADGME;

	public MapField<uint, uint> MJBEIBBKNIN => CDLGLPAMBLK;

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
				IPKNKCEBCBH = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				OMPKIALFHKL = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				if (KCJLDBFDJPP == null)
				{
					KCJLDBFDJPP = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(KCJLDBFDJPP);
				break;
			case 40u:
				OONNNPCGPIO = NJLELAOLJLP.ReadUInt32();
				break;
			case 49u:
			case 50u:
				MGHJDJEFNCE.AddEntriesFrom(NJLELAOLJLP, DOJOIBDKLLJ);
				break;
			case 57u:
			case 58u:
				KIMOLDNOIDK.AddEntriesFrom(NJLELAOLJLP, ENFFHIMDABP);
				break;
			case 64u:
				NJFFAJKCGPF = NJLELAOLJLP.ReadUInt32();
				break;
			case 74u:
				KLFBOGNEFBM.AddEntriesFrom(NJLELAOLJLP, GMCDIEEBPNH);
				break;
			case 82u:
				NGCHFKAFNBN.AddEntriesFrom(NJLELAOLJLP, JEHNMJICHEL);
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
		if (IPKNKCEBCBH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IPKNKCEBCBH);
		}
		if (OMPKIALFHKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMPKIALFHKL);
		}
		if (KCJLDBFDJPP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MABCCOIFKFN);
		}
		if (OONNNPCGPIO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OONNNPCGPIO);
		}
		num += MGHJDJEFNCE.CalculateSize(DOJOIBDKLLJ);
		num += KIMOLDNOIDK.CalculateSize(ENFFHIMDABP);
		if (NJFFAJKCGPF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NJFFAJKCGPF);
		}
		num += KLFBOGNEFBM.CalculateSize(GMCDIEEBPNH);
		return num + NGCHFKAFNBN.CalculateSize(JEHNMJICHEL);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GAFMNKPDBBB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.IPKNKCEBCBH != 0)
		{
			IPKNKCEBCBH = FAGMGGJEEDO.IPKNKCEBCBH;
		}
		if (FAGMGGJEEDO.OMPKIALFHKL != 0)
		{
			OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
		}
		if (FAGMGGJEEDO.KCJLDBFDJPP != null)
		{
			if (KCJLDBFDJPP == null)
			{
				KCJLDBFDJPP = new JPKBLHJDOAI();
			}
			MABCCOIFKFN.MergeFrom(FAGMGGJEEDO.MABCCOIFKFN);
		}
		if (FAGMGGJEEDO.OONNNPCGPIO != 0)
		{
			OONNNPCGPIO = FAGMGGJEEDO.OONNNPCGPIO;
		}
		MGHJDJEFNCE.Add(FAGMGGJEEDO.MGHJDJEFNCE);
		KIMOLDNOIDK.Add(FAGMGGJEEDO.KIMOLDNOIDK);
		if (FAGMGGJEEDO.NJFFAJKCGPF != 0)
		{
			NJFFAJKCGPF = FAGMGGJEEDO.NJFFAJKCGPF;
		}
		KLFBOGNEFBM.Add(FAGMGGJEEDO.KLFBOGNEFBM);
		NGCHFKAFNBN.Add(FAGMGGJEEDO.NGCHFKAFNBN);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (IPKNKCEBCBH != 0)
		{
			num ^= IPKNKCEBCBH.GetHashCode();
		}
		if (OMPKIALFHKL != 0)
		{
			num ^= OMPKIALFHKL.GetHashCode();
		}
		if (KCJLDBFDJPP != null)
		{
			num ^= MABCCOIFKFN.GetHashCode();
		}
		if (OONNNPCGPIO != 0)
		{
			num ^= OONNNPCGPIO.GetHashCode();
		}
		num ^= MGHJDJEFNCE.GetHashCode();
		num ^= KIMOLDNOIDK.GetHashCode();
		if (NJFFAJKCGPF != 0)
		{
			num ^= NJFFAJKCGPF.GetHashCode();
		}
		num ^= NJOJPMADGME.GetHashCode();
		return num ^ CDLGLPAMBLK.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GAFMNKPDBBB);
	}

	[DebuggerNonUserCode]
	public GAFMNKPDBBB()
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
		if (IPKNKCEBCBH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(IPKNKCEBCBH);
		}
		if (OMPKIALFHKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(OMPKIALFHKL);
		}
		if (KCJLDBFDJPP != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(MABCCOIFKFN);
		}
		if (OONNNPCGPIO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(OONNNPCGPIO);
		}
		MGHJDJEFNCE.WriteTo(PIDKCNDGKEF, DOJOIBDKLLJ);
		KIMOLDNOIDK.WriteTo(PIDKCNDGKEF, ENFFHIMDABP);
		if (NJFFAJKCGPF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(NJFFAJKCGPF);
		}
		KLFBOGNEFBM.WriteTo(PIDKCNDGKEF, GMCDIEEBPNH);
		NGCHFKAFNBN.WriteTo(PIDKCNDGKEF, JEHNMJICHEL);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public GAFMNKPDBBB(GAFMNKPDBBB FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		LKLOGHHDFAN = FAGMGGJEEDO.LKLOGHHDFAN;
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		MABCCOIFKFN = ((FAGMGGJEEDO.KCJLDBFDJPP != null) ? FAGMGGJEEDO.MABCCOIFKFN.Clone() : null);
		HGLEFMEILDE = FAGMGGJEEDO.HGLEFMEILDE;
		MGHJDJEFNCE = FAGMGGJEEDO.MGHJDJEFNCE.Clone();
		KIMOLDNOIDK = FAGMGGJEEDO.KIMOLDNOIDK.Clone();
		IGAALPPHGNL = FAGMGGJEEDO.IGAALPPHGNL;
		KLFBOGNEFBM = FAGMGGJEEDO.KLFBOGNEFBM.Clone();
		NGCHFKAFNBN = FAGMGGJEEDO.NGCHFKAFNBN.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(GAFMNKPDBBB FAGMGGJEEDO)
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
		if (IPKNKCEBCBH != FAGMGGJEEDO.IPKNKCEBCBH)
		{
			return false;
		}
		if (OMPKIALFHKL != FAGMGGJEEDO.OMPKIALFHKL)
		{
			return false;
		}
		if (!object.Equals(MABCCOIFKFN, FAGMGGJEEDO.MABCCOIFKFN))
		{
			return false;
		}
		if (OONNNPCGPIO != FAGMGGJEEDO.OONNNPCGPIO)
		{
			return false;
		}
		if (!MGHJDJEFNCE.Equals(FAGMGGJEEDO.MGHJDJEFNCE))
		{
			return false;
		}
		if (!KIMOLDNOIDK.Equals(FAGMGGJEEDO.KIMOLDNOIDK))
		{
			return false;
		}
		if (NJFFAJKCGPF != FAGMGGJEEDO.NJFFAJKCGPF)
		{
			return false;
		}
		if (!NJOJPMADGME.Equals(FAGMGGJEEDO.NJOJPMADGME))
		{
			return false;
		}
		if (!CDLGLPAMBLK.Equals(FAGMGGJEEDO.CDLGLPAMBLK))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public GAFMNKPDBBB Clone()
	{
		return new GAFMNKPDBBB(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
