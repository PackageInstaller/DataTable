using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MMMDDCHPBFH : global::LINLNMOMNGG<GMCDHKJAOLM>, IMessage<MMMDDCHPBFH>, IMessage, IEquatable<MMMDDCHPBFH>, IDeepCloneable<MMMDDCHPBFH>
{
	private static readonly MessageParser<MMMDDCHPBFH> MMNJJHHIGGP = new MessageParser<MMMDDCHPBFH>(() => new MMMDDCHPBFH());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<GMCDHKJAOLM> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, GMCDHKJAOLM.IDHIIDONIOL);

	private readonly RepeatedField<GMCDHKJAOLM> LOMMLHFDEBO = new RepeatedField<GMCDHKJAOLM>();

	[DebuggerNonUserCode]
	public static MessageParser<MMMDDCHPBFH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyDurabilityEventReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<GMCDHKJAOLM> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MMMDDCHPBFH);
	}

	[DebuggerNonUserCode]
	public MMMDDCHPBFH(MMMDDCHPBFH FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MMMDDCHPBFH FAGMGGJEEDO)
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
	public bool Equals(MMMDDCHPBFH FAGMGGJEEDO)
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
	public MMMDDCHPBFH()
	{
	}

	[DebuggerNonUserCode]
	public MMMDDCHPBFH Clone()
	{
		return new MMMDDCHPBFH(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	public override RepeatedField<GMCDHKJAOLM> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
