using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HLIHAIDKAFA : global::LINLNMOMNGG<FFBFKPPJGHO>, IMessage<HLIHAIDKAFA>, IMessage, IEquatable<HLIHAIDKAFA>, IDeepCloneable<HLIHAIDKAFA>
{
	private static readonly MessageParser<HLIHAIDKAFA> MMNJJHHIGGP = new MessageParser<HLIHAIDKAFA>(() => new HLIHAIDKAFA());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<FFBFKPPJGHO> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, FFBFKPPJGHO.IDHIIDONIOL);

	private readonly RepeatedField<FFBFKPPJGHO> LOMMLHFDEBO = new RepeatedField<FFBFKPPJGHO>();

	[DebuggerNonUserCode]
	public static MessageParser<HLIHAIDKAFA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AffectionGiftReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<FFBFKPPJGHO> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public HLIHAIDKAFA(HLIHAIDKAFA FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HLIHAIDKAFA);
	}

	[DebuggerNonUserCode]
	public HLIHAIDKAFA Clone()
	{
		return new HLIHAIDKAFA(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HLIHAIDKAFA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(HLIHAIDKAFA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!LOMMLHFDEBO.Equals(FAGMGGJEEDO.LOMMLHFDEBO))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			if (num != 10)
			{
				NJLELAOLJLP.SkipLastField();
			}
			else
			{
				LOMMLHFDEBO.AddEntriesFrom(NJLELAOLJLP, IKCNIGOHBDJ);
			}
		}
	}

	public override RepeatedField<FFBFKPPJGHO> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public HLIHAIDKAFA()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}
}
