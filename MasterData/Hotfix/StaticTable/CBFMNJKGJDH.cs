using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class CBFMNJKGJDH : FNJFJGIKAEC, IMessage<CBFMNJKGJDH>, IMessage, IEquatable<CBFMNJKGJDH>, IDeepCloneable<CBFMNJKGJDH>
{
	private static readonly MessageParser<CBFMNJKGJDH> MMNJJHHIGGP = new MessageParser<CBFMNJKGJDH>(() => new CBFMNJKGJDH());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int FDKHLMIMDFN = 2;

	private uint KNMOEHPGIFE;

	public const int JNOGGACEHLH = 3;

	private int GDFOJBPONEJ;

	public const int EMFHGFMOPBK = 4;

	private string DBPDBDBKGKJ = "";

	public const int PNOJLPJFLIB = 5;

	private string PMEONDAGBHE = "";

	public const int FINAPKOPIKH = 6;

	private JPKBLHJDOAI NNMBOHNNIEB;

	public const int LAFOKNJOBBF = 7;

	private string BGJEJLOKMFM = "";

	[DebuggerNonUserCode]
	public static MessageParser<CBFMNJKGJDH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SkillGroupTacticReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string INPCOFHJHIA
	{
		get
		{
			return DBPDBDBKGKJ;
		}
		set
		{
			DBPDBDBKGKJ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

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
	public JPKBLHJDOAI BMDBFEOEHGN
	{
		get
		{
			return NNMBOHNNIEB;
		}
		set
		{
			NNMBOHNNIEB = value;
		}
	}

	[DebuggerNonUserCode]
	public string IEABPPIEKOF
	{
		get
		{
			return BGJEJLOKMFM;
		}
		set
		{
			BGJEJLOKMFM = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint KCIPJFKDOHH => NIGNAOPNOIE;

	public int GMKDHNNCNDB => OBOANGJFEJP;

	public string AFOODPIFHKD => INPCOFHJHIA;

	public string ALCOMIMMAJM => AICEIHLMAOO;

	public JPKBLHJDOAI CACEMGFOMJL => BMDBFEOEHGN;

	public string OHPBMOHJPAE => IEABPPIEKOF;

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
		if (INPCOFHJHIA.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(INPCOFHJHIA);
		}
		if (AICEIHLMAOO.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AICEIHLMAOO);
		}
		if (NNMBOHNNIEB != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BMDBFEOEHGN);
		}
		if (IEABPPIEKOF.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(IEABPPIEKOF);
		}
		return num;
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
		if (INPCOFHJHIA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(INPCOFHJHIA);
		}
		if (AICEIHLMAOO.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(AICEIHLMAOO);
		}
		if (NNMBOHNNIEB != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(BMDBFEOEHGN);
		}
		if (IEABPPIEKOF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(IEABPPIEKOF);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CBFMNJKGJDH);
	}

	[DebuggerNonUserCode]
	public CBFMNJKGJDH(CBFMNJKGJDH FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		KNMOEHPGIFE = FAGMGGJEEDO.KNMOEHPGIFE;
		GDFOJBPONEJ = FAGMGGJEEDO.GDFOJBPONEJ;
		DBPDBDBKGKJ = FAGMGGJEEDO.DBPDBDBKGKJ;
		PMEONDAGBHE = FAGMGGJEEDO.PMEONDAGBHE;
		BMDBFEOEHGN = ((FAGMGGJEEDO.NNMBOHNNIEB != null) ? FAGMGGJEEDO.BMDBFEOEHGN.Clone() : null);
		BGJEJLOKMFM = FAGMGGJEEDO.BGJEJLOKMFM;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public CBFMNJKGJDH Clone()
	{
		return new CBFMNJKGJDH(this);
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
			case 34u:
				INPCOFHJHIA = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				AICEIHLMAOO = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				if (NNMBOHNNIEB == null)
				{
					NNMBOHNNIEB = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(NNMBOHNNIEB);
				break;
			case 58u:
				IEABPPIEKOF = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public CBFMNJKGJDH()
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
		if (NIGNAOPNOIE != 0)
		{
			num ^= NIGNAOPNOIE.GetHashCode();
		}
		if (OBOANGJFEJP != 0)
		{
			num ^= OBOANGJFEJP.GetHashCode();
		}
		if (INPCOFHJHIA.Length != 0)
		{
			num ^= INPCOFHJHIA.GetHashCode();
		}
		if (AICEIHLMAOO.Length != 0)
		{
			num ^= AICEIHLMAOO.GetHashCode();
		}
		if (NNMBOHNNIEB != null)
		{
			num ^= BMDBFEOEHGN.GetHashCode();
		}
		if (IEABPPIEKOF.Length != 0)
		{
			num ^= IEABPPIEKOF.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(CBFMNJKGJDH FAGMGGJEEDO)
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
		if (INPCOFHJHIA != FAGMGGJEEDO.INPCOFHJHIA)
		{
			return false;
		}
		if (AICEIHLMAOO != FAGMGGJEEDO.AICEIHLMAOO)
		{
			return false;
		}
		if (!object.Equals(BMDBFEOEHGN, FAGMGGJEEDO.BMDBFEOEHGN))
		{
			return false;
		}
		if (IEABPPIEKOF != FAGMGGJEEDO.IEABPPIEKOF)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CBFMNJKGJDH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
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
		if (FAGMGGJEEDO.INPCOFHJHIA.Length != 0)
		{
			INPCOFHJHIA = FAGMGGJEEDO.INPCOFHJHIA;
		}
		if (FAGMGGJEEDO.AICEIHLMAOO.Length != 0)
		{
			AICEIHLMAOO = FAGMGGJEEDO.AICEIHLMAOO;
		}
		if (FAGMGGJEEDO.NNMBOHNNIEB != null)
		{
			if (NNMBOHNNIEB == null)
			{
				NNMBOHNNIEB = new JPKBLHJDOAI();
			}
			BMDBFEOEHGN.MergeFrom(FAGMGGJEEDO.BMDBFEOEHGN);
		}
		if (FAGMGGJEEDO.IEABPPIEKOF.Length != 0)
		{
			IEABPPIEKOF = FAGMGGJEEDO.IEABPPIEKOF;
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}
}
