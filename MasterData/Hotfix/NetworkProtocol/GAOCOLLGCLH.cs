using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class GAOCOLLGCLH : IMessage<GAOCOLLGCLH>, IMessage, IEquatable<GAOCOLLGCLH>, IDeepCloneable<GAOCOLLGCLH>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<GAOCOLLGCLH> MMNJJHHIGGP = new MessageParser<GAOCOLLGCLH>(() => new GAOCOLLGCLH());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KGMMNHDCILD = 1;

	private static readonly FieldCodec<KAHKLEMAHMF> BEGLIJNHIEE = FieldCodec.ForMessage(10u, KAHKLEMAHMF.IDHIIDONIOL);

	private readonly RepeatedField<KAHKLEMAHMF> NFFBBLIIGAD = new RepeatedField<KAHKLEMAHMF>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<GAOCOLLGCLH> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SystemReflection.Descriptor.MessageTypes.get_Item(97);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<KAHKLEMAHMF> EGIMHLPJPGG => NFFBBLIIGAD;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GAOCOLLGCLH()
	{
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
				NFFBBLIIGAD.AddEntriesFrom(ref NJLELAOLJLP, BEGLIJNHIEE);
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += NFFBBLIIGAD.CalculateSize(BEGLIJNHIEE);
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
	public override int GetHashCode()
	{
		int num = 1;
		num ^= NFFBBLIIGAD.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GAOCOLLGCLH(GAOCOLLGCLH FAGMGGJEEDO)
		: this()
	{
		NFFBBLIIGAD = FAGMGGJEEDO.NFFBBLIIGAD.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GAOCOLLGCLH);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GAOCOLLGCLH Clone()
	{
		return new GAOCOLLGCLH(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(GAOCOLLGCLH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			NFFBBLIIGAD.Add(FAGMGGJEEDO.NFFBBLIIGAD);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 10492u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		NFFBBLIIGAD.WriteTo(ref PIDKCNDGKEF, BEGLIJNHIEE);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(GAOCOLLGCLH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!NFFBBLIIGAD.Equals(FAGMGGJEEDO.NFFBBLIIGAD))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}
}
