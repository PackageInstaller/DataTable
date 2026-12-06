using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class BFNGAIJDAAE : IMessage<BFNGAIJDAAE>, IMessage, IEquatable<BFNGAIJDAAE>, IDeepCloneable<BFNGAIJDAAE>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<BFNGAIJDAAE> MMNJJHHIGGP = new MessageParser<BFNGAIJDAAE>(() => new BFNGAIJDAAE());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int HKGDDBKCNBL = 1;

	private OEGLCICNAOB EBICKKANKAK;

	public const int DDAKOEAKPGI = 2;

	private uint KFFBMACOLHD;

	public const int AANMNICICON = 3;

	private HBDLCJFLECG JMBALGOLLEG;

	public const int AHNCPAAJGLM = 4;

	private static readonly MapField<uint, KOBCEEDIILF>.Codec POBBCMJAPJO = new MapField<uint, KOBCEEDIILF>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, KOBCEEDIILF.IDHIIDONIOL), 34u);

	private readonly MapField<uint, KOBCEEDIILF> ADGHJCANHNB = new MapField<uint, KOBCEEDIILF>();

	public const int HOIJPCJNNMF = 5;

	private static readonly MapField<uint, KOBCEEDIILF>.Codec BFKHJNBNMFN = new MapField<uint, KOBCEEDIILF>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, KOBCEEDIILF.IDHIIDONIOL), 42u);

	private readonly MapField<uint, KOBCEEDIILF> DBKNCMFJAHB = new MapField<uint, KOBCEEDIILF>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<BFNGAIJDAAE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ActivityReflection.Descriptor.MessageTypes.get_Item(30);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OEGLCICNAOB KDLDDGGLGFI
	{
		get
		{
			return EBICKKANKAK;
		}
		set
		{
			EBICKKANKAK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BPFEPODOAGF
	{
		get
		{
			return KFFBMACOLHD;
		}
		set
		{
			KFFBMACOLHD = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HBDLCJFLECG JGPLIONLMGG
	{
		get
		{
			return JMBALGOLLEG;
		}
		set
		{
			JMBALGOLLEG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, KOBCEEDIILF> DJNBHOBFNNP => ADGHJCANHNB;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, KOBCEEDIILF> MGLGBMPGPFO => DBKNCMFJAHB;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BFNGAIJDAAE);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BFNGAIJDAAE Clone()
	{
		return new BFNGAIJDAAE(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (KDLDDGGLGFI != OEGLCICNAOB.Normal)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteEnum((int)KDLDDGGLGFI);
		}
		if (BPFEPODOAGF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BPFEPODOAGF);
		}
		if (JGPLIONLMGG != HBDLCJFLECG.GetTypeNone)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteEnum((int)JGPLIONLMGG);
		}
		ADGHJCANHNB.WriteTo(ref PIDKCNDGKEF, POBBCMJAPJO);
		DBKNCMFJAHB.WriteTo(ref PIDKCNDGKEF, BFKHJNBNMFN);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
	public BFNGAIJDAAE()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BFNGAIJDAAE(BFNGAIJDAAE FAGMGGJEEDO)
		: this()
	{
		EBICKKANKAK = FAGMGGJEEDO.EBICKKANKAK;
		KFFBMACOLHD = FAGMGGJEEDO.KFFBMACOLHD;
		JMBALGOLLEG = FAGMGGJEEDO.JMBALGOLLEG;
		ADGHJCANHNB = FAGMGGJEEDO.ADGHJCANHNB.Clone();
		DBKNCMFJAHB = FAGMGGJEEDO.DBKNCMFJAHB.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 12580u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (KDLDDGGLGFI != OEGLCICNAOB.Normal)
		{
			num ^= KDLDDGGLGFI.GetHashCode();
		}
		if (BPFEPODOAGF != 0)
		{
			num ^= BPFEPODOAGF.GetHashCode();
		}
		if (JGPLIONLMGG != HBDLCJFLECG.GetTypeNone)
		{
			num ^= JGPLIONLMGG.GetHashCode();
		}
		num ^= DJNBHOBFNNP.GetHashCode();
		num ^= MGLGBMPGPFO.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BFNGAIJDAAE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (KDLDDGGLGFI != FAGMGGJEEDO.KDLDDGGLGFI)
		{
			return false;
		}
		if (BPFEPODOAGF != FAGMGGJEEDO.BPFEPODOAGF)
		{
			return false;
		}
		if (JGPLIONLMGG != FAGMGGJEEDO.JGPLIONLMGG)
		{
			return false;
		}
		if (!DJNBHOBFNNP.Equals(FAGMGGJEEDO.DJNBHOBFNNP))
		{
			return false;
		}
		if (!MGLGBMPGPFO.Equals(FAGMGGJEEDO.MGLGBMPGPFO))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (KDLDDGGLGFI != OEGLCICNAOB.Normal)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)KDLDDGGLGFI);
		}
		if (BPFEPODOAGF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BPFEPODOAGF);
		}
		if (JGPLIONLMGG != HBDLCJFLECG.GetTypeNone)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)JGPLIONLMGG);
		}
		num += ADGHJCANHNB.CalculateSize(POBBCMJAPJO);
		num += DBKNCMFJAHB.CalculateSize(BFKHJNBNMFN);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BFNGAIJDAAE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.KDLDDGGLGFI != OEGLCICNAOB.Normal)
			{
				KDLDDGGLGFI = FAGMGGJEEDO.KDLDDGGLGFI;
			}
			if (FAGMGGJEEDO.BPFEPODOAGF != 0)
			{
				BPFEPODOAGF = FAGMGGJEEDO.BPFEPODOAGF;
			}
			if (FAGMGGJEEDO.JGPLIONLMGG != HBDLCJFLECG.GetTypeNone)
			{
				JGPLIONLMGG = FAGMGGJEEDO.JGPLIONLMGG;
			}
			ADGHJCANHNB.Add(FAGMGGJEEDO.ADGHJCANHNB);
			DBKNCMFJAHB.Add(FAGMGGJEEDO.DBKNCMFJAHB);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				KDLDDGGLGFI = (OEGLCICNAOB)NJLELAOLJLP.ReadEnum();
				break;
			case 16u:
				BPFEPODOAGF = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				JGPLIONLMGG = (HBDLCJFLECG)NJLELAOLJLP.ReadEnum();
				break;
			case 34u:
				ADGHJCANHNB.AddEntriesFrom(ref NJLELAOLJLP, POBBCMJAPJO);
				break;
			case 42u:
				DBKNCMFJAHB.AddEntriesFrom(ref NJLELAOLJLP, BFKHJNBNMFN);
				break;
			}
		}
	}
}
