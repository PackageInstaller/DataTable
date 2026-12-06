using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KNMDKIOHELP : global::LINLNMOMNGG<OHBBGEIKFKE>, IMessage<KNMDKIOHELP>, IMessage, IEquatable<KNMDKIOHELP>, IDeepCloneable<KNMDKIOHELP>
{
	private static readonly MessageParser<KNMDKIOHELP> MMNJJHHIGGP = new MessageParser<KNMDKIOHELP>(() => new KNMDKIOHELP());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<OHBBGEIKFKE> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, OHBBGEIKFKE.IDHIIDONIOL);

	private readonly RepeatedField<OHBBGEIKFKE> LOMMLHFDEBO = new RepeatedField<OHBBGEIKFKE>();

	[DebuggerNonUserCode]
	public static MessageParser<KNMDKIOHELP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EventStageTaskGroupReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<OHBBGEIKFKE> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public KNMDKIOHELP()
	{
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

	[DebuggerNonUserCode]
	public KNMDKIOHELP(KNMDKIOHELP FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KNMDKIOHELP);
	}

	[DebuggerNonUserCode]
	public bool Equals(KNMDKIOHELP FAGMGGJEEDO)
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
	public KNMDKIOHELP Clone()
	{
		return new KNMDKIOHELP(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KNMDKIOHELP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	public override RepeatedField<OHBBGEIKFKE> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
