using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JJFCLNAGPAA : global::LINLNMOMNGG<OOHPDAEPNIM>, IMessage<JJFCLNAGPAA>, IMessage, IEquatable<JJFCLNAGPAA>, IDeepCloneable<JJFCLNAGPAA>
{
	private static readonly MessageParser<JJFCLNAGPAA> MMNJJHHIGGP = new MessageParser<JJFCLNAGPAA>(() => new JJFCLNAGPAA());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<OOHPDAEPNIM> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, OOHPDAEPNIM.IDHIIDONIOL);

	private readonly RepeatedField<OOHPDAEPNIM> LOMMLHFDEBO = new RepeatedField<OOHPDAEPNIM>();

	[DebuggerNonUserCode]
	public static MessageParser<JJFCLNAGPAA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => TpsshootEnemySkillReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<OOHPDAEPNIM> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public JJFCLNAGPAA Clone()
	{
		return new JJFCLNAGPAA(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JJFCLNAGPAA);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JJFCLNAGPAA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(JJFCLNAGPAA FAGMGGJEEDO)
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
	public JJFCLNAGPAA()
	{
	}

	[DebuggerNonUserCode]
	public JJFCLNAGPAA(JJFCLNAGPAA FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	public override RepeatedField<OOHPDAEPNIM> GHMPEKMPECH()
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}
}
