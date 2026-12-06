using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FHBBKBEFOKC : FNJFJGIKAEC, IMessage<FHBBKBEFOKC>, IMessage, IEquatable<FHBBKBEFOKC>, IDeepCloneable<FHBBKBEFOKC>
{
	private static readonly MessageParser<FHBBKBEFOKC> MMNJJHHIGGP = new MessageParser<FHBBKBEFOKC>(() => new FHBBKBEFOKC());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int AIILPMAIHJC = 2;

	private uint LKGNADLMBDA;

	public const int OJMEJDMMDEJ = 3;

	private uint JHHKEILDKKJ;

	public const int KDHBOPDBGIA = 4;

	private uint GKGKLFIHPIA;

	public const int CBLLODJOLPM = 5;

	private uint NMJHDDLLICL;

	public const int LGJGEALGIBK = 6;

	private static readonly FieldCodec<uint> ECOFOPBJGDK = FieldCodec.ForUInt32(50u);

	private readonly RepeatedField<uint> JCGGNJMJEHE = new RepeatedField<uint>();

	public const int LIAENAIKLMP = 7;

	private JPKBLHJDOAI EBKOAEEKBIM;

	public const int GKIDCPCHCNL = 8;

	private string HMNLEBMKEKD = "";

	public const int IFFJFOJMLGO = 9;

	private JPKBLHJDOAI PMKLPHMALJI;

	[DebuggerNonUserCode]
	public static MessageParser<FHBBKBEFOKC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => TargetPracticeStageReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint IDKCAJBPGAD
	{
		get
		{
			return LKGNADLMBDA;
		}
		set
		{
			LKGNADLMBDA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HJKHEFCHECK
	{
		get
		{
			return JHHKEILDKKJ;
		}
		set
		{
			JHHKEILDKKJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GGKHFBJKFHB
	{
		get
		{
			return GKGKLFIHPIA;
		}
		set
		{
			GKGKLFIHPIA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NCOMMHALEFA
	{
		get
		{
			return NMJHDDLLICL;
		}
		set
		{
			NMJHDDLLICL = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> OOPCDMFNNIE => JCGGNJMJEHE;

	[DebuggerNonUserCode]
	public JPKBLHJDOAI NAMLFGPIBPA
	{
		get
		{
			return EBKOAEEKBIM;
		}
		set
		{
			EBKOAEEKBIM = value;
		}
	}

	[DebuggerNonUserCode]
	public string MLFNELOEIIH
	{
		get
		{
			return HMNLEBMKEKD;
		}
		set
		{
			HMNLEBMKEKD = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI MFANLOFHILA
	{
		get
		{
			return PMKLPHMALJI;
		}
		set
		{
			PMKLPHMALJI = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint NDPDLEEFKFJ => IDKCAJBPGAD;

	public uint PJFLHOCADHE => HJKHEFCHECK;

	public uint LPBLGGIGODE => GGKHFBJKFHB;

	public uint CDEDAPAFMPH => NCOMMHALEFA;

	public RepeatedField<uint> CFPDINLKEEA => OOPCDMFNNIE;

	public JPKBLHJDOAI ILKIEMINLIB => NAMLFGPIBPA;

	public string AIONPIAJOCO => MLFNELOEIIH;

	public JPKBLHJDOAI HJJPDJPEEII => MFANLOFHILA;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FHBBKBEFOKC);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (IDKCAJBPGAD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(IDKCAJBPGAD);
		}
		if (HJKHEFCHECK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(HJKHEFCHECK);
		}
		if (GGKHFBJKFHB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(GGKHFBJKFHB);
		}
		if (NCOMMHALEFA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(NCOMMHALEFA);
		}
		JCGGNJMJEHE.WriteTo(PIDKCNDGKEF, ECOFOPBJGDK);
		if (EBKOAEEKBIM != null)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(NAMLFGPIBPA);
		}
		if (MLFNELOEIIH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(MLFNELOEIIH);
		}
		if (PMKLPHMALJI != null)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteMessage(MFANLOFHILA);
		}
	}

	[DebuggerNonUserCode]
	public FHBBKBEFOKC Clone()
	{
		return new FHBBKBEFOKC(this);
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
				IDKCAJBPGAD = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				HJKHEFCHECK = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				GGKHFBJKFHB = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				NCOMMHALEFA = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
			case 50u:
				JCGGNJMJEHE.AddEntriesFrom(NJLELAOLJLP, ECOFOPBJGDK);
				break;
			case 58u:
				if (EBKOAEEKBIM == null)
				{
					EBKOAEEKBIM = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(EBKOAEEKBIM);
				break;
			case 66u:
				MLFNELOEIIH = NJLELAOLJLP.ReadString();
				break;
			case 74u:
				if (PMKLPHMALJI == null)
				{
					PMKLPHMALJI = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(PMKLPHMALJI);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FHBBKBEFOKC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.IDKCAJBPGAD != 0)
		{
			IDKCAJBPGAD = FAGMGGJEEDO.IDKCAJBPGAD;
		}
		if (FAGMGGJEEDO.HJKHEFCHECK != 0)
		{
			HJKHEFCHECK = FAGMGGJEEDO.HJKHEFCHECK;
		}
		if (FAGMGGJEEDO.GGKHFBJKFHB != 0)
		{
			GGKHFBJKFHB = FAGMGGJEEDO.GGKHFBJKFHB;
		}
		if (FAGMGGJEEDO.NCOMMHALEFA != 0)
		{
			NCOMMHALEFA = FAGMGGJEEDO.NCOMMHALEFA;
		}
		JCGGNJMJEHE.Add(FAGMGGJEEDO.JCGGNJMJEHE);
		if (FAGMGGJEEDO.EBKOAEEKBIM != null)
		{
			if (EBKOAEEKBIM == null)
			{
				EBKOAEEKBIM = new JPKBLHJDOAI();
			}
			NAMLFGPIBPA.MergeFrom(FAGMGGJEEDO.NAMLFGPIBPA);
		}
		if (FAGMGGJEEDO.MLFNELOEIIH.Length != 0)
		{
			MLFNELOEIIH = FAGMGGJEEDO.MLFNELOEIIH;
		}
		if (FAGMGGJEEDO.PMKLPHMALJI != null)
		{
			if (PMKLPHMALJI == null)
			{
				PMKLPHMALJI = new JPKBLHJDOAI();
			}
			MFANLOFHILA.MergeFrom(FAGMGGJEEDO.MFANLOFHILA);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public FHBBKBEFOKC(FHBBKBEFOKC FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		LKGNADLMBDA = FAGMGGJEEDO.LKGNADLMBDA;
		JHHKEILDKKJ = FAGMGGJEEDO.JHHKEILDKKJ;
		GKGKLFIHPIA = FAGMGGJEEDO.GKGKLFIHPIA;
		NMJHDDLLICL = FAGMGGJEEDO.NMJHDDLLICL;
		JCGGNJMJEHE = FAGMGGJEEDO.JCGGNJMJEHE.Clone();
		NAMLFGPIBPA = ((FAGMGGJEEDO.EBKOAEEKBIM != null) ? FAGMGGJEEDO.NAMLFGPIBPA.Clone() : null);
		HMNLEBMKEKD = FAGMGGJEEDO.HMNLEBMKEKD;
		MFANLOFHILA = ((FAGMGGJEEDO.PMKLPHMALJI != null) ? FAGMGGJEEDO.MFANLOFHILA.Clone() : null);
	}

	[DebuggerNonUserCode]
	public bool Equals(FHBBKBEFOKC FAGMGGJEEDO)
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
		if (IDKCAJBPGAD != FAGMGGJEEDO.IDKCAJBPGAD)
		{
			return false;
		}
		if (HJKHEFCHECK != FAGMGGJEEDO.HJKHEFCHECK)
		{
			return false;
		}
		if (GGKHFBJKFHB != FAGMGGJEEDO.GGKHFBJKFHB)
		{
			return false;
		}
		if (NCOMMHALEFA != FAGMGGJEEDO.NCOMMHALEFA)
		{
			return false;
		}
		if (!JCGGNJMJEHE.Equals(FAGMGGJEEDO.JCGGNJMJEHE))
		{
			return false;
		}
		if (!object.Equals(NAMLFGPIBPA, FAGMGGJEEDO.NAMLFGPIBPA))
		{
			return false;
		}
		if (MLFNELOEIIH != FAGMGGJEEDO.MLFNELOEIIH)
		{
			return false;
		}
		if (!object.Equals(MFANLOFHILA, FAGMGGJEEDO.MFANLOFHILA))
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
		if (IDKCAJBPGAD != 0)
		{
			num ^= IDKCAJBPGAD.GetHashCode();
		}
		if (HJKHEFCHECK != 0)
		{
			num ^= HJKHEFCHECK.GetHashCode();
		}
		if (GGKHFBJKFHB != 0)
		{
			num ^= GGKHFBJKFHB.GetHashCode();
		}
		if (NCOMMHALEFA != 0)
		{
			num ^= NCOMMHALEFA.GetHashCode();
		}
		num ^= JCGGNJMJEHE.GetHashCode();
		if (EBKOAEEKBIM != null)
		{
			num ^= NAMLFGPIBPA.GetHashCode();
		}
		if (MLFNELOEIIH.Length != 0)
		{
			num ^= MLFNELOEIIH.GetHashCode();
		}
		if (PMKLPHMALJI != null)
		{
			num ^= MFANLOFHILA.GetHashCode();
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public FHBBKBEFOKC()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (IDKCAJBPGAD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IDKCAJBPGAD);
		}
		if (HJKHEFCHECK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HJKHEFCHECK);
		}
		if (GGKHFBJKFHB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GGKHFBJKFHB);
		}
		if (NCOMMHALEFA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NCOMMHALEFA);
		}
		num += JCGGNJMJEHE.CalculateSize(ECOFOPBJGDK);
		if (EBKOAEEKBIM != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NAMLFGPIBPA);
		}
		if (MLFNELOEIIH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MLFNELOEIIH);
		}
		if (PMKLPHMALJI != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MFANLOFHILA);
		}
		return num;
	}
}
