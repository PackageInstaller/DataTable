using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BFJIEFDKBAJ : global::LINLNMOMNGG<IJHHMIELNKL>, IMessage<BFJIEFDKBAJ>, IMessage, IEquatable<BFJIEFDKBAJ>, IDeepCloneable<BFJIEFDKBAJ>
{
	private static readonly MessageParser<BFJIEFDKBAJ> MMNJJHHIGGP = new MessageParser<BFJIEFDKBAJ>(() => new BFJIEFDKBAJ());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<IJHHMIELNKL> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, IJHHMIELNKL.IDHIIDONIOL);

	private readonly RepeatedField<IJHHMIELNKL> LOMMLHFDEBO = new RepeatedField<IJHHMIELNKL>();

	[DebuggerNonUserCode]
	public static MessageParser<BFJIEFDKBAJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => TaskRewardReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<IJHHMIELNKL> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BFJIEFDKBAJ);
	}

	public override RepeatedField<IJHHMIELNKL> GHMPEKMPECH()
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
	public void MergeFrom(BFJIEFDKBAJ FAGMGGJEEDO)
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
	public BFJIEFDKBAJ Clone()
	{
		return new BFJIEFDKBAJ(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(BFJIEFDKBAJ FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public BFJIEFDKBAJ()
	{
	}

	[DebuggerNonUserCode]
	public BFJIEFDKBAJ(BFJIEFDKBAJ FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}
}
