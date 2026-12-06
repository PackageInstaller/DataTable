using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OMOAGNCECDP : FNJFJGIKAEC, IMessage<OMOAGNCECDP>, IMessage, IEquatable<OMOAGNCECDP>, IDeepCloneable<OMOAGNCECDP>
{
	private static readonly MessageParser<OMOAGNCECDP> MMNJJHHIGGP = new MessageParser<OMOAGNCECDP>(() => new OMOAGNCECDP());

	public const int MIEOHHEGMIH = 1;

	private uint NHAPGKCAHED;

	public const int PGEBIDDMLBP = 2;

	private uint FJNIOCBBOJI;

	public const int PHNCBOKILEF = 3;

	private string ICEJGMCDNAD = "";

	public const int CCBFJGJCHBN = 4;

	private uint GMIPOBICKMA;

	public const int LEJOIPHKOHM = 5;

	private uint IGMOAJMJOND;

	public const int CMCHJEIKGDD = 6;

	private uint LNCOCNKBGHC;

	public const int EOONIDLKKKI = 7;

	private static readonly FieldCodec<string> OLHJLPONLFM = FieldCodec.ForString(58u);

	private readonly RepeatedField<string> COLABIBCIOP = new RepeatedField<string>();

	[DebuggerNonUserCode]
	public static MessageParser<OMOAGNCECDP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AudioQuoteClothesReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint BJHIGAPDGBP
	{
		get
		{
			return NHAPGKCAHED;
		}
		set
		{
			NHAPGKCAHED = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HGNEHDNOFMH
	{
		get
		{
			return FJNIOCBBOJI;
		}
		set
		{
			FJNIOCBBOJI = value;
		}
	}

	[DebuggerNonUserCode]
	public string AEMIODFJKKJ
	{
		get
		{
			return ICEJGMCDNAD;
		}
		set
		{
			ICEJGMCDNAD = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint AGGCOGFMJDJ
	{
		get
		{
			return GMIPOBICKMA;
		}
		set
		{
			GMIPOBICKMA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FMIAOAPFKHC
	{
		get
		{
			return IGMOAJMJOND;
		}
		set
		{
			IGMOAJMJOND = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HHNPNGGLDHK
	{
		get
		{
			return LNCOCNKBGHC;
		}
		set
		{
			LNCOCNKBGHC = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<string> CHEAELPIOAD => COLABIBCIOP;

	public uint FFEKBIMOLKK => BJHIGAPDGBP;

	public uint MFECNBGKIPE => HGNEHDNOFMH;

	public string FPGEFLMBLHH => AEMIODFJKKJ;

	public uint KPADBLELODA => AGGCOGFMJDJ;

	public uint BBJNAOOGEPD => FMIAOAPFKHC;

	public uint BLFHCKIEJKM => HHNPNGGLDHK;

	public RepeatedField<string> DNKFFIHDCNP => CHEAELPIOAD;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OMOAGNCECDP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.HGNEHDNOFMH != 0)
			{
				HGNEHDNOFMH = FAGMGGJEEDO.HGNEHDNOFMH;
			}
			if (FAGMGGJEEDO.AEMIODFJKKJ.Length != 0)
			{
				AEMIODFJKKJ = FAGMGGJEEDO.AEMIODFJKKJ;
			}
			if (FAGMGGJEEDO.AGGCOGFMJDJ != 0)
			{
				AGGCOGFMJDJ = FAGMGGJEEDO.AGGCOGFMJDJ;
			}
			if (FAGMGGJEEDO.FMIAOAPFKHC != 0)
			{
				FMIAOAPFKHC = FAGMGGJEEDO.FMIAOAPFKHC;
			}
			if (FAGMGGJEEDO.HHNPNGGLDHK != 0)
			{
				HHNPNGGLDHK = FAGMGGJEEDO.HHNPNGGLDHK;
			}
			COLABIBCIOP.Add(FAGMGGJEEDO.COLABIBCIOP);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OMOAGNCECDP);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (HGNEHDNOFMH != 0)
		{
			num ^= HGNEHDNOFMH.GetHashCode();
		}
		if (AEMIODFJKKJ.Length != 0)
		{
			num ^= AEMIODFJKKJ.GetHashCode();
		}
		if (AGGCOGFMJDJ != 0)
		{
			num ^= AGGCOGFMJDJ.GetHashCode();
		}
		if (FMIAOAPFKHC != 0)
		{
			num ^= FMIAOAPFKHC.GetHashCode();
		}
		if (HHNPNGGLDHK != 0)
		{
			num ^= HHNPNGGLDHK.GetHashCode();
		}
		return num ^ COLABIBCIOP.GetHashCode();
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
				HGNEHDNOFMH = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				AEMIODFJKKJ = NJLELAOLJLP.ReadString();
				break;
			case 32u:
				AGGCOGFMJDJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				FMIAOAPFKHC = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				HHNPNGGLDHK = NJLELAOLJLP.ReadUInt32();
				break;
			case 58u:
				COLABIBCIOP.AddEntriesFrom(NJLELAOLJLP, OLHJLPONLFM);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public OMOAGNCECDP(OMOAGNCECDP FAGMGGJEEDO)
		: this()
	{
		NHAPGKCAHED = FAGMGGJEEDO.NHAPGKCAHED;
		FJNIOCBBOJI = FAGMGGJEEDO.FJNIOCBBOJI;
		ICEJGMCDNAD = FAGMGGJEEDO.ICEJGMCDNAD;
		GMIPOBICKMA = FAGMGGJEEDO.GMIPOBICKMA;
		IGMOAJMJOND = FAGMGGJEEDO.IGMOAJMJOND;
		LNCOCNKBGHC = FAGMGGJEEDO.LNCOCNKBGHC;
		COLABIBCIOP = FAGMGGJEEDO.COLABIBCIOP.Clone();
	}

	[DebuggerNonUserCode]
	public OMOAGNCECDP Clone()
	{
		return new OMOAGNCECDP(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(OMOAGNCECDP FAGMGGJEEDO)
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
		if (HGNEHDNOFMH != FAGMGGJEEDO.HGNEHDNOFMH)
		{
			return false;
		}
		if (AEMIODFJKKJ != FAGMGGJEEDO.AEMIODFJKKJ)
		{
			return false;
		}
		if (AGGCOGFMJDJ != FAGMGGJEEDO.AGGCOGFMJDJ)
		{
			return false;
		}
		if (FMIAOAPFKHC != FAGMGGJEEDO.FMIAOAPFKHC)
		{
			return false;
		}
		if (HHNPNGGLDHK != FAGMGGJEEDO.HHNPNGGLDHK)
		{
			return false;
		}
		if (!COLABIBCIOP.Equals(FAGMGGJEEDO.COLABIBCIOP))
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
		if (HGNEHDNOFMH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HGNEHDNOFMH);
		}
		if (AEMIODFJKKJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AEMIODFJKKJ);
		}
		if (AGGCOGFMJDJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AGGCOGFMJDJ);
		}
		if (FMIAOAPFKHC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FMIAOAPFKHC);
		}
		if (HHNPNGGLDHK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HHNPNGGLDHK);
		}
		return num + COLABIBCIOP.CalculateSize(OLHJLPONLFM);
	}

	[DebuggerNonUserCode]
	public OMOAGNCECDP()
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
		if (HGNEHDNOFMH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(HGNEHDNOFMH);
		}
		if (AEMIODFJKKJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(AEMIODFJKKJ);
		}
		if (AGGCOGFMJDJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(AGGCOGFMJDJ);
		}
		if (FMIAOAPFKHC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(FMIAOAPFKHC);
		}
		if (HHNPNGGLDHK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(HHNPNGGLDHK);
		}
		COLABIBCIOP.WriteTo(PIDKCNDGKEF, OLHJLPONLFM);
	}
}
