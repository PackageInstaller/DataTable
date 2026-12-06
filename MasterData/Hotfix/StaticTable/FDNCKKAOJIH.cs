using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FDNCKKAOJIH : global::LINLNMOMNGG<NPPEDAMPGMG>, IMessage<FDNCKKAOJIH>, IMessage, IEquatable<FDNCKKAOJIH>, IDeepCloneable<FDNCKKAOJIH>
{
	private static readonly MessageParser<FDNCKKAOJIH> MMNJJHHIGGP = new MessageParser<FDNCKKAOJIH>(() => new FDNCKKAOJIH());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<NPPEDAMPGMG> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, NPPEDAMPGMG.IDHIIDONIOL);

	private readonly RepeatedField<NPPEDAMPGMG> LOMMLHFDEBO = new RepeatedField<NPPEDAMPGMG>();

	[DebuggerNonUserCode]
	public static MessageParser<FDNCKKAOJIH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyMNgameDoodlejumpReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<NPPEDAMPGMG> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public FDNCKKAOJIH(FDNCKKAOJIH FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public FDNCKKAOJIH()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(FDNCKKAOJIH FAGMGGJEEDO)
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
	public void MergeFrom(FDNCKKAOJIH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public FDNCKKAOJIH Clone()
	{
		return new FDNCKKAOJIH(this);
	}

	public override RepeatedField<NPPEDAMPGMG> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FDNCKKAOJIH);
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
