using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class CCJKFNPKFNM : IMessage<CCJKFNPKFNM>, IMessage, IEquatable<CCJKFNPKFNM>, IDeepCloneable<CCJKFNPKFNM>, IBufferMessage
{
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static class MIHIKONABOE
	{
		public enum IHBOPEJIFDP
		{
			[OriginalName("None")]
			None,
			[OriginalName("Playing")]
			Playing,
			[OriginalName("Complete")]
			Complete,
			[OriginalName("Pause")]
			Pause
		}
	}

	private static readonly MessageParser<CCJKFNPKFNM> MMNJJHHIGGP = new MessageParser<CCJKFNPKFNM>(() => new CCJKFNPKFNM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int PNOFBLHLOIM = 2;

	private MIHIKONABOE.IHBOPEJIFDP ENGLNJNNAOJ;

	public const int KAPFLDAODCJ = 3;

	private bool CFPGMINJHLJ;

	public const int LGGHMEGCALN = 4;

	private uint MJLALMLBKDN;

	public const int NICDHGDHEMB = 5;

	private static readonly MapField<uint, uint>.Codec LONNEMIKFJF = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 42u);

	private readonly MapField<uint, uint> DKNCILNIILM = new MapField<uint, uint>();

	public const int BHLNMFKBBMC = 6;

	private uint FMMCEOLHMMG;

	public const int ALMELOAIBKN = 7;

	private static readonly MapField<uint, IJIGANPAKKD>.Codec OICCDKKHJPF = new MapField<uint, IJIGANPAKKD>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, IJIGANPAKKD.IDHIIDONIOL), 58u);

	private readonly MapField<uint, IJIGANPAKKD> EBGPBHHIDNA = new MapField<uint, IJIGANPAKKD>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<CCJKFNPKFNM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ThemeReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MIHIKONABOE.IHBOPEJIFDP OFCHBADIANN
	{
		get
		{
			return ENGLNJNNAOJ;
		}
		set
		{
			ENGLNJNNAOJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool AMIMBJODCHH
	{
		get
		{
			return CFPGMINJHLJ;
		}
		set
		{
			CFPGMINJHLJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint OBABGIKACIM
	{
		get
		{
			return MJLALMLBKDN;
		}
		set
		{
			MJLALMLBKDN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> IAGACIPGBOG => DKNCILNIILM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint ICGIOOANFAI
	{
		get
		{
			return FMMCEOLHMMG;
		}
		set
		{
			FMMCEOLHMMG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, IJIGANPAKKD> POEEBHIEEAJ => EBGPBHHIDNA;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(CCJKFNPKFNM FAGMGGJEEDO)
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
		if (OFCHBADIANN != FAGMGGJEEDO.OFCHBADIANN)
		{
			return false;
		}
		if (AMIMBJODCHH != FAGMGGJEEDO.AMIMBJODCHH)
		{
			return false;
		}
		if (OBABGIKACIM != FAGMGGJEEDO.OBABGIKACIM)
		{
			return false;
		}
		if (!IAGACIPGBOG.Equals(FAGMGGJEEDO.IAGACIPGBOG))
		{
			return false;
		}
		if (ICGIOOANFAI != FAGMGGJEEDO.ICGIOOANFAI)
		{
			return false;
		}
		if (!POEEBHIEEAJ.Equals(FAGMGGJEEDO.POEEBHIEEAJ))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CCJKFNPKFNM Clone()
	{
		return new CCJKFNPKFNM(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (OFCHBADIANN != MIHIKONABOE.IHBOPEJIFDP.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)OFCHBADIANN);
		}
		if (AMIMBJODCHH)
		{
			num += 2;
		}
		if (OBABGIKACIM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OBABGIKACIM);
		}
		num += DKNCILNIILM.CalculateSize(LONNEMIKFJF);
		if (ICGIOOANFAI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ICGIOOANFAI);
		}
		num += EBGPBHHIDNA.CalculateSize(OICCDKKHJPF);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (OFCHBADIANN != MIHIKONABOE.IHBOPEJIFDP.None)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteEnum((int)OFCHBADIANN);
		}
		if (AMIMBJODCHH)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteBool(AMIMBJODCHH);
		}
		if (OBABGIKACIM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(OBABGIKACIM);
		}
		DKNCILNIILM.WriteTo(ref PIDKCNDGKEF, LONNEMIKFJF);
		if (ICGIOOANFAI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(ICGIOOANFAI);
		}
		EBGPBHHIDNA.WriteTo(ref PIDKCNDGKEF, OICCDKKHJPF);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CCJKFNPKFNM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.OFCHBADIANN != MIHIKONABOE.IHBOPEJIFDP.None)
			{
				OFCHBADIANN = FAGMGGJEEDO.OFCHBADIANN;
			}
			if (FAGMGGJEEDO.AMIMBJODCHH)
			{
				AMIMBJODCHH = FAGMGGJEEDO.AMIMBJODCHH;
			}
			if (FAGMGGJEEDO.OBABGIKACIM != 0)
			{
				OBABGIKACIM = FAGMGGJEEDO.OBABGIKACIM;
			}
			DKNCILNIILM.Add(FAGMGGJEEDO.DKNCILNIILM);
			if (FAGMGGJEEDO.ICGIOOANFAI != 0)
			{
				ICGIOOANFAI = FAGMGGJEEDO.ICGIOOANFAI;
			}
			EBGPBHHIDNA.Add(FAGMGGJEEDO.EBGPBHHIDNA);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				OFCHBADIANN = (MIHIKONABOE.IHBOPEJIFDP)NJLELAOLJLP.ReadEnum();
				break;
			case 24u:
				AMIMBJODCHH = NJLELAOLJLP.ReadBool();
				break;
			case 32u:
				OBABGIKACIM = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				DKNCILNIILM.AddEntriesFrom(ref NJLELAOLJLP, LONNEMIKFJF);
				break;
			case 48u:
				ICGIOOANFAI = NJLELAOLJLP.ReadUInt32();
				break;
			case 58u:
				EBGPBHHIDNA.AddEntriesFrom(ref NJLELAOLJLP, OICCDKKHJPF);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CCJKFNPKFNM(CCJKFNPKFNM FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		ENGLNJNNAOJ = FAGMGGJEEDO.ENGLNJNNAOJ;
		CFPGMINJHLJ = FAGMGGJEEDO.CFPGMINJHLJ;
		MJLALMLBKDN = FAGMGGJEEDO.MJLALMLBKDN;
		DKNCILNIILM = FAGMGGJEEDO.DKNCILNIILM.Clone();
		FMMCEOLHMMG = FAGMGGJEEDO.FMMCEOLHMMG;
		EBGPBHHIDNA = FAGMGGJEEDO.EBGPBHHIDNA.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CCJKFNPKFNM);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CCJKFNPKFNM()
	{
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
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (OFCHBADIANN != MIHIKONABOE.IHBOPEJIFDP.None)
		{
			num ^= OFCHBADIANN.GetHashCode();
		}
		if (AMIMBJODCHH)
		{
			num ^= AMIMBJODCHH.GetHashCode();
		}
		if (OBABGIKACIM != 0)
		{
			num ^= OBABGIKACIM.GetHashCode();
		}
		num ^= IAGACIPGBOG.GetHashCode();
		if (ICGIOOANFAI != 0)
		{
			num ^= ICGIOOANFAI.GetHashCode();
		}
		num ^= POEEBHIEEAJ.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
