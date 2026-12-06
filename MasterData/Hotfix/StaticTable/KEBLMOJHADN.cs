using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KEBLMOJHADN : global::LINLNMOMNGG<KALEEBNAGFK>, IMessage<KEBLMOJHADN>, IMessage, IEquatable<KEBLMOJHADN>, IDeepCloneable<KEBLMOJHADN>
{
	private static readonly MessageParser<KEBLMOJHADN> MMNJJHHIGGP = new MessageParser<KEBLMOJHADN>(() => new KEBLMOJHADN());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<KALEEBNAGFK> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, KALEEBNAGFK.IDHIIDONIOL);

	private readonly RepeatedField<KALEEBNAGFK> LOMMLHFDEBO = new RepeatedField<KALEEBNAGFK>();

	[DebuggerNonUserCode]
	public static MessageParser<KEBLMOJHADN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EntryLibraryReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<KALEEBNAGFK> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public KEBLMOJHADN()
	{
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
	public void MergeFrom(KEBLMOJHADN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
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
	public KEBLMOJHADN(KEBLMOJHADN FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KEBLMOJHADN);
	}

	public override RepeatedField<KALEEBNAGFK> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public bool Equals(KEBLMOJHADN FAGMGGJEEDO)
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
	public KEBLMOJHADN Clone()
	{
		return new KEBLMOJHADN(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}
}
