using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IFKDKBOKLEF : global::LINLNMOMNGG<BJIFMCKNCFA>, IMessage<IFKDKBOKLEF>, IMessage, IEquatable<IFKDKBOKLEF>, IDeepCloneable<IFKDKBOKLEF>
{
	private static readonly MessageParser<IFKDKBOKLEF> MMNJJHHIGGP = new MessageParser<IFKDKBOKLEF>(() => new IFKDKBOKLEF());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<BJIFMCKNCFA> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, BJIFMCKNCFA.IDHIIDONIOL);

	private readonly RepeatedField<BJIFMCKNCFA> LOMMLHFDEBO = new RepeatedField<BJIFMCKNCFA>();

	[DebuggerNonUserCode]
	public static MessageParser<IFKDKBOKLEF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SupportCoreAutoLockCsReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<BJIFMCKNCFA> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public IFKDKBOKLEF Clone()
	{
		return new IFKDKBOKLEF(this);
	}

	public override RepeatedField<BJIFMCKNCFA> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public IFKDKBOKLEF()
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
	public void MergeFrom(IFKDKBOKLEF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IFKDKBOKLEF);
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
	public bool Equals(IFKDKBOKLEF FAGMGGJEEDO)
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
	public IFKDKBOKLEF(IFKDKBOKLEF FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}
}
