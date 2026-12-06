using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NOJHBKIBOKP : global::LINLNMOMNGG<HNDKFHMLPJD>, IMessage<NOJHBKIBOKP>, IMessage, IEquatable<NOJHBKIBOKP>, IDeepCloneable<NOJHBKIBOKP>
{
	private static readonly MessageParser<NOJHBKIBOKP> MMNJJHHIGGP = new MessageParser<NOJHBKIBOKP>(() => new NOJHBKIBOKP());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<HNDKFHMLPJD> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, HNDKFHMLPJD.IDHIIDONIOL);

	private readonly RepeatedField<HNDKFHMLPJD> LOMMLHFDEBO = new RepeatedField<HNDKFHMLPJD>();

	[DebuggerNonUserCode]
	public static MessageParser<NOJHBKIBOKP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovTriggerConfigReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<HNDKFHMLPJD> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NOJHBKIBOKP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(NOJHBKIBOKP FAGMGGJEEDO)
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
		return Equals(FAGMGGJEEDO as NOJHBKIBOKP);
	}

	[DebuggerNonUserCode]
	public NOJHBKIBOKP Clone()
	{
		return new NOJHBKIBOKP(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public NOJHBKIBOKP()
	{
	}

	public override RepeatedField<HNDKFHMLPJD> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public NOJHBKIBOKP(NOJHBKIBOKP FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}
}
