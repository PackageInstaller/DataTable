using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FFMGGJKBLGE : global::LINLNMOMNGG<EIJBMFNOAEM>, IMessage<FFMGGJKBLGE>, IMessage, IEquatable<FFMGGJKBLGE>, IDeepCloneable<FFMGGJKBLGE>
{
	private static readonly MessageParser<FFMGGJKBLGE> MMNJJHHIGGP = new MessageParser<FFMGGJKBLGE>(() => new FFMGGJKBLGE());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<EIJBMFNOAEM> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, EIJBMFNOAEM.IDHIIDONIOL);

	private readonly RepeatedField<EIJBMFNOAEM> LOMMLHFDEBO = new RepeatedField<EIJBMFNOAEM>();

	[DebuggerNonUserCode]
	public static MessageParser<FFMGGJKBLGE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => WeaponBulletTypeReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<EIJBMFNOAEM> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<EIJBMFNOAEM> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public FFMGGJKBLGE Clone()
	{
		return new FFMGGJKBLGE(this);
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
	public void MergeFrom(FFMGGJKBLGE FAGMGGJEEDO)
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FFMGGJKBLGE);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public FFMGGJKBLGE(FFMGGJKBLGE FAGMGGJEEDO)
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
	public FFMGGJKBLGE()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(FFMGGJKBLGE FAGMGGJEEDO)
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
}
