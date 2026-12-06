using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FEJPJEELNKD : global::LINLNMOMNGG<MOODOJDJEEL>, IMessage<FEJPJEELNKD>, IMessage, IEquatable<FEJPJEELNKD>, IDeepCloneable<FEJPJEELNKD>
{
	private static readonly MessageParser<FEJPJEELNKD> MMNJJHHIGGP = new MessageParser<FEJPJEELNKD>(() => new FEJPJEELNKD());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<MOODOJDJEEL> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, MOODOJDJEEL.IDHIIDONIOL);

	private readonly RepeatedField<MOODOJDJEEL> LOMMLHFDEBO = new RepeatedField<MOODOJDJEEL>();

	[DebuggerNonUserCode]
	public static MessageParser<FEJPJEELNKD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ControlFightTaskReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<MOODOJDJEEL> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public FEJPJEELNKD(FEJPJEELNKD FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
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
	public void MergeFrom(FEJPJEELNKD FAGMGGJEEDO)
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
	public FEJPJEELNKD Clone()
	{
		return new FEJPJEELNKD(this);
	}

	public override RepeatedField<MOODOJDJEEL> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public bool Equals(FEJPJEELNKD FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public FEJPJEELNKD()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FEJPJEELNKD);
	}
}
