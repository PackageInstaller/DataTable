using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MCAPKABJKFD : global::LINLNMOMNGG<PLLDEKBIMMH>, IMessage<MCAPKABJKFD>, IMessage, IEquatable<MCAPKABJKFD>, IDeepCloneable<MCAPKABJKFD>
{
	private static readonly MessageParser<MCAPKABJKFD> MMNJJHHIGGP = new MessageParser<MCAPKABJKFD>(() => new MCAPKABJKFD());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<PLLDEKBIMMH> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, PLLDEKBIMMH.IDHIIDONIOL);

	private readonly RepeatedField<PLLDEKBIMMH> LOMMLHFDEBO = new RepeatedField<PLLDEKBIMMH>();

	[DebuggerNonUserCode]
	public static MessageParser<MCAPKABJKFD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RichmanCardReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<PLLDEKBIMMH> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public MCAPKABJKFD Clone()
	{
		return new MCAPKABJKFD(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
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

	[DebuggerNonUserCode]
	public void MergeFrom(MCAPKABJKFD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	public override RepeatedField<PLLDEKBIMMH> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public MCAPKABJKFD(MCAPKABJKFD FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public MCAPKABJKFD()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MCAPKABJKFD);
	}

	[DebuggerNonUserCode]
	public bool Equals(MCAPKABJKFD FAGMGGJEEDO)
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
}
