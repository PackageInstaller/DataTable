using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class ABPJJBOJNAI : IMessage<ABPJJBOJNAI>, IMessage, IEquatable<ABPJJBOJNAI>, IDeepCloneable<ABPJJBOJNAI>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<ABPJJBOJNAI> MMNJJHHIGGP = new MessageParser<ABPJJBOJNAI>(() => new ABPJJBOJNAI());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MGFBHAMEFGN = 1;

	private uint JFNCNLLOBAA;

	public const int LDFIIGCIDEO = 2;

	private static readonly MapField<uint, PBDLLBOKHMJ>.Codec DECFMFKKGKF = new MapField<uint, PBDLLBOKHMJ>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, PBDLLBOKHMJ.IDHIIDONIOL), 18u);

	private readonly MapField<uint, PBDLLBOKHMJ> HKECDHCGELD = new MapField<uint, PBDLLBOKHMJ>();

	public const int LHIFNNNOGNE = 4;

	private static readonly MapField<uint, uint>.Codec AGJPMDCEOCG = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 34u);

	private readonly MapField<uint, uint> PLNLFFCOFFC = new MapField<uint, uint>();

	public const int CAPKJGOGLHF = 5;

	private GJKGCALKGAH KHCAOLMKIEO;

	public const int GDPHJHFHHBJ = 6;

	private static readonly FieldCodec<uint> MBGBACEJACG = FieldCodec.ForUInt32(50u);

	private readonly RepeatedField<uint> LDAMBHFJLGM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ABPJJBOJNAI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GuildWarV2Reflection.Descriptor.MessageTypes.get_Item(10);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint LMCKFHOGJDO
	{
		get
		{
			return JFNCNLLOBAA;
		}
		set
		{
			JFNCNLLOBAA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, PBDLLBOKHMJ> LBBACHGDOPE => HKECDHCGELD;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> FNBBNBMIJLN => PLNLFFCOFFC;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GJKGCALKGAH BDLEMAPGPGG
	{
		get
		{
			return KHCAOLMKIEO;
		}
		set
		{
			KHCAOLMKIEO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> OFBCHIDLLEI => LDAMBHFJLGM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ABPJJBOJNAI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ABPJJBOJNAI()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ABPJJBOJNAI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (LMCKFHOGJDO != FAGMGGJEEDO.LMCKFHOGJDO)
		{
			return false;
		}
		if (!LBBACHGDOPE.Equals(FAGMGGJEEDO.LBBACHGDOPE))
		{
			return false;
		}
		if (!FNBBNBMIJLN.Equals(FAGMGGJEEDO.FNBBNBMIJLN))
		{
			return false;
		}
		if (!object.Equals(BDLEMAPGPGG, FAGMGGJEEDO.BDLEMAPGPGG))
		{
			return false;
		}
		if (!LDAMBHFJLGM.Equals(FAGMGGJEEDO.LDAMBHFJLGM))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	public uint KGGCAEPMFHB()
	{
		return 22130u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (LMCKFHOGJDO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LMCKFHOGJDO);
		}
		num += HKECDHCGELD.CalculateSize(DECFMFKKGKF);
		num += PLNLFFCOFFC.CalculateSize(AGJPMDCEOCG);
		if (KHCAOLMKIEO != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BDLEMAPGPGG);
		}
		num += LDAMBHFJLGM.CalculateSize(MBGBACEJACG);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ABPJJBOJNAI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.LMCKFHOGJDO != 0)
		{
			LMCKFHOGJDO = FAGMGGJEEDO.LMCKFHOGJDO;
		}
		HKECDHCGELD.Add(FAGMGGJEEDO.HKECDHCGELD);
		PLNLFFCOFFC.Add(FAGMGGJEEDO.PLNLFFCOFFC);
		if (FAGMGGJEEDO.KHCAOLMKIEO != null)
		{
			if (KHCAOLMKIEO == null)
			{
				BDLEMAPGPGG = new GJKGCALKGAH();
			}
			BDLEMAPGPGG.MergeFrom(FAGMGGJEEDO.BDLEMAPGPGG);
		}
		LDAMBHFJLGM.Add(FAGMGGJEEDO.LDAMBHFJLGM);
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ABPJJBOJNAI Clone()
	{
		return new ABPJJBOJNAI(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (LMCKFHOGJDO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(LMCKFHOGJDO);
		}
		HKECDHCGELD.WriteTo(ref PIDKCNDGKEF, DECFMFKKGKF);
		PLNLFFCOFFC.WriteTo(ref PIDKCNDGKEF, AGJPMDCEOCG);
		if (KHCAOLMKIEO != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(BDLEMAPGPGG);
		}
		LDAMBHFJLGM.WriteTo(ref PIDKCNDGKEF, MBGBACEJACG);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
			case 8u:
				LMCKFHOGJDO = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				HKECDHCGELD.AddEntriesFrom(ref NJLELAOLJLP, DECFMFKKGKF);
				break;
			case 34u:
				PLNLFFCOFFC.AddEntriesFrom(ref NJLELAOLJLP, AGJPMDCEOCG);
				break;
			case 42u:
				if (KHCAOLMKIEO == null)
				{
					BDLEMAPGPGG = new GJKGCALKGAH();
				}
				NJLELAOLJLP.ReadMessage(BDLEMAPGPGG);
				break;
			case 48u:
			case 50u:
				LDAMBHFJLGM.AddEntriesFrom(ref NJLELAOLJLP, MBGBACEJACG);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ABPJJBOJNAI(ABPJJBOJNAI FAGMGGJEEDO)
		: this()
	{
		JFNCNLLOBAA = FAGMGGJEEDO.JFNCNLLOBAA;
		HKECDHCGELD = FAGMGGJEEDO.HKECDHCGELD.Clone();
		PLNLFFCOFFC = FAGMGGJEEDO.PLNLFFCOFFC.Clone();
		KHCAOLMKIEO = ((FAGMGGJEEDO.KHCAOLMKIEO != null) ? FAGMGGJEEDO.KHCAOLMKIEO.Clone() : null);
		LDAMBHFJLGM = FAGMGGJEEDO.LDAMBHFJLGM.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (LMCKFHOGJDO != 0)
		{
			num ^= LMCKFHOGJDO.GetHashCode();
		}
		num ^= LBBACHGDOPE.GetHashCode();
		num ^= FNBBNBMIJLN.GetHashCode();
		if (KHCAOLMKIEO != null)
		{
			num ^= BDLEMAPGPGG.GetHashCode();
		}
		num ^= LDAMBHFJLGM.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
