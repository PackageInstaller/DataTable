using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HJOFCHOAJFE : global::LINLNMOMNGG<GDNNKCBOAIJ>, IMessage<HJOFCHOAJFE>, IMessage, IEquatable<HJOFCHOAJFE>, IDeepCloneable<HJOFCHOAJFE>
{
	private static readonly MessageParser<HJOFCHOAJFE> MMNJJHHIGGP = new MessageParser<HJOFCHOAJFE>(() => new HJOFCHOAJFE());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<GDNNKCBOAIJ> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, GDNNKCBOAIJ.IDHIIDONIOL);

	private readonly RepeatedField<GDNNKCBOAIJ> LOMMLHFDEBO = new RepeatedField<GDNNKCBOAIJ>();

	[DebuggerNonUserCode]
	public static MessageParser<HJOFCHOAJFE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LoungePathReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<GDNNKCBOAIJ> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public HJOFCHOAJFE Clone()
	{
		return new HJOFCHOAJFE(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(HJOFCHOAJFE FAGMGGJEEDO)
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
		return Equals(FAGMGGJEEDO as HJOFCHOAJFE);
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
	public HJOFCHOAJFE()
	{
	}

	public override RepeatedField<GDNNKCBOAIJ> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HJOFCHOAJFE FAGMGGJEEDO)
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
	public HJOFCHOAJFE(HJOFCHOAJFE FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}
}
