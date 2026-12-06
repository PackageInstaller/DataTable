using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

[Obsolete]
public sealed class AMIMMJIHNPH : IMessage<AMIMMJIHNPH>, IMessage, IEquatable<AMIMMJIHNPH>, IDeepCloneable<AMIMMJIHNPH>, IBufferMessage
{
	private static readonly MessageParser<AMIMMJIHNPH> MMNJJHHIGGP = new MessageParser<AMIMMJIHNPH>(() => new AMIMMJIHNPH());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LKPBJFDBGIJ = 1;

	private static readonly FieldCodec<CEAEFDODDFO> CDJAKNNAJPL = FieldCodec.ForMessage(10u, CEAEFDODDFO.IDHIIDONIOL);

	private readonly RepeatedField<CEAEFDODDFO> BBNALJPIKLN = new RepeatedField<CEAEFDODDFO>();

	public const int DKAMLGPCAON = 2;

	private static readonly MapField<uint, bool>.Codec LKHKHLJFABF = new MapField<uint, bool>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForBool(16u, defaultValue: false), 18u);

	private readonly MapField<uint, bool> DFOPBLMJJKN = new MapField<uint, bool>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<AMIMMJIHNPH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => SimCombatReflection.Descriptor.MessageTypes.get_Item(14);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<CEAEFDODDFO> NNLNCDFHMCM => BBNALJPIKLN;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, bool> HGOLLIJAOMA => DFOPBLMJJKN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		BBNALJPIKLN.WriteTo(ref PIDKCNDGKEF, CDJAKNNAJPL);
		DFOPBLMJJKN.WriteTo(ref PIDKCNDGKEF, LKHKHLJFABF);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AMIMMJIHNPH);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += BBNALJPIKLN.CalculateSize(CDJAKNNAJPL);
		num += DFOPBLMJJKN.CalculateSize(LKHKHLJFABF);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AMIMMJIHNPH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!BBNALJPIKLN.Equals(FAGMGGJEEDO.BBNALJPIKLN))
		{
			return false;
		}
		if (!HGOLLIJAOMA.Equals(FAGMGGJEEDO.HGOLLIJAOMA))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				BBNALJPIKLN.AddEntriesFrom(ref NJLELAOLJLP, CDJAKNNAJPL);
				break;
			case 18u:
				DFOPBLMJJKN.AddEntriesFrom(ref NJLELAOLJLP, LKHKHLJFABF);
				break;
			}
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
	public AMIMMJIHNPH(AMIMMJIHNPH FAGMGGJEEDO)
		: this()
	{
		BBNALJPIKLN = FAGMGGJEEDO.BBNALJPIKLN.Clone();
		DFOPBLMJJKN = FAGMGGJEEDO.DFOPBLMJJKN.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= BBNALJPIKLN.GetHashCode();
		num ^= HGOLLIJAOMA.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(AMIMMJIHNPH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			BBNALJPIKLN.Add(FAGMGGJEEDO.BBNALJPIKLN);
			DFOPBLMJJKN.Add(FAGMGGJEEDO.DFOPBLMJJKN);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AMIMMJIHNPH()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AMIMMJIHNPH Clone()
	{
		return new AMIMMJIHNPH(this);
	}
}
