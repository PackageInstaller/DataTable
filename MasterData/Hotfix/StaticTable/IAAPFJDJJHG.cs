using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IAAPFJDJJHG : FNJFJGIKAEC, IMessage<IAAPFJDJJHG>, IMessage, IEquatable<IAAPFJDJJHG>, IDeepCloneable<IAAPFJDJJHG>
{
	private static readonly MessageParser<IAAPFJDJJHG> MMNJJHHIGGP = new MessageParser<IAAPFJDJJHG>(() => new IAAPFJDJJHG());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GHLPGLMLKEG = 2;

	private uint AFIEKLAFENK;

	public const int OFGOOIGPMIF = 3;

	private uint JICBKICBPIK;

	public const int CKKJNFPOIEF = 4;

	private uint DEMNKNDBLGH;

	public const int BDPHBICFLCD = 5;

	private static readonly FieldCodec<uint> FENAFLEIKHC = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> EKOBENDFMKG = new RepeatedField<uint>();

	public const int HKKKCBGPEBO = 6;

	private uint FEJJBALAEIF;

	public const int FNKDDKGPJEL = 7;

	private uint AKBIGCNELEF;

	public const int LKGPCBMECIK = 8;

	private static readonly FieldCodec<uint> MBNEMDBELHC = FieldCodec.ForUInt32(66u);

	private readonly RepeatedField<uint> BCFMFJBJENC = new RepeatedField<uint>();

	public const int PNEAHHBBKEA = 9;

	private static readonly MapField<uint, string>.Codec FHEELEOKNBA = new MapField<uint, string>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForString(18u), 74u);

	private readonly MapField<uint, string> ABEHDNLCHEE = new MapField<uint, string>();

	[DebuggerNonUserCode]
	public static MessageParser<IAAPFJDJJHG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyTutorialGroupReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint APCHGALNNDA
	{
		get
		{
			return AFIEKLAFENK;
		}
		set
		{
			AFIEKLAFENK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint ADDKIGDKKCA
	{
		get
		{
			return JICBKICBPIK;
		}
		set
		{
			JICBKICBPIK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint AMAINBNGKAK
	{
		get
		{
			return DEMNKNDBLGH;
		}
		set
		{
			DEMNKNDBLGH = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> KDPIDPNJOOL => EKOBENDFMKG;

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
	public RepeatedField<uint> KBOHHHCGPCA => BCFMFJBJENC;

	[DebuggerNonUserCode]
	public MapField<uint, string> DKOJADDAGII => ABEHDNLCHEE;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint FOMFAONJJPG => APCHGALNNDA;

	public uint IPGDKBBHHFL => ADDKIGDKKCA;

	public uint FJPEDDJOIPP => AMAINBNGKAK;

	public RepeatedField<uint> NEJIHEOAKGJ => KDPIDPNJOOL;

	public uint OFEAMDIDEMG => GMMDDKGEFAI;

	public uint BENJNNMJKNG => MEMPOFNAOKJ;

	public RepeatedField<uint> FALLDMFEAMH => KBOHHHCGPCA;

	public MapField<uint, string> BIFFNDEELNO => DKOJADDAGII;

	[DebuggerNonUserCode]
	public bool Equals(IAAPFJDJJHG FAGMGGJEEDO)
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
		if (APCHGALNNDA != FAGMGGJEEDO.APCHGALNNDA)
		{
			return false;
		}
		if (ADDKIGDKKCA != FAGMGGJEEDO.ADDKIGDKKCA)
		{
			return false;
		}
		if (AMAINBNGKAK != FAGMGGJEEDO.AMAINBNGKAK)
		{
			return false;
		}
		if (!EKOBENDFMKG.Equals(FAGMGGJEEDO.EKOBENDFMKG))
		{
			return false;
		}
		if (GMMDDKGEFAI != FAGMGGJEEDO.GMMDDKGEFAI)
		{
			return false;
		}
		if (MEMPOFNAOKJ != FAGMGGJEEDO.MEMPOFNAOKJ)
		{
			return false;
		}
		if (!BCFMFJBJENC.Equals(FAGMGGJEEDO.BCFMFJBJENC))
		{
			return false;
		}
		if (!DKOJADDAGII.Equals(FAGMGGJEEDO.DKOJADDAGII))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IAAPFJDJJHG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.APCHGALNNDA != 0)
			{
				APCHGALNNDA = FAGMGGJEEDO.APCHGALNNDA;
			}
			if (FAGMGGJEEDO.ADDKIGDKKCA != 0)
			{
				ADDKIGDKKCA = FAGMGGJEEDO.ADDKIGDKKCA;
			}
			if (FAGMGGJEEDO.AMAINBNGKAK != 0)
			{
				AMAINBNGKAK = FAGMGGJEEDO.AMAINBNGKAK;
			}
			EKOBENDFMKG.Add(FAGMGGJEEDO.EKOBENDFMKG);
			if (FAGMGGJEEDO.GMMDDKGEFAI != 0)
			{
				GMMDDKGEFAI = FAGMGGJEEDO.GMMDDKGEFAI;
			}
			if (FAGMGGJEEDO.MEMPOFNAOKJ != 0)
			{
				MEMPOFNAOKJ = FAGMGGJEEDO.MEMPOFNAOKJ;
			}
			BCFMFJBJENC.Add(FAGMGGJEEDO.BCFMFJBJENC);
			ABEHDNLCHEE.Add(FAGMGGJEEDO.ABEHDNLCHEE);
		}
	}

	[DebuggerNonUserCode]
	public IAAPFJDJJHG Clone()
	{
		return new IAAPFJDJJHG(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IAAPFJDJJHG);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (APCHGALNNDA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(APCHGALNNDA);
		}
		if (ADDKIGDKKCA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(ADDKIGDKKCA);
		}
		if (AMAINBNGKAK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(AMAINBNGKAK);
		}
		EKOBENDFMKG.WriteTo(PIDKCNDGKEF, FENAFLEIKHC);
		if (GMMDDKGEFAI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(GMMDDKGEFAI);
		}
		if (MEMPOFNAOKJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(MEMPOFNAOKJ);
		}
		BCFMFJBJENC.WriteTo(PIDKCNDGKEF, MBNEMDBELHC);
		ABEHDNLCHEE.WriteTo(PIDKCNDGKEF, FHEELEOKNBA);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public IAAPFJDJJHG(IAAPFJDJJHG FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		AFIEKLAFENK = FAGMGGJEEDO.AFIEKLAFENK;
		JICBKICBPIK = FAGMGGJEEDO.JICBKICBPIK;
		DEMNKNDBLGH = FAGMGGJEEDO.DEMNKNDBLGH;
		EKOBENDFMKG = FAGMGGJEEDO.EKOBENDFMKG.Clone();
		FEJJBALAEIF = FAGMGGJEEDO.FEJJBALAEIF;
		AKBIGCNELEF = FAGMGGJEEDO.AKBIGCNELEF;
		BCFMFJBJENC = FAGMGGJEEDO.BCFMFJBJENC.Clone();
		ABEHDNLCHEE = FAGMGGJEEDO.ABEHDNLCHEE.Clone();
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
				APCHGALNNDA = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				ADDKIGDKKCA = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				AMAINBNGKAK = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
			case 42u:
				EKOBENDFMKG.AddEntriesFrom(NJLELAOLJLP, FENAFLEIKHC);
				break;
			case 48u:
				GMMDDKGEFAI = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				MEMPOFNAOKJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
			case 66u:
				BCFMFJBJENC.AddEntriesFrom(NJLELAOLJLP, MBNEMDBELHC);
				break;
			case 74u:
				ABEHDNLCHEE.AddEntriesFrom(NJLELAOLJLP, FHEELEOKNBA);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public IAAPFJDJJHG()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (APCHGALNNDA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(APCHGALNNDA);
		}
		if (ADDKIGDKKCA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ADDKIGDKKCA);
		}
		if (AMAINBNGKAK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AMAINBNGKAK);
		}
		num += EKOBENDFMKG.CalculateSize(FENAFLEIKHC);
		if (GMMDDKGEFAI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GMMDDKGEFAI);
		}
		if (MEMPOFNAOKJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MEMPOFNAOKJ);
		}
		num += BCFMFJBJENC.CalculateSize(MBNEMDBELHC);
		return num + ABEHDNLCHEE.CalculateSize(FHEELEOKNBA);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (APCHGALNNDA != 0)
		{
			num ^= APCHGALNNDA.GetHashCode();
		}
		if (ADDKIGDKKCA != 0)
		{
			num ^= ADDKIGDKKCA.GetHashCode();
		}
		if (AMAINBNGKAK != 0)
		{
			num ^= AMAINBNGKAK.GetHashCode();
		}
		num ^= EKOBENDFMKG.GetHashCode();
		if (GMMDDKGEFAI != 0)
		{
			num ^= GMMDDKGEFAI.GetHashCode();
		}
		if (MEMPOFNAOKJ != 0)
		{
			num ^= MEMPOFNAOKJ.GetHashCode();
		}
		num ^= BCFMFJBJENC.GetHashCode();
		return num ^ DKOJADDAGII.GetHashCode();
	}
}
