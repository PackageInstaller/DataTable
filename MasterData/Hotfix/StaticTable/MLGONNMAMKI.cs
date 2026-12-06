using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MLGONNMAMKI : global::LINLNMOMNGG<HGEPAKNKODO>, IMessage<MLGONNMAMKI>, IMessage, IEquatable<MLGONNMAMKI>, IDeepCloneable<MLGONNMAMKI>
{
	private static readonly MessageParser<MLGONNMAMKI> MMNJJHHIGGP = new MessageParser<MLGONNMAMKI>(() => new MLGONNMAMKI());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<HGEPAKNKODO> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, HGEPAKNKODO.IDHIIDONIOL);

	private readonly RepeatedField<HGEPAKNKODO> LOMMLHFDEBO = new RepeatedField<HGEPAKNKODO>();

	[DebuggerNonUserCode]
	public static MessageParser<MLGONNMAMKI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyMagnetReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<HGEPAKNKODO> MDOEPDEILIN => LOMMLHFDEBO;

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

	[DebuggerNonUserCode]
	public bool Equals(MLGONNMAMKI FAGMGGJEEDO)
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
	public MLGONNMAMKI()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MLGONNMAMKI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	public override RepeatedField<HGEPAKNKODO> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public MLGONNMAMKI Clone()
	{
		return new MLGONNMAMKI(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MLGONNMAMKI);
	}

	[DebuggerNonUserCode]
	public MLGONNMAMKI(MLGONNMAMKI FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}
}
