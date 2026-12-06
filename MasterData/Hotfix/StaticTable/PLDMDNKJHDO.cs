using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PLDMDNKJHDO : global::LINLNMOMNGG<JNECDGNCOGG>, IMessage<PLDMDNKJHDO>, IMessage, IEquatable<PLDMDNKJHDO>, IDeepCloneable<PLDMDNKJHDO>
{
	private static readonly MessageParser<PLDMDNKJHDO> MMNJJHHIGGP = new MessageParser<PLDMDNKJHDO>(() => new PLDMDNKJHDO());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<JNECDGNCOGG> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, JNECDGNCOGG.IDHIIDONIOL);

	private readonly RepeatedField<JNECDGNCOGG> LOMMLHFDEBO = new RepeatedField<JNECDGNCOGG>();

	[DebuggerNonUserCode]
	public static MessageParser<PLDMDNKJHDO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RichmanDebuffReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<JNECDGNCOGG> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public PLDMDNKJHDO()
	{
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
	public void MergeFrom(PLDMDNKJHDO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public PLDMDNKJHDO Clone()
	{
		return new PLDMDNKJHDO(this);
	}

	[DebuggerNonUserCode]
	public PLDMDNKJHDO(PLDMDNKJHDO FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	public override RepeatedField<JNECDGNCOGG> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PLDMDNKJHDO);
	}

	[DebuggerNonUserCode]
	public bool Equals(PLDMDNKJHDO FAGMGGJEEDO)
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}
}
