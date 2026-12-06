using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OOKAFOOMNEJ : global::LINLNMOMNGG<LAKABJMAAGG>, IMessage<OOKAFOOMNEJ>, IMessage, IEquatable<OOKAFOOMNEJ>, IDeepCloneable<OOKAFOOMNEJ>
{
	private static readonly MessageParser<OOKAFOOMNEJ> MMNJJHHIGGP = new MessageParser<OOKAFOOMNEJ>(() => new OOKAFOOMNEJ());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<LAKABJMAAGG> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, LAKABJMAAGG.IDHIIDONIOL);

	private readonly RepeatedField<LAKABJMAAGG> LOMMLHFDEBO = new RepeatedField<LAKABJMAAGG>();

	[DebuggerNonUserCode]
	public static MessageParser<OOKAFOOMNEJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PsFunctionsReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<LAKABJMAAGG> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public OOKAFOOMNEJ()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OOKAFOOMNEJ);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public OOKAFOOMNEJ(OOKAFOOMNEJ FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(OOKAFOOMNEJ FAGMGGJEEDO)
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
	public OOKAFOOMNEJ Clone()
	{
		return new OOKAFOOMNEJ(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OOKAFOOMNEJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	public override RepeatedField<LAKABJMAAGG> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}
}
