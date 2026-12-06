using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class MOBPKFMJJEK : IMessage<MOBPKFMJJEK>, IMessage, IEquatable<MOBPKFMJJEK>, IDeepCloneable<MOBPKFMJJEK>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<MOBPKFMJJEK> MMNJJHHIGGP = new MessageParser<MOBPKFMJJEK>(() => new MOBPKFMJJEK());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KBPJKCFJJMC = 1;

	private static readonly FieldCodec<IFLHMBPNEPO> HIGMFKPKNOC = FieldCodec.ForMessage(10u, IFLHMBPNEPO.IDHIIDONIOL);

	private readonly RepeatedField<IFLHMBPNEPO> AOBJDAMJPCE = new RepeatedField<IFLHMBPNEPO>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MOBPKFMJJEK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GuildReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<IFLHMBPNEPO> FNLAACEMHOF => AOBJDAMJPCE;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MOBPKFMJJEK(MOBPKFMJJEK FAGMGGJEEDO)
		: this()
	{
		AOBJDAMJPCE = FAGMGGJEEDO.AOBJDAMJPCE.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
				AOBJDAMJPCE.AddEntriesFrom(ref NJLELAOLJLP, HIGMFKPKNOC);
			}
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 21901u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MOBPKFMJJEK Clone()
	{
		return new MOBPKFMJJEK(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		AOBJDAMJPCE.WriteTo(ref PIDKCNDGKEF, HIGMFKPKNOC);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MOBPKFMJJEK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!AOBJDAMJPCE.Equals(FAGMGGJEEDO.AOBJDAMJPCE))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MOBPKFMJJEK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			AOBJDAMJPCE.Add(FAGMGGJEEDO.AOBJDAMJPCE);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MOBPKFMJJEK);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MOBPKFMJJEK()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= AOBJDAMJPCE.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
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
	public int CalculateSize()
	{
		int num = 0;
		num += AOBJDAMJPCE.CalculateSize(HIGMFKPKNOC);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
