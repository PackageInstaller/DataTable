using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FOKAAFLOCFA : FNJFJGIKAEC, IMessage<FOKAAFLOCFA>, IMessage, IEquatable<FOKAAFLOCFA>, IDeepCloneable<FOKAAFLOCFA>
{
	private static readonly MessageParser<FOKAAFLOCFA> MMNJJHHIGGP = new MessageParser<FOKAAFLOCFA>(() => new FOKAAFLOCFA());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int CJABCOELAEJ = 2;

	private uint LGHBAAEICCH;

	public const int DPFDPANKCPK = 3;

	private static readonly MapField<uint, uint>.Codec KKELMGNGGEG = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 26u);

	private readonly MapField<uint, uint> HJBDMFEPMLA = new MapField<uint, uint>();

	public const int BLMHOCKOLGF = 4;

	private static readonly FieldCodec<int> AKIPBEJDCBA = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> AFPHANANCNO = new RepeatedField<int>();

	public const int KIBDOEDNEDB = 5;

	private static readonly FieldCodec<int> HFOCLAGJCHD = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> KDHGOOAADCB = new RepeatedField<int>();

	public const int MJKOOOBKBDP = 6;

	private string KCBCLDAGKAK = "";

	[DebuggerNonUserCode]
	public static MessageParser<FOKAAFLOCFA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AccumulateRechargeReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint DCCILBICMHA
	{
		get
		{
			return LGHBAAEICCH;
		}
		set
		{
			LGHBAAEICCH = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> IEJMHKIGCLA => HJBDMFEPMLA;

	[DebuggerNonUserCode]
	public RepeatedField<int> JHLFNPIDKGL => AFPHANANCNO;

	[DebuggerNonUserCode]
	public RepeatedField<int> PCOCIHNICCP => KDHGOOAADCB;

	[DebuggerNonUserCode]
	public string OMIBMHHMEMM
	{
		get
		{
			return KCBCLDAGKAK;
		}
		set
		{
			KCBCLDAGKAK = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint OJKKNAFKLLD => DCCILBICMHA;

	public MapField<uint, uint> INKFIDIJJPN => IEJMHKIGCLA;

	public RepeatedField<int> CNJBACJCCKP => JHLFNPIDKGL;

	public RepeatedField<int> KPPDLDMJKGB => PCOCIHNICCP;

	public string CKDEHPPKOEB => OMIBMHHMEMM;

	[DebuggerNonUserCode]
	public FOKAAFLOCFA()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FOKAAFLOCFA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.DCCILBICMHA != 0)
			{
				DCCILBICMHA = FAGMGGJEEDO.DCCILBICMHA;
			}
			HJBDMFEPMLA.Add(FAGMGGJEEDO.HJBDMFEPMLA);
			AFPHANANCNO.Add(FAGMGGJEEDO.AFPHANANCNO);
			KDHGOOAADCB.Add(FAGMGGJEEDO.KDHGOOAADCB);
			if (FAGMGGJEEDO.OMIBMHHMEMM.Length != 0)
			{
				OMIBMHHMEMM = FAGMGGJEEDO.OMIBMHHMEMM;
			}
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
		if (DCCILBICMHA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DCCILBICMHA);
		}
		num += HJBDMFEPMLA.CalculateSize(KKELMGNGGEG);
		num += AFPHANANCNO.CalculateSize(AKIPBEJDCBA);
		num += KDHGOOAADCB.CalculateSize(HFOCLAGJCHD);
		if (OMIBMHHMEMM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OMIBMHHMEMM);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public FOKAAFLOCFA(FOKAAFLOCFA FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		LGHBAAEICCH = FAGMGGJEEDO.LGHBAAEICCH;
		HJBDMFEPMLA = FAGMGGJEEDO.HJBDMFEPMLA.Clone();
		AFPHANANCNO = FAGMGGJEEDO.AFPHANANCNO.Clone();
		KDHGOOAADCB = FAGMGGJEEDO.KDHGOOAADCB.Clone();
		KCBCLDAGKAK = FAGMGGJEEDO.KCBCLDAGKAK;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FOKAAFLOCFA);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (DCCILBICMHA != 0)
		{
			num ^= DCCILBICMHA.GetHashCode();
		}
		num ^= IEJMHKIGCLA.GetHashCode();
		num ^= AFPHANANCNO.GetHashCode();
		num ^= KDHGOOAADCB.GetHashCode();
		if (OMIBMHHMEMM.Length != 0)
		{
			num ^= OMIBMHHMEMM.GetHashCode();
		}
		return num;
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
				DCCILBICMHA = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				HJBDMFEPMLA.AddEntriesFrom(NJLELAOLJLP, KKELMGNGGEG);
				break;
			case 32u:
			case 34u:
				AFPHANANCNO.AddEntriesFrom(NJLELAOLJLP, AKIPBEJDCBA);
				break;
			case 40u:
			case 42u:
				KDHGOOAADCB.AddEntriesFrom(NJLELAOLJLP, HFOCLAGJCHD);
				break;
			case 50u:
				OMIBMHHMEMM = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (DCCILBICMHA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(DCCILBICMHA);
		}
		HJBDMFEPMLA.WriteTo(PIDKCNDGKEF, KKELMGNGGEG);
		AFPHANANCNO.WriteTo(PIDKCNDGKEF, AKIPBEJDCBA);
		KDHGOOAADCB.WriteTo(PIDKCNDGKEF, HFOCLAGJCHD);
		if (OMIBMHHMEMM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(OMIBMHHMEMM);
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public FOKAAFLOCFA Clone()
	{
		return new FOKAAFLOCFA(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(FOKAAFLOCFA FAGMGGJEEDO)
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
		if (DCCILBICMHA != FAGMGGJEEDO.DCCILBICMHA)
		{
			return false;
		}
		if (!IEJMHKIGCLA.Equals(FAGMGGJEEDO.IEJMHKIGCLA))
		{
			return false;
		}
		if (!AFPHANANCNO.Equals(FAGMGGJEEDO.AFPHANANCNO))
		{
			return false;
		}
		if (!KDHGOOAADCB.Equals(FAGMGGJEEDO.KDHGOOAADCB))
		{
			return false;
		}
		if (OMIBMHHMEMM != FAGMGGJEEDO.OMIBMHHMEMM)
		{
			return false;
		}
		return true;
	}
}
