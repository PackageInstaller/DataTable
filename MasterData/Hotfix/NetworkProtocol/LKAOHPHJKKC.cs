using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class LKAOHPHJKKC : IMessage<LKAOHPHJKKC>, IMessage, IEquatable<LKAOHPHJKKC>, IDeepCloneable<LKAOHPHJKKC>, IBufferMessage
{
	private static readonly MessageParser<LKAOHPHJKKC> MMNJJHHIGGP = new MessageParser<LKAOHPHJKKC>(() => new LKAOHPHJKKC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int JCNEKIDKCMJ = 1;

	private uint AIAMNKPFIEJ;

	public const int NFMHKFJBDPA = 2;

	private static readonly FieldCodec<uint> ECPEAPJCDEI = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> FKFBIALEBKE = new RepeatedField<uint>();

	public const int LLABPPLKHKB = 3;

	private static readonly FieldCodec<uint> KDAFDEPJHGB = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> DJDLOLDJBOD = new RepeatedField<uint>();

	public const int KKPFEAOPMJJ = 4;

	private uint NMPCBBGBNDO;

	public const int GJGAGBLDJCP = 5;

	private uint ENDAIJFCDPJ;

	public const int BEDPFPLGINP = 6;

	private uint ACDACEANGDH;

	public const int ODGCMFPBHDK = 7;

	private uint NOOBCFCGEJB;

	public const int LHONIHGBLCA = 8;

	private uint BDOLGIHOMJC;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<LKAOHPHJKKC> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovReflection.Descriptor.MessageTypes.get_Item(70);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint KMDKDPHBIHI
	{
		get
		{
			return AIAMNKPFIEJ;
		}
		set
		{
			AIAMNKPFIEJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> FDEIJDCBDPF => FKFBIALEBKE;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> OAJDHIFMOEF => DJDLOLDJBOD;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint IHOHFMDEBFC
	{
		get
		{
			return NMPCBBGBNDO;
		}
		set
		{
			NMPCBBGBNDO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint BAELOPJDMHH
	{
		get
		{
			return ENDAIJFCDPJ;
		}
		set
		{
			ENDAIJFCDPJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint JILLGFEECEA
	{
		get
		{
			return ACDACEANGDH;
		}
		set
		{
			ACDACEANGDH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint EJMJFEJLLIH
	{
		get
		{
			return NOOBCFCGEJB;
		}
		set
		{
			NOOBCFCGEJB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint PKBADLGAGDL
	{
		get
		{
			return BDOLGIHOMJC;
		}
		set
		{
			BDOLGIHOMJC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LKAOHPHJKKC Clone()
	{
		return new LKAOHPHJKKC(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LKAOHPHJKKC);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (KMDKDPHBIHI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KMDKDPHBIHI);
		}
		num += FKFBIALEBKE.CalculateSize(ECPEAPJCDEI);
		num += DJDLOLDJBOD.CalculateSize(KDAFDEPJHGB);
		if (IHOHFMDEBFC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IHOHFMDEBFC);
		}
		if (BAELOPJDMHH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BAELOPJDMHH);
		}
		if (JILLGFEECEA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JILLGFEECEA);
		}
		if (EJMJFEJLLIH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EJMJFEJLLIH);
		}
		if (PKBADLGAGDL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PKBADLGAGDL);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(LKAOHPHJKKC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.KMDKDPHBIHI != 0)
			{
				KMDKDPHBIHI = FAGMGGJEEDO.KMDKDPHBIHI;
			}
			FKFBIALEBKE.Add(FAGMGGJEEDO.FKFBIALEBKE);
			DJDLOLDJBOD.Add(FAGMGGJEEDO.DJDLOLDJBOD);
			if (FAGMGGJEEDO.IHOHFMDEBFC != 0)
			{
				IHOHFMDEBFC = FAGMGGJEEDO.IHOHFMDEBFC;
			}
			if (FAGMGGJEEDO.BAELOPJDMHH != 0)
			{
				BAELOPJDMHH = FAGMGGJEEDO.BAELOPJDMHH;
			}
			if (FAGMGGJEEDO.JILLGFEECEA != 0)
			{
				JILLGFEECEA = FAGMGGJEEDO.JILLGFEECEA;
			}
			if (FAGMGGJEEDO.EJMJFEJLLIH != 0)
			{
				EJMJFEJLLIH = FAGMGGJEEDO.EJMJFEJLLIH;
			}
			if (FAGMGGJEEDO.PKBADLGAGDL != 0)
			{
				PKBADLGAGDL = FAGMGGJEEDO.PKBADLGAGDL;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (KMDKDPHBIHI != 0)
		{
			num ^= KMDKDPHBIHI.GetHashCode();
		}
		num ^= FKFBIALEBKE.GetHashCode();
		num ^= DJDLOLDJBOD.GetHashCode();
		if (IHOHFMDEBFC != 0)
		{
			num ^= IHOHFMDEBFC.GetHashCode();
		}
		if (BAELOPJDMHH != 0)
		{
			num ^= BAELOPJDMHH.GetHashCode();
		}
		if (JILLGFEECEA != 0)
		{
			num ^= JILLGFEECEA.GetHashCode();
		}
		if (EJMJFEJLLIH != 0)
		{
			num ^= EJMJFEJLLIH.GetHashCode();
		}
		if (PKBADLGAGDL != 0)
		{
			num ^= PKBADLGAGDL.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LKAOHPHJKKC()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LKAOHPHJKKC(LKAOHPHJKKC FAGMGGJEEDO)
		: this()
	{
		AIAMNKPFIEJ = FAGMGGJEEDO.AIAMNKPFIEJ;
		FKFBIALEBKE = FAGMGGJEEDO.FKFBIALEBKE.Clone();
		DJDLOLDJBOD = FAGMGGJEEDO.DJDLOLDJBOD.Clone();
		NMPCBBGBNDO = FAGMGGJEEDO.NMPCBBGBNDO;
		ENDAIJFCDPJ = FAGMGGJEEDO.ENDAIJFCDPJ;
		ACDACEANGDH = FAGMGGJEEDO.ACDACEANGDH;
		NOOBCFCGEJB = FAGMGGJEEDO.NOOBCFCGEJB;
		BDOLGIHOMJC = FAGMGGJEEDO.BDOLGIHOMJC;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (KMDKDPHBIHI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(KMDKDPHBIHI);
		}
		FKFBIALEBKE.WriteTo(ref PIDKCNDGKEF, ECPEAPJCDEI);
		DJDLOLDJBOD.WriteTo(ref PIDKCNDGKEF, KDAFDEPJHGB);
		if (IHOHFMDEBFC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(IHOHFMDEBFC);
		}
		if (BAELOPJDMHH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(BAELOPJDMHH);
		}
		if (JILLGFEECEA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(JILLGFEECEA);
		}
		if (EJMJFEJLLIH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(EJMJFEJLLIH);
		}
		if (PKBADLGAGDL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(PKBADLGAGDL);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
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
				KMDKDPHBIHI = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				FKFBIALEBKE.AddEntriesFrom(ref NJLELAOLJLP, ECPEAPJCDEI);
				break;
			case 24u:
			case 26u:
				DJDLOLDJBOD.AddEntriesFrom(ref NJLELAOLJLP, KDAFDEPJHGB);
				break;
			case 32u:
				IHOHFMDEBFC = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				BAELOPJDMHH = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				JILLGFEECEA = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				EJMJFEJLLIH = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				PKBADLGAGDL = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LKAOHPHJKKC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (KMDKDPHBIHI != FAGMGGJEEDO.KMDKDPHBIHI)
		{
			return false;
		}
		if (!FKFBIALEBKE.Equals(FAGMGGJEEDO.FKFBIALEBKE))
		{
			return false;
		}
		if (!DJDLOLDJBOD.Equals(FAGMGGJEEDO.DJDLOLDJBOD))
		{
			return false;
		}
		if (IHOHFMDEBFC != FAGMGGJEEDO.IHOHFMDEBFC)
		{
			return false;
		}
		if (BAELOPJDMHH != FAGMGGJEEDO.BAELOPJDMHH)
		{
			return false;
		}
		if (JILLGFEECEA != FAGMGGJEEDO.JILLGFEECEA)
		{
			return false;
		}
		if (EJMJFEJLLIH != FAGMGGJEEDO.EJMJFEJLLIH)
		{
			return false;
		}
		if (PKBADLGAGDL != FAGMGGJEEDO.PKBADLGAGDL)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
