using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JEFKEPJHOOI : FNJFJGIKAEC, IMessage<JEFKEPJHOOI>, IMessage, IEquatable<JEFKEPJHOOI>, IDeepCloneable<JEFKEPJHOOI>
{
	private static readonly MessageParser<JEFKEPJHOOI> MMNJJHHIGGP = new MessageParser<JEFKEPJHOOI>(() => new JEFKEPJHOOI());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int BANFGNNJHPC = 2;

	private uint IIFEOLOMCAJ;

	public const int AODDIFFPMNO = 3;

	private uint HPCCOAGJIJL;

	public const int DMBLANODMLL = 4;

	private static readonly MapField<uint, uint>.Codec HMGPNFJPKEB = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 34u);

	private readonly MapField<uint, uint> AKOBLLEIPPI = new MapField<uint, uint>();

	public const int LCCPONNLFDL = 5;

	private static readonly FieldCodec<uint> DKBFFHNJCEB = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> GGFGHKEDIDM = new RepeatedField<uint>();

	public const int AKPIAKMHGBL = 6;

	private static readonly FieldCodec<uint> PPMJONDKAMD = FieldCodec.ForUInt32(50u);

	private readonly RepeatedField<uint> JLNADDPADLD = new RepeatedField<uint>();

	public const int FPEKKBBPAHO = 7;

	private uint LDMBLOFCLAJ;

	[DebuggerNonUserCode]
	public static MessageParser<JEFKEPJHOOI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SimMenuReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint GCKODEEJDMP
	{
		get
		{
			return IIFEOLOMCAJ;
		}
		set
		{
			IIFEOLOMCAJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OFECINKCBKB
	{
		get
		{
			return HPCCOAGJIJL;
		}
		set
		{
			HPCCOAGJIJL = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> MBDABOECGJH => AKOBLLEIPPI;

	[DebuggerNonUserCode]
	public RepeatedField<uint> PJANDAKLMFD => GGFGHKEDIDM;

	[DebuggerNonUserCode]
	public RepeatedField<uint> FNAEJJEFMLJ => JLNADDPADLD;

	[DebuggerNonUserCode]
	public uint DOPIPABBOCC
	{
		get
		{
			return LDMBLOFCLAJ;
		}
		set
		{
			LDMBLOFCLAJ = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint FNFAOHNCBBG => GCKODEEJDMP;

	public uint ECBKMINKMJP => OFECINKCBKB;

	public MapField<uint, uint> KPLBBCMGMKJ => MBDABOECGJH;

	public RepeatedField<uint> LNDDNIDDPND => PJANDAKLMFD;

	public RepeatedField<uint> NKJEPGJJKPB => FNAEJJEFMLJ;

	public uint HKMHEJNCIDL => DOPIPABBOCC;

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
		if (GCKODEEJDMP != 0)
		{
			num ^= GCKODEEJDMP.GetHashCode();
		}
		if (OFECINKCBKB != 0)
		{
			num ^= OFECINKCBKB.GetHashCode();
		}
		num ^= MBDABOECGJH.GetHashCode();
		num ^= GGFGHKEDIDM.GetHashCode();
		num ^= JLNADDPADLD.GetHashCode();
		if (DOPIPABBOCC != 0)
		{
			num ^= DOPIPABBOCC.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public JEFKEPJHOOI(JEFKEPJHOOI FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		IIFEOLOMCAJ = FAGMGGJEEDO.IIFEOLOMCAJ;
		HPCCOAGJIJL = FAGMGGJEEDO.HPCCOAGJIJL;
		AKOBLLEIPPI = FAGMGGJEEDO.AKOBLLEIPPI.Clone();
		GGFGHKEDIDM = FAGMGGJEEDO.GGFGHKEDIDM.Clone();
		JLNADDPADLD = FAGMGGJEEDO.JLNADDPADLD.Clone();
		LDMBLOFCLAJ = FAGMGGJEEDO.LDMBLOFCLAJ;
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
				GCKODEEJDMP = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				OFECINKCBKB = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				AKOBLLEIPPI.AddEntriesFrom(NJLELAOLJLP, HMGPNFJPKEB);
				break;
			case 40u:
			case 42u:
				GGFGHKEDIDM.AddEntriesFrom(NJLELAOLJLP, DKBFFHNJCEB);
				break;
			case 48u:
			case 50u:
				JLNADDPADLD.AddEntriesFrom(NJLELAOLJLP, PPMJONDKAMD);
				break;
			case 56u:
				DOPIPABBOCC = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JEFKEPJHOOI);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (GCKODEEJDMP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(GCKODEEJDMP);
		}
		if (OFECINKCBKB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(OFECINKCBKB);
		}
		AKOBLLEIPPI.WriteTo(PIDKCNDGKEF, HMGPNFJPKEB);
		GGFGHKEDIDM.WriteTo(PIDKCNDGKEF, DKBFFHNJCEB);
		JLNADDPADLD.WriteTo(PIDKCNDGKEF, PPMJONDKAMD);
		if (DOPIPABBOCC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(DOPIPABBOCC);
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public JEFKEPJHOOI Clone()
	{
		return new JEFKEPJHOOI(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (GCKODEEJDMP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GCKODEEJDMP);
		}
		if (OFECINKCBKB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OFECINKCBKB);
		}
		num += AKOBLLEIPPI.CalculateSize(HMGPNFJPKEB);
		num += GGFGHKEDIDM.CalculateSize(DKBFFHNJCEB);
		num += JLNADDPADLD.CalculateSize(PPMJONDKAMD);
		if (DOPIPABBOCC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DOPIPABBOCC);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JEFKEPJHOOI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.GCKODEEJDMP != 0)
			{
				GCKODEEJDMP = FAGMGGJEEDO.GCKODEEJDMP;
			}
			if (FAGMGGJEEDO.OFECINKCBKB != 0)
			{
				OFECINKCBKB = FAGMGGJEEDO.OFECINKCBKB;
			}
			AKOBLLEIPPI.Add(FAGMGGJEEDO.AKOBLLEIPPI);
			GGFGHKEDIDM.Add(FAGMGGJEEDO.GGFGHKEDIDM);
			JLNADDPADLD.Add(FAGMGGJEEDO.JLNADDPADLD);
			if (FAGMGGJEEDO.DOPIPABBOCC != 0)
			{
				DOPIPABBOCC = FAGMGGJEEDO.DOPIPABBOCC;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(JEFKEPJHOOI FAGMGGJEEDO)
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
		if (GCKODEEJDMP != FAGMGGJEEDO.GCKODEEJDMP)
		{
			return false;
		}
		if (OFECINKCBKB != FAGMGGJEEDO.OFECINKCBKB)
		{
			return false;
		}
		if (!MBDABOECGJH.Equals(FAGMGGJEEDO.MBDABOECGJH))
		{
			return false;
		}
		if (!GGFGHKEDIDM.Equals(FAGMGGJEEDO.GGFGHKEDIDM))
		{
			return false;
		}
		if (!JLNADDPADLD.Equals(FAGMGGJEEDO.JLNADDPADLD))
		{
			return false;
		}
		if (DOPIPABBOCC != FAGMGGJEEDO.DOPIPABBOCC)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public JEFKEPJHOOI()
	{
	}
}
