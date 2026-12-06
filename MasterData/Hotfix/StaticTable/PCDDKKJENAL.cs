using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PCDDKKJENAL : global::LINLNMOMNGG<AOGGHLDHKLF>, IMessage<PCDDKKJENAL>, IMessage, IEquatable<PCDDKKJENAL>, IDeepCloneable<PCDDKKJENAL>
{
	private static readonly MessageParser<PCDDKKJENAL> MMNJJHHIGGP = new MessageParser<PCDDKKJENAL>(() => new PCDDKKJENAL());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<AOGGHLDHKLF> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, AOGGHLDHKLF.IDHIIDONIOL);

	private readonly RepeatedField<AOGGHLDHKLF> LOMMLHFDEBO = new RepeatedField<AOGGHLDHKLF>();

	[DebuggerNonUserCode]
	public static MessageParser<PCDDKKJENAL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SkillFrameConfigReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<AOGGHLDHKLF> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PCDDKKJENAL);
	}

	[DebuggerNonUserCode]
	public PCDDKKJENAL()
	{
	}

	public override RepeatedField<AOGGHLDHKLF> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PCDDKKJENAL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(PCDDKKJENAL FAGMGGJEEDO)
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

	[DebuggerNonUserCode]
	public PCDDKKJENAL(PCDDKKJENAL FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public PCDDKKJENAL Clone()
	{
		return new PCDDKKJENAL(this);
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
