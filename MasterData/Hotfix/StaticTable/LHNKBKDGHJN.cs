using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LHNKBKDGHJN : global::LINLNMOMNGG<HFHNELNBBGO>, IMessage<LHNKBKDGHJN>, IMessage, IEquatable<LHNKBKDGHJN>, IDeepCloneable<LHNKBKDGHJN>
{
	private static readonly MessageParser<LHNKBKDGHJN> MMNJJHHIGGP = new MessageParser<LHNKBKDGHJN>(() => new LHNKBKDGHJN());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<HFHNELNBBGO> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, HFHNELNBBGO.IDHIIDONIOL);

	private readonly RepeatedField<HFHNELNBBGO> LOMMLHFDEBO = new RepeatedField<HFHNELNBBGO>();

	[DebuggerNonUserCode]
	public static MessageParser<LHNKBKDGHJN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StoryReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<HFHNELNBBGO> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public LHNKBKDGHJN()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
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
	public void MergeFrom(LHNKBKDGHJN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LHNKBKDGHJN);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(LHNKBKDGHJN FAGMGGJEEDO)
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
	public LHNKBKDGHJN(LHNKBKDGHJN FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	public override RepeatedField<HFHNELNBBGO> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public LHNKBKDGHJN Clone()
	{
		return new LHNKBKDGHJN(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}
}
