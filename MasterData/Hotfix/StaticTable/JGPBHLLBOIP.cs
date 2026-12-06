using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JGPBHLLBOIP : global::LINLNMOMNGG<DGJDJNKONNH>, IMessage<JGPBHLLBOIP>, IMessage, IEquatable<JGPBHLLBOIP>, IDeepCloneable<JGPBHLLBOIP>
{
	private static readonly MessageParser<JGPBHLLBOIP> MMNJJHHIGGP = new MessageParser<JGPBHLLBOIP>(() => new JGPBHLLBOIP());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<DGJDJNKONNH> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, DGJDJNKONNH.IDHIIDONIOL);

	private readonly RepeatedField<DGJDJNKONNH> LOMMLHFDEBO = new RepeatedField<DGJDJNKONNH>();

	[DebuggerNonUserCode]
	public static MessageParser<JGPBHLLBOIP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ModAutoLockReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<DGJDJNKONNH> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JGPBHLLBOIP);
	}

	[DebuggerNonUserCode]
	public JGPBHLLBOIP()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JGPBHLLBOIP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public JGPBHLLBOIP(JGPBHLLBOIP FAGMGGJEEDO)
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
	public JGPBHLLBOIP Clone()
	{
		return new JGPBHLLBOIP(this);
	}

	public override RepeatedField<DGJDJNKONNH> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(JGPBHLLBOIP FAGMGGJEEDO)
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
