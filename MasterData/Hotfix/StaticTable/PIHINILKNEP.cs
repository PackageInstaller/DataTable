using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PIHINILKNEP : global::LINLNMOMNGG<ONJNKOPDBMO>, IMessage<PIHINILKNEP>, IMessage, IEquatable<PIHINILKNEP>, IDeepCloneable<PIHINILKNEP>
{
	private static readonly MessageParser<PIHINILKNEP> MMNJJHHIGGP = new MessageParser<PIHINILKNEP>(() => new PIHINILKNEP());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<ONJNKOPDBMO> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, ONJNKOPDBMO.IDHIIDONIOL);

	private readonly RepeatedField<ONJNKOPDBMO> LOMMLHFDEBO = new RepeatedField<ONJNKOPDBMO>();

	[DebuggerNonUserCode]
	public static MessageParser<PIHINILKNEP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyMapReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<ONJNKOPDBMO> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<ONJNKOPDBMO> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public PIHINILKNEP(PIHINILKNEP FAGMGGJEEDO)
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

	[DebuggerNonUserCode]
	public void MergeFrom(PIHINILKNEP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public PIHINILKNEP()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(PIHINILKNEP FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PIHINILKNEP);
	}

	[DebuggerNonUserCode]
	public PIHINILKNEP Clone()
	{
		return new PIHINILKNEP(this);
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
}
