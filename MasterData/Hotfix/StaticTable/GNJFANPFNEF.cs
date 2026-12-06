using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GNJFANPFNEF : global::LINLNMOMNGG<KCIDPLIPGAM>, IMessage<GNJFANPFNEF>, IMessage, IEquatable<GNJFANPFNEF>, IDeepCloneable<GNJFANPFNEF>
{
	private static readonly MessageParser<GNJFANPFNEF> MMNJJHHIGGP = new MessageParser<GNJFANPFNEF>(() => new GNJFANPFNEF());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<KCIDPLIPGAM> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, KCIDPLIPGAM.IDHIIDONIOL);

	private readonly RepeatedField<KCIDPLIPGAM> LOMMLHFDEBO = new RepeatedField<KCIDPLIPGAM>();

	[DebuggerNonUserCode]
	public static MessageParser<GNJFANPFNEF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsAttributeUnitTypeReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<KCIDPLIPGAM> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public GNJFANPFNEF()
	{
	}

	public override RepeatedField<KCIDPLIPGAM> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public GNJFANPFNEF Clone()
	{
		return new GNJFANPFNEF(this);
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GNJFANPFNEF);
	}

	[DebuggerNonUserCode]
	public bool Equals(GNJFANPFNEF FAGMGGJEEDO)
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
	public void MergeFrom(GNJFANPFNEF FAGMGGJEEDO)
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public GNJFANPFNEF(GNJFANPFNEF FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}
}
