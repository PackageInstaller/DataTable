using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HOBBKDMHLIO : global::LINLNMOMNGG<ELGFMOGGICO>, IMessage<HOBBKDMHLIO>, IMessage, IEquatable<HOBBKDMHLIO>, IDeepCloneable<HOBBKDMHLIO>
{
	private static readonly MessageParser<HOBBKDMHLIO> MMNJJHHIGGP = new MessageParser<HOBBKDMHLIO>(() => new HOBBKDMHLIO());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<ELGFMOGGICO> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, ELGFMOGGICO.IDHIIDONIOL);

	private readonly RepeatedField<ELGFMOGGICO> LOMMLHFDEBO = new RepeatedField<ELGFMOGGICO>();

	[DebuggerNonUserCode]
	public static MessageParser<HOBBKDMHLIO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyActionReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<ELGFMOGGICO> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public HOBBKDMHLIO(HOBBKDMHLIO FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HOBBKDMHLIO);
	}

	[DebuggerNonUserCode]
	public bool Equals(HOBBKDMHLIO FAGMGGJEEDO)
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
	public void MergeFrom(HOBBKDMHLIO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public HOBBKDMHLIO Clone()
	{
		return new HOBBKDMHLIO(this);
	}

	[DebuggerNonUserCode]
	public HOBBKDMHLIO()
	{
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

	public override RepeatedField<ELGFMOGGICO> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
}
