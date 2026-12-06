using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class CDKFNDHBLJH : IMessage<CDKFNDHBLJH>, IMessage, IEquatable<CDKFNDHBLJH>, IDeepCloneable<CDKFNDHBLJH>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<CDKFNDHBLJH> MMNJJHHIGGP = new MessageParser<CDKFNDHBLJH>(() => new CDKFNDHBLJH());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MBKDANLEPDK = 1;

	private INCOCGJCMFI GCMIOPOCHGH;

	public const int DDAKOEAKPGI = 2;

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
	public static MessageParser<CDKFNDHBLJH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => BattlepassReflection.Descriptor.MessageTypes.get_Item(13);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CDKFNDHBLJH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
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
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CDKFNDHBLJH(CDKFNDHBLJH FAGMGGJEEDO)
		: this()
	{
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		KFFBMACOLHD = FAGMGGJEEDO.KFFBMACOLHD;
		JMBBMBOMCKB = FAGMGGJEEDO.JMBBMBOMCKB;
		ADGHJCANHNB = FAGMGGJEEDO.ADGHJCANHNB.Clone();
		DBKNCMFJAHB = FAGMGGJEEDO.DBKNCMFJAHB.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CDKFNDHBLJH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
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

	public uint KGGCAEPMFHB()
	{
		return 12302u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (NLCEOGLCJCH != INCOCGJCMFI.None)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteEnum((int)NLCEOGLCJCH);
		}
		if (BPFEPODOAGF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CDKFNDHBLJH);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CDKFNDHBLJH Clone()
	{
		return new CDKFNDHBLJH(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CDKFNDHBLJH()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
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
				NLCEOGLCJCH = (INCOCGJCMFI)NJLELAOLJLP.ReadEnum();
				break;
			case 16u:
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
}
