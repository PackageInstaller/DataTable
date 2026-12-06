using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

[Obsolete]
public sealed class NAECPFLODJN : IMessage<NAECPFLODJN>, IMessage, IEquatable<NAECPFLODJN>, IDeepCloneable<NAECPFLODJN>, IBufferMessage
{
	private static readonly MessageParser<NAECPFLODJN> MMNJJHHIGGP = new MessageParser<NAECPFLODJN>(() => new NAECPFLODJN());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int HBMDOBDJCHD = 1;

	private long FOMCIHAPDOD;

	public const int OJMFBNIGPDF = 2;

	private static readonly MapField<uint, CKNBAEMJBAB>.Codec GEOIFMLIHAC = new MapField<uint, CKNBAEMJBAB>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, CKNBAEMJBAB.IDHIIDONIOL), 18u);

	private readonly MapField<uint, CKNBAEMJBAB> GLNDPDEBPHE = new MapField<uint, CKNBAEMJBAB>();

	public const int DJLCNIJLGAL = 4;

	private uint ABODCCODPPO;

	public const int GAHKGOAKPCH = 5;

	private uint FDGCPOGJLGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<NAECPFLODJN> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ThemeReflection.Descriptor.MessageTypes.get_Item(26);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long LEEDIBIMLMC
	{
		get
		{
			return FOMCIHAPDOD;
		}
		set
		{
			FOMCIHAPDOD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, CKNBAEMJBAB> LMFPOPFFKPI => GLNDPDEBPHE;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint LKKOKACDLFE
	{
		get
		{
			return ABODCCODPPO;
		}
		set
		{
			ABODCCODPPO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint GDENHINOHAJ
	{
		get
		{
			return FDGCPOGJLGP;
		}
		set
		{
			FDGCPOGJLGP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NAECPFLODJN(NAECPFLODJN FAGMGGJEEDO)
		: this()
	{
		FOMCIHAPDOD = FAGMGGJEEDO.FOMCIHAPDOD;
		GLNDPDEBPHE = FAGMGGJEEDO.GLNDPDEBPHE.Clone();
		ABODCCODPPO = FAGMGGJEEDO.ABODCCODPPO;
		FDGCPOGJLGP = FAGMGGJEEDO.FDGCPOGJLGP;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NAECPFLODJN()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (LEEDIBIMLMC != 0L)
		{
			num ^= LEEDIBIMLMC.GetHashCode();
		}
		num ^= LMFPOPFFKPI.GetHashCode();
		if (LKKOKACDLFE != 0)
		{
			num ^= LKKOKACDLFE.GetHashCode();
		}
		if (GDENHINOHAJ != 0)
		{
			num ^= GDENHINOHAJ.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NAECPFLODJN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.LEEDIBIMLMC != 0L)
			{
				LEEDIBIMLMC = FAGMGGJEEDO.LEEDIBIMLMC;
			}
			GLNDPDEBPHE.Add(FAGMGGJEEDO.GLNDPDEBPHE);
			if (FAGMGGJEEDO.LKKOKACDLFE != 0)
			{
				LKKOKACDLFE = FAGMGGJEEDO.LKKOKACDLFE;
			}
			if (FAGMGGJEEDO.GDENHINOHAJ != 0)
			{
				GDENHINOHAJ = FAGMGGJEEDO.GDENHINOHAJ;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NAECPFLODJN);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NAECPFLODJN Clone()
	{
		return new NAECPFLODJN(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (LEEDIBIMLMC != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(LEEDIBIMLMC);
		}
		num += GLNDPDEBPHE.CalculateSize(GEOIFMLIHAC);
		if (LKKOKACDLFE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LKKOKACDLFE);
		}
		if (GDENHINOHAJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GDENHINOHAJ);
		}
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
				LEEDIBIMLMC = NJLELAOLJLP.ReadInt64();
				break;
			case 18u:
				GLNDPDEBPHE.AddEntriesFrom(ref NJLELAOLJLP, GEOIFMLIHAC);
				break;
			case 32u:
				LKKOKACDLFE = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				GDENHINOHAJ = NJLELAOLJLP.ReadUInt32();
				break;
			}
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (LEEDIBIMLMC != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt64(LEEDIBIMLMC);
		}
		GLNDPDEBPHE.WriteTo(ref PIDKCNDGKEF, GEOIFMLIHAC);
		if (LKKOKACDLFE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(LKKOKACDLFE);
		}
		if (GDENHINOHAJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(GDENHINOHAJ);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NAECPFLODJN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (LEEDIBIMLMC != FAGMGGJEEDO.LEEDIBIMLMC)
		{
			return false;
		}
		if (!LMFPOPFFKPI.Equals(FAGMGGJEEDO.LMFPOPFFKPI))
		{
			return false;
		}
		if (LKKOKACDLFE != FAGMGGJEEDO.LKKOKACDLFE)
		{
			return false;
		}
		if (GDENHINOHAJ != FAGMGGJEEDO.GDENHINOHAJ)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
