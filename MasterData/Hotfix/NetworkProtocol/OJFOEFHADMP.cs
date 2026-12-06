using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class OJFOEFHADMP : IMessage<OJFOEFHADMP>, IMessage, IEquatable<OJFOEFHADMP>, IDeepCloneable<OJFOEFHADMP>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<OJFOEFHADMP> MMNJJHHIGGP = new MessageParser<OJFOEFHADMP>(() => new OJFOEFHADMP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int ANKOLIPLDNP = 3;

	private static readonly MapField<uint, EDAKMOCIJEB>.Codec GFCLLABDPJC = new MapField<uint, EDAKMOCIJEB>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, EDAKMOCIJEB.IDHIIDONIOL), 26u);

	private readonly MapField<uint, EDAKMOCIJEB> GKEHCHNDKJG = new MapField<uint, EDAKMOCIJEB>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<OJFOEFHADMP> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ActivityReflection.Descriptor.MessageTypes.get_Item(78);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, EDAKMOCIJEB> MDDPGGNIDBO => GKEHCHNDKJG;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= MDDPGGNIDBO.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OJFOEFHADMP()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OJFOEFHADMP(OJFOEFHADMP FAGMGGJEEDO)
		: this()
	{
		GKEHCHNDKJG = FAGMGGJEEDO.GKEHCHNDKJG.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OJFOEFHADMP);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			if (num != 26)
			{
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
			}
			else
			{
				GKEHCHNDKJG.AddEntriesFrom(ref NJLELAOLJLP, GFCLLABDPJC);
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(OJFOEFHADMP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!MDDPGGNIDBO.Equals(FAGMGGJEEDO.MDDPGGNIDBO))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(OJFOEFHADMP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			GKEHCHNDKJG.Add(FAGMGGJEEDO.GKEHCHNDKJG);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 21421u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OJFOEFHADMP Clone()
	{
		return new OJFOEFHADMP(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		GKEHCHNDKJG.WriteTo(ref PIDKCNDGKEF, GFCLLABDPJC);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += GKEHCHNDKJG.CalculateSize(GFCLLABDPJC);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
