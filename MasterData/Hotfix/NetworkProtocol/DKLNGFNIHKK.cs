using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class DKLNGFNIHKK : IMessage<DKLNGFNIHKK>, IMessage, IEquatable<DKLNGFNIHKK>, IDeepCloneable<DKLNGFNIHKK>, IBufferMessage
{
	private static readonly MessageParser<DKLNGFNIHKK> MMNJJHHIGGP = new MessageParser<DKLNGFNIHKK>(() => new DKLNGFNIHKK());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GLIOMAMPBDG = 1;

	private IDLMNLGOAJC MJCJIFNMCKL;

	public const int PAJGCMCEKCJ = 2;

	private static readonly FieldCodec<LCMOEJCJLPJ> OEJMHEECNAA = FieldCodec.ForMessage(18u, LCMOEJCJLPJ.IDHIIDONIOL);

	private readonly RepeatedField<LCMOEJCJLPJ> AAGOEOIKBHF = new RepeatedField<LCMOEJCJLPJ>();

	public const int EAEDNPFALLN = 3;

	private static readonly MapField<uint, IJOEPJHJOFJ>.Codec JILJMEELNEC = new MapField<uint, IJOEPJHJOFJ>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, IJOEPJHJOFJ.IDHIIDONIOL), 26u);

	private readonly MapField<uint, IJOEPJHJOFJ> JIICBPILBFO = new MapField<uint, IJOEPJHJOFJ>();

	public const int OBLDMOPANAO = 4;

	private static readonly MapField<uint, JICEMPFMNHH>.Codec KJACFKCJJGH = new MapField<uint, JICEMPFMNHH>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, JICEMPFMNHH.IDHIIDONIOL), 34u);

	private readonly MapField<uint, JICEMPFMNHH> DLHMKBHBBND = new MapField<uint, JICEMPFMNHH>();

	public const int NEFNFDJALIN = 5;

	private uint KJPNKEBDNPE;

	public const int INKLHNEKGJF = 6;

	private uint OJLBHDPDCIH;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<DKLNGFNIHKK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => CommandRoomReflection.Descriptor.MessageTypes.get_Item(0);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	[Obsolete]
	public IDLMNLGOAJC NMBKJALOFNH
	{
		get
		{
			return MJCJIFNMCKL;
		}
		set
		{
			MJCJIFNMCKL = value;
		}
	}

	[DebuggerNonUserCode]
	[Obsolete]
	[GeneratedCode("protoc", null)]
	public RepeatedField<LCMOEJCJLPJ> OACLEKMCLAH => AAGOEOIKBHF;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, IJOEPJHJOFJ> IIPLJJGIPHD => JIICBPILBFO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, JICEMPFMNHH> EEOJALBPEBP => DLHMKBHBBND;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint IENFAKKIPEM
	{
		get
		{
			return KJPNKEBDNPE;
		}
		set
		{
			KJPNKEBDNPE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint DGDHLPECLNN
	{
		get
		{
			return OJLBHDPDCIH;
		}
		set
		{
			OJLBHDPDCIH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DKLNGFNIHKK()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(DKLNGFNIHKK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(NMBKJALOFNH, FAGMGGJEEDO.NMBKJALOFNH))
		{
			return false;
		}
		if (!AAGOEOIKBHF.Equals(FAGMGGJEEDO.AAGOEOIKBHF))
		{
			return false;
		}
		if (!IIPLJJGIPHD.Equals(FAGMGGJEEDO.IIPLJJGIPHD))
		{
			return false;
		}
		if (!EEOJALBPEBP.Equals(FAGMGGJEEDO.EEOJALBPEBP))
		{
			return false;
		}
		if (IENFAKKIPEM != FAGMGGJEEDO.IENFAKKIPEM)
		{
			return false;
		}
		if (DGDHLPECLNN != FAGMGGJEEDO.DGDHLPECLNN)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DKLNGFNIHKK);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (MJCJIFNMCKL != null)
		{
			num ^= NMBKJALOFNH.GetHashCode();
		}
		num ^= AAGOEOIKBHF.GetHashCode();
		num ^= IIPLJJGIPHD.GetHashCode();
		num ^= EEOJALBPEBP.GetHashCode();
		if (IENFAKKIPEM != 0)
		{
			num ^= IENFAKKIPEM.GetHashCode();
		}
		if (DGDHLPECLNN != 0)
		{
			num ^= DGDHLPECLNN.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (MJCJIFNMCKL != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(NMBKJALOFNH);
		}
		AAGOEOIKBHF.WriteTo(ref PIDKCNDGKEF, OEJMHEECNAA);
		JIICBPILBFO.WriteTo(ref PIDKCNDGKEF, JILJMEELNEC);
		DLHMKBHBBND.WriteTo(ref PIDKCNDGKEF, KJACFKCJJGH);
		if (IENFAKKIPEM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(IENFAKKIPEM);
		}
		if (DGDHLPECLNN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(DGDHLPECLNN);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DKLNGFNIHKK Clone()
	{
		return new DKLNGFNIHKK(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DKLNGFNIHKK(DKLNGFNIHKK FAGMGGJEEDO)
		: this()
	{
		MJCJIFNMCKL = ((FAGMGGJEEDO.MJCJIFNMCKL != null) ? FAGMGGJEEDO.MJCJIFNMCKL.Clone() : null);
		AAGOEOIKBHF = FAGMGGJEEDO.AAGOEOIKBHF.Clone();
		JIICBPILBFO = FAGMGGJEEDO.JIICBPILBFO.Clone();
		DLHMKBHBBND = FAGMGGJEEDO.DLHMKBHBBND.Clone();
		KJPNKEBDNPE = FAGMGGJEEDO.KJPNKEBDNPE;
		OJLBHDPDCIH = FAGMGGJEEDO.OJLBHDPDCIH;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
				if (MJCJIFNMCKL == null)
				{
					NMBKJALOFNH = new IDLMNLGOAJC();
				}
				NJLELAOLJLP.ReadMessage(NMBKJALOFNH);
				break;
			case 18u:
				AAGOEOIKBHF.AddEntriesFrom(ref NJLELAOLJLP, OEJMHEECNAA);
				break;
			case 26u:
				JIICBPILBFO.AddEntriesFrom(ref NJLELAOLJLP, JILJMEELNEC);
				break;
			case 34u:
				DLHMKBHBBND.AddEntriesFrom(ref NJLELAOLJLP, KJACFKCJJGH);
				break;
			case 40u:
				IENFAKKIPEM = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				DGDHLPECLNN = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DKLNGFNIHKK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.MJCJIFNMCKL != null)
		{
			if (MJCJIFNMCKL == null)
			{
				NMBKJALOFNH = new IDLMNLGOAJC();
			}
			NMBKJALOFNH.MergeFrom(FAGMGGJEEDO.NMBKJALOFNH);
		}
		AAGOEOIKBHF.Add(FAGMGGJEEDO.AAGOEOIKBHF);
		JIICBPILBFO.Add(FAGMGGJEEDO.JIICBPILBFO);
		DLHMKBHBBND.Add(FAGMGGJEEDO.DLHMKBHBBND);
		if (FAGMGGJEEDO.IENFAKKIPEM != 0)
		{
			IENFAKKIPEM = FAGMGGJEEDO.IENFAKKIPEM;
		}
		if (FAGMGGJEEDO.DGDHLPECLNN != 0)
		{
			DGDHLPECLNN = FAGMGGJEEDO.DGDHLPECLNN;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (MJCJIFNMCKL != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NMBKJALOFNH);
		}
		num += AAGOEOIKBHF.CalculateSize(OEJMHEECNAA);
		num += JIICBPILBFO.CalculateSize(JILJMEELNEC);
		num += DLHMKBHBBND.CalculateSize(KJACFKCJJGH);
		if (IENFAKKIPEM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IENFAKKIPEM);
		}
		if (DGDHLPECLNN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DGDHLPECLNN);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
