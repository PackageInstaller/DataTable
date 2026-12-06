using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FEDABNKFNOA : global::LINLNMOMNGG<DNIICCDDNEN>, IMessage<FEDABNKFNOA>, IMessage, IEquatable<FEDABNKFNOA>, IDeepCloneable<FEDABNKFNOA>
{
	private static readonly MessageParser<FEDABNKFNOA> MMNJJHHIGGP = new MessageParser<FEDABNKFNOA>(() => new FEDABNKFNOA());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<DNIICCDDNEN> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, DNIICCDDNEN.IDHIIDONIOL);

	private readonly RepeatedField<DNIICCDDNEN> LOMMLHFDEBO = new RepeatedField<DNIICCDDNEN>();

	[DebuggerNonUserCode]
	public static MessageParser<FEDABNKFNOA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AchievementChallengeReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<DNIICCDDNEN> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public FEDABNKFNOA()
	{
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
		return Equals(FAGMGGJEEDO as FEDABNKFNOA);
	}

	[DebuggerNonUserCode]
	public bool Equals(FEDABNKFNOA FAGMGGJEEDO)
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
	public FEDABNKFNOA Clone()
	{
		return new FEDABNKFNOA(this);
	}

	public override RepeatedField<DNIICCDDNEN> GHMPEKMPECH()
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
	public FEDABNKFNOA(FEDABNKFNOA FAGMGGJEEDO)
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
	public void MergeFrom(FEDABNKFNOA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}
}
