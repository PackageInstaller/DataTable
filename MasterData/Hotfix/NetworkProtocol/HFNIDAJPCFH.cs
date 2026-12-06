using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class HFNIDAJPCFH : IMessage<HFNIDAJPCFH>, IMessage, IEquatable<HFNIDAJPCFH>, IDeepCloneable<HFNIDAJPCFH>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<HFNIDAJPCFH> MMNJJHHIGGP = new MessageParser<HFNIDAJPCFH>(() => new HFNIDAJPCFH());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PGDICCPJIMO = 1;

	private uint LEEGEFDPOFE;

	public const int MBKDANLEPDK = 2;

	private INCOCGJCMFI GCMIOPOCHGH;

	public const int DDAKOEAKPGI = 3;

	private uint KFFBMACOLHD;

	public const int NIHNOCKBDPG = 4;

	private HBDLCJFLECG JMBBMBOMCKB;

	public const int AHNCPAAJGLM = 5;

	private static readonly MapField<uint, KOBCEEDIILF>.Codec POBBCMJAPJO = new MapField<uint, KOBCEEDIILF>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, KOBCEEDIILF.IDHIIDONIOL), 42u);

	private readonly MapField<uint, KOBCEEDIILF> ADGHJCANHNB = new MapField<uint, KOBCEEDIILF>();

	public const int HOIJPCJNNMF = 6;

	private static readonly MapField<uint, KOBCEEDIILF>.Codec BFKHJNBNMFN = new MapField<uint, KOBCEEDIILF>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, KOBCEEDIILF.IDHIIDONIOL), 50u);

	private readonly MapField<uint, KOBCEEDIILF> DBKNCMFJAHB = new MapField<uint, KOBCEEDIILF>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<HFNIDAJPCFH> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BattlepassCommonReflection.Descriptor.MessageTypes.get_Item(2);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint KPHCPDGPJBC
	{
		get
		{
			return LEEGEFDPOFE;
		}
		set
		{
			LEEGEFDPOFE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public INCOCGJCMFI NLCEOGLCJCH
	{
		get
		{
			return GCMIOPOCHGH;
		}
		set
		{
			GCMIOPOCHGH = value;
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
	public HBDLCJFLECG MJCJGJMKAGE
	{
		get
		{
			return JMBBMBOMCKB;
		}
		set
		{
			JMBBMBOMCKB = value;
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
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (KPHCPDGPJBC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(KPHCPDGPJBC);
		}
		if (NLCEOGLCJCH != INCOCGJCMFI.None)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteEnum((int)NLCEOGLCJCH);
		}
		if (BPFEPODOAGF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(BPFEPODOAGF);
		}
		if (MJCJGJMKAGE != HBDLCJFLECG.GetTypeNone)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteEnum((int)MJCJGJMKAGE);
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HFNIDAJPCFH);
	}

	public uint KGGCAEPMFHB()
	{
		return 12352u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(HFNIDAJPCFH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (KPHCPDGPJBC != FAGMGGJEEDO.KPHCPDGPJBC)
		{
			return false;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (BPFEPODOAGF != FAGMGGJEEDO.BPFEPODOAGF)
		{
			return false;
		}
		if (MJCJGJMKAGE != FAGMGGJEEDO.MJCJGJMKAGE)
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HFNIDAJPCFH Clone()
	{
		return new HFNIDAJPCFH(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HFNIDAJPCFH()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (KPHCPDGPJBC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KPHCPDGPJBC);
		}
		if (NLCEOGLCJCH != INCOCGJCMFI.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)NLCEOGLCJCH);
		}
		if (BPFEPODOAGF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BPFEPODOAGF);
		}
		if (MJCJGJMKAGE != HBDLCJFLECG.GetTypeNone)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)MJCJGJMKAGE);
		}
		num += ADGHJCANHNB.CalculateSize(POBBCMJAPJO);
		num += DBKNCMFJAHB.CalculateSize(BFKHJNBNMFN);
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
			case 8u:
				KPHCPDGPJBC = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				NLCEOGLCJCH = (INCOCGJCMFI)NJLELAOLJLP.ReadEnum();
				break;
			case 24u:
				BPFEPODOAGF = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				MJCJGJMKAGE = (HBDLCJFLECG)NJLELAOLJLP.ReadEnum();
				break;
			case 42u:
				ADGHJCANHNB.AddEntriesFrom(ref NJLELAOLJLP, POBBCMJAPJO);
				break;
			case 50u:
				DBKNCMFJAHB.AddEntriesFrom(ref NJLELAOLJLP, BFKHJNBNMFN);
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
	public void MergeFrom(HFNIDAJPCFH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.KPHCPDGPJBC != 0)
			{
				KPHCPDGPJBC = FAGMGGJEEDO.KPHCPDGPJBC;
			}
			if (FAGMGGJEEDO.NLCEOGLCJCH != INCOCGJCMFI.None)
			{
				NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
			}
			if (FAGMGGJEEDO.BPFEPODOAGF != 0)
			{
				BPFEPODOAGF = FAGMGGJEEDO.BPFEPODOAGF;
			}
			if (FAGMGGJEEDO.MJCJGJMKAGE != HBDLCJFLECG.GetTypeNone)
			{
				MJCJGJMKAGE = FAGMGGJEEDO.MJCJGJMKAGE;
			}
			ADGHJCANHNB.Add(FAGMGGJEEDO.ADGHJCANHNB);
			DBKNCMFJAHB.Add(FAGMGGJEEDO.DBKNCMFJAHB);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HFNIDAJPCFH(HFNIDAJPCFH FAGMGGJEEDO)
		: this()
	{
		LEEGEFDPOFE = FAGMGGJEEDO.LEEGEFDPOFE;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		KFFBMACOLHD = FAGMGGJEEDO.KFFBMACOLHD;
		JMBBMBOMCKB = FAGMGGJEEDO.JMBBMBOMCKB;
		ADGHJCANHNB = FAGMGGJEEDO.ADGHJCANHNB.Clone();
		DBKNCMFJAHB = FAGMGGJEEDO.DBKNCMFJAHB.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (KPHCPDGPJBC != 0)
		{
			num ^= KPHCPDGPJBC.GetHashCode();
		}
		if (NLCEOGLCJCH != INCOCGJCMFI.None)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (BPFEPODOAGF != 0)
		{
			num ^= BPFEPODOAGF.GetHashCode();
		}
		if (MJCJGJMKAGE != HBDLCJFLECG.GetTypeNone)
		{
			num ^= MJCJGJMKAGE.GetHashCode();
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
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}
}
