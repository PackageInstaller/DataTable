using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OCILIOLDNBI : IMessage<OCILIOLDNBI>, IMessage, IEquatable<OCILIOLDNBI>, IDeepCloneable<OCILIOLDNBI>, IBufferMessage
{
	private static readonly MessageParser<OCILIOLDNBI> MMNJJHHIGGP = new MessageParser<OCILIOLDNBI>(() => new OCILIOLDNBI());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KJOHJBKLPHD = 1;

	private static readonly FieldCodec<CAHJKIGHPIA> NELGGMOAINI = FieldCodec.ForMessage(10u, CAHJKIGHPIA.IDHIIDONIOL);

	private readonly RepeatedField<CAHJKIGHPIA> EOPHPPHKEBF = new RepeatedField<CAHJKIGHPIA>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<OCILIOLDNBI> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EBIDKBFGIDM.AJBGJDMNCDO.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<CAHJKIGHPIA> DIGNIMLKPLN => EOPHPPHKEBF;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		EOPHPPHKEBF.WriteTo(ref PIDKCNDGKEF, NELGGMOAINI);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OCILIOLDNBI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OCILIOLDNBI()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(OCILIOLDNBI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!EOPHPPHKEBF.Equals(FAGMGGJEEDO.EOPHPPHKEBF))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += EOPHPPHKEBF.CalculateSize(NELGGMOAINI);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(OCILIOLDNBI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			EOPHPPHKEBF.Add(FAGMGGJEEDO.EOPHPPHKEBF);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= EOPHPPHKEBF.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OCILIOLDNBI(OCILIOLDNBI FAGMGGJEEDO)
		: this()
	{
		EOPHPPHKEBF = FAGMGGJEEDO.EOPHPPHKEBF.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OCILIOLDNBI Clone()
	{
		return new OCILIOLDNBI(this);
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
				EOPHPPHKEBF.AddEntriesFrom(ref NJLELAOLJLP, NELGGMOAINI);
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}
}
