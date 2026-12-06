using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FFBKPOGDKPC : global::LINLNMOMNGG<JLNCHBDIEOJ>, IMessage<FFBKPOGDKPC>, IMessage, IEquatable<FFBKPOGDKPC>, IDeepCloneable<FFBKPOGDKPC>
{
	private static readonly MessageParser<FFBKPOGDKPC> MMNJJHHIGGP = new MessageParser<FFBKPOGDKPC>(() => new FFBKPOGDKPC());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<JLNCHBDIEOJ> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, JLNCHBDIEOJ.IDHIIDONIOL);

	private readonly RepeatedField<JLNCHBDIEOJ> LOMMLHFDEBO = new RepeatedField<JLNCHBDIEOJ>();

	[DebuggerNonUserCode]
	public static MessageParser<FFBKPOGDKPC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Kittycafe2AvatarTypeReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<JLNCHBDIEOJ> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public FFBKPOGDKPC Clone()
	{
		return new FFBKPOGDKPC(this);
	}

	public override RepeatedField<JLNCHBDIEOJ> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
	public FFBKPOGDKPC()
	{
	}

	[DebuggerNonUserCode]
	public FFBKPOGDKPC(FFBKPOGDKPC FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(FFBKPOGDKPC FAGMGGJEEDO)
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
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

	[DebuggerNonUserCode]
	public void MergeFrom(FFBKPOGDKPC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FFBKPOGDKPC);
	}
}
