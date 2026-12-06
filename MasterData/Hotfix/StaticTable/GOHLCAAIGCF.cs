using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GOHLCAAIGCF : FNJFJGIKAEC, IMessage<GOHLCAAIGCF>, IMessage, IEquatable<GOHLCAAIGCF>, IDeepCloneable<GOHLCAAIGCF>
{
	private static readonly MessageParser<GOHLCAAIGCF> MMNJJHHIGGP = new MessageParser<GOHLCAAIGCF>(() => new GOHLCAAIGCF());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int IKMAALEJAJO = 2;

	private static readonly FieldCodec<uint> LAEGAEBALGE = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> FHNHHMKHFDL = new RepeatedField<uint>();

	public const int NKEPCFJAMND = 3;

	private uint OKCHCNNDCKI;

	public const int GDHDEDOJMNB = 4;

	private uint BIFOIGICGJG;

	public const int BGCJMPKGGAH = 5;

	private uint ALFEJOPFBCK;

	[DebuggerNonUserCode]
	public static MessageParser<GOHLCAAIGCF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EventDispatchConfigReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<uint> NCJEBBJBGDG => FHNHHMKHFDL;

	[DebuggerNonUserCode]
	public uint JMGNAHEIBLN
	{
		get
		{
			return OKCHCNNDCKI;
		}
		set
		{
			OKCHCNNDCKI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MFBIJCHNECN
	{
		get
		{
			return BIFOIGICGJG;
		}
		set
		{
			BIFOIGICGJG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint ABHFCJLDEKI
	{
		get
		{
			return ALFEJOPFBCK;
		}
		set
		{
			ALFEJOPFBCK = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public RepeatedField<uint> BGDKPFLMGCN => NCJEBBJBGDG;

	public uint NHEMKDMMPNI => JMGNAHEIBLN;

	public uint HLMNJGHCPKJ => MFBIJCHNECN;

	public uint IIDPCLFMLNB => ABHFCJLDEKI;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		num += FHNHHMKHFDL.CalculateSize(LAEGAEBALGE);
		if (JMGNAHEIBLN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JMGNAHEIBLN);
		}
		if (MFBIJCHNECN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MFBIJCHNECN);
		}
		if (ABHFCJLDEKI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ABHFCJLDEKI);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(GOHLCAAIGCF FAGMGGJEEDO)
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
		if (!FHNHHMKHFDL.Equals(FAGMGGJEEDO.FHNHHMKHFDL))
		{
			return false;
		}
		if (JMGNAHEIBLN != FAGMGGJEEDO.JMGNAHEIBLN)
		{
			return false;
		}
		if (MFBIJCHNECN != FAGMGGJEEDO.MFBIJCHNECN)
		{
			return false;
		}
		if (ABHFCJLDEKI != FAGMGGJEEDO.ABHFCJLDEKI)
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

	[DebuggerNonUserCode]
	public void MergeFrom(GOHLCAAIGCF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			FHNHHMKHFDL.Add(FAGMGGJEEDO.FHNHHMKHFDL);
			if (FAGMGGJEEDO.JMGNAHEIBLN != 0)
			{
				JMGNAHEIBLN = FAGMGGJEEDO.JMGNAHEIBLN;
			}
			if (FAGMGGJEEDO.MFBIJCHNECN != 0)
			{
				MFBIJCHNECN = FAGMGGJEEDO.MFBIJCHNECN;
			}
			if (FAGMGGJEEDO.ABHFCJLDEKI != 0)
			{
				ABHFCJLDEKI = FAGMGGJEEDO.ABHFCJLDEKI;
			}
		}
	}

	[DebuggerNonUserCode]
	public GOHLCAAIGCF(GOHLCAAIGCF FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		FHNHHMKHFDL = FAGMGGJEEDO.FHNHHMKHFDL.Clone();
		OKCHCNNDCKI = FAGMGGJEEDO.OKCHCNNDCKI;
		BIFOIGICGJG = FAGMGGJEEDO.BIFOIGICGJG;
		ALFEJOPFBCK = FAGMGGJEEDO.ALFEJOPFBCK;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		FHNHHMKHFDL.WriteTo(PIDKCNDGKEF, LAEGAEBALGE);
		if (JMGNAHEIBLN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(JMGNAHEIBLN);
		}
		if (MFBIJCHNECN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(MFBIJCHNECN);
		}
		if (ABHFCJLDEKI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(ABHFCJLDEKI);
		}
	}

	[DebuggerNonUserCode]
	public GOHLCAAIGCF()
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
			case 18u:
				FHNHHMKHFDL.AddEntriesFrom(NJLELAOLJLP, LAEGAEBALGE);
				break;
			case 24u:
				JMGNAHEIBLN = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				MFBIJCHNECN = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				ABHFCJLDEKI = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		num ^= FHNHHMKHFDL.GetHashCode();
		if (JMGNAHEIBLN != 0)
		{
			num ^= JMGNAHEIBLN.GetHashCode();
		}
		if (MFBIJCHNECN != 0)
		{
			num ^= MFBIJCHNECN.GetHashCode();
		}
		if (ABHFCJLDEKI != 0)
		{
			num ^= ABHFCJLDEKI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public GOHLCAAIGCF Clone()
	{
		return new GOHLCAAIGCF(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GOHLCAAIGCF);
	}
}
