using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class JJALLDPOFMN : IMessage<JJALLDPOFMN>, IMessage, IEquatable<JJALLDPOFMN>, IDeepCloneable<JJALLDPOFMN>, IBufferMessage
{
	private static readonly MessageParser<JJALLDPOFMN> MMNJJHHIGGP = new MessageParser<JJALLDPOFMN>(() => new JJALLDPOFMN());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int CCOCMPEFCKL = 5;

	private static readonly MapField<uint, IEHLEGIHDBC>.Codec BBDDNHMLHGM = new MapField<uint, IEHLEGIHDBC>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, IEHLEGIHDBC.IDHIIDONIOL), 42u);

	private readonly MapField<uint, IEHLEGIHDBC> NCHDFFHFDIF = new MapField<uint, IEHLEGIHDBC>();

	public const int BMKPOHEHAEJ = 6;

	private static readonly MapField<uint, NIGKDCFOOIE>.Codec MMDBAFFIKPO = new MapField<uint, NIGKDCFOOIE>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, NIGKDCFOOIE.IDHIIDONIOL), 50u);

	private readonly MapField<uint, NIGKDCFOOIE> CNELCGLFBND = new MapField<uint, NIGKDCFOOIE>();

	public const int JGIMAMIJIBD = 7;

	private static readonly MapField<uint, NJKKILMJAPE>.Codec OCKPAEHDPFG = new MapField<uint, NJKKILMJAPE>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, NJKKILMJAPE.IDHIIDONIOL), 58u);

	private readonly MapField<uint, NJKKILMJAPE> IACACGKKHKD = new MapField<uint, NJKKILMJAPE>();

	public const int GDIMPIIINPF = 9;

	private static readonly MapField<uint, uint>.Codec HNHAPHANIHH = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 74u);

	private readonly MapField<uint, uint> KPMPAJLIMKI = new MapField<uint, uint>();

	public const int BHCPGKJBMLM = 10;

	private bool LFLEEKIKADH;

	public const int DPOCEDFDFBF = 11;

	private FPPFEKFIHPH HNHEPMCHMFN;

	public const int JNLOMAOKOIE = 12;

	private uint FBKLOMEEBKC;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<JJALLDPOFMN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => StageReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, IEHLEGIHDBC> AKPDIFDDPGD => NCHDFFHFDIF;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, NIGKDCFOOIE> JPCKKOFOOFF => CNELCGLFBND;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, NJKKILMJAPE> BHNMCKJEKOB => IACACGKKHKD;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> CHPNFKFDHGJ => KPMPAJLIMKI;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool AEDKCJEKHKP
	{
		get
		{
			return LFLEEKIKADH;
		}
		set
		{
			LFLEEKIKADH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FPPFEKFIHPH NBKLDNAEADD
	{
		get
		{
			return HNHEPMCHMFN;
		}
		set
		{
			HNHEPMCHMFN = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint HADMCCBGOEK
	{
		get
		{
			return FBKLOMEEBKC;
		}
		set
		{
			FBKLOMEEBKC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		NCHDFFHFDIF.WriteTo(ref PIDKCNDGKEF, BBDDNHMLHGM);
		CNELCGLFBND.WriteTo(ref PIDKCNDGKEF, MMDBAFFIKPO);
		IACACGKKHKD.WriteTo(ref PIDKCNDGKEF, OCKPAEHDPFG);
		KPMPAJLIMKI.WriteTo(ref PIDKCNDGKEF, HNHAPHANIHH);
		if (AEDKCJEKHKP)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteBool(AEDKCJEKHKP);
		}
		if (HNHEPMCHMFN != null)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteMessage(NBKLDNAEADD);
		}
		if (HADMCCBGOEK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(HADMCCBGOEK);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(JJALLDPOFMN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		NCHDFFHFDIF.Add(FAGMGGJEEDO.NCHDFFHFDIF);
		CNELCGLFBND.Add(FAGMGGJEEDO.CNELCGLFBND);
		IACACGKKHKD.Add(FAGMGGJEEDO.IACACGKKHKD);
		KPMPAJLIMKI.Add(FAGMGGJEEDO.KPMPAJLIMKI);
		if (FAGMGGJEEDO.AEDKCJEKHKP)
		{
			AEDKCJEKHKP = FAGMGGJEEDO.AEDKCJEKHKP;
		}
		if (FAGMGGJEEDO.HNHEPMCHMFN != null)
		{
			if (HNHEPMCHMFN == null)
			{
				NBKLDNAEADD = new FPPFEKFIHPH();
			}
			NBKLDNAEADD.MergeFrom(FAGMGGJEEDO.NBKLDNAEADD);
		}
		if (FAGMGGJEEDO.HADMCCBGOEK != 0)
		{
			HADMCCBGOEK = FAGMGGJEEDO.HADMCCBGOEK;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
			case 42u:
				NCHDFFHFDIF.AddEntriesFrom(ref NJLELAOLJLP, BBDDNHMLHGM);
				break;
			case 50u:
				CNELCGLFBND.AddEntriesFrom(ref NJLELAOLJLP, MMDBAFFIKPO);
				break;
			case 58u:
				IACACGKKHKD.AddEntriesFrom(ref NJLELAOLJLP, OCKPAEHDPFG);
				break;
			case 74u:
				KPMPAJLIMKI.AddEntriesFrom(ref NJLELAOLJLP, HNHAPHANIHH);
				break;
			case 80u:
				AEDKCJEKHKP = NJLELAOLJLP.ReadBool();
				break;
			case 90u:
				if (HNHEPMCHMFN == null)
				{
					NBKLDNAEADD = new FPPFEKFIHPH();
				}
				NJLELAOLJLP.ReadMessage(NBKLDNAEADD);
				break;
			case 96u:
				HADMCCBGOEK = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += NCHDFFHFDIF.CalculateSize(BBDDNHMLHGM);
		num += CNELCGLFBND.CalculateSize(MMDBAFFIKPO);
		num += IACACGKKHKD.CalculateSize(OCKPAEHDPFG);
		num += KPMPAJLIMKI.CalculateSize(HNHAPHANIHH);
		if (AEDKCJEKHKP)
		{
			num += 2;
		}
		if (HNHEPMCHMFN != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NBKLDNAEADD);
		}
		if (HADMCCBGOEK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HADMCCBGOEK);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JJALLDPOFMN()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JJALLDPOFMN Clone()
	{
		return new JJALLDPOFMN(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JJALLDPOFMN(JJALLDPOFMN FAGMGGJEEDO)
		: this()
	{
		NCHDFFHFDIF = FAGMGGJEEDO.NCHDFFHFDIF.Clone();
		CNELCGLFBND = FAGMGGJEEDO.CNELCGLFBND.Clone();
		IACACGKKHKD = FAGMGGJEEDO.IACACGKKHKD.Clone();
		KPMPAJLIMKI = FAGMGGJEEDO.KPMPAJLIMKI.Clone();
		LFLEEKIKADH = FAGMGGJEEDO.LFLEEKIKADH;
		HNHEPMCHMFN = ((FAGMGGJEEDO.HNHEPMCHMFN != null) ? FAGMGGJEEDO.HNHEPMCHMFN.Clone() : null);
		FBKLOMEEBKC = FAGMGGJEEDO.FBKLOMEEBKC;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JJALLDPOFMN);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(JJALLDPOFMN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!AKPDIFDDPGD.Equals(FAGMGGJEEDO.AKPDIFDDPGD))
		{
			return false;
		}
		if (!JPCKKOFOOFF.Equals(FAGMGGJEEDO.JPCKKOFOOFF))
		{
			return false;
		}
		if (!BHNMCKJEKOB.Equals(FAGMGGJEEDO.BHNMCKJEKOB))
		{
			return false;
		}
		if (!CHPNFKFDHGJ.Equals(FAGMGGJEEDO.CHPNFKFDHGJ))
		{
			return false;
		}
		if (AEDKCJEKHKP != FAGMGGJEEDO.AEDKCJEKHKP)
		{
			return false;
		}
		if (!object.Equals(NBKLDNAEADD, FAGMGGJEEDO.NBKLDNAEADD))
		{
			return false;
		}
		if (HADMCCBGOEK != FAGMGGJEEDO.HADMCCBGOEK)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= AKPDIFDDPGD.GetHashCode();
		num ^= JPCKKOFOOFF.GetHashCode();
		num ^= BHNMCKJEKOB.GetHashCode();
		num ^= CHPNFKFDHGJ.GetHashCode();
		if (AEDKCJEKHKP)
		{
			num ^= AEDKCJEKHKP.GetHashCode();
		}
		if (HNHEPMCHMFN != null)
		{
			num ^= NBKLDNAEADD.GetHashCode();
		}
		if (HADMCCBGOEK != 0)
		{
			num ^= HADMCCBGOEK.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
