using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class PIKFLANABIM : IMessage<PIKFLANABIM>, IMessage, IEquatable<PIKFLANABIM>, IDeepCloneable<PIKFLANABIM>, IBufferMessage
{
	private static readonly MessageParser<PIKFLANABIM> MMNJJHHIGGP = new MessageParser<PIKFLANABIM>(() => new PIKFLANABIM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int HEKKICINCFN = 1;

	private HHKBPAPLLIM JFPPPNMMPDB;

	public const int BNLPDHAPEGP = 2;

	private static readonly MapField<long, LOKDOPKGALF>.Codec MEMONFHKNKM = new MapField<long, LOKDOPKGALF>.Codec(FieldCodec.ForInt64(8u, 0L), FieldCodec.ForMessage(18u, LOKDOPKGALF.IDHIIDONIOL), 18u);

	private readonly MapField<long, LOKDOPKGALF> LFCGMAMNFAI = new MapField<long, LOKDOPKGALF>();

	public const int DGDDKIKPAEH = 3;

	private static readonly MapField<uint, LOKDOPKGALF>.Codec HNGDDGAGBFI = new MapField<uint, LOKDOPKGALF>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, LOKDOPKGALF.IDHIIDONIOL), 26u);

	private readonly MapField<uint, LOKDOPKGALF> FCCILAPOJLM = new MapField<uint, LOKDOPKGALF>();

	public const int CILNHDHDBEB = 4;

	private static readonly MapField<uint, EGLHBKDIDHI>.Codec IIJIACFCGOI = new MapField<uint, EGLHBKDIDHI>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, EGLHBKDIDHI.IDHIIDONIOL), 34u);

	private readonly MapField<uint, EGLHBKDIDHI> CJEGGMFBLNB = new MapField<uint, EGLHBKDIDHI>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PIKFLANABIM> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyReflection.Descriptor.MessageTypes.get_Item(54);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<long, LOKDOPKGALF> KAHHDJFEBMA => LFCGMAMNFAI;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, LOKDOPKGALF> AOGBJPDLBHK => FCCILAPOJLM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, EGLHBKDIDHI> ECLDKCFNEFI => CJEGGMFBLNB;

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
		num ^= ECLDKCFNEFI.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PIKFLANABIM Clone()
	{
		return new PIKFLANABIM(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (JFPPPNMMPDB != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(IPPMDHLADAE);
		}
		num += LFCGMAMNFAI.CalculateSize(MEMONFHKNKM);
		num += FCCILAPOJLM.CalculateSize(HNGDDGAGBFI);
		num += CJEGGMFBLNB.CalculateSize(IIJIACFCGOI);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PIKFLANABIM);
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
			case 34u:
				CJEGGMFBLNB.AddEntriesFrom(ref NJLELAOLJLP, IIJIACFCGOI);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PIKFLANABIM()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PIKFLANABIM(PIKFLANABIM FAGMGGJEEDO)
		: this()
	{
		JFPPPNMMPDB = ((FAGMGGJEEDO.JFPPPNMMPDB != null) ? FAGMGGJEEDO.JFPPPNMMPDB.Clone() : null);
		LFCGMAMNFAI = FAGMGGJEEDO.LFCGMAMNFAI.Clone();
		FCCILAPOJLM = FAGMGGJEEDO.FCCILAPOJLM.Clone();
		CJEGGMFBLNB = FAGMGGJEEDO.CJEGGMFBLNB.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (JFPPPNMMPDB != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(IPPMDHLADAE);
		}
		LFCGMAMNFAI.WriteTo(ref PIDKCNDGKEF, MEMONFHKNKM);
		FCCILAPOJLM.WriteTo(ref PIDKCNDGKEF, HNGDDGAGBFI);
		CJEGGMFBLNB.WriteTo(ref PIDKCNDGKEF, IIJIACFCGOI);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(PIKFLANABIM FAGMGGJEEDO)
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
		if (!ECLDKCFNEFI.Equals(FAGMGGJEEDO.ECLDKCFNEFI))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PIKFLANABIM FAGMGGJEEDO)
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
		CJEGGMFBLNB.Add(FAGMGGJEEDO.CJEGGMFBLNB);
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
