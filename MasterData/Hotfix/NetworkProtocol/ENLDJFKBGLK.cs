using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class ENLDJFKBGLK : IMessage<ENLDJFKBGLK>, IMessage, IEquatable<ENLDJFKBGLK>, IDeepCloneable<ENLDJFKBGLK>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<ENLDJFKBGLK> MMNJJHHIGGP = new MessageParser<ENLDJFKBGLK>(() => new ENLDJFKBGLK());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GFFKMDNFIBN = 1;

	private static readonly FieldCodec<GNKIPJANNLL> AFAHOKMMKID = FieldCodec.ForMessage(10u, GNKIPJANNLL.IDHIIDONIOL);

	private readonly RepeatedField<GNKIPJANNLL> AILMACHBHLC = new RepeatedField<GNKIPJANNLL>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<ENLDJFKBGLK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => BattleReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<GNKIPJANNLL> FDADICAIGDD => AILMACHBHLC;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ENLDJFKBGLK()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ENLDJFKBGLK);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		AILMACHBHLC.WriteTo(ref PIDKCNDGKEF, AFAHOKMMKID);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ENLDJFKBGLK Clone()
	{
		return new ENLDJFKBGLK(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += AILMACHBHLC.CalculateSize(AFAHOKMMKID);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(ENLDJFKBGLK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			AILMACHBHLC.Add(FAGMGGJEEDO.AILMACHBHLC);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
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
				AILMACHBHLC.AddEntriesFrom(ref NJLELAOLJLP, AFAHOKMMKID);
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= AILMACHBHLC.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	public uint KGGCAEPMFHB()
	{
		return 20704u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ENLDJFKBGLK(ENLDJFKBGLK FAGMGGJEEDO)
		: this()
	{
		AILMACHBHLC = FAGMGGJEEDO.AILMACHBHLC.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(ENLDJFKBGLK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!AILMACHBHLC.Equals(FAGMGGJEEDO.AILMACHBHLC))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
