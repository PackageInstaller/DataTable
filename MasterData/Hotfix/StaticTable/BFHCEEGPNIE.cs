using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BFHCEEGPNIE : global::LINLNMOMNGG<KADMGIAPDJK>, IMessage<BFHCEEGPNIE>, IMessage, IEquatable<BFHCEEGPNIE>, IDeepCloneable<BFHCEEGPNIE>
{
	private static readonly MessageParser<BFHCEEGPNIE> MMNJJHHIGGP = new MessageParser<BFHCEEGPNIE>(() => new BFHCEEGPNIE());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<KADMGIAPDJK> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, KADMGIAPDJK.IDHIIDONIOL);

	private readonly RepeatedField<KADMGIAPDJK> LOMMLHFDEBO = new RepeatedField<KADMGIAPDJK>();

	[DebuggerNonUserCode]
	public static MessageParser<BFHCEEGPNIE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AiMoveReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<KADMGIAPDJK> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BFHCEEGPNIE);
	}

	[DebuggerNonUserCode]
	public BFHCEEGPNIE()
	{
	}

	public override RepeatedField<KADMGIAPDJK> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public BFHCEEGPNIE(BFHCEEGPNIE FAGMGGJEEDO)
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
	public void MergeFrom(BFHCEEGPNIE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public BFHCEEGPNIE Clone()
	{
		return new BFHCEEGPNIE(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(BFHCEEGPNIE FAGMGGJEEDO)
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
