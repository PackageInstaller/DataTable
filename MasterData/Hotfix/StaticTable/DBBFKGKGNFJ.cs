using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DBBFKGKGNFJ : global::LINLNMOMNGG<DJJOMELAAEK>, IMessage<DBBFKGKGNFJ>, IMessage, IEquatable<DBBFKGKGNFJ>, IDeepCloneable<DBBFKGKGNFJ>
{
	private static readonly MessageParser<DBBFKGKGNFJ> MMNJJHHIGGP = new MessageParser<DBBFKGKGNFJ>(() => new DBBFKGKGNFJ());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<DJJOMELAAEK> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, DJJOMELAAEK.IDHIIDONIOL);

	private readonly RepeatedField<DJJOMELAAEK> LOMMLHFDEBO = new RepeatedField<DJJOMELAAEK>();

	[DebuggerNonUserCode]
	public static MessageParser<DBBFKGKGNFJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MNgameDoodlejumpBossReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<DJJOMELAAEK> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<DJJOMELAAEK> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DBBFKGKGNFJ FAGMGGJEEDO)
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
	public DBBFKGKGNFJ()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(DBBFKGKGNFJ FAGMGGJEEDO)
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public DBBFKGKGNFJ(DBBFKGKGNFJ FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public DBBFKGKGNFJ Clone()
	{
		return new DBBFKGKGNFJ(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DBBFKGKGNFJ);
	}
}
