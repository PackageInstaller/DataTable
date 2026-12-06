using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CBEDHBKMNIB : IMessage<CBEDHBKMNIB>, IMessage, IEquatable<CBEDHBKMNIB>, IDeepCloneable<CBEDHBKMNIB>, IBufferMessage
{
	private static readonly MessageParser<CBEDHBKMNIB> MMNJJHHIGGP = new MessageParser<CBEDHBKMNIB>(() => new CBEDHBKMNIB());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int CNBKIBEKKCA = 1;

	private static readonly MapField<uint, JKNAJKNCGNN>.Codec MHHBMHMKDIC = new MapField<uint, JKNAJKNCGNN>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, JKNAJKNCGNN.IDHIIDONIOL), 10u);

	private readonly MapField<uint, JKNAJKNCGNN> LAKHOHGFDJH = new MapField<uint, JKNAJKNCGNN>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<CBEDHBKMNIB> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LNNLCJNMLAG.AJBGJDMNCDO.MessageTypes.get_Item(21);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, JKNAJKNCGNN> EGPGAHEBPAC => LAKHOHGFDJH;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CBEDHBKMNIB(CBEDHBKMNIB FAGMGGJEEDO)
		: this()
	{
		LAKHOHGFDJH = FAGMGGJEEDO.LAKHOHGFDJH.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CBEDHBKMNIB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!EGPGAHEBPAC.Equals(FAGMGGJEEDO.EGPGAHEBPAC))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += LAKHOHGFDJH.CalculateSize(MHHBMHMKDIC);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CBEDHBKMNIB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LAKHOHGFDJH.Add(FAGMGGJEEDO.LAKHOHGFDJH);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CBEDHBKMNIB);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CBEDHBKMNIB Clone()
	{
		return new CBEDHBKMNIB(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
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
				LAKHOHGFDJH.AddEntriesFrom(ref NJLELAOLJLP, MHHBMHMKDIC);
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CBEDHBKMNIB()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		LAKHOHGFDJH.WriteTo(ref PIDKCNDGKEF, MHHBMHMKDIC);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
	public override int GetHashCode()
	{
		int num = 1;
		num ^= EGPGAHEBPAC.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
