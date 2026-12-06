using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

[Obsolete]
public sealed class CMKGNNKCFED : IMessage<CMKGNNKCFED>, IMessage, IEquatable<CMKGNNKCFED>, IDeepCloneable<CMKGNNKCFED>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<CMKGNNKCFED> MMNJJHHIGGP = new MessageParser<CMKGNNKCFED>(() => new CMKGNNKCFED());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int FKAOPAAPAIP = 1;

	private static readonly MapField<uint, HDHLMJOKIEC>.Codec OJJJLFJOHLJ = new MapField<uint, HDHLMJOKIEC>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, HDHLMJOKIEC.IDHIIDONIOL), 10u);

	private readonly MapField<uint, HDHLMJOKIEC> MANFBFNKPMH = new MapField<uint, HDHLMJOKIEC>();

	public const int ICNOGIEOLKF = 2;

	private static readonly MapField<uint, JHIBJGFPFJL>.Codec GNKLCIDIALF = new MapField<uint, JHIBJGFPFJL>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, JHIBJGFPFJL.IDHIIDONIOL), 18u);

	private readonly MapField<uint, JHIBJGFPFJL> IOLMABCKIPM = new MapField<uint, JHIBJGFPFJL>();

	public const int NNBHPLPAOIN = 3;

	private static readonly FieldCodec<CLOIODFBNAO> HLEEDNADCDD = FieldCodec.ForMessage(26u, CLOIODFBNAO.IDHIIDONIOL);

	private readonly RepeatedField<CLOIODFBNAO> BLBJKHPCBDJ = new RepeatedField<CLOIODFBNAO>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<CMKGNNKCFED> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ThemeReflection.Descriptor.MessageTypes.get_Item(64);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[Obsolete]
	[DebuggerNonUserCode]
	public MapField<uint, HDHLMJOKIEC> FJCFHFDOOOA => MANFBFNKPMH;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, JHIBJGFPFJL> FKDPLNPGOKH => IOLMABCKIPM;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	[Obsolete]
	public RepeatedField<CLOIODFBNAO> MHBKGNCBDFG => BLBJKHPCBDJ;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CMKGNNKCFED);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
	public CMKGNNKCFED(CMKGNNKCFED FAGMGGJEEDO)
		: this()
	{
		MANFBFNKPMH = FAGMGGJEEDO.MANFBFNKPMH.Clone();
		IOLMABCKIPM = FAGMGGJEEDO.IOLMABCKIPM.Clone();
		BLBJKHPCBDJ = FAGMGGJEEDO.BLBJKHPCBDJ.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CMKGNNKCFED Clone()
	{
		return new CMKGNNKCFED(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= FJCFHFDOOOA.GetHashCode();
		num ^= FKDPLNPGOKH.GetHashCode();
		num ^= BLBJKHPCBDJ.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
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
			case 10u:
				MANFBFNKPMH.AddEntriesFrom(ref NJLELAOLJLP, OJJJLFJOHLJ);
				break;
			case 18u:
				IOLMABCKIPM.AddEntriesFrom(ref NJLELAOLJLP, GNKLCIDIALF);
				break;
			case 26u:
				BLBJKHPCBDJ.AddEntriesFrom(ref NJLELAOLJLP, HLEEDNADCDD);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		MANFBFNKPMH.WriteTo(ref PIDKCNDGKEF, OJJJLFJOHLJ);
		IOLMABCKIPM.WriteTo(ref PIDKCNDGKEF, GNKLCIDIALF);
		BLBJKHPCBDJ.WriteTo(ref PIDKCNDGKEF, HLEEDNADCDD);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CMKGNNKCFED FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			MANFBFNKPMH.Add(FAGMGGJEEDO.MANFBFNKPMH);
			IOLMABCKIPM.Add(FAGMGGJEEDO.IOLMABCKIPM);
			BLBJKHPCBDJ.Add(FAGMGGJEEDO.BLBJKHPCBDJ);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += MANFBFNKPMH.CalculateSize(OJJJLFJOHLJ);
		num += IOLMABCKIPM.CalculateSize(GNKLCIDIALF);
		num += BLBJKHPCBDJ.CalculateSize(HLEEDNADCDD);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	public uint KGGCAEPMFHB()
	{
		return 12486u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CMKGNNKCFED()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(CMKGNNKCFED FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!FJCFHFDOOOA.Equals(FAGMGGJEEDO.FJCFHFDOOOA))
		{
			return false;
		}
		if (!FKDPLNPGOKH.Equals(FAGMGGJEEDO.FKDPLNPGOKH))
		{
			return false;
		}
		if (!BLBJKHPCBDJ.Equals(FAGMGGJEEDO.BLBJKHPCBDJ))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
