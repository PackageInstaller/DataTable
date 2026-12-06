using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class HFFAFNOCOEG : IMessage<HFFAFNOCOEG>, IMessage, IEquatable<HFFAFNOCOEG>, IDeepCloneable<HFFAFNOCOEG>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<HFFAFNOCOEG> MMNJJHHIGGP = new MessageParser<HFFAFNOCOEG>(() => new HFFAFNOCOEG());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int CMCPNKMDPLB = 1;

	private GBFJCKGNEJP HMCCGIPIFNF;

	public const int GJKNBBGCJFP = 2;

	private static readonly MapField<uint, uint>.Codec HDBKBGCGLDH = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 18u);

	private readonly MapField<uint, uint> NNHGNFCHAMG = new MapField<uint, uint>();

	public const int IFEOKPNMGHB = 3;

	private static readonly MapField<uint, uint>.Codec FMPIKEACPCD = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 26u);

	private readonly MapField<uint, uint> GGDHOJIIICM = new MapField<uint, uint>();

	public const int BFFLGEBFBFO = 4;

	private bool JONIPNDGCKK;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<HFFAFNOCOEG> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyReflection.Descriptor.MessageTypes.get_Item(176);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GBFJCKGNEJP GEKFKLNOMJI
	{
		get
		{
			return HMCCGIPIFNF;
		}
		set
		{
			HMCCGIPIFNF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> MJMJNILEJEB => NNHGNFCHAMG;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> CJDPLJNJPHE => GGDHOJIIICM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool AIGKIMDNJGI
	{
		get
		{
			return JONIPNDGCKK;
		}
		set
		{
			JONIPNDGCKK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HFFAFNOCOEG Clone()
	{
		return new HFFAFNOCOEG(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (HMCCGIPIFNF != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GEKFKLNOMJI);
		}
		num += NNHGNFCHAMG.CalculateSize(HDBKBGCGLDH);
		num += GGDHOJIIICM.CalculateSize(FMPIKEACPCD);
		if (AIGKIMDNJGI)
		{
			num += 2;
		}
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
			case 10u:
				if (HMCCGIPIFNF == null)
				{
					GEKFKLNOMJI = new GBFJCKGNEJP();
				}
				NJLELAOLJLP.ReadMessage(GEKFKLNOMJI);
				break;
			case 18u:
				NNHGNFCHAMG.AddEntriesFrom(ref NJLELAOLJLP, HDBKBGCGLDH);
				break;
			case 26u:
				GGDHOJIIICM.AddEntriesFrom(ref NJLELAOLJLP, FMPIKEACPCD);
				break;
			case 32u:
				AIGKIMDNJGI = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (HMCCGIPIFNF != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(GEKFKLNOMJI);
		}
		NNHGNFCHAMG.WriteTo(ref PIDKCNDGKEF, HDBKBGCGLDH);
		GGDHOJIIICM.WriteTo(ref PIDKCNDGKEF, FMPIKEACPCD);
		if (AIGKIMDNJGI)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteBool(AIGKIMDNJGI);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HFFAFNOCOEG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.HMCCGIPIFNF != null)
		{
			if (HMCCGIPIFNF == null)
			{
				GEKFKLNOMJI = new GBFJCKGNEJP();
			}
			GEKFKLNOMJI.MergeFrom(FAGMGGJEEDO.GEKFKLNOMJI);
		}
		NNHGNFCHAMG.Add(FAGMGGJEEDO.NNHGNFCHAMG);
		GGDHOJIIICM.Add(FAGMGGJEEDO.GGDHOJIIICM);
		if (FAGMGGJEEDO.AIGKIMDNJGI)
		{
			AIGKIMDNJGI = FAGMGGJEEDO.AIGKIMDNJGI;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HFFAFNOCOEG(HFFAFNOCOEG FAGMGGJEEDO)
		: this()
	{
		HMCCGIPIFNF = ((FAGMGGJEEDO.HMCCGIPIFNF != null) ? FAGMGGJEEDO.HMCCGIPIFNF.Clone() : null);
		NNHGNFCHAMG = FAGMGGJEEDO.NNHGNFCHAMG.Clone();
		GGDHOJIIICM = FAGMGGJEEDO.GGDHOJIIICM.Clone();
		JONIPNDGCKK = FAGMGGJEEDO.JONIPNDGCKK;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(HFFAFNOCOEG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(GEKFKLNOMJI, FAGMGGJEEDO.GEKFKLNOMJI))
		{
			return false;
		}
		if (!MJMJNILEJEB.Equals(FAGMGGJEEDO.MJMJNILEJEB))
		{
			return false;
		}
		if (!CJDPLJNJPHE.Equals(FAGMGGJEEDO.CJDPLJNJPHE))
		{
			return false;
		}
		if (AIGKIMDNJGI != FAGMGGJEEDO.AIGKIMDNJGI)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (HMCCGIPIFNF != null)
		{
			num ^= GEKFKLNOMJI.GetHashCode();
		}
		num ^= MJMJNILEJEB.GetHashCode();
		num ^= CJDPLJNJPHE.GetHashCode();
		if (AIGKIMDNJGI)
		{
			num ^= AIGKIMDNJGI.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	public uint KGGCAEPMFHB()
	{
		return 29305u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HFFAFNOCOEG);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HFFAFNOCOEG()
	{
	}
}
