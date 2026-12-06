using System;
using System.Collections.Generic;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LKPNLJGDFAE : FNJFJGIKAEC, IMessage<LKPNLJGDFAE>, IMessage, IEquatable<LKPNLJGDFAE>, IDeepCloneable<LKPNLJGDFAE>, OCKHJIPBLAO
{
	private static readonly MessageParser<LKPNLJGDFAE> MMNJJHHIGGP = new MessageParser<LKPNLJGDFAE>(() => new LKPNLJGDFAE());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int FDKHLMIMDFN = 2;

	private uint KNMOEHPGIFE;

	public const int JNOGGACEHLH = 3;

	private int GDFOJBPONEJ;

	public const int EMFHGFMOPBK = 4;

	private static readonly FieldCodec<uint> JMALJLBBFCL = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> DBPDBDBKGKJ = new RepeatedField<uint>();

	public const int PNOJLPJFLIB = 5;

	private string PMEONDAGBHE = "";

	public const int FINAPKOPIKH = 6;

	private string NNMBOHNNIEB = "";

	public const int LAFOKNJOBBF = 7;

	private static readonly MapField<uint, uint>.Codec ELOHCBKMKGM = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 58u);

	private readonly MapField<uint, uint> BGJEJLOKMFM = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	public static MessageParser<LKPNLJGDFAE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SkillGroupReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int OBOANGJFEJP
	{
		get
		{
			return GDFOJBPONEJ;
		}
		set
		{
			GDFOJBPONEJ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> INPCOFHJHIA => DBPDBDBKGKJ;

	[DebuggerNonUserCode]
	public string AICEIHLMAOO
	{
		get
		{
			return PMEONDAGBHE;
		}
		set
		{
			PMEONDAGBHE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string BMDBFEOEHGN
	{
		get
		{
			return NNMBOHNNIEB;
		}
		set
		{
			NNMBOHNNIEB = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> IEABPPIEKOF => BGJEJLOKMFM;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint KCIPJFKDOHH => NIGNAOPNOIE;

	public int GMKDHNNCNDB => OBOANGJFEJP;

	public RepeatedField<uint> AFOODPIFHKD => INPCOFHJHIA;

	public string ALCOMIMMAJM => AICEIHLMAOO;

	public string CACEMGFOMJL => BMDBFEOEHGN;

	public MapField<uint, uint> OHPBMOHJPAE => IEABPPIEKOF;

	public SortedDictionary<uint, uint> OEHFKJEIIGO()
	{
		SortedDictionary<uint, uint> sortedDictionary = new SortedDictionary<uint, uint>();
		if (OHPBMOHJPAE != null)
		{
			foreach (KeyValuePair<uint, uint> item in OHPBMOHJPAE)
			{
				uint key = item.Key;
				uint value = item.Value;
				sortedDictionary.set_Item(key, value);
			}
		}
		return sortedDictionary;
	}

	public void Init()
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
				NIGNAOPNOIE = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				OBOANGJFEJP = NJLELAOLJLP.ReadInt32();
				break;
			case 32u:
			case 34u:
				DBPDBDBKGKJ.AddEntriesFrom(NJLELAOLJLP, JMALJLBBFCL);
				break;
			case 42u:
				AICEIHLMAOO = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				BMDBFEOEHGN = NJLELAOLJLP.ReadString();
				break;
			case 58u:
				BGJEJLOKMFM.AddEntriesFrom(NJLELAOLJLP, ELOHCBKMKGM);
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
		if (OBOANGJFEJP != 0)
		{
			num ^= OBOANGJFEJP.GetHashCode();
		}
		num ^= DBPDBDBKGKJ.GetHashCode();
		if (AICEIHLMAOO.Length != 0)
		{
			num ^= AICEIHLMAOO.GetHashCode();
		}
		if (BMDBFEOEHGN.Length != 0)
		{
			num ^= BMDBFEOEHGN.GetHashCode();
		}
		return num ^ IEABPPIEKOF.GetHashCode();
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LKPNLJGDFAE FAGMGGJEEDO)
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
			if (FAGMGGJEEDO.OBOANGJFEJP != 0)
			{
				OBOANGJFEJP = FAGMGGJEEDO.OBOANGJFEJP;
			}
			DBPDBDBKGKJ.Add(FAGMGGJEEDO.DBPDBDBKGKJ);
			if (FAGMGGJEEDO.AICEIHLMAOO.Length != 0)
			{
				AICEIHLMAOO = FAGMGGJEEDO.AICEIHLMAOO;
			}
			if (FAGMGGJEEDO.BMDBFEOEHGN.Length != 0)
			{
				BMDBFEOEHGN = FAGMGGJEEDO.BMDBFEOEHGN;
			}
			BGJEJLOKMFM.Add(FAGMGGJEEDO.BGJEJLOKMFM);
		}
	}

	[DebuggerNonUserCode]
	public LKPNLJGDFAE Clone()
	{
		return new LKPNLJGDFAE(this);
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
		if (OBOANGJFEJP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(OBOANGJFEJP);
		}
		DBPDBDBKGKJ.WriteTo(PIDKCNDGKEF, JMALJLBBFCL);
		if (AICEIHLMAOO.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(AICEIHLMAOO);
		}
		if (BMDBFEOEHGN.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(BMDBFEOEHGN);
		}
		BGJEJLOKMFM.WriteTo(PIDKCNDGKEF, ELOHCBKMKGM);
	}

	[DebuggerNonUserCode]
	public LKPNLJGDFAE()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(LKPNLJGDFAE FAGMGGJEEDO)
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
		if (OBOANGJFEJP != FAGMGGJEEDO.OBOANGJFEJP)
		{
			return false;
		}
		if (!DBPDBDBKGKJ.Equals(FAGMGGJEEDO.DBPDBDBKGKJ))
		{
			return false;
		}
		if (AICEIHLMAOO != FAGMGGJEEDO.AICEIHLMAOO)
		{
			return false;
		}
		if (BMDBFEOEHGN != FAGMGGJEEDO.BMDBFEOEHGN)
		{
			return false;
		}
		if (!IEABPPIEKOF.Equals(FAGMGGJEEDO.IEABPPIEKOF))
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
		if (NIGNAOPNOIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NIGNAOPNOIE);
		}
		if (OBOANGJFEJP != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OBOANGJFEJP);
		}
		num += DBPDBDBKGKJ.CalculateSize(JMALJLBBFCL);
		if (AICEIHLMAOO.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AICEIHLMAOO);
		}
		if (BMDBFEOEHGN.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BMDBFEOEHGN);
		}
		return num + BGJEJLOKMFM.CalculateSize(ELOHCBKMKGM);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public LKPNLJGDFAE(LKPNLJGDFAE FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		KNMOEHPGIFE = FAGMGGJEEDO.KNMOEHPGIFE;
		GDFOJBPONEJ = FAGMGGJEEDO.GDFOJBPONEJ;
		DBPDBDBKGKJ = FAGMGGJEEDO.DBPDBDBKGKJ.Clone();
		PMEONDAGBHE = FAGMGGJEEDO.PMEONDAGBHE;
		NNMBOHNNIEB = FAGMGGJEEDO.NNMBOHNNIEB;
		BGJEJLOKMFM = FAGMGGJEEDO.BGJEJLOKMFM.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LKPNLJGDFAE);
	}
}
