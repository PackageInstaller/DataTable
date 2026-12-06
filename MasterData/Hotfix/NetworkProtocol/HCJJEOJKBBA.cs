using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

[Obsolete]
public sealed class HCJJEOJKBBA : IMessage<HCJJEOJKBBA>, IMessage, IEquatable<HCJJEOJKBBA>, IDeepCloneable<HCJJEOJKBBA>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<HCJJEOJKBBA> MMNJJHHIGGP = new MessageParser<HCJJEOJKBBA>(() => new HCJJEOJKBBA());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int HCKMMDDBIHL = 1;

	private static readonly FieldCodec<ulong> CEECAEOBBGD = FieldCodec.ForUInt64(10u);

	private readonly RepeatedField<ulong> BPCJLCOEIAC = new RepeatedField<ulong>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<HCJJEOJKBBA> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneGunReflection.Descriptor.MessageTypes.get_Item(18);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<ulong> GOMHKPGCFHA => BPCJLCOEIAC;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HCJJEOJKBBA(HCJJEOJKBBA FAGMGGJEEDO)
		: this()
	{
		BPCJLCOEIAC = FAGMGGJEEDO.BPCJLCOEIAC.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HCJJEOJKBBA);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HCJJEOJKBBA()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HCJJEOJKBBA Clone()
	{
		return new HCJJEOJKBBA(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		BPCJLCOEIAC.WriteTo(ref PIDKCNDGKEF, CEECAEOBBGD);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(HCJJEOJKBBA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!BPCJLCOEIAC.Equals(FAGMGGJEEDO.BPCJLCOEIAC))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 21009u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(HCJJEOJKBBA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			BPCJLCOEIAC.Add(FAGMGGJEEDO.BPCJLCOEIAC);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += BPCJLCOEIAC.CalculateSize(CEECAEOBBGD);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= BPCJLCOEIAC.GetHashCode();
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
				BPCJLCOEIAC.AddEntriesFrom(ref NJLELAOLJLP, CEECAEOBBGD);
			}
		}
	}
}
