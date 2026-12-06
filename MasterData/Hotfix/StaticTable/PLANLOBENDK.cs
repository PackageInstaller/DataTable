using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PLANLOBENDK : global::LINLNMOMNGG<FMONAHHMOCC>, IMessage<PLANLOBENDK>, IMessage, IEquatable<PLANLOBENDK>, IDeepCloneable<PLANLOBENDK>
{
	private static readonly MessageParser<PLANLOBENDK> MMNJJHHIGGP = new MessageParser<PLANLOBENDK>(() => new PLANLOBENDK());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<FMONAHHMOCC> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, FMONAHHMOCC.IDHIIDONIOL);

	private readonly RepeatedField<FMONAHHMOCC> LOMMLHFDEBO = new RepeatedField<FMONAHHMOCC>();

	[DebuggerNonUserCode]
	public static MessageParser<PLANLOBENDK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EventNewSystemTaskListReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<FMONAHHMOCC> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public PLANLOBENDK()
	{
	}

	[DebuggerNonUserCode]
	public PLANLOBENDK(PLANLOBENDK FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PLANLOBENDK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public PLANLOBENDK Clone()
	{
		return new PLANLOBENDK(this);
	}

	public override RepeatedField<FMONAHHMOCC> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public bool Equals(PLANLOBENDK FAGMGGJEEDO)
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
		return Equals(FAGMGGJEEDO as PLANLOBENDK);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
