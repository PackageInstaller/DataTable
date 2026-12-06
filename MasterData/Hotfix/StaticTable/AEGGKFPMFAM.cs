using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class AEGGKFPMFAM : global::LINLNMOMNGG<KNCFLJNFOGE>, IMessage<AEGGKFPMFAM>, IMessage, IEquatable<AEGGKFPMFAM>, IDeepCloneable<AEGGKFPMFAM>
{
	private static readonly MessageParser<AEGGKFPMFAM> MMNJJHHIGGP = new MessageParser<AEGGKFPMFAM>(() => new AEGGKFPMFAM());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<KNCFLJNFOGE> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, KNCFLJNFOGE.IDHIIDONIOL);

	private readonly RepeatedField<KNCFLJNFOGE> LOMMLHFDEBO = new RepeatedField<KNCFLJNFOGE>();

	[DebuggerNonUserCode]
	public static MessageParser<AEGGKFPMFAM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyDarkovLootReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<KNCFLJNFOGE> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<KNCFLJNFOGE> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public bool Equals(AEGGKFPMFAM FAGMGGJEEDO)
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
	public AEGGKFPMFAM(AEGGKFPMFAM FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AEGGKFPMFAM);
	}

	[DebuggerNonUserCode]
	public AEGGKFPMFAM()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public AEGGKFPMFAM Clone()
	{
		return new AEGGKFPMFAM(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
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
	public void MergeFrom(AEGGKFPMFAM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}
}
