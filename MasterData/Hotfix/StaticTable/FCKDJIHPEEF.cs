using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FCKDJIHPEEF : global::LINLNMOMNGG<MMGOGDFGBIJ>, IMessage<FCKDJIHPEEF>, IMessage, IEquatable<FCKDJIHPEEF>, IDeepCloneable<FCKDJIHPEEF>
{
	private static readonly MessageParser<FCKDJIHPEEF> MMNJJHHIGGP = new MessageParser<FCKDJIHPEEF>(() => new FCKDJIHPEEF());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<MMGOGDFGBIJ> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, MMGOGDFGBIJ.IDHIIDONIOL);

	private readonly RepeatedField<MMGOGDFGBIJ> LOMMLHFDEBO = new RepeatedField<MMGOGDFGBIJ>();

	[DebuggerNonUserCode]
	public static MessageParser<FCKDJIHPEEF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => UniteStarRewardReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<MMGOGDFGBIJ> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public FCKDJIHPEEF(FCKDJIHPEEF FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public FCKDJIHPEEF()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FCKDJIHPEEF FAGMGGJEEDO)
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
	public FCKDJIHPEEF Clone()
	{
		return new FCKDJIHPEEF(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FCKDJIHPEEF);
	}

	[DebuggerNonUserCode]
	public bool Equals(FCKDJIHPEEF FAGMGGJEEDO)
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

	public override RepeatedField<MMGOGDFGBIJ> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}
}
