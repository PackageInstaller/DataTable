using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class JGLNDNLHFNA : IMessage<JGLNDNLHFNA>, IMessage, IEquatable<JGLNDNLHFNA>, IDeepCloneable<JGLNDNLHFNA>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<JGLNDNLHFNA> MMNJJHHIGGP = new MessageParser<JGLNDNLHFNA>(() => new JGLNDNLHFNA());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int HEKKICINCFN = 1;

	private HHKBPAPLLIM JFPPPNMMPDB;

	public const int BNLPDHAPEGP = 2;

	private static readonly MapField<long, LOKDOPKGALF>.Codec MEMONFHKNKM = new MapField<long, LOKDOPKGALF>.Codec(FieldCodec.ForInt64(8u, 0L), FieldCodec.ForMessage(18u, LOKDOPKGALF.IDHIIDONIOL), 18u);

	private readonly MapField<long, LOKDOPKGALF> LFCGMAMNFAI = new MapField<long, LOKDOPKGALF>();

	public const int DGDDKIKPAEH = 3;

	private static readonly MapField<uint, LOKDOPKGALF>.Codec HNGDDGAGBFI = new MapField<uint, LOKDOPKGALF>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, LOKDOPKGALF.IDHIIDONIOL), 26u);

	private readonly MapField<uint, LOKDOPKGALF> FCCILAPOJLM = new MapField<uint, LOKDOPKGALF>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<JGLNDNLHFNA> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyReflection.Descriptor.MessageTypes.get_Item(185);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HHKBPAPLLIM IPPMDHLADAE
	{
		get
		{
			return JFPPPNMMPDB;
		}
		set
		{
			JFPPPNMMPDB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<long, LOKDOPKGALF> KAHHDJFEBMA => LFCGMAMNFAI;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, LOKDOPKGALF> AOGBJPDLBHK => FCCILAPOJLM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (JFPPPNMMPDB != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(IPPMDHLADAE);
		}
		num += LFCGMAMNFAI.CalculateSize(MEMONFHKNKM);
		num += FCCILAPOJLM.CalculateSize(HNGDDGAGBFI);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JGLNDNLHFNA()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (JFPPPNMMPDB != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(IPPMDHLADAE);
		}
		LFCGMAMNFAI.WriteTo(ref PIDKCNDGKEF, MEMONFHKNKM);
		FCCILAPOJLM.WriteTo(ref PIDKCNDGKEF, HNGDDGAGBFI);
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
			case 10u:
				if (JFPPPNMMPDB == null)
				{
					IPPMDHLADAE = new HHKBPAPLLIM();
				}
				NJLELAOLJLP.ReadMessage(IPPMDHLADAE);
				break;
			case 18u:
				LFCGMAMNFAI.AddEntriesFrom(ref NJLELAOLJLP, MEMONFHKNKM);
				break;
			case 26u:
				FCCILAPOJLM.AddEntriesFrom(ref NJLELAOLJLP, HNGDDGAGBFI);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JGLNDNLHFNA(JGLNDNLHFNA FAGMGGJEEDO)
		: this()
	{
		JFPPPNMMPDB = ((FAGMGGJEEDO.JFPPPNMMPDB != null) ? FAGMGGJEEDO.JFPPPNMMPDB.Clone() : null);
		LFCGMAMNFAI = FAGMGGJEEDO.LFCGMAMNFAI.Clone();
		FCCILAPOJLM = FAGMGGJEEDO.FCCILAPOJLM.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JGLNDNLHFNA);
	}

	public uint KGGCAEPMFHB()
	{
		return 29190u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JGLNDNLHFNA Clone()
	{
		return new JGLNDNLHFNA(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(JGLNDNLHFNA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.JFPPPNMMPDB != null)
		{
			if (JFPPPNMMPDB == null)
			{
				IPPMDHLADAE = new HHKBPAPLLIM();
			}
			IPPMDHLADAE.MergeFrom(FAGMGGJEEDO.IPPMDHLADAE);
		}
		LFCGMAMNFAI.Add(FAGMGGJEEDO.LFCGMAMNFAI);
		FCCILAPOJLM.Add(FAGMGGJEEDO.FCCILAPOJLM);
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (JFPPPNMMPDB != null)
		{
			num ^= IPPMDHLADAE.GetHashCode();
		}
		num ^= KAHHDJFEBMA.GetHashCode();
		num ^= AOGBJPDLBHK.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(JGLNDNLHFNA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(IPPMDHLADAE, FAGMGGJEEDO.IPPMDHLADAE))
		{
			return false;
		}
		if (!KAHHDJFEBMA.Equals(FAGMGGJEEDO.KAHHDJFEBMA))
		{
			return false;
		}
		if (!AOGBJPDLBHK.Equals(FAGMGGJEEDO.AOGBJPDLBHK))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}
}
