using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LIPMGECAFGP : FNJFJGIKAEC, IMessage<LIPMGECAFGP>, IMessage, IEquatable<LIPMGECAFGP>, IDeepCloneable<LIPMGECAFGP>
{
	private static readonly MessageParser<LIPMGECAFGP> MMNJJHHIGGP = new MessageParser<LIPMGECAFGP>(() => new LIPMGECAFGP());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int LHJCAMPLNKK = 2;

	private string NIJMCIDOGPF = "";

	public const int KGECCJOLFKJ = 3;

	private static readonly FieldCodec<int> PKEDMKJOEEK = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> FBOJMPGMMEF = new RepeatedField<int>();

	public const int CJAMGCEIMJG = 4;

	private static readonly MapField<uint, uint>.Codec GKCKHCBPKGF = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 34u);

	private readonly MapField<uint, uint> EGIIPJINFLP = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	public static MessageParser<LIPMGECAFGP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => WeaponPartCalibrationReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string GHKKEBHDKIN
	{
		get
		{
			return NIJMCIDOGPF;
		}
		set
		{
			NIJMCIDOGPF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> BEPIPHFIFIG => FBOJMPGMMEF;

	[DebuggerNonUserCode]
	public MapField<uint, uint> HMPJLNBDAGO => EGIIPJINFLP;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string EDHHFIMBJMN => GHKKEBHDKIN;

	public RepeatedField<int> LKIIHEEPJCJ => BEPIPHFIFIG;

	public MapField<uint, uint> OIODPGKGCGH => HMPJLNBDAGO;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (GHKKEBHDKIN.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(GHKKEBHDKIN);
		}
		FBOJMPGMMEF.WriteTo(PIDKCNDGKEF, PKEDMKJOEEK);
		EGIIPJINFLP.WriteTo(PIDKCNDGKEF, GKCKHCBPKGF);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (GHKKEBHDKIN.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GHKKEBHDKIN);
		}
		num += FBOJMPGMMEF.CalculateSize(PKEDMKJOEEK);
		return num + EGIIPJINFLP.CalculateSize(GKCKHCBPKGF);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LIPMGECAFGP);
	}

	[DebuggerNonUserCode]
	public LIPMGECAFGP(LIPMGECAFGP FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		NIJMCIDOGPF = FAGMGGJEEDO.NIJMCIDOGPF;
		FBOJMPGMMEF = FAGMGGJEEDO.FBOJMPGMMEF.Clone();
		EGIIPJINFLP = FAGMGGJEEDO.EGIIPJINFLP.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(LIPMGECAFGP FAGMGGJEEDO)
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
		if (GHKKEBHDKIN != FAGMGGJEEDO.GHKKEBHDKIN)
		{
			return false;
		}
		if (!FBOJMPGMMEF.Equals(FAGMGGJEEDO.FBOJMPGMMEF))
		{
			return false;
		}
		if (!HMPJLNBDAGO.Equals(FAGMGGJEEDO.HMPJLNBDAGO))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public LIPMGECAFGP Clone()
	{
		return new LIPMGECAFGP(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LIPMGECAFGP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.GHKKEBHDKIN.Length != 0)
			{
				GHKKEBHDKIN = FAGMGGJEEDO.GHKKEBHDKIN;
			}
			FBOJMPGMMEF.Add(FAGMGGJEEDO.FBOJMPGMMEF);
			EGIIPJINFLP.Add(FAGMGGJEEDO.EGIIPJINFLP);
		}
	}

	[DebuggerNonUserCode]
	public LIPMGECAFGP()
	{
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
		if (GHKKEBHDKIN.Length != 0)
		{
			num ^= GHKKEBHDKIN.GetHashCode();
		}
		num ^= FBOJMPGMMEF.GetHashCode();
		return num ^ HMPJLNBDAGO.GetHashCode();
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
				GHKKEBHDKIN = NJLELAOLJLP.ReadString();
				break;
			case 24u:
			case 26u:
				FBOJMPGMMEF.AddEntriesFrom(NJLELAOLJLP, PKEDMKJOEEK);
				break;
			case 34u:
				EGIIPJINFLP.AddEntriesFrom(NJLELAOLJLP, GKCKHCBPKGF);
				break;
			}
		}
	}
}
