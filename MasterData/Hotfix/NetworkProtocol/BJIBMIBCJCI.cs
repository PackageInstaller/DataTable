using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class BJIBMIBCJCI : IMessage<BJIBMIBCJCI>, IMessage, IEquatable<BJIBMIBCJCI>, IDeepCloneable<BJIBMIBCJCI>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<BJIBMIBCJCI> MMNJJHHIGGP = new MessageParser<BJIBMIBCJCI>(() => new BJIBMIBCJCI());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int HBMLKNJBEBB = 1;

	private static readonly MapField<uint, MDBPMDKGCIF>.Codec BGOHNNLEELG = new MapField<uint, MDBPMDKGCIF>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, MDBPMDKGCIF.IDHIIDONIOL), 10u);

	private readonly MapField<uint, MDBPMDKGCIF> PIELDBPCGAH = new MapField<uint, MDBPMDKGCIF>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<BJIBMIBCJCI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneReflection.Descriptor.MessageTypes.get_Item(41);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, MDBPMDKGCIF> IMOGHHAFELJ => PIELDBPCGAH;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BJIBMIBCJCI(BJIBMIBCJCI FAGMGGJEEDO)
		: this()
	{
		PIELDBPCGAH = FAGMGGJEEDO.PIELDBPCGAH.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(BJIBMIBCJCI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			PIELDBPCGAH.Add(FAGMGGJEEDO.PIELDBPCGAH);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 12142u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BJIBMIBCJCI()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
				PIELDBPCGAH.AddEntriesFrom(ref NJLELAOLJLP, BGOHNNLEELG);
			}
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
	public bool Equals(BJIBMIBCJCI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!IMOGHHAFELJ.Equals(FAGMGGJEEDO.IMOGHHAFELJ))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BJIBMIBCJCI Clone()
	{
		return new BJIBMIBCJCI(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += PIELDBPCGAH.CalculateSize(BGOHNNLEELG);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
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
		PIELDBPCGAH.WriteTo(ref PIDKCNDGKEF, BGOHNNLEELG);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= IMOGHHAFELJ.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BJIBMIBCJCI);
	}
}
