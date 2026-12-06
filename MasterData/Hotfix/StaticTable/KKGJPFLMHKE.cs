using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KKGJPFLMHKE : FNJFJGIKAEC, IMessage<KKGJPFLMHKE>, IMessage, IEquatable<KKGJPFLMHKE>, IDeepCloneable<KKGJPFLMHKE>
{
	private static readonly MessageParser<KKGJPFLMHKE> MMNJJHHIGGP = new MessageParser<KKGJPFLMHKE>(() => new KKGJPFLMHKE());

	public const int MIEOHHEGMIH = 1;

	private uint NHAPGKCAHED;

	public const int PGEBIDDMLBP = 2;

	private uint FJNIOCBBOJI;

	public const int PHNCBOKILEF = 3;

	private string ICEJGMCDNAD = "";

	public const int CMCHJEIKGDD = 4;

	private uint LNCOCNKBGHC;

	public const int EOONIDLKKKI = 5;

	private static readonly FieldCodec<string> OLHJLPONLFM = FieldCodec.ForString(42u);

	private readonly RepeatedField<string> COLABIBCIOP = new RepeatedField<string>();

	[DebuggerNonUserCode]
	public static MessageParser<KKGJPFLMHKE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AudioQuoteEnemyReflection.Descriptor.MessageTypes.get_Item(0);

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

	public uint BLFHCKIEJKM => HHNPNGGLDHK;

	public RepeatedField<string> DNKFFIHDCNP => CHEAELPIOAD;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KKGJPFLMHKE FAGMGGJEEDO)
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
			if (FAGMGGJEEDO.HHNPNGGLDHK != 0)
			{
				HHNPNGGLDHK = FAGMGGJEEDO.HHNPNGGLDHK;
			}
			COLABIBCIOP.Add(FAGMGGJEEDO.COLABIBCIOP);
		}
	}

	[DebuggerNonUserCode]
	public KKGJPFLMHKE Clone()
	{
		return new KKGJPFLMHKE(this);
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
		if (HHNPNGGLDHK != 0)
		{
			num ^= HHNPNGGLDHK.GetHashCode();
		}
		return num ^ COLABIBCIOP.GetHashCode();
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
		if (HHNPNGGLDHK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HHNPNGGLDHK);
		}
		return num + COLABIBCIOP.CalculateSize(OLHJLPONLFM);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public bool Equals(KKGJPFLMHKE FAGMGGJEEDO)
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
				HHNPNGGLDHK = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				COLABIBCIOP.AddEntriesFrom(NJLELAOLJLP, OLHJLPONLFM);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KKGJPFLMHKE);
	}

	[DebuggerNonUserCode]
	public KKGJPFLMHKE()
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
		if (HHNPNGGLDHK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(HHNPNGGLDHK);
		}
		COLABIBCIOP.WriteTo(PIDKCNDGKEF, OLHJLPONLFM);
	}

	[DebuggerNonUserCode]
	public KKGJPFLMHKE(KKGJPFLMHKE FAGMGGJEEDO)
		: this()
	{
		NHAPGKCAHED = FAGMGGJEEDO.NHAPGKCAHED;
		FJNIOCBBOJI = FAGMGGJEEDO.FJNIOCBBOJI;
		ICEJGMCDNAD = FAGMGGJEEDO.ICEJGMCDNAD;
		LNCOCNKBGHC = FAGMGGJEEDO.LNCOCNKBGHC;
		COLABIBCIOP = FAGMGGJEEDO.COLABIBCIOP.Clone();
	}
}
