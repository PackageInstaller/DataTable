using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GIBCOMFBCCF : global::LINLNMOMNGG<AKIKFKDOLOF>, IMessage<GIBCOMFBCCF>, IMessage, IEquatable<GIBCOMFBCCF>, IDeepCloneable<GIBCOMFBCCF>
{
	private static readonly MessageParser<GIBCOMFBCCF> MMNJJHHIGGP = new MessageParser<GIBCOMFBCCF>(() => new GIBCOMFBCCF());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<AKIKFKDOLOF> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, AKIKFKDOLOF.IDHIIDONIOL);

	private readonly RepeatedField<AKIKFKDOLOF> LOMMLHFDEBO = new RepeatedField<AKIKFKDOLOF>();

	[DebuggerNonUserCode]
	public static MessageParser<GIBCOMFBCCF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EventRewardReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<AKIKFKDOLOF> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public bool Equals(GIBCOMFBCCF FAGMGGJEEDO)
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
		return Equals(FAGMGGJEEDO as GIBCOMFBCCF);
	}

	[DebuggerNonUserCode]
	public GIBCOMFBCCF()
	{
	}

	public override RepeatedField<AKIKFKDOLOF> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GIBCOMFBCCF FAGMGGJEEDO)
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
	public GIBCOMFBCCF Clone()
	{
		return new GIBCOMFBCCF(this);
	}

	[DebuggerNonUserCode]
	public GIBCOMFBCCF(GIBCOMFBCCF FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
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
}
