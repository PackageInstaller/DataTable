using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class EIKCOBOJKIL : IMessage<EIKCOBOJKIL>, IMessage, IEquatable<EIKCOBOJKIL>, IDeepCloneable<EIKCOBOJKIL>, IBufferMessage
{
	private static readonly MessageParser<EIKCOBOJKIL> MMNJJHHIGGP = new MessageParser<EIKCOBOJKIL>(() => new EIKCOBOJKIL());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GNLHMIMJBAF = 1;

	private CLBFHBIFLPO NGNLOLDJHDM;

	public const int EGKFAEMHOBF = 2;

	private static readonly MapField<uint, uint>.Codec BPDLANNODMM = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 18u);

	private readonly MapField<uint, uint> MOKKKCBDIOA = new MapField<uint, uint>();

	public const int EHCKLAIJLIP = 3;

	private static readonly MapField<uint, uint>.Codec JPCCOKKHGGH = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 26u);

	private readonly MapField<uint, uint> GNGOECLEAAH = new MapField<uint, uint>();

	public const int ECLKOGFOPII = 4;

	private uint HFKKKJOOMBP;

	public const int IKCFCKHHLFH = 5;

	private uint KOBPMDMLEJO;

	public const int KFFMBDJNKKP = 6;

	private uint EACCAJKCJAG;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<EIKCOBOJKIL> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(57);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CLBFHBIFLPO LKAGCAPLJOM
	{
		get
		{
			return NGNLOLDJHDM;
		}
		set
		{
			NGNLOLDJHDM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> FLNJCFEOKCF => MOKKKCBDIOA;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> OPAEIHICLBN => GNGOECLEAAH;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint BAOEPAKCDLP
	{
		get
		{
			return HFKKKJOOMBP;
		}
		set
		{
			HFKKKJOOMBP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint NMNILIOKKFP
	{
		get
		{
			return KOBPMDMLEJO;
		}
		set
		{
			KOBPMDMLEJO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint NEHAAJCANMG
	{
		get
		{
			return EACCAJKCJAG;
		}
		set
		{
			EACCAJKCJAG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EIKCOBOJKIL(EIKCOBOJKIL FAGMGGJEEDO)
		: this()
	{
		NGNLOLDJHDM = FAGMGGJEEDO.NGNLOLDJHDM;
		MOKKKCBDIOA = FAGMGGJEEDO.MOKKKCBDIOA.Clone();
		GNGOECLEAAH = FAGMGGJEEDO.GNGOECLEAAH.Clone();
		HFKKKJOOMBP = FAGMGGJEEDO.HFKKKJOOMBP;
		KOBPMDMLEJO = FAGMGGJEEDO.KOBPMDMLEJO;
		EACCAJKCJAG = FAGMGGJEEDO.EACCAJKCJAG;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EIKCOBOJKIL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.LKAGCAPLJOM != CLBFHBIFLPO.WishNone)
			{
				LKAGCAPLJOM = FAGMGGJEEDO.LKAGCAPLJOM;
			}
			MOKKKCBDIOA.Add(FAGMGGJEEDO.MOKKKCBDIOA);
			GNGOECLEAAH.Add(FAGMGGJEEDO.GNGOECLEAAH);
			if (FAGMGGJEEDO.BAOEPAKCDLP != 0)
			{
				BAOEPAKCDLP = FAGMGGJEEDO.BAOEPAKCDLP;
			}
			if (FAGMGGJEEDO.NMNILIOKKFP != 0)
			{
				NMNILIOKKFP = FAGMGGJEEDO.NMNILIOKKFP;
			}
			if (FAGMGGJEEDO.NEHAAJCANMG != 0)
			{
				NEHAAJCANMG = FAGMGGJEEDO.NEHAAJCANMG;
			}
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
				LKAGCAPLJOM = (CLBFHBIFLPO)NJLELAOLJLP.ReadEnum();
				break;
			case 18u:
				MOKKKCBDIOA.AddEntriesFrom(ref NJLELAOLJLP, BPDLANNODMM);
				break;
			case 26u:
				GNGOECLEAAH.AddEntriesFrom(ref NJLELAOLJLP, JPCCOKKHGGH);
				break;
			case 32u:
				BAOEPAKCDLP = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				NMNILIOKKFP = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				NEHAAJCANMG = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EIKCOBOJKIL);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EIKCOBOJKIL()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (LKAGCAPLJOM != CLBFHBIFLPO.WishNone)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteEnum((int)LKAGCAPLJOM);
		}
		MOKKKCBDIOA.WriteTo(ref PIDKCNDGKEF, BPDLANNODMM);
		GNGOECLEAAH.WriteTo(ref PIDKCNDGKEF, JPCCOKKHGGH);
		if (BAOEPAKCDLP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(BAOEPAKCDLP);
		}
		if (NMNILIOKKFP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(NMNILIOKKFP);
		}
		if (NEHAAJCANMG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(NEHAAJCANMG);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EIKCOBOJKIL Clone()
	{
		return new EIKCOBOJKIL(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(EIKCOBOJKIL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (LKAGCAPLJOM != FAGMGGJEEDO.LKAGCAPLJOM)
		{
			return false;
		}
		if (!FLNJCFEOKCF.Equals(FAGMGGJEEDO.FLNJCFEOKCF))
		{
			return false;
		}
		if (!OPAEIHICLBN.Equals(FAGMGGJEEDO.OPAEIHICLBN))
		{
			return false;
		}
		if (BAOEPAKCDLP != FAGMGGJEEDO.BAOEPAKCDLP)
		{
			return false;
		}
		if (NMNILIOKKFP != FAGMGGJEEDO.NMNILIOKKFP)
		{
			return false;
		}
		if (NEHAAJCANMG != FAGMGGJEEDO.NEHAAJCANMG)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (LKAGCAPLJOM != CLBFHBIFLPO.WishNone)
		{
			num ^= LKAGCAPLJOM.GetHashCode();
		}
		num ^= FLNJCFEOKCF.GetHashCode();
		num ^= OPAEIHICLBN.GetHashCode();
		if (BAOEPAKCDLP != 0)
		{
			num ^= BAOEPAKCDLP.GetHashCode();
		}
		if (NMNILIOKKFP != 0)
		{
			num ^= NMNILIOKKFP.GetHashCode();
		}
		if (NEHAAJCANMG != 0)
		{
			num ^= NEHAAJCANMG.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (LKAGCAPLJOM != CLBFHBIFLPO.WishNone)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)LKAGCAPLJOM);
		}
		num += MOKKKCBDIOA.CalculateSize(BPDLANNODMM);
		num += GNGOECLEAAH.CalculateSize(JPCCOKKHGGH);
		if (BAOEPAKCDLP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BAOEPAKCDLP);
		}
		if (NMNILIOKKFP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NMNILIOKKFP);
		}
		if (NEHAAJCANMG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NEHAAJCANMG);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
