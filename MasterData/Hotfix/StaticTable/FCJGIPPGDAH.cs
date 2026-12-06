using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class FCJGIPPGDAH : FNJFJGIKAEC, IMessage<FCJGIPPGDAH>, IMessage, IEquatable<FCJGIPPGDAH>, IDeepCloneable<FCJGIPPGDAH>
{
	private static readonly MessageParser<FCJGIPPGDAH> MMNJJHHIGGP = new MessageParser<FCJGIPPGDAH>(() => new FCJGIPPGDAH());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int DDDIBKOKHKK = 2;

	private JPKBLHJDOAI CBEDEOEGADN;

	public const int LPDMKABEHLJ = 3;

	private uint PPEKMLDDNND;

	public const int ALODHOIHHLN = 4;

	private uint NJPKMOIPKNI;

	public const int JCNLAJELEIA = 5;

	private uint GAOGFOMMBDA;

	public const int LBINGCJLCIA = 6;

	private uint ALBFCJACIAE;

	[DebuggerNonUserCode]
	public static MessageParser<FCJGIPPGDAH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RobotFriendReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI GOLAOIABNFD
	{
		get
		{
			return CBEDEOEGADN;
		}
		set
		{
			CBEDEOEGADN = value;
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
	public uint MGHHIKEPMBM
	{
		get
		{
			return NJPKMOIPKNI;
		}
		set
		{
			NJPKMOIPKNI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint ODFNNDKHJOC
	{
		get
		{
			return GAOGFOMMBDA;
		}
		set
		{
			GAOGFOMMBDA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LNONACNKODN
	{
		get
		{
			return ALBFCJACIAE;
		}
		set
		{
			ALBFCJACIAE = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI FGEANDDHBBM => GOLAOIABNFD;

	public uint KOPEKKOAHAD => OMPKIALFHKL;

	public uint BCIJLMDILFL => MGHHIKEPMBM;

	public uint AJKJLCIDBCL => ODFNNDKHJOC;

	public uint PCOOGILJFCO => LNONACNKODN;

	[DebuggerNonUserCode]
	public FCJGIPPGDAH(FCJGIPPGDAH FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GOLAOIABNFD = ((FAGMGGJEEDO.CBEDEOEGADN != null) ? FAGMGGJEEDO.GOLAOIABNFD.Clone() : null);
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		NJPKMOIPKNI = FAGMGGJEEDO.NJPKMOIPKNI;
		GAOGFOMMBDA = FAGMGGJEEDO.GAOGFOMMBDA;
		ALBFCJACIAE = FAGMGGJEEDO.ALBFCJACIAE;
	}

	[DebuggerNonUserCode]
	public FCJGIPPGDAH()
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
			case 18u:
				if (CBEDEOEGADN == null)
				{
					CBEDEOEGADN = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(CBEDEOEGADN);
				break;
			case 24u:
				OMPKIALFHKL = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				MGHHIKEPMBM = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				ODFNNDKHJOC = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				LNONACNKODN = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(FCJGIPPGDAH FAGMGGJEEDO)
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
		if (!object.Equals(GOLAOIABNFD, FAGMGGJEEDO.GOLAOIABNFD))
		{
			return false;
		}
		if (OMPKIALFHKL != FAGMGGJEEDO.OMPKIALFHKL)
		{
			return false;
		}
		if (MGHHIKEPMBM != FAGMGGJEEDO.MGHHIKEPMBM)
		{
			return false;
		}
		if (ODFNNDKHJOC != FAGMGGJEEDO.ODFNNDKHJOC)
		{
			return false;
		}
		if (LNONACNKODN != FAGMGGJEEDO.LNONACNKODN)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FCJGIPPGDAH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.CBEDEOEGADN != null)
		{
			if (CBEDEOEGADN == null)
			{
				CBEDEOEGADN = new JPKBLHJDOAI();
			}
			GOLAOIABNFD.MergeFrom(FAGMGGJEEDO.GOLAOIABNFD);
		}
		if (FAGMGGJEEDO.OMPKIALFHKL != 0)
		{
			OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
		}
		if (FAGMGGJEEDO.MGHHIKEPMBM != 0)
		{
			MGHHIKEPMBM = FAGMGGJEEDO.MGHHIKEPMBM;
		}
		if (FAGMGGJEEDO.ODFNNDKHJOC != 0)
		{
			ODFNNDKHJOC = FAGMGGJEEDO.ODFNNDKHJOC;
		}
		if (FAGMGGJEEDO.LNONACNKODN != 0)
		{
			LNONACNKODN = FAGMGGJEEDO.LNONACNKODN;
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
		if (CBEDEOEGADN != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GOLAOIABNFD);
		}
		if (OMPKIALFHKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMPKIALFHKL);
		}
		if (MGHHIKEPMBM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MGHHIKEPMBM);
		}
		if (ODFNNDKHJOC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ODFNNDKHJOC);
		}
		if (LNONACNKODN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LNONACNKODN);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FCJGIPPGDAH);
	}

	[DebuggerNonUserCode]
	public FCJGIPPGDAH Clone()
	{
		return new FCJGIPPGDAH(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (CBEDEOEGADN != null)
		{
			num ^= GOLAOIABNFD.GetHashCode();
		}
		if (OMPKIALFHKL != 0)
		{
			num ^= OMPKIALFHKL.GetHashCode();
		}
		if (MGHHIKEPMBM != 0)
		{
			num ^= MGHHIKEPMBM.GetHashCode();
		}
		if (ODFNNDKHJOC != 0)
		{
			num ^= ODFNNDKHJOC.GetHashCode();
		}
		if (LNONACNKODN != 0)
		{
			num ^= LNONACNKODN.GetHashCode();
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
		if (CBEDEOEGADN != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(GOLAOIABNFD);
		}
		if (OMPKIALFHKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(OMPKIALFHKL);
		}
		if (MGHHIKEPMBM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(MGHHIKEPMBM);
		}
		if (ODFNNDKHJOC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(ODFNNDKHJOC);
		}
		if (LNONACNKODN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(LNONACNKODN);
		}
	}
}
