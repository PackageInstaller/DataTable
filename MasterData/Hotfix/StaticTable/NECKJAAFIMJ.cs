using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NECKJAAFIMJ : global::LINLNMOMNGG<JKCEEGNPDOH>, IMessage<NECKJAAFIMJ>, IMessage, IEquatable<NECKJAAFIMJ>, IDeepCloneable<NECKJAAFIMJ>
{
	private static readonly MessageParser<NECKJAAFIMJ> MMNJJHHIGGP = new MessageParser<NECKJAAFIMJ>(() => new NECKJAAFIMJ());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<JKCEEGNPDOH> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, JKCEEGNPDOH.IDHIIDONIOL);

	private readonly RepeatedField<JKCEEGNPDOH> LOMMLHFDEBO = new RepeatedField<JKCEEGNPDOH>();

	[DebuggerNonUserCode]
	public static MessageParser<NECKJAAFIMJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LoveGunReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<JKCEEGNPDOH> MDOEPDEILIN => LOMMLHFDEBO;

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

	public override RepeatedField<JKCEEGNPDOH> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public bool Equals(NECKJAAFIMJ FAGMGGJEEDO)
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
		return Equals(FAGMGGJEEDO as NECKJAAFIMJ);
	}

	[DebuggerNonUserCode]
	public NECKJAAFIMJ(NECKJAAFIMJ FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public NECKJAAFIMJ Clone()
	{
		return new NECKJAAFIMJ(this);
	}

	[DebuggerNonUserCode]
	public NECKJAAFIMJ()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NECKJAAFIMJ FAGMGGJEEDO)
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
}
