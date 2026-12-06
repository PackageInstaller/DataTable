using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IOJEMLOLCOJ : global::LINLNMOMNGG<LKFOLKBOGIO>, IMessage<IOJEMLOLCOJ>, IMessage, IEquatable<IOJEMLOLCOJ>, IDeepCloneable<IOJEMLOLCOJ>
{
	private static readonly MessageParser<IOJEMLOLCOJ> MMNJJHHIGGP = new MessageParser<IOJEMLOLCOJ>(() => new IOJEMLOLCOJ());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<LKFOLKBOGIO> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, LKFOLKBOGIO.IDHIIDONIOL);

	private readonly RepeatedField<LKFOLKBOGIO> LOMMLHFDEBO = new RepeatedField<LKFOLKBOGIO>();

	[DebuggerNonUserCode]
	public static MessageParser<IOJEMLOLCOJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ActivityBingoTaskReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<LKFOLKBOGIO> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public IOJEMLOLCOJ()
	{
	}

	public override RepeatedField<LKFOLKBOGIO> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IOJEMLOLCOJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public IOJEMLOLCOJ(IOJEMLOLCOJ FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public bool Equals(IOJEMLOLCOJ FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IOJEMLOLCOJ);
	}

	[DebuggerNonUserCode]
	public IOJEMLOLCOJ Clone()
	{
		return new IOJEMLOLCOJ(this);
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
	public override string ToString()
	{
		return string.Empty;
	}
}
