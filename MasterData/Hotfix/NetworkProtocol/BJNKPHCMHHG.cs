using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class BJNKPHCMHHG : IMessage<BJNKPHCMHHG>, IMessage, IEquatable<BJNKPHCMHHG>, IDeepCloneable<BJNKPHCMHHG>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<BJNKPHCMHHG> MMNJJHHIGGP = new MessageParser<BJNKPHCMHHG>(() => new BJNKPHCMHHG());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MGFBHAMEFGN = 1;

	private uint JFNCNLLOBAA;

	public const int BIADOMKAMBF = 2;

	private static readonly MapField<uint, uint>.Codec BKNDEPBIDJF = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 18u);

	private readonly MapField<uint, uint> PNHPAIBIHOO = new MapField<uint, uint>();

	public const int LHIFNNNOGNE = 4;

	private static readonly MapField<uint, uint>.Codec AGJPMDCEOCG = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 34u);

	private readonly MapField<uint, uint> PLNLFFCOFFC = new MapField<uint, uint>();

	public const int AACMHBKCNPM = 6;

	private static readonly MapField<uint, uint>.Codec GMNOLDLCCGN = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 50u);

	private readonly MapField<uint, uint> IIIKIBNAAOF = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<BJNKPHCMHHG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GuildWarReflection.Descriptor.MessageTypes.get_Item(12);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
	public MapField<uint, uint> HKECMDNGLKH => PNHPAIBIHOO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> FNBBNBMIJLN => PLNLFFCOFFC;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> NEJLHJBCNNK => IIIKIBNAAOF;

	public uint KGGCAEPMFHB()
	{
		return 22038u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BJNKPHCMHHG()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BJNKPHCMHHG(BJNKPHCMHHG FAGMGGJEEDO)
		: this()
	{
		JFNCNLLOBAA = FAGMGGJEEDO.JFNCNLLOBAA;
		PNHPAIBIHOO = FAGMGGJEEDO.PNHPAIBIHOO.Clone();
		PLNLFFCOFFC = FAGMGGJEEDO.PLNLFFCOFFC.Clone();
		IIIKIBNAAOF = FAGMGGJEEDO.IIIKIBNAAOF.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BJNKPHCMHHG FAGMGGJEEDO)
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
		if (!HKECMDNGLKH.Equals(FAGMGGJEEDO.HKECMDNGLKH))
		{
			return false;
		}
		if (!FNBBNBMIJLN.Equals(FAGMGGJEEDO.FNBBNBMIJLN))
		{
			return false;
		}
		if (!NEJLHJBCNNK.Equals(FAGMGGJEEDO.NEJLHJBCNNK))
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
		if (LMCKFHOGJDO != 0)
		{
			num ^= LMCKFHOGJDO.GetHashCode();
		}
		num ^= HKECMDNGLKH.GetHashCode();
		num ^= FNBBNBMIJLN.GetHashCode();
		num ^= NEJLHJBCNNK.GetHashCode();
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(BJNKPHCMHHG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.LMCKFHOGJDO != 0)
			{
				LMCKFHOGJDO = FAGMGGJEEDO.LMCKFHOGJDO;
			}
			PNHPAIBIHOO.Add(FAGMGGJEEDO.PNHPAIBIHOO);
			PLNLFFCOFFC.Add(FAGMGGJEEDO.PLNLFFCOFFC);
			IIIKIBNAAOF.Add(FAGMGGJEEDO.IIIKIBNAAOF);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
	public int CalculateSize()
	{
		int num = 0;
		if (LMCKFHOGJDO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LMCKFHOGJDO);
		}
		num += PNHPAIBIHOO.CalculateSize(BKNDEPBIDJF);
		num += PLNLFFCOFFC.CalculateSize(AGJPMDCEOCG);
		num += IIIKIBNAAOF.CalculateSize(GMNOLDLCCGN);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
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
		PNHPAIBIHOO.WriteTo(ref PIDKCNDGKEF, BKNDEPBIDJF);
		PLNLFFCOFFC.WriteTo(ref PIDKCNDGKEF, AGJPMDCEOCG);
		IIIKIBNAAOF.WriteTo(ref PIDKCNDGKEF, GMNOLDLCCGN);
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
				LMCKFHOGJDO = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				PNHPAIBIHOO.AddEntriesFrom(ref NJLELAOLJLP, BKNDEPBIDJF);
				break;
			case 34u:
				PLNLFFCOFFC.AddEntriesFrom(ref NJLELAOLJLP, AGJPMDCEOCG);
				break;
			case 50u:
				IIIKIBNAAOF.AddEntriesFrom(ref NJLELAOLJLP, GMNOLDLCCGN);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BJNKPHCMHHG Clone()
	{
		return new BJNKPHCMHHG(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BJNKPHCMHHG);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
