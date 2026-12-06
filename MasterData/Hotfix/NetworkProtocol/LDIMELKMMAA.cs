using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class LDIMELKMMAA : IMessage<LDIMELKMMAA>, IMessage, IEquatable<LDIMELKMMAA>, IDeepCloneable<LDIMELKMMAA>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<LDIMELKMMAA> MMNJJHHIGGP = new MessageParser<LDIMELKMMAA>(() => new LDIMELKMMAA());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int OGECBKLHINF = 1;

	private static readonly FieldCodec<uint> FIEMIKJJIHB = FieldCodec.ForUInt32(10u);

	private readonly RepeatedField<uint> FJLNJAOACLI = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<LDIMELKMMAA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GuildReflection.Descriptor.MessageTypes.get_Item(55);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> ANBNAFAFAFC => FJLNJAOACLI;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 21951u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LDIMELKMMAA()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= FJLNJAOACLI.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(LDIMELKMMAA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			FJLNJAOACLI.Add(FAGMGGJEEDO.FJLNJAOACLI);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LDIMELKMMAA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!FJLNJAOACLI.Equals(FAGMGGJEEDO.FJLNJAOACLI))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += FJLNJAOACLI.CalculateSize(FIEMIKJJIHB);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		FJLNJAOACLI.WriteTo(ref PIDKCNDGKEF, FIEMIKJJIHB);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LDIMELKMMAA);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LDIMELKMMAA Clone()
	{
		return new LDIMELKMMAA(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LDIMELKMMAA(LDIMELKMMAA FAGMGGJEEDO)
		: this()
	{
		FJLNJAOACLI = FAGMGGJEEDO.FJLNJAOACLI.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			if (num != 8 && num != 10)
			{
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
			}
			else
			{
				FJLNJAOACLI.AddEntriesFrom(ref NJLELAOLJLP, FIEMIKJJIHB);
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
