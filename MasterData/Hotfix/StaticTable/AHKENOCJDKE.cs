using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class AHKENOCJDKE : global::LINLNMOMNGG<OLHHEFFNOKP>, IMessage<AHKENOCJDKE>, IMessage, IEquatable<AHKENOCJDKE>, IDeepCloneable<AHKENOCJDKE>
{
	private static readonly MessageParser<AHKENOCJDKE> MMNJJHHIGGP = new MessageParser<AHKENOCJDKE>(() => new AHKENOCJDKE());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<OLHHEFFNOKP> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, OLHHEFFNOKP.IDHIIDONIOL);

	private readonly RepeatedField<OLHHEFFNOKP> LOMMLHFDEBO = new RepeatedField<OLHHEFFNOKP>();

	[DebuggerNonUserCode]
	public static MessageParser<AHKENOCJDKE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EventEndlessTowerMissionGroupReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<OLHHEFFNOKP> MDOEPDEILIN => LOMMLHFDEBO;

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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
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
	public AHKENOCJDKE(AHKENOCJDKE FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	public override RepeatedField<OLHHEFFNOKP> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public AHKENOCJDKE()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AHKENOCJDKE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AHKENOCJDKE);
	}

	[DebuggerNonUserCode]
	public bool Equals(AHKENOCJDKE FAGMGGJEEDO)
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
	public AHKENOCJDKE Clone()
	{
		return new AHKENOCJDKE(this);
	}
}
