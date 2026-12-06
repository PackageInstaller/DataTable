using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class FDHMBKNADLP : IMessage<FDHMBKNADLP>, IMessage, IEquatable<FDHMBKNADLP>, IDeepCloneable<FDHMBKNADLP>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<FDHMBKNADLP> MMNJJHHIGGP = new MessageParser<FDHMBKNADLP>(() => new FDHMBKNADLP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GHIFMDKICNB = 1;

	private uint NEBEOEIEGAI;

	public const int OIGMCAOFNBA = 2;

	private static readonly MapField<uint, CAGJJEPHEDN>.Codec LPKHIMFJFEP = new MapField<uint, CAGJJEPHEDN>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, CAGJJEPHEDN.IDHIIDONIOL), 18u);

	private readonly MapField<uint, CAGJJEPHEDN> MHFCBHIJCMD = new MapField<uint, CAGJJEPHEDN>();

	public const int CJLKHMNIDDC = 3;

	private static readonly FieldCodec<uint> FJEFBAHJCDD = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> MMFPLBDGHHF = new RepeatedField<uint>();

	public const int DGKFGMBHAKN = 4;

	private uint NMODLCLKJMJ;

	public const int IIBDEKBFBOD = 5;

	private static readonly MapField<uint, uint>.Codec EEFDHLLIBGC = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 42u);

	private readonly MapField<uint, uint> LCBEDMMOODC = new MapField<uint, uint>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<FDHMBKNADLP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ThemeReflection.Descriptor.MessageTypes.get_Item(95);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint FHIJJKLFAHG
	{
		get
		{
			return NEBEOEIEGAI;
		}
		set
		{
			NEBEOEIEGAI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, CAGJJEPHEDN> MHAAEOLCGCK => MHFCBHIJCMD;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> DNDNKIGPCDN => MMFPLBDGHHF;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint LPCLHAAFECG
	{
		get
		{
			return NMODLCLKJMJ;
		}
		set
		{
			NMODLCLKJMJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> OJFBPEDLJJL => LCBEDMMOODC;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FDHMBKNADLP(FDHMBKNADLP FAGMGGJEEDO)
		: this()
	{
		NEBEOEIEGAI = FAGMGGJEEDO.NEBEOEIEGAI;
		MHFCBHIJCMD = FAGMGGJEEDO.MHFCBHIJCMD.Clone();
		MMFPLBDGHHF = FAGMGGJEEDO.MMFPLBDGHHF.Clone();
		NMODLCLKJMJ = FAGMGGJEEDO.NMODLCLKJMJ;
		LCBEDMMOODC = FAGMGGJEEDO.LCBEDMMOODC.Clone();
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
	public FDHMBKNADLP Clone()
	{
		return new FDHMBKNADLP(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (FHIJJKLFAHG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(FHIJJKLFAHG);
		}
		MHFCBHIJCMD.WriteTo(ref PIDKCNDGKEF, LPKHIMFJFEP);
		MMFPLBDGHHF.WriteTo(ref PIDKCNDGKEF, FJEFBAHJCDD);
		if (LPCLHAAFECG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(LPCLHAAFECG);
		}
		LCBEDMMOODC.WriteTo(ref PIDKCNDGKEF, EEFDHLLIBGC);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 21762u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FDHMBKNADLP()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (FHIJJKLFAHG != 0)
		{
			num ^= FHIJJKLFAHG.GetHashCode();
		}
		num ^= MHAAEOLCGCK.GetHashCode();
		num ^= MMFPLBDGHHF.GetHashCode();
		if (LPCLHAAFECG != 0)
		{
			num ^= LPCLHAAFECG.GetHashCode();
		}
		num ^= OJFBPEDLJJL.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FDHMBKNADLP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.FHIJJKLFAHG != 0)
			{
				FHIJJKLFAHG = FAGMGGJEEDO.FHIJJKLFAHG;
			}
			MHFCBHIJCMD.Add(FAGMGGJEEDO.MHFCBHIJCMD);
			MMFPLBDGHHF.Add(FAGMGGJEEDO.MMFPLBDGHHF);
			if (FAGMGGJEEDO.LPCLHAAFECG != 0)
			{
				LPCLHAAFECG = FAGMGGJEEDO.LPCLHAAFECG;
			}
			LCBEDMMOODC.Add(FAGMGGJEEDO.LCBEDMMOODC);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FDHMBKNADLP);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (FHIJJKLFAHG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FHIJJKLFAHG);
		}
		num += MHFCBHIJCMD.CalculateSize(LPKHIMFJFEP);
		num += MMFPLBDGHHF.CalculateSize(FJEFBAHJCDD);
		if (LPCLHAAFECG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LPCLHAAFECG);
		}
		num += LCBEDMMOODC.CalculateSize(EEFDHLLIBGC);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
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
				FHIJJKLFAHG = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				MHFCBHIJCMD.AddEntriesFrom(ref NJLELAOLJLP, LPKHIMFJFEP);
				break;
			case 24u:
			case 26u:
				MMFPLBDGHHF.AddEntriesFrom(ref NJLELAOLJLP, FJEFBAHJCDD);
				break;
			case 32u:
				LPCLHAAFECG = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				LCBEDMMOODC.AddEntriesFrom(ref NJLELAOLJLP, EEFDHLLIBGC);
				break;
			}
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
	public bool Equals(FDHMBKNADLP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (FHIJJKLFAHG != FAGMGGJEEDO.FHIJJKLFAHG)
		{
			return false;
		}
		if (!MHAAEOLCGCK.Equals(FAGMGGJEEDO.MHAAEOLCGCK))
		{
			return false;
		}
		if (!MMFPLBDGHHF.Equals(FAGMGGJEEDO.MMFPLBDGHHF))
		{
			return false;
		}
		if (LPCLHAAFECG != FAGMGGJEEDO.LPCLHAAFECG)
		{
			return false;
		}
		if (!OJFBPEDLJJL.Equals(FAGMGGJEEDO.OJFBPEDLJJL))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
