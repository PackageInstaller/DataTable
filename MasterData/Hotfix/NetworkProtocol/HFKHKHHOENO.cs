using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class HFKHKHHOENO : IMessage<HFKHKHHOENO>, IMessage, IEquatable<HFKHKHHOENO>, IDeepCloneable<HFKHKHHOENO>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<HFKHKHHOENO> MMNJJHHIGGP = new MessageParser<HFKHKHHOENO>(() => new HFKHKHHOENO());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LOOEMEHOFIF = 1;

	private static readonly FieldCodec<ulong> OCACGECBCJN = FieldCodec.ForUInt64(10u);

	private readonly RepeatedField<ulong> IDLOOGLINAH = new RepeatedField<ulong>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<HFKHKHHOENO> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneReflection.Descriptor.MessageTypes.get_Item(16);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ulong> ILPHFBAEMLG => IDLOOGLINAH;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(HFKHKHHOENO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!IDLOOGLINAH.Equals(FAGMGGJEEDO.IDLOOGLINAH))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HFKHKHHOENO()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HFKHKHHOENO(HFKHKHHOENO FAGMGGJEEDO)
		: this()
	{
		IDLOOGLINAH = FAGMGGJEEDO.IDLOOGLINAH.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	public uint KGGCAEPMFHB()
	{
		return 12112u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= IDLOOGLINAH.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		IDLOOGLINAH.WriteTo(ref PIDKCNDGKEF, OCACGECBCJN);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HFKHKHHOENO);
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
	public HFKHKHHOENO Clone()
	{
		return new HFKHKHHOENO(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
				IDLOOGLINAH.AddEntriesFrom(ref NJLELAOLJLP, OCACGECBCJN);
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(HFKHKHHOENO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			IDLOOGLINAH.Add(FAGMGGJEEDO.IDLOOGLINAH);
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
	public int CalculateSize()
	{
		int num = 0;
		num += IDLOOGLINAH.CalculateSize(OCACGECBCJN);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
