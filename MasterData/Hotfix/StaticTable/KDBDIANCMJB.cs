using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KDBDIANCMJB : FNJFJGIKAEC, IMessage<KDBDIANCMJB>, IMessage, IEquatable<KDBDIANCMJB>, IDeepCloneable<KDBDIANCMJB>
{
	private static readonly MessageParser<KDBDIANCMJB> MMNJJHHIGGP = new MessageParser<KDBDIANCMJB>(() => new KDBDIANCMJB());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int IOLHKMLNEGA = 3;

	private static readonly FieldCodec<uint> CGLFEFGAKME = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> JNHJMHNNABA = new RepeatedField<uint>();

	public const int AKGOOAPGBFM = 4;

	private static readonly FieldCodec<uint> BHMODCJNLIP = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> LCPJJCCBDIH = new RepeatedField<uint>();

	public const int HKBAGNLBKME = 5;

	private static readonly FieldCodec<uint> OIGOAOPIBNC = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> KIBAFJJJCKC = new RepeatedField<uint>();

	public const int HKLELLBJJIJ = 6;

	private static readonly FieldCodec<uint> JDJGGNINDMF = FieldCodec.ForUInt32(50u);

	private readonly RepeatedField<uint> EFNPLDPDBEL = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<KDBDIANCMJB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SupportPresetReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI MOLMKCBPIAH
	{
		get
		{
			return BIEBIKNGKIC;
		}
		set
		{
			BIEBIKNGKIC = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> MHLDOJEEPEP => JNHJMHNNABA;

	[DebuggerNonUserCode]
	public RepeatedField<uint> GFPOIPFEHIG => LCPJJCCBDIH;

	[DebuggerNonUserCode]
	public RepeatedField<uint> LDLBEBOLIDH => KIBAFJJJCKC;

	[DebuggerNonUserCode]
	public RepeatedField<uint> OPPJLAANDMD => EFNPLDPDBEL;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public RepeatedField<uint> KDDJFNCBJPI => MHLDOJEEPEP;

	public RepeatedField<uint> IMICBLGPBDB => GFPOIPFEHIG;

	public RepeatedField<uint> BENAIGGFCKN => LDLBEBOLIDH;

	public RepeatedField<uint> EFKLPICPEEE => OPPJLAANDMD;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		num ^= JNHJMHNNABA.GetHashCode();
		num ^= LCPJJCCBDIH.GetHashCode();
		num ^= KIBAFJJJCKC.GetHashCode();
		return num ^ EFNPLDPDBEL.GetHashCode();
	}

	[DebuggerNonUserCode]
	public KDBDIANCMJB()
	{
	}

	[DebuggerNonUserCode]
	public KDBDIANCMJB Clone()
	{
		return new KDBDIANCMJB(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public KDBDIANCMJB(KDBDIANCMJB FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		JNHJMHNNABA = FAGMGGJEEDO.JNHJMHNNABA.Clone();
		LCPJJCCBDIH = FAGMGGJEEDO.LCPJJCCBDIH.Clone();
		KIBAFJJJCKC = FAGMGGJEEDO.KIBAFJJJCKC.Clone();
		EFNPLDPDBEL = FAGMGGJEEDO.EFNPLDPDBEL.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KDBDIANCMJB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		JNHJMHNNABA.Add(FAGMGGJEEDO.JNHJMHNNABA);
		LCPJJCCBDIH.Add(FAGMGGJEEDO.LCPJJCCBDIH);
		KIBAFJJJCKC.Add(FAGMGGJEEDO.KIBAFJJJCKC);
		EFNPLDPDBEL.Add(FAGMGGJEEDO.EFNPLDPDBEL);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		num += JNHJMHNNABA.CalculateSize(CGLFEFGAKME);
		num += LCPJJCCBDIH.CalculateSize(BHMODCJNLIP);
		num += KIBAFJJJCKC.CalculateSize(OIGOAOPIBNC);
		return num + EFNPLDPDBEL.CalculateSize(JDJGGNINDMF);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		JNHJMHNNABA.WriteTo(PIDKCNDGKEF, CGLFEFGAKME);
		LCPJJCCBDIH.WriteTo(PIDKCNDGKEF, BHMODCJNLIP);
		KIBAFJJJCKC.WriteTo(PIDKCNDGKEF, OIGOAOPIBNC);
		EFNPLDPDBEL.WriteTo(PIDKCNDGKEF, JDJGGNINDMF);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public bool Equals(KDBDIANCMJB FAGMGGJEEDO)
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
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (!JNHJMHNNABA.Equals(FAGMGGJEEDO.JNHJMHNNABA))
		{
			return false;
		}
		if (!LCPJJCCBDIH.Equals(FAGMGGJEEDO.LCPJJCCBDIH))
		{
			return false;
		}
		if (!KIBAFJJJCKC.Equals(FAGMGGJEEDO.KIBAFJJJCKC))
		{
			return false;
		}
		if (!EFNPLDPDBEL.Equals(FAGMGGJEEDO.EFNPLDPDBEL))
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
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 24u:
			case 26u:
				JNHJMHNNABA.AddEntriesFrom(NJLELAOLJLP, CGLFEFGAKME);
				break;
			case 32u:
			case 34u:
				LCPJJCCBDIH.AddEntriesFrom(NJLELAOLJLP, BHMODCJNLIP);
				break;
			case 40u:
			case 42u:
				KIBAFJJJCKC.AddEntriesFrom(NJLELAOLJLP, OIGOAOPIBNC);
				break;
			case 48u:
			case 50u:
				EFNPLDPDBEL.AddEntriesFrom(NJLELAOLJLP, JDJGGNINDMF);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KDBDIANCMJB);
	}
}
