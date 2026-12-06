using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LENAMLKMEFJ : global::LINLNMOMNGG<OBIMNMNNKAM>, IMessage<LENAMLKMEFJ>, IMessage, IEquatable<LENAMLKMEFJ>, IDeepCloneable<LENAMLKMEFJ>
{
	private static readonly MessageParser<LENAMLKMEFJ> MMNJJHHIGGP = new MessageParser<LENAMLKMEFJ>(() => new LENAMLKMEFJ());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<OBIMNMNNKAM> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, OBIMNMNNKAM.IDHIIDONIOL);

	private readonly RepeatedField<OBIMNMNNKAM> LOMMLHFDEBO = new RepeatedField<OBIMNMNNKAM>();

	[DebuggerNonUserCode]
	public static MessageParser<LENAMLKMEFJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ControlFightSubStageReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<OBIMNMNNKAM> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public LENAMLKMEFJ()
	{
	}

	public override RepeatedField<OBIMNMNNKAM> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public bool Equals(LENAMLKMEFJ FAGMGGJEEDO)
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
	public void MergeFrom(LENAMLKMEFJ FAGMGGJEEDO)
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
	public LENAMLKMEFJ Clone()
	{
		return new LENAMLKMEFJ(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LENAMLKMEFJ);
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
	public LENAMLKMEFJ(LENAMLKMEFJ FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}
}
