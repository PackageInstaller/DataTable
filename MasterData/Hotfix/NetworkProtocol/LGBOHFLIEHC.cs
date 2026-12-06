using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class LGBOHFLIEHC : IMessage<LGBOHFLIEHC>, IMessage, IEquatable<LGBOHFLIEHC>, IDeepCloneable<LGBOHFLIEHC>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<LGBOHFLIEHC> MMNJJHHIGGP = new MessageParser<LGBOHFLIEHC>(() => new LGBOHFLIEHC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LOPHDPGKELC = 1;

	private static readonly MapField<uint, EFDNPMPHOHD>.Codec FNDNIPNHBHE = new MapField<uint, EFDNPMPHOHD>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, EFDNPMPHOHD.IDHIIDONIOL), 10u);

	private readonly MapField<uint, EFDNPMPHOHD> NEOAFFKAGNG = new MapField<uint, EFDNPMPHOHD>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<LGBOHFLIEHC> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ActivityReflection.Descriptor.MessageTypes.get_Item(117);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, EFDNPMPHOHD> GNFCOGGNDKE => NEOAFFKAGNG;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LGBOHFLIEHC()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		NEOAFFKAGNG.WriteTo(ref PIDKCNDGKEF, FNDNIPNHBHE);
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
		num ^= GNFCOGGNDKE.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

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
				NEOAFFKAGNG.AddEntriesFrom(ref NJLELAOLJLP, FNDNIPNHBHE);
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LGBOHFLIEHC(LGBOHFLIEHC FAGMGGJEEDO)
		: this()
	{
		NEOAFFKAGNG = FAGMGGJEEDO.NEOAFFKAGNG.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LGBOHFLIEHC);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LGBOHFLIEHC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!GNFCOGGNDKE.Equals(FAGMGGJEEDO.GNFCOGGNDKE))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	public uint KGGCAEPMFHB()
	{
		return 12589u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(LGBOHFLIEHC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			NEOAFFKAGNG.Add(FAGMGGJEEDO.NEOAFFKAGNG);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += NEOAFFKAGNG.CalculateSize(FNDNIPNHBHE);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LGBOHFLIEHC Clone()
	{
		return new LGBOHFLIEHC(this);
	}
}
