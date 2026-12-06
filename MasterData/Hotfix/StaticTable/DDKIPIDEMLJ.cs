using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DDKIPIDEMLJ : global::LINLNMOMNGG<INCHONNIDCI>, IMessage<DDKIPIDEMLJ>, IMessage, IEquatable<DDKIPIDEMLJ>, IDeepCloneable<DDKIPIDEMLJ>
{
	private static readonly MessageParser<DDKIPIDEMLJ> MMNJJHHIGGP = new MessageParser<DDKIPIDEMLJ>(() => new DDKIPIDEMLJ());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<INCHONNIDCI> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, INCHONNIDCI.IDHIIDONIOL);

	private readonly RepeatedField<INCHONNIDCI> LOMMLHFDEBO = new RepeatedField<INCHONNIDCI>();

	[DebuggerNonUserCode]
	public static MessageParser<DDKIPIDEMLJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildwarBossrushRewardReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<INCHONNIDCI> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public bool Equals(DDKIPIDEMLJ FAGMGGJEEDO)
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public DDKIPIDEMLJ()
	{
	}

	public override RepeatedField<INCHONNIDCI> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public DDKIPIDEMLJ Clone()
	{
		return new DDKIPIDEMLJ(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DDKIPIDEMLJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public DDKIPIDEMLJ(DDKIPIDEMLJ FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DDKIPIDEMLJ);
	}
}
