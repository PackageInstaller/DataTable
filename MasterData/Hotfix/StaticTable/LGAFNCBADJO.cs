using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LGAFNCBADJO : global::LINLNMOMNGG<BAGIHBPBGEH>, IMessage<LGAFNCBADJO>, IMessage, IEquatable<LGAFNCBADJO>, IDeepCloneable<LGAFNCBADJO>
{
	private static readonly MessageParser<LGAFNCBADJO> MMNJJHHIGGP = new MessageParser<LGAFNCBADJO>(() => new LGAFNCBADJO());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<BAGIHBPBGEH> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, BAGIHBPBGEH.IDHIIDONIOL);

	private readonly RepeatedField<BAGIHBPBGEH> LOMMLHFDEBO = new RepeatedField<BAGIHBPBGEH>();

	[DebuggerNonUserCode]
	public static MessageParser<LGAFNCBADJO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DzActivityPhaseReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<BAGIHBPBGEH> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void MergeFrom(LGAFNCBADJO FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LGAFNCBADJO);
	}

	[DebuggerNonUserCode]
	public LGAFNCBADJO(LGAFNCBADJO FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	public override RepeatedField<BAGIHBPBGEH> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public bool Equals(LGAFNCBADJO FAGMGGJEEDO)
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
	public LGAFNCBADJO()
	{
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
	public LGAFNCBADJO Clone()
	{
		return new LGAFNCBADJO(this);
	}
}
