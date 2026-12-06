using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class POBHCIOOJOL : IMessage<POBHCIOOJOL>, IMessage, IEquatable<POBHCIOOJOL>, IDeepCloneable<POBHCIOOJOL>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<POBHCIOOJOL> MMNJJHHIGGP = new MessageParser<POBHCIOOJOL>(() => new POBHCIOOJOL());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int ANKIEDEMPNF = 1;

	private static readonly MapField<uint, JGDIIPFEFFA>.Codec DHFMEECJJKH = new MapField<uint, JGDIIPFEFFA>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, JGDIIPFEFFA.IDHIIDONIOL), 10u);

	private readonly MapField<uint, JGDIIPFEFFA> JPPALHGNCFF = new MapField<uint, JGDIIPFEFFA>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<POBHCIOOJOL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ActivityReflection.Descriptor.MessageTypes.get_Item(139);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, JGDIIPFEFFA> ICLACCEDHBA => JPPALHGNCFF;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			if (num != 10)
			{
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
			}
			else
			{
				JPPALHGNCFF.AddEntriesFrom(ref NJLELAOLJLP, DHFMEECJJKH);
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(POBHCIOOJOL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!ICLACCEDHBA.Equals(FAGMGGJEEDO.ICLACCEDHBA))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	public uint KGGCAEPMFHB()
	{
		return 22321u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public POBHCIOOJOL()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as POBHCIOOJOL);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= ICLACCEDHBA.GetHashCode();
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
		num += JPPALHGNCFF.CalculateSize(DHFMEECJJKH);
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
	public POBHCIOOJOL Clone()
	{
		return new POBHCIOOJOL(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		JPPALHGNCFF.WriteTo(ref PIDKCNDGKEF, DHFMEECJJKH);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(POBHCIOOJOL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			JPPALHGNCFF.Add(FAGMGGJEEDO.JPPALHGNCFF);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public POBHCIOOJOL(POBHCIOOJOL FAGMGGJEEDO)
		: this()
	{
		JPPALHGNCFF = FAGMGGJEEDO.JPPALHGNCFF.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
