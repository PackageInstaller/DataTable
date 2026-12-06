using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HHJBJOLCOAD : global::LINLNMOMNGG<AMHABFANAKA>, IMessage<HHJBJOLCOAD>, IMessage, IEquatable<HHJBJOLCOAD>, IDeepCloneable<HHJBJOLCOAD>
{
	private static readonly MessageParser<HHJBJOLCOAD> MMNJJHHIGGP = new MessageParser<HHJBJOLCOAD>(() => new HHJBJOLCOAD());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<AMHABFANAKA> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, AMHABFANAKA.IDHIIDONIOL);

	private readonly RepeatedField<AMHABFANAKA> LOMMLHFDEBO = new RepeatedField<AMHABFANAKA>();

	[DebuggerNonUserCode]
	public static MessageParser<HHJBJOLCOAD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DifficultyChapterReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<AMHABFANAKA> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public HHJBJOLCOAD Clone()
	{
		return new HHJBJOLCOAD(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HHJBJOLCOAD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public HHJBJOLCOAD(HHJBJOLCOAD FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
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
	public HHJBJOLCOAD()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(HHJBJOLCOAD FAGMGGJEEDO)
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
		return Equals(FAGMGGJEEDO as HHJBJOLCOAD);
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

	public override RepeatedField<AMHABFANAKA> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
