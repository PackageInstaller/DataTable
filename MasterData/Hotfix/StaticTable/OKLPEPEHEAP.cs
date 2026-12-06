using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OKLPEPEHEAP : global::LINLNMOMNGG<KNCABLHLMFD>, IMessage<OKLPEPEHEAP>, IMessage, IEquatable<OKLPEPEHEAP>, IDeepCloneable<OKLPEPEHEAP>
{
	private static readonly MessageParser<OKLPEPEHEAP> MMNJJHHIGGP = new MessageParser<OKLPEPEHEAP>(() => new OKLPEPEHEAP());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<KNCABLHLMFD> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, KNCABLHLMFD.IDHIIDONIOL);

	private readonly RepeatedField<KNCABLHLMFD> LOMMLHFDEBO = new RepeatedField<KNCABLHLMFD>();

	[DebuggerNonUserCode]
	public static MessageParser<OKLPEPEHEAP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsCellCombineReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<KNCABLHLMFD> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public OKLPEPEHEAP()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OKLPEPEHEAP);
	}

	[DebuggerNonUserCode]
	public OKLPEPEHEAP Clone()
	{
		return new OKLPEPEHEAP(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OKLPEPEHEAP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	public override RepeatedField<KNCABLHLMFD> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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

	[DebuggerNonUserCode]
	public OKLPEPEHEAP(OKLPEPEHEAP FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(OKLPEPEHEAP FAGMGGJEEDO)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
