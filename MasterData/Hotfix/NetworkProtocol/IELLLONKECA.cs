using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class IELLLONKECA : IMessage<IELLLONKECA>, IMessage, IEquatable<IELLLONKECA>, IDeepCloneable<IELLLONKECA>, IBufferMessage
{
	private static readonly MessageParser<IELLLONKECA> MMNJJHHIGGP = new MessageParser<IELLLONKECA>(() => new IELLLONKECA());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MMMMJDMKLJF = 1;

	private static readonly MapField<uint, AACKFODDAAE>.Codec JJMMKPHPDJF = new MapField<uint, AACKFODDAAE>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, AACKFODDAAE.IDHIIDONIOL), 10u);

	private readonly MapField<uint, AACKFODDAAE> GPFPGEAHBHM = new MapField<uint, AACKFODDAAE>();

	public const int LPEDLGPJDGO = 2;

	private uint ODFKJJMJKKL;

	public const int MPNDHIBMCKI = 5;

	private static readonly MapField<uint, AACKFODDAAE>.Codec LOOMHDCBIKJ = new MapField<uint, AACKFODDAAE>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, AACKFODDAAE.IDHIIDONIOL), 42u);

	private readonly MapField<uint, AACKFODDAAE> MJBKNEMNBCM = new MapField<uint, AACKFODDAAE>();

	public const int ELLMAGFJCKI = 6;

	private static readonly MapField<uint, GJBDNODLFOP>.Codec HGMBGIEFFLJ = new MapField<uint, GJBDNODLFOP>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, GJBDNODLFOP.IDHIIDONIOL), 50u);

	private readonly MapField<uint, GJBDNODLFOP> MHMOPBIEABG = new MapField<uint, GJBDNODLFOP>();

	public const int GEPFJAEJPOI = 7;

	private static readonly MapField<string, long>.Codec BHAHJMKIGHJ = new MapField<string, long>.Codec(FieldCodec.ForString(10u, ""), FieldCodec.ForInt64(16u, 0L), 58u);

	private readonly MapField<string, long> NBHENCINMPF = new MapField<string, long>();

	public const int LDAHEMDJCPF = 8;

	private static readonly MapField<uint, AACKFODDAAE>.Codec EBKDCEAMCBB = new MapField<uint, AACKFODDAAE>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, AACKFODDAAE.IDHIIDONIOL), 66u);

	private readonly MapField<uint, AACKFODDAAE> KJMEHECMDOI = new MapField<uint, AACKFODDAAE>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<IELLLONKECA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => MailReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, AACKFODDAAE> MOKMEBMGMMP => GPFPGEAHBHM;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint GDNDKBDGIEL
	{
		get
		{
			return ODFKJJMJKKL;
		}
		set
		{
			ODFKJJMJKKL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, AACKFODDAAE> ALIGGBMBFLG => MJBKNEMNBCM;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, GJBDNODLFOP> HEDGHDJCLGD => MHMOPBIEABG;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<string, long> INGHPBGAGPK => NBHENCINMPF;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, AACKFODDAAE> EBDIAJLCGJC => KJMEHECMDOI;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= MOKMEBMGMMP.GetHashCode();
		if (GDNDKBDGIEL != 0)
		{
			num ^= GDNDKBDGIEL.GetHashCode();
		}
		num ^= ALIGGBMBFLG.GetHashCode();
		num ^= HEDGHDJCLGD.GetHashCode();
		num ^= INGHPBGAGPK.GetHashCode();
		num ^= EBDIAJLCGJC.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IELLLONKECA(IELLLONKECA FAGMGGJEEDO)
		: this()
	{
		GPFPGEAHBHM = FAGMGGJEEDO.GPFPGEAHBHM.Clone();
		ODFKJJMJKKL = FAGMGGJEEDO.ODFKJJMJKKL;
		MJBKNEMNBCM = FAGMGGJEEDO.MJBKNEMNBCM.Clone();
		MHMOPBIEABG = FAGMGGJEEDO.MHMOPBIEABG.Clone();
		NBHENCINMPF = FAGMGGJEEDO.NBHENCINMPF.Clone();
		KJMEHECMDOI = FAGMGGJEEDO.KJMEHECMDOI.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IELLLONKECA Clone()
	{
		return new IELLLONKECA(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IELLLONKECA()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		GPFPGEAHBHM.WriteTo(ref PIDKCNDGKEF, JJMMKPHPDJF);
		if (GDNDKBDGIEL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(GDNDKBDGIEL);
		}
		MJBKNEMNBCM.WriteTo(ref PIDKCNDGKEF, LOOMHDCBIKJ);
		MHMOPBIEABG.WriteTo(ref PIDKCNDGKEF, HGMBGIEFFLJ);
		NBHENCINMPF.WriteTo(ref PIDKCNDGKEF, BHAHJMKIGHJ);
		KJMEHECMDOI.WriteTo(ref PIDKCNDGKEF, EBKDCEAMCBB);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IELLLONKECA);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += GPFPGEAHBHM.CalculateSize(JJMMKPHPDJF);
		if (GDNDKBDGIEL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GDNDKBDGIEL);
		}
		num += MJBKNEMNBCM.CalculateSize(LOOMHDCBIKJ);
		num += MHMOPBIEABG.CalculateSize(HGMBGIEFFLJ);
		num += NBHENCINMPF.CalculateSize(BHAHJMKIGHJ);
		num += KJMEHECMDOI.CalculateSize(EBKDCEAMCBB);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
				break;
			case 10u:
				GPFPGEAHBHM.AddEntriesFrom(ref NJLELAOLJLP, JJMMKPHPDJF);
				break;
			case 16u:
				GDNDKBDGIEL = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				MJBKNEMNBCM.AddEntriesFrom(ref NJLELAOLJLP, LOOMHDCBIKJ);
				break;
			case 50u:
				MHMOPBIEABG.AddEntriesFrom(ref NJLELAOLJLP, HGMBGIEFFLJ);
				break;
			case 58u:
				NBHENCINMPF.AddEntriesFrom(ref NJLELAOLJLP, BHAHJMKIGHJ);
				break;
			case 66u:
				KJMEHECMDOI.AddEntriesFrom(ref NJLELAOLJLP, EBKDCEAMCBB);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(IELLLONKECA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			GPFPGEAHBHM.Add(FAGMGGJEEDO.GPFPGEAHBHM);
			if (FAGMGGJEEDO.GDNDKBDGIEL != 0)
			{
				GDNDKBDGIEL = FAGMGGJEEDO.GDNDKBDGIEL;
			}
			MJBKNEMNBCM.Add(FAGMGGJEEDO.MJBKNEMNBCM);
			MHMOPBIEABG.Add(FAGMGGJEEDO.MHMOPBIEABG);
			NBHENCINMPF.Add(FAGMGGJEEDO.NBHENCINMPF);
			KJMEHECMDOI.Add(FAGMGGJEEDO.KJMEHECMDOI);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(IELLLONKECA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!MOKMEBMGMMP.Equals(FAGMGGJEEDO.MOKMEBMGMMP))
		{
			return false;
		}
		if (GDNDKBDGIEL != FAGMGGJEEDO.GDNDKBDGIEL)
		{
			return false;
		}
		if (!ALIGGBMBFLG.Equals(FAGMGGJEEDO.ALIGGBMBFLG))
		{
			return false;
		}
		if (!HEDGHDJCLGD.Equals(FAGMGGJEEDO.HEDGHDJCLGD))
		{
			return false;
		}
		if (!INGHPBGAGPK.Equals(FAGMGGJEEDO.INGHPBGAGPK))
		{
			return false;
		}
		if (!EBDIAJLCGJC.Equals(FAGMGGJEEDO.EBDIAJLCGJC))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
