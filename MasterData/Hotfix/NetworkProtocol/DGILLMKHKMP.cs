using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class DGILLMKHKMP : IMessage<DGILLMKHKMP>, IMessage, IEquatable<DGILLMKHKMP>, IDeepCloneable<DGILLMKHKMP>, IBufferMessage
{
	private static readonly MessageParser<DGILLMKHKMP> MMNJJHHIGGP = new MessageParser<DGILLMKHKMP>(() => new DGILLMKHKMP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GGKFBHKANLA = 1;

	private uint ANIGEPFCIAD;

	public const int FDFKBHBOOIE = 2;

	private EPOHKGEKGON AHHNGKPIILF;

	public const int OFIADAFHCGD = 3;

	private static readonly MapField<uint, EPOHKGEKGON>.Codec OJJLFOCDDPG = new MapField<uint, EPOHKGEKGON>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, EPOHKGEKGON.IDHIIDONIOL), 26u);

	private readonly MapField<uint, EPOHKGEKGON> AHPLLBGFJBO = new MapField<uint, EPOHKGEKGON>();

	public const int AHEOGPBDHHE = 4;

	private static readonly MapField<uint, JPMPMFICJBO>.Codec HCGDDLONMEJ = new MapField<uint, JPMPMFICJBO>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, JPMPMFICJBO.IDHIIDONIOL), 34u);

	private readonly MapField<uint, JPMPMFICJBO> NLJCJCCFMBA = new MapField<uint, JPMPMFICJBO>();

	public const int PFFFIJPLDOE = 5;

	private static readonly FieldCodec<ulong> HNNDBMFKOOM = FieldCodec.ForUInt64(42u);

	private readonly RepeatedField<ulong> IAOEPKGCCOO = new RepeatedField<ulong>();

	public const int JKKMJMDIPBH = 6;

	private uint OHKDBGHHPGP;

	public const int EMCEGBKKNCH = 7;

	private static readonly FieldCodec<uint> MGHKOHDOKCN = FieldCodec.ForUInt32(58u);

	private readonly RepeatedField<uint> CENNHBNFLEG = new RepeatedField<uint>();

	public const int FBLFICNHFPF = 8;

	private uint HCOHINHGFOM;

	public const int DNLKEBHFNKE = 9;

	private uint GKCMJPDKKKA;

	public const int IBJFOJOJCPA = 10;

	private NDICICOELBD HNPCIJCPDIB;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<DGILLMKHKMP> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DbReflection.Descriptor.MessageTypes.get_Item(7);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint CBLHHMLLKCE
	{
		get
		{
			return ANIGEPFCIAD;
		}
		set
		{
			ANIGEPFCIAD = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EPOHKGEKGON MNLPMGLNLEE
	{
		get
		{
			return AHHNGKPIILF;
		}
		set
		{
			AHHNGKPIILF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, EPOHKGEKGON> PEFGJMCKAIL => AHPLLBGFJBO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, JPMPMFICJBO> FOKGIECGNFO => NLJCJCCFMBA;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<ulong> JGOJGKKKGLC => IAOEPKGCCOO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint ANAJPKPGNII
	{
		get
		{
			return OHKDBGHHPGP;
		}
		set
		{
			OHKDBGHHPGP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> PANCNLGENJB => CENNHBNFLEG;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint JHGDFCHIEFM
	{
		get
		{
			return HCOHINHGFOM;
		}
		set
		{
			HCOHINHGFOM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint GKALPIEGMOO
	{
		get
		{
			return GKCMJPDKKKA;
		}
		set
		{
			GKCMJPDKKKA = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	[Obsolete]
	public NDICICOELBD ONGIJBPKOLF
	{
		get
		{
			return HNPCIJCPDIB;
		}
		set
		{
			HNPCIJCPDIB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (CBLHHMLLKCE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(CBLHHMLLKCE);
		}
		if (AHHNGKPIILF != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(MNLPMGLNLEE);
		}
		AHPLLBGFJBO.WriteTo(ref PIDKCNDGKEF, OJJLFOCDDPG);
		NLJCJCCFMBA.WriteTo(ref PIDKCNDGKEF, HCGDDLONMEJ);
		IAOEPKGCCOO.WriteTo(ref PIDKCNDGKEF, HNNDBMFKOOM);
		if (ANAJPKPGNII != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(ANAJPKPGNII);
		}
		CENNHBNFLEG.WriteTo(ref PIDKCNDGKEF, MGHKOHDOKCN);
		if (JHGDFCHIEFM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(JHGDFCHIEFM);
		}
		if (GKALPIEGMOO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(GKALPIEGMOO);
		}
		if (HNPCIJCPDIB != null)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteMessage(ONGIJBPKOLF);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DGILLMKHKMP Clone()
	{
		return new DGILLMKHKMP(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DGILLMKHKMP(DGILLMKHKMP FAGMGGJEEDO)
		: this()
	{
		ANIGEPFCIAD = FAGMGGJEEDO.ANIGEPFCIAD;
		AHHNGKPIILF = ((FAGMGGJEEDO.AHHNGKPIILF != null) ? FAGMGGJEEDO.AHHNGKPIILF.Clone() : null);
		AHPLLBGFJBO = FAGMGGJEEDO.AHPLLBGFJBO.Clone();
		NLJCJCCFMBA = FAGMGGJEEDO.NLJCJCCFMBA.Clone();
		IAOEPKGCCOO = FAGMGGJEEDO.IAOEPKGCCOO.Clone();
		OHKDBGHHPGP = FAGMGGJEEDO.OHKDBGHHPGP;
		CENNHBNFLEG = FAGMGGJEEDO.CENNHBNFLEG.Clone();
		HCOHINHGFOM = FAGMGGJEEDO.HCOHINHGFOM;
		GKCMJPDKKKA = FAGMGGJEEDO.GKCMJPDKKKA;
		HNPCIJCPDIB = ((FAGMGGJEEDO.HNPCIJCPDIB != null) ? FAGMGGJEEDO.HNPCIJCPDIB.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (CBLHHMLLKCE != 0)
		{
			num ^= CBLHHMLLKCE.GetHashCode();
		}
		if (AHHNGKPIILF != null)
		{
			num ^= MNLPMGLNLEE.GetHashCode();
		}
		num ^= PEFGJMCKAIL.GetHashCode();
		num ^= FOKGIECGNFO.GetHashCode();
		num ^= IAOEPKGCCOO.GetHashCode();
		if (ANAJPKPGNII != 0)
		{
			num ^= ANAJPKPGNII.GetHashCode();
		}
		num ^= CENNHBNFLEG.GetHashCode();
		if (JHGDFCHIEFM != 0)
		{
			num ^= JHGDFCHIEFM.GetHashCode();
		}
		if (GKALPIEGMOO != 0)
		{
			num ^= GKALPIEGMOO.GetHashCode();
		}
		if (HNPCIJCPDIB != null)
		{
			num ^= ONGIJBPKOLF.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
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
			case 8u:
				CBLHHMLLKCE = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				if (AHHNGKPIILF == null)
				{
					MNLPMGLNLEE = new EPOHKGEKGON();
				}
				NJLELAOLJLP.ReadMessage(MNLPMGLNLEE);
				break;
			case 26u:
				AHPLLBGFJBO.AddEntriesFrom(ref NJLELAOLJLP, OJJLFOCDDPG);
				break;
			case 34u:
				NLJCJCCFMBA.AddEntriesFrom(ref NJLELAOLJLP, HCGDDLONMEJ);
				break;
			case 40u:
			case 42u:
				IAOEPKGCCOO.AddEntriesFrom(ref NJLELAOLJLP, HNNDBMFKOOM);
				break;
			case 48u:
				ANAJPKPGNII = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
			case 58u:
				CENNHBNFLEG.AddEntriesFrom(ref NJLELAOLJLP, MGHKOHDOKCN);
				break;
			case 64u:
				JHGDFCHIEFM = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				GKALPIEGMOO = NJLELAOLJLP.ReadUInt32();
				break;
			case 82u:
				if (HNPCIJCPDIB == null)
				{
					ONGIJBPKOLF = new NDICICOELBD();
				}
				NJLELAOLJLP.ReadMessage(ONGIJBPKOLF);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DGILLMKHKMP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.CBLHHMLLKCE != 0)
		{
			CBLHHMLLKCE = FAGMGGJEEDO.CBLHHMLLKCE;
		}
		if (FAGMGGJEEDO.AHHNGKPIILF != null)
		{
			if (AHHNGKPIILF == null)
			{
				MNLPMGLNLEE = new EPOHKGEKGON();
			}
			MNLPMGLNLEE.MergeFrom(FAGMGGJEEDO.MNLPMGLNLEE);
		}
		AHPLLBGFJBO.Add(FAGMGGJEEDO.AHPLLBGFJBO);
		NLJCJCCFMBA.Add(FAGMGGJEEDO.NLJCJCCFMBA);
		IAOEPKGCCOO.Add(FAGMGGJEEDO.IAOEPKGCCOO);
		if (FAGMGGJEEDO.ANAJPKPGNII != 0)
		{
			ANAJPKPGNII = FAGMGGJEEDO.ANAJPKPGNII;
		}
		CENNHBNFLEG.Add(FAGMGGJEEDO.CENNHBNFLEG);
		if (FAGMGGJEEDO.JHGDFCHIEFM != 0)
		{
			JHGDFCHIEFM = FAGMGGJEEDO.JHGDFCHIEFM;
		}
		if (FAGMGGJEEDO.GKALPIEGMOO != 0)
		{
			GKALPIEGMOO = FAGMGGJEEDO.GKALPIEGMOO;
		}
		if (FAGMGGJEEDO.HNPCIJCPDIB != null)
		{
			if (HNPCIJCPDIB == null)
			{
				ONGIJBPKOLF = new NDICICOELBD();
			}
			ONGIJBPKOLF.MergeFrom(FAGMGGJEEDO.ONGIJBPKOLF);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DGILLMKHKMP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (CBLHHMLLKCE != FAGMGGJEEDO.CBLHHMLLKCE)
		{
			return false;
		}
		if (!object.Equals(MNLPMGLNLEE, FAGMGGJEEDO.MNLPMGLNLEE))
		{
			return false;
		}
		if (!PEFGJMCKAIL.Equals(FAGMGGJEEDO.PEFGJMCKAIL))
		{
			return false;
		}
		if (!FOKGIECGNFO.Equals(FAGMGGJEEDO.FOKGIECGNFO))
		{
			return false;
		}
		if (!IAOEPKGCCOO.Equals(FAGMGGJEEDO.IAOEPKGCCOO))
		{
			return false;
		}
		if (ANAJPKPGNII != FAGMGGJEEDO.ANAJPKPGNII)
		{
			return false;
		}
		if (!CENNHBNFLEG.Equals(FAGMGGJEEDO.CENNHBNFLEG))
		{
			return false;
		}
		if (JHGDFCHIEFM != FAGMGGJEEDO.JHGDFCHIEFM)
		{
			return false;
		}
		if (GKALPIEGMOO != FAGMGGJEEDO.GKALPIEGMOO)
		{
			return false;
		}
		if (!object.Equals(ONGIJBPKOLF, FAGMGGJEEDO.ONGIJBPKOLF))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DGILLMKHKMP);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (CBLHHMLLKCE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CBLHHMLLKCE);
		}
		if (AHHNGKPIILF != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MNLPMGLNLEE);
		}
		num += AHPLLBGFJBO.CalculateSize(OJJLFOCDDPG);
		num += NLJCJCCFMBA.CalculateSize(HCGDDLONMEJ);
		num += IAOEPKGCCOO.CalculateSize(HNNDBMFKOOM);
		if (ANAJPKPGNII != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ANAJPKPGNII);
		}
		num += CENNHBNFLEG.CalculateSize(MGHKOHDOKCN);
		if (JHGDFCHIEFM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JHGDFCHIEFM);
		}
		if (GKALPIEGMOO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GKALPIEGMOO);
		}
		if (HNPCIJCPDIB != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ONGIJBPKOLF);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DGILLMKHKMP()
	{
	}
}
