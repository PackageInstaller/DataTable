using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class PBDLLBOKHMJ : IMessage<PBDLLBOKHMJ>, IMessage, IEquatable<PBDLLBOKHMJ>, IDeepCloneable<PBDLLBOKHMJ>, IBufferMessage
{
	private static readonly MessageParser<PBDLLBOKHMJ> MMNJJHHIGGP = new MessageParser<PBDLLBOKHMJ>(() => new PBDLLBOKHMJ());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int OICJPKIDBFM = 1;

	private static readonly MapField<uint, CEIFHFJPLJE>.Codec DBDCHAPGFIL = new MapField<uint, CEIFHFJPLJE>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, CEIFHFJPLJE.IDHIIDONIOL), 10u);

	private readonly MapField<uint, CEIFHFJPLJE> CLMLKMICHDI = new MapField<uint, CEIFHFJPLJE>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PBDLLBOKHMJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GuildWarReflection.Descriptor.MessageTypes.get_Item(27);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, CEIFHFJPLJE> BHIIBCPEPKG => CLMLKMICHDI;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		CLMLKMICHDI.WriteTo(ref PIDKCNDGKEF, DBDCHAPGFIL);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PBDLLBOKHMJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			CLMLKMICHDI.Add(FAGMGGJEEDO.CLMLKMICHDI);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(PBDLLBOKHMJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!BHIIBCPEPKG.Equals(FAGMGGJEEDO.BHIIBCPEPKG))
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PBDLLBOKHMJ()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PBDLLBOKHMJ);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PBDLLBOKHMJ Clone()
	{
		return new PBDLLBOKHMJ(this);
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
				CLMLKMICHDI.AddEntriesFrom(ref NJLELAOLJLP, DBDCHAPGFIL);
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += CLMLKMICHDI.CalculateSize(DBDCHAPGFIL);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PBDLLBOKHMJ(PBDLLBOKHMJ FAGMGGJEEDO)
		: this()
	{
		CLMLKMICHDI = FAGMGGJEEDO.CLMLKMICHDI.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= BHIIBCPEPKG.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
