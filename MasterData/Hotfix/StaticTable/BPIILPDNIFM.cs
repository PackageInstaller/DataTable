using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BPIILPDNIFM : FNJFJGIKAEC, IMessage<BPIILPDNIFM>, IMessage, IEquatable<BPIILPDNIFM>, IDeepCloneable<BPIILPDNIFM>
{
	private static readonly MessageParser<BPIILPDNIFM> MMNJJHHIGGP = new MessageParser<BPIILPDNIFM>(() => new BPIILPDNIFM());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int LPDMKABEHLJ = 2;

	private uint PPEKMLDDNND;

	public const int BEHPBBFNDMO = 3;

	private uint LKELOPHJIEH;

	public const int ALODHOIHHLN = 4;

	private uint NJPKMOIPKNI;

	public const int ANMFHBBNCNJ = 5;

	private uint JELBAAGDCMK;

	public const int JCPFIHABGJF = 6;

	private uint EBCFFIJJPBG;

	public const int OLPDALCJKNE = 7;

	private static readonly FieldCodec<uint> PCAEHABHGJL = FieldCodec.ForUInt32(58u);

	private readonly RepeatedField<uint> KLKCDMIBJFF = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<BPIILPDNIFM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Rouge2PresetReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint GEHDGIPELJC
	{
		get
		{
			return LKELOPHJIEH;
		}
		set
		{
			LKELOPHJIEH = value;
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
	public uint LJOIKMOOJBD
	{
		get
		{
			return JELBAAGDCMK;
		}
		set
		{
			JELBAAGDCMK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FMGBEOFMIDM
	{
		get
		{
			return EBCFFIJJPBG;
		}
		set
		{
			EBCFFIJJPBG = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> DCHNJLEMICN => KLKCDMIBJFF;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint KOPEKKOAHAD => OMPKIALFHKL;

	public uint MFEDIPDEJIO => GEHDGIPELJC;

	public uint BCIJLMDILFL => MGHHIKEPMBM;

	public uint PNBLDENEGLI => LJOIKMOOJBD;

	public uint PLBJLNMMDCI => FMGBEOFMIDM;

	public RepeatedField<uint> LMOCFCKKJEK => DCHNJLEMICN;

	[DebuggerNonUserCode]
	public BPIILPDNIFM Clone()
	{
		return new BPIILPDNIFM(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BPIILPDNIFM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.OMPKIALFHKL != 0)
			{
				OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
			}
			if (FAGMGGJEEDO.GEHDGIPELJC != 0)
			{
				GEHDGIPELJC = FAGMGGJEEDO.GEHDGIPELJC;
			}
			if (FAGMGGJEEDO.MGHHIKEPMBM != 0)
			{
				MGHHIKEPMBM = FAGMGGJEEDO.MGHHIKEPMBM;
			}
			if (FAGMGGJEEDO.LJOIKMOOJBD != 0)
			{
				LJOIKMOOJBD = FAGMGGJEEDO.LJOIKMOOJBD;
			}
			if (FAGMGGJEEDO.FMGBEOFMIDM != 0)
			{
				FMGBEOFMIDM = FAGMGGJEEDO.FMGBEOFMIDM;
			}
			KLKCDMIBJFF.Add(FAGMGGJEEDO.KLKCDMIBJFF);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(BPIILPDNIFM FAGMGGJEEDO)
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
		if (GEHDGIPELJC != FAGMGGJEEDO.GEHDGIPELJC)
		{
			return false;
		}
		if (MGHHIKEPMBM != FAGMGGJEEDO.MGHHIKEPMBM)
		{
			return false;
		}
		if (LJOIKMOOJBD != FAGMGGJEEDO.LJOIKMOOJBD)
		{
			return false;
		}
		if (FMGBEOFMIDM != FAGMGGJEEDO.FMGBEOFMIDM)
		{
			return false;
		}
		if (!KLKCDMIBJFF.Equals(FAGMGGJEEDO.KLKCDMIBJFF))
		{
			return false;
		}
		return true;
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
		if (GEHDGIPELJC != 0)
		{
			num ^= GEHDGIPELJC.GetHashCode();
		}
		if (MGHHIKEPMBM != 0)
		{
			num ^= MGHHIKEPMBM.GetHashCode();
		}
		if (LJOIKMOOJBD != 0)
		{
			num ^= LJOIKMOOJBD.GetHashCode();
		}
		if (FMGBEOFMIDM != 0)
		{
			num ^= FMGBEOFMIDM.GetHashCode();
		}
		return num ^ KLKCDMIBJFF.GetHashCode();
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
		if (GEHDGIPELJC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GEHDGIPELJC);
		}
		if (MGHHIKEPMBM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MGHHIKEPMBM);
		}
		if (LJOIKMOOJBD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LJOIKMOOJBD);
		}
		if (FMGBEOFMIDM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FMGBEOFMIDM);
		}
		return num + KLKCDMIBJFF.CalculateSize(PCAEHABHGJL);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BPIILPDNIFM);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public BPIILPDNIFM(BPIILPDNIFM FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		LKELOPHJIEH = FAGMGGJEEDO.LKELOPHJIEH;
		NJPKMOIPKNI = FAGMGGJEEDO.NJPKMOIPKNI;
		JELBAAGDCMK = FAGMGGJEEDO.JELBAAGDCMK;
		EBCFFIJJPBG = FAGMGGJEEDO.EBCFFIJJPBG;
		KLKCDMIBJFF = FAGMGGJEEDO.KLKCDMIBJFF.Clone();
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
		if (GEHDGIPELJC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(GEHDGIPELJC);
		}
		if (MGHHIKEPMBM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(MGHHIKEPMBM);
		}
		if (LJOIKMOOJBD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(LJOIKMOOJBD);
		}
		if (FMGBEOFMIDM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(FMGBEOFMIDM);
		}
		KLKCDMIBJFF.WriteTo(PIDKCNDGKEF, PCAEHABHGJL);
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
			case 24u:
				GEHDGIPELJC = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				MGHHIKEPMBM = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				LJOIKMOOJBD = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				FMGBEOFMIDM = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
			case 58u:
				KLKCDMIBJFF.AddEntriesFrom(NJLELAOLJLP, PCAEHABHGJL);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public BPIILPDNIFM()
	{
	}
}
