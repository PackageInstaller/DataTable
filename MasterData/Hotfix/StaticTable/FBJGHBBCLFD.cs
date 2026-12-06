using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FBJGHBBCLFD : FNJFJGIKAEC, IMessage<FBJGHBBCLFD>, IMessage, IEquatable<FBJGHBBCLFD>, IDeepCloneable<FBJGHBBCLFD>
{
	private static readonly MessageParser<FBJGHBBCLFD> MMNJJHHIGGP = new MessageParser<FBJGHBBCLFD>(() => new FBJGHBBCLFD());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int LPDMKABEHLJ = 2;

	private uint PPEKMLDDNND;

	public const int DANMLEJBOGI = 3;

	private JPKBLHJDOAI KCJLDBFDJPP;

	public const int PBANLOLIHBA = 4;

	private uint DDPIBCGKNPO;

	public const int AHHMGAABPJE = 5;

	private uint HGLEFMEILDE;

	public const int ODOLINAMFIA = 6;

	private static readonly MapField<uint, uint>.Codec GMCDIEEBPNH = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 50u);

	private readonly MapField<uint, uint> KLFBOGNEFBM = new MapField<uint, uint>();

	public const int OKMLHDAHKMB = 7;

	private static readonly MapField<uint, uint>.Codec JEHNMJICHEL = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 58u);

	private readonly MapField<uint, uint> NGCHFKAFNBN = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	public static MessageParser<FBJGHBBCLFD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => CharacterStroyListReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint LIIDPALFCAF
	{
		get
		{
			return DDPIBCGKNPO;
		}
		set
		{
			DDPIBCGKNPO = value;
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
	public MapField<uint, uint> NJOJPMADGME => KLFBOGNEFBM;

	[DebuggerNonUserCode]
	public MapField<uint, uint> CDLGLPAMBLK => NGCHFKAFNBN;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint KOPEKKOAHAD => OMPKIALFHKL;

	public JPKBLHJDOAI CNKMHFKCNMJ => MABCCOIFKFN;

	public uint HKPKIHEIFDO => LIIDPALFCAF;

	public uint JLJNBKNNDJF => OONNNPCGPIO;

	public MapField<uint, uint> FNCPCBDIIOM => NJOJPMADGME;

	public MapField<uint, uint> MJBEIBBKNIN => CDLGLPAMBLK;

	[DebuggerNonUserCode]
	public FBJGHBBCLFD()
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
		if (OMPKIALFHKL != 0)
		{
			num ^= OMPKIALFHKL.GetHashCode();
		}
		if (KCJLDBFDJPP != null)
		{
			num ^= MABCCOIFKFN.GetHashCode();
		}
		if (LIIDPALFCAF != 0)
		{
			num ^= LIIDPALFCAF.GetHashCode();
		}
		if (OONNNPCGPIO != 0)
		{
			num ^= OONNNPCGPIO.GetHashCode();
		}
		num ^= NJOJPMADGME.GetHashCode();
		return num ^ CDLGLPAMBLK.GetHashCode();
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
				OMPKIALFHKL = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				if (KCJLDBFDJPP == null)
				{
					KCJLDBFDJPP = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(KCJLDBFDJPP);
				break;
			case 32u:
				LIIDPALFCAF = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				OONNNPCGPIO = NJLELAOLJLP.ReadUInt32();
				break;
			case 50u:
				KLFBOGNEFBM.AddEntriesFrom(NJLELAOLJLP, GMCDIEEBPNH);
				break;
			case 58u:
				NGCHFKAFNBN.AddEntriesFrom(NJLELAOLJLP, JEHNMJICHEL);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(FBJGHBBCLFD FAGMGGJEEDO)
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
		if (OMPKIALFHKL != FAGMGGJEEDO.OMPKIALFHKL)
		{
			return false;
		}
		if (!object.Equals(MABCCOIFKFN, FAGMGGJEEDO.MABCCOIFKFN))
		{
			return false;
		}
		if (LIIDPALFCAF != FAGMGGJEEDO.LIIDPALFCAF)
		{
			return false;
		}
		if (OONNNPCGPIO != FAGMGGJEEDO.OONNNPCGPIO)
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
	public FBJGHBBCLFD Clone()
	{
		return new FBJGHBBCLFD(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public FBJGHBBCLFD(FBJGHBBCLFD FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		MABCCOIFKFN = ((FAGMGGJEEDO.KCJLDBFDJPP != null) ? FAGMGGJEEDO.MABCCOIFKFN.Clone() : null);
		DDPIBCGKNPO = FAGMGGJEEDO.DDPIBCGKNPO;
		HGLEFMEILDE = FAGMGGJEEDO.HGLEFMEILDE;
		KLFBOGNEFBM = FAGMGGJEEDO.KLFBOGNEFBM.Clone();
		NGCHFKAFNBN = FAGMGGJEEDO.NGCHFKAFNBN.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FBJGHBBCLFD);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (OMPKIALFHKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(OMPKIALFHKL);
		}
		if (KCJLDBFDJPP != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(MABCCOIFKFN);
		}
		if (LIIDPALFCAF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(LIIDPALFCAF);
		}
		if (OONNNPCGPIO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(OONNNPCGPIO);
		}
		KLFBOGNEFBM.WriteTo(PIDKCNDGKEF, GMCDIEEBPNH);
		NGCHFKAFNBN.WriteTo(PIDKCNDGKEF, JEHNMJICHEL);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FBJGHBBCLFD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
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
		if (FAGMGGJEEDO.LIIDPALFCAF != 0)
		{
			LIIDPALFCAF = FAGMGGJEEDO.LIIDPALFCAF;
		}
		if (FAGMGGJEEDO.OONNNPCGPIO != 0)
		{
			OONNNPCGPIO = FAGMGGJEEDO.OONNNPCGPIO;
		}
		KLFBOGNEFBM.Add(FAGMGGJEEDO.KLFBOGNEFBM);
		NGCHFKAFNBN.Add(FAGMGGJEEDO.NGCHFKAFNBN);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (OMPKIALFHKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMPKIALFHKL);
		}
		if (KCJLDBFDJPP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MABCCOIFKFN);
		}
		if (LIIDPALFCAF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LIIDPALFCAF);
		}
		if (OONNNPCGPIO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OONNNPCGPIO);
		}
		num += KLFBOGNEFBM.CalculateSize(GMCDIEEBPNH);
		return num + NGCHFKAFNBN.CalculateSize(JEHNMJICHEL);
	}
}
