using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class BIOODCPOCCH : IMessage<BIOODCPOCCH>, IMessage, IEquatable<BIOODCPOCCH>, IDeepCloneable<BIOODCPOCCH>, IBufferMessage
{
	private static readonly MessageParser<BIOODCPOCCH> MMNJJHHIGGP = new MessageParser<BIOODCPOCCH>(() => new BIOODCPOCCH());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KFFMBDJNKKP = 1;

	private uint EACCAJKCJAG;

	public const int ICHHGNJMLMM = 2;

	private BINPFOCFNGJ AHHEOFFANKI;

	public const int DIOJMEKODMA = 3;

	private static readonly MapField<uint, uint>.Codec CFOHEBKAMFL = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 26u);

	private readonly MapField<uint, uint> BKHPOOHENIN = new MapField<uint, uint>();

	public const int KCICKBNFMMP = 4;

	private long IADMCCJOILG;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<BIOODCPOCCH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkovSeasonReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BINPFOCFNGJ KGGCLLMDHNK
	{
		get
		{
			return AHHEOFFANKI;
		}
		set
		{
			AHHEOFFANKI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> OBFOOLEJCAG => BKHPOOHENIN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long IMNCAHHPCAH
	{
		get
		{
			return IADMCCJOILG;
		}
		set
		{
			IADMCCJOILG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BIOODCPOCCH Clone()
	{
		return new BIOODCPOCCH(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (NEHAAJCANMG != 0)
		{
			num ^= NEHAAJCANMG.GetHashCode();
		}
		if (AHHEOFFANKI != null)
		{
			num ^= KGGCLLMDHNK.GetHashCode();
		}
		num ^= OBFOOLEJCAG.GetHashCode();
		if (IMNCAHHPCAH != 0L)
		{
			num ^= IMNCAHHPCAH.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BIOODCPOCCH(BIOODCPOCCH FAGMGGJEEDO)
		: this()
	{
		EACCAJKCJAG = FAGMGGJEEDO.EACCAJKCJAG;
		AHHEOFFANKI = ((FAGMGGJEEDO.AHHEOFFANKI != null) ? FAGMGGJEEDO.AHHEOFFANKI.Clone() : null);
		BKHPOOHENIN = FAGMGGJEEDO.BKHPOOHENIN.Clone();
		IADMCCJOILG = FAGMGGJEEDO.IADMCCJOILG;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BIOODCPOCCH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.NEHAAJCANMG != 0)
		{
			NEHAAJCANMG = FAGMGGJEEDO.NEHAAJCANMG;
		}
		if (FAGMGGJEEDO.AHHEOFFANKI != null)
		{
			if (AHHEOFFANKI == null)
			{
				KGGCLLMDHNK = new BINPFOCFNGJ();
			}
			KGGCLLMDHNK.MergeFrom(FAGMGGJEEDO.KGGCLLMDHNK);
		}
		BKHPOOHENIN.Add(FAGMGGJEEDO.BKHPOOHENIN);
		if (FAGMGGJEEDO.IMNCAHHPCAH != 0L)
		{
			IMNCAHHPCAH = FAGMGGJEEDO.IMNCAHHPCAH;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
				NEHAAJCANMG = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				if (AHHEOFFANKI == null)
				{
					KGGCLLMDHNK = new BINPFOCFNGJ();
				}
				NJLELAOLJLP.ReadMessage(KGGCLLMDHNK);
				break;
			case 26u:
				BKHPOOHENIN.AddEntriesFrom(ref NJLELAOLJLP, CFOHEBKAMFL);
				break;
			case 32u:
				IMNCAHHPCAH = NJLELAOLJLP.ReadInt64();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (NEHAAJCANMG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NEHAAJCANMG);
		}
		if (AHHEOFFANKI != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(KGGCLLMDHNK);
		}
		num += BKHPOOHENIN.CalculateSize(CFOHEBKAMFL);
		if (IMNCAHHPCAH != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(IMNCAHHPCAH);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BIOODCPOCCH()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BIOODCPOCCH);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (NEHAAJCANMG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(NEHAAJCANMG);
		}
		if (AHHEOFFANKI != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(KGGCLLMDHNK);
		}
		BKHPOOHENIN.WriteTo(ref PIDKCNDGKEF, CFOHEBKAMFL);
		if (IMNCAHHPCAH != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt64(IMNCAHHPCAH);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(BIOODCPOCCH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NEHAAJCANMG != FAGMGGJEEDO.NEHAAJCANMG)
		{
			return false;
		}
		if (!object.Equals(KGGCLLMDHNK, FAGMGGJEEDO.KGGCLLMDHNK))
		{
			return false;
		}
		if (!OBFOOLEJCAG.Equals(FAGMGGJEEDO.OBFOOLEJCAG))
		{
			return false;
		}
		if (IMNCAHHPCAH != FAGMGGJEEDO.IMNCAHHPCAH)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}
}
