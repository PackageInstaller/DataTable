using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class EDEOGCHFHMH : global::LINLNMOMNGG<MMFEBKIBILJ>, IMessage<EDEOGCHFHMH>, IMessage, IEquatable<EDEOGCHFHMH>, IDeepCloneable<EDEOGCHFHMH>
{
	private static readonly MessageParser<EDEOGCHFHMH> MMNJJHHIGGP = new MessageParser<EDEOGCHFHMH>(() => new EDEOGCHFHMH());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<MMFEBKIBILJ> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, MMFEBKIBILJ.IDHIIDONIOL);

	private readonly RepeatedField<MMFEBKIBILJ> LOMMLHFDEBO = new RepeatedField<MMFEBKIBILJ>();

	[DebuggerNonUserCode]
	public static MessageParser<EDEOGCHFHMH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ShortcutKeyTypeReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<MMFEBKIBILJ> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public EDEOGCHFHMH(EDEOGCHFHMH FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	public override RepeatedField<MMFEBKIBILJ> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public EDEOGCHFHMH()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EDEOGCHFHMH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(EDEOGCHFHMH FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EDEOGCHFHMH);
	}

	[DebuggerNonUserCode]
	public EDEOGCHFHMH Clone()
	{
		return new EDEOGCHFHMH(this);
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
}
