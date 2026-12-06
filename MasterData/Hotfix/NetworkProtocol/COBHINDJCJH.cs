using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class COBHINDJCJH : IMessage<COBHINDJCJH>, IMessage, IEquatable<COBHINDJCJH>, IDeepCloneable<COBHINDJCJH>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<COBHINDJCJH> MMNJJHHIGGP = new MessageParser<COBHINDJCJH>(() => new COBHINDJCJH());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PLGJECIAJIG = 6;

	private static readonly FieldCodec<uint> OCBIMPJMCIM = FieldCodec.ForUInt32(50u);

	private readonly RepeatedField<uint> GJFGPIHOOII = new RepeatedField<uint>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<COBHINDJCJH> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneReflection.Descriptor.MessageTypes.get_Item(145);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> JHMDPFGBALN => GJFGPIHOOII;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public COBHINDJCJH(COBHINDJCJH FAGMGGJEEDO)
		: this()
	{
		GJFGPIHOOII = FAGMGGJEEDO.GJFGPIHOOII.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			if (num != 48 && num != 50)
			{
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
			}
			else
			{
				GJFGPIHOOII.AddEntriesFrom(ref NJLELAOLJLP, OCBIMPJMCIM);
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += GJFGPIHOOII.CalculateSize(OCBIMPJMCIM);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		GJFGPIHOOII.WriteTo(ref PIDKCNDGKEF, OCBIMPJMCIM);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= GJFGPIHOOII.GetHashCode();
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public COBHINDJCJH Clone()
	{
		return new COBHINDJCJH(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public COBHINDJCJH()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(COBHINDJCJH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!GJFGPIHOOII.Equals(FAGMGGJEEDO.GJFGPIHOOII))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 24017u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as COBHINDJCJH);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(COBHINDJCJH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			GJFGPIHOOII.Add(FAGMGGJEEDO.GJFGPIHOOII);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}
}
