using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KDBMMHFJHPO : FNJFJGIKAEC, IMessage<KDBMMHFJHPO>, IMessage, IEquatable<KDBMMHFJHPO>, IDeepCloneable<KDBMMHFJHPO>
{
	private static readonly MessageParser<KDBMMHFJHPO> MMNJJHHIGGP = new MessageParser<KDBMMHFJHPO>(() => new KDBMMHFJHPO());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int PHNCBOKILEF = 2;

	private string ICEJGMCDNAD = "";

	public const int CMCHJEIKGDD = 3;

	private uint LNCOCNKBGHC;

	public const int EOONIDLKKKI = 4;

	private static readonly FieldCodec<string> OLHJLPONLFM = FieldCodec.ForString(34u);

	private readonly RepeatedField<string> COLABIBCIOP = new RepeatedField<string>();

	public const int CCBFJGJCHBN = 5;

	private uint GMIPOBICKMA;

	public const int LEJOIPHKOHM = 6;

	private uint IGMOAJMJOND;

	[DebuggerNonUserCode]
	public static MessageParser<KDBMMHFJHPO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AudioModelReflection.Descriptor.MessageTypes.get_Item(0);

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

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string FPGEFLMBLHH => AEMIODFJKKJ;

	public uint BLFHCKIEJKM => HHNPNGGLDHK;

	public RepeatedField<string> DNKFFIHDCNP => CHEAELPIOAD;

	public uint KPADBLELODA => AGGCOGFMJDJ;

	public uint BBJNAOOGEPD => FMIAOAPFKHC;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KDBMMHFJHPO);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (AEMIODFJKKJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(AEMIODFJKKJ);
		}
		if (HHNPNGGLDHK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(HHNPNGGLDHK);
		}
		COLABIBCIOP.WriteTo(PIDKCNDGKEF, OLHJLPONLFM);
		if (AGGCOGFMJDJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(AGGCOGFMJDJ);
		}
		if (FMIAOAPFKHC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(FMIAOAPFKHC);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KDBMMHFJHPO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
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
			if (FAGMGGJEEDO.AGGCOGFMJDJ != 0)
			{
				AGGCOGFMJDJ = FAGMGGJEEDO.AGGCOGFMJDJ;
			}
			if (FAGMGGJEEDO.FMIAOAPFKHC != 0)
			{
				FMIAOAPFKHC = FAGMGGJEEDO.FMIAOAPFKHC;
			}
		}
	}

	[DebuggerNonUserCode]
	public KDBMMHFJHPO(KDBMMHFJHPO FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		ICEJGMCDNAD = FAGMGGJEEDO.ICEJGMCDNAD;
		LNCOCNKBGHC = FAGMGGJEEDO.LNCOCNKBGHC;
		COLABIBCIOP = FAGMGGJEEDO.COLABIBCIOP.Clone();
		GMIPOBICKMA = FAGMGGJEEDO.GMIPOBICKMA;
		IGMOAJMJOND = FAGMGGJEEDO.IGMOAJMJOND;
	}

	[DebuggerNonUserCode]
	public KDBMMHFJHPO Clone()
	{
		return new KDBMMHFJHPO(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (AEMIODFJKKJ.Length != 0)
		{
			num ^= AEMIODFJKKJ.GetHashCode();
		}
		if (HHNPNGGLDHK != 0)
		{
			num ^= HHNPNGGLDHK.GetHashCode();
		}
		num ^= COLABIBCIOP.GetHashCode();
		if (AGGCOGFMJDJ != 0)
		{
			num ^= AGGCOGFMJDJ.GetHashCode();
		}
		if (FMIAOAPFKHC != 0)
		{
			num ^= FMIAOAPFKHC.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (AEMIODFJKKJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AEMIODFJKKJ);
		}
		if (HHNPNGGLDHK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HHNPNGGLDHK);
		}
		num += COLABIBCIOP.CalculateSize(OLHJLPONLFM);
		if (AGGCOGFMJDJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AGGCOGFMJDJ);
		}
		if (FMIAOAPFKHC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FMIAOAPFKHC);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public KDBMMHFJHPO()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(KDBMMHFJHPO FAGMGGJEEDO)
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
		if (AGGCOGFMJDJ != FAGMGGJEEDO.AGGCOGFMJDJ)
		{
			return false;
		}
		if (FMIAOAPFKHC != FAGMGGJEEDO.FMIAOAPFKHC)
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
			case 18u:
				AEMIODFJKKJ = NJLELAOLJLP.ReadString();
				break;
			case 24u:
				HHNPNGGLDHK = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				COLABIBCIOP.AddEntriesFrom(NJLELAOLJLP, OLHJLPONLFM);
				break;
			case 40u:
				AGGCOGFMJDJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				FMIAOAPFKHC = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}
}
