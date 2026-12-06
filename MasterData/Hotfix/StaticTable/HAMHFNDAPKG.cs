using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HAMHFNDAPKG : global::LINLNMOMNGG<JOBCNDCKLBB>, IMessage<HAMHFNDAPKG>, IMessage, IEquatable<HAMHFNDAPKG>, IDeepCloneable<HAMHFNDAPKG>
{
	private static readonly MessageParser<HAMHFNDAPKG> MMNJJHHIGGP = new MessageParser<HAMHFNDAPKG>(() => new HAMHFNDAPKG());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<JOBCNDCKLBB> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, JOBCNDCKLBB.IDHIIDONIOL);

	private readonly RepeatedField<JOBCNDCKLBB> LOMMLHFDEBO = new RepeatedField<JOBCNDCKLBB>();

	[DebuggerNonUserCode]
	public static MessageParser<HAMHFNDAPKG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PuzzleMonologueReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<JOBCNDCKLBB> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<JOBCNDCKLBB> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public HAMHFNDAPKG()
	{
	}

	[DebuggerNonUserCode]
	public HAMHFNDAPKG(HAMHFNDAPKG FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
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
	public bool Equals(HAMHFNDAPKG FAGMGGJEEDO)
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HAMHFNDAPKG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public HAMHFNDAPKG Clone()
	{
		return new HAMHFNDAPKG(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HAMHFNDAPKG);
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
}
