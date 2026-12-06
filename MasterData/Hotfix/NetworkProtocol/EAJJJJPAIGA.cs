using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class EAJJJJPAIGA : IMessage<EAJJJJPAIGA>, IMessage, IEquatable<EAJJJJPAIGA>, IDeepCloneable<EAJJJJPAIGA>, IBufferMessage
{
	private static readonly MessageParser<EAJJJJPAIGA> MMNJJHHIGGP = new MessageParser<EAJJJJPAIGA>(() => new EAJJJJPAIGA());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int DIODPNEMFDL = 1;

	private static readonly FieldCodec<long> IKEDLDPMFEN = FieldCodec.ForInt64(10u);

	private readonly RepeatedField<long> AALAPKEGGNL = new RepeatedField<long>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<EAJJJJPAIGA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ECMLJLBICPK.AJBGJDMNCDO.MessageTypes.get_Item(26);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<long> PEFEKEGHKIN => AALAPKEGGNL;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EAJJJJPAIGA Clone()
	{
		return new EAJJJJPAIGA(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EAJJJJPAIGA()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EAJJJJPAIGA);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EAJJJJPAIGA(EAJJJJPAIGA FAGMGGJEEDO)
		: this()
	{
		AALAPKEGGNL = FAGMGGJEEDO.AALAPKEGGNL.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += AALAPKEGGNL.CalculateSize(IKEDLDPMFEN);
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
		AALAPKEGGNL.WriteTo(ref PIDKCNDGKEF, IKEDLDPMFEN);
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
		num ^= AALAPKEGGNL.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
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
				AALAPKEGGNL.AddEntriesFrom(ref NJLELAOLJLP, IKEDLDPMFEN);
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(EAJJJJPAIGA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			AALAPKEGGNL.Add(FAGMGGJEEDO.AALAPKEGGNL);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EAJJJJPAIGA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!AALAPKEGGNL.Equals(FAGMGGJEEDO.AALAPKEGGNL))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
