using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

[Obsolete]
public sealed class FFJOLIPMGDG : IMessage<FFJOLIPMGDG>, IMessage, IEquatable<FFJOLIPMGDG>, IDeepCloneable<FFJOLIPMGDG>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<FFJOLIPMGDG> MMNJJHHIGGP = new MessageParser<FFJOLIPMGDG>(() => new FFJOLIPMGDG());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int FKAOPAAPAIP = 1;

	private static readonly MapField<uint, HDHLMJOKIEC>.Codec OJJJLFJOHLJ = new MapField<uint, HDHLMJOKIEC>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, HDHLMJOKIEC.IDHIIDONIOL), 10u);

	private readonly MapField<uint, HDHLMJOKIEC> MANFBFNKPMH = new MapField<uint, HDHLMJOKIEC>();

	public const int FJKKGNGKMFM = 2;

	private static readonly MapField<long, LPLLBGALBFH>.Codec JHGMMKOIIDI = new MapField<long, LPLLBGALBFH>.Codec(FieldCodec.ForInt64(8u, 0L), FieldCodec.ForMessage(18u, LPLLBGALBFH.IDHIIDONIOL), 18u);

	private readonly MapField<long, LPLLBGALBFH> EBBEHCJIIBP = new MapField<long, LPLLBGALBFH>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<FFJOLIPMGDG> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ThemeReflection.Descriptor.MessageTypes.get_Item(57);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, HDHLMJOKIEC> FJCFHFDOOOA => MANFBFNKPMH;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<long, LPLLBGALBFH> KEHBCCJDEHE => EBBEHCJIIBP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += MANFBFNKPMH.CalculateSize(OJJJLFJOHLJ);
		num += EBBEHCJIIBP.CalculateSize(JHGMMKOIIDI);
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
		MANFBFNKPMH.WriteTo(ref PIDKCNDGKEF, OJJJLFJOHLJ);
		EBBEHCJIIBP.WriteTo(ref PIDKCNDGKEF, JHGMMKOIIDI);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FFJOLIPMGDG(FFJOLIPMGDG FAGMGGJEEDO)
		: this()
	{
		MANFBFNKPMH = FAGMGGJEEDO.MANFBFNKPMH.Clone();
		EBBEHCJIIBP = FAGMGGJEEDO.EBBEHCJIIBP.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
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
		num ^= FJCFHFDOOOA.GetHashCode();
		num ^= KEHBCCJDEHE.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FFJOLIPMGDG FAGMGGJEEDO)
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
		if (!KEHBCCJDEHE.Equals(FAGMGGJEEDO.KEHBCCJDEHE))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FFJOLIPMGDG()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FFJOLIPMGDG Clone()
	{
		return new FFJOLIPMGDG(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 12466u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FFJOLIPMGDG);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FFJOLIPMGDG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			MANFBFNKPMH.Add(FAGMGGJEEDO.MANFBFNKPMH);
			EBBEHCJIIBP.Add(FAGMGGJEEDO.EBBEHCJIIBP);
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
			case 10u:
				MANFBFNKPMH.AddEntriesFrom(ref NJLELAOLJLP, OJJJLFJOHLJ);
				break;
			case 18u:
				EBBEHCJIIBP.AddEntriesFrom(ref NJLELAOLJLP, JHGMMKOIIDI);
				break;
			}
		}
	}
}
