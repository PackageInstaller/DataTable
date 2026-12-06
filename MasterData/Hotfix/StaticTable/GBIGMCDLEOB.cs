using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GBIGMCDLEOB : FNJFJGIKAEC, IMessage<GBIGMCDLEOB>, IMessage, IEquatable<GBIGMCDLEOB>, IDeepCloneable<GBIGMCDLEOB>
{
	private static readonly MessageParser<GBIGMCDLEOB> MMNJJHHIGGP = new MessageParser<GBIGMCDLEOB>(() => new GBIGMCDLEOB());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int CKKJNFPOIEF = 2;

	private static readonly FieldCodec<uint> PPBOGNKIBCN = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> DEMNKNDBLGH = new RepeatedField<uint>();

	public const int HKKKCBGPEBO = 3;

	private uint FEJJBALAEIF;

	public const int FJPIFIIGGKI = 4;

	private uint EFKCJDBHBFO;

	public const int FNKDDKGPJEL = 5;

	private uint AKBIGCNELEF;

	public const int JCOIJCNEKML = 6;

	private uint AKBFNIFMNEL;

	public const int LKGPCBMECIK = 7;

	private static readonly FieldCodec<uint> MBNEMDBELHC = FieldCodec.ForUInt32(58u);

	private readonly RepeatedField<uint> BCFMFJBJENC = new RepeatedField<uint>();

	public const int FALCMDPNNAJ = 8;

	private bool IOHEJAMMMJH;

	[DebuggerNonUserCode]
	public static MessageParser<GBIGMCDLEOB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => TutorialGroupReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<uint> AMAINBNGKAK => DEMNKNDBLGH;

	[DebuggerNonUserCode]
	public uint GMMDDKGEFAI
	{
		get
		{
			return FEJJBALAEIF;
		}
		set
		{
			FEJJBALAEIF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NBIFPAEECFE
	{
		get
		{
			return EFKCJDBHBFO;
		}
		set
		{
			EFKCJDBHBFO = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MEMPOFNAOKJ
	{
		get
		{
			return AKBIGCNELEF;
		}
		set
		{
			AKBIGCNELEF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BJOCDONIKOC
	{
		get
		{
			return AKBFNIFMNEL;
		}
		set
		{
			AKBFNIFMNEL = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> KBOHHHCGPCA => BCFMFJBJENC;

	[DebuggerNonUserCode]
	public bool AMIFGLEPMIP
	{
		get
		{
			return IOHEJAMMMJH;
		}
		set
		{
			IOHEJAMMMJH = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public RepeatedField<uint> FJPEDDJOIPP => AMAINBNGKAK;

	public uint OFEAMDIDEMG => GMMDDKGEFAI;

	public uint KABNCFELFCB => NBIFPAEECFE;

	public uint BENJNNMJKNG => MEMPOFNAOKJ;

	public uint DAIDMHIGMLB => BJOCDONIKOC;

	public RepeatedField<uint> FALLDMFEAMH => KBOHHHCGPCA;

	public bool FEKAEBDHKGC => AMIFGLEPMIP;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		num += DEMNKNDBLGH.CalculateSize(PPBOGNKIBCN);
		if (GMMDDKGEFAI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GMMDDKGEFAI);
		}
		if (NBIFPAEECFE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NBIFPAEECFE);
		}
		if (MEMPOFNAOKJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MEMPOFNAOKJ);
		}
		if (BJOCDONIKOC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJOCDONIKOC);
		}
		num += BCFMFJBJENC.CalculateSize(MBNEMDBELHC);
		if (AMIFGLEPMIP)
		{
			num += 2;
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GBIGMCDLEOB);
	}

	[DebuggerNonUserCode]
	public GBIGMCDLEOB(GBIGMCDLEOB FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		DEMNKNDBLGH = FAGMGGJEEDO.DEMNKNDBLGH.Clone();
		FEJJBALAEIF = FAGMGGJEEDO.FEJJBALAEIF;
		EFKCJDBHBFO = FAGMGGJEEDO.EFKCJDBHBFO;
		AKBIGCNELEF = FAGMGGJEEDO.AKBIGCNELEF;
		AKBFNIFMNEL = FAGMGGJEEDO.AKBFNIFMNEL;
		BCFMFJBJENC = FAGMGGJEEDO.BCFMFJBJENC.Clone();
		IOHEJAMMMJH = FAGMGGJEEDO.IOHEJAMMMJH;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(GBIGMCDLEOB FAGMGGJEEDO)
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
		if (!DEMNKNDBLGH.Equals(FAGMGGJEEDO.DEMNKNDBLGH))
		{
			return false;
		}
		if (GMMDDKGEFAI != FAGMGGJEEDO.GMMDDKGEFAI)
		{
			return false;
		}
		if (NBIFPAEECFE != FAGMGGJEEDO.NBIFPAEECFE)
		{
			return false;
		}
		if (MEMPOFNAOKJ != FAGMGGJEEDO.MEMPOFNAOKJ)
		{
			return false;
		}
		if (BJOCDONIKOC != FAGMGGJEEDO.BJOCDONIKOC)
		{
			return false;
		}
		if (!BCFMFJBJENC.Equals(FAGMGGJEEDO.BCFMFJBJENC))
		{
			return false;
		}
		if (AMIFGLEPMIP != FAGMGGJEEDO.AMIFGLEPMIP)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		DEMNKNDBLGH.WriteTo(PIDKCNDGKEF, PPBOGNKIBCN);
		if (GMMDDKGEFAI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(GMMDDKGEFAI);
		}
		if (NBIFPAEECFE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(NBIFPAEECFE);
		}
		if (MEMPOFNAOKJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(MEMPOFNAOKJ);
		}
		if (BJOCDONIKOC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(BJOCDONIKOC);
		}
		BCFMFJBJENC.WriteTo(PIDKCNDGKEF, MBNEMDBELHC);
		if (AMIFGLEPMIP)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteBool(AMIFGLEPMIP);
		}
	}

	[DebuggerNonUserCode]
	public GBIGMCDLEOB()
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
		num ^= DEMNKNDBLGH.GetHashCode();
		if (GMMDDKGEFAI != 0)
		{
			num ^= GMMDDKGEFAI.GetHashCode();
		}
		if (NBIFPAEECFE != 0)
		{
			num ^= NBIFPAEECFE.GetHashCode();
		}
		if (MEMPOFNAOKJ != 0)
		{
			num ^= MEMPOFNAOKJ.GetHashCode();
		}
		if (BJOCDONIKOC != 0)
		{
			num ^= BJOCDONIKOC.GetHashCode();
		}
		num ^= BCFMFJBJENC.GetHashCode();
		if (AMIFGLEPMIP)
		{
			num ^= AMIFGLEPMIP.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GBIGMCDLEOB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			DEMNKNDBLGH.Add(FAGMGGJEEDO.DEMNKNDBLGH);
			if (FAGMGGJEEDO.GMMDDKGEFAI != 0)
			{
				GMMDDKGEFAI = FAGMGGJEEDO.GMMDDKGEFAI;
			}
			if (FAGMGGJEEDO.NBIFPAEECFE != 0)
			{
				NBIFPAEECFE = FAGMGGJEEDO.NBIFPAEECFE;
			}
			if (FAGMGGJEEDO.MEMPOFNAOKJ != 0)
			{
				MEMPOFNAOKJ = FAGMGGJEEDO.MEMPOFNAOKJ;
			}
			if (FAGMGGJEEDO.BJOCDONIKOC != 0)
			{
				BJOCDONIKOC = FAGMGGJEEDO.BJOCDONIKOC;
			}
			BCFMFJBJENC.Add(FAGMGGJEEDO.BCFMFJBJENC);
			if (FAGMGGJEEDO.AMIFGLEPMIP)
			{
				AMIFGLEPMIP = FAGMGGJEEDO.AMIFGLEPMIP;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public GBIGMCDLEOB Clone()
	{
		return new GBIGMCDLEOB(this);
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
				DEMNKNDBLGH.AddEntriesFrom(NJLELAOLJLP, PPBOGNKIBCN);
				break;
			case 24u:
				GMMDDKGEFAI = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				NBIFPAEECFE = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				MEMPOFNAOKJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				BJOCDONIKOC = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
			case 58u:
				BCFMFJBJENC.AddEntriesFrom(NJLELAOLJLP, MBNEMDBELHC);
				break;
			case 64u:
				AMIFGLEPMIP = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}
}
