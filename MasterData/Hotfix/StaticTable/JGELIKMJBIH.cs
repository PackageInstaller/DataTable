using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JGELIKMJBIH : global::LINLNMOMNGG<LPLCDHKCGEJ>, IMessage<JGELIKMJBIH>, IMessage, IEquatable<JGELIKMJBIH>, IDeepCloneable<JGELIKMJBIH>
{
	private static readonly MessageParser<JGELIKMJBIH> MMNJJHHIGGP = new MessageParser<JGELIKMJBIH>(() => new JGELIKMJBIH());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<LPLCDHKCGEJ> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, LPLCDHKCGEJ.IDHIIDONIOL);

	private readonly RepeatedField<LPLCDHKCGEJ> LOMMLHFDEBO = new RepeatedField<LPLCDHKCGEJ>();

	[DebuggerNonUserCode]
	public static MessageParser<JGELIKMJBIH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SandboxBuffReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<LPLCDHKCGEJ> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JGELIKMJBIH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	public override RepeatedField<LPLCDHKCGEJ> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JGELIKMJBIH);
	}

	[DebuggerNonUserCode]
	public JGELIKMJBIH(JGELIKMJBIH FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public JGELIKMJBIH Clone()
	{
		return new JGELIKMJBIH(this);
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
	public bool Equals(JGELIKMJBIH FAGMGGJEEDO)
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
	public JGELIKMJBIH()
	{
	}
}
