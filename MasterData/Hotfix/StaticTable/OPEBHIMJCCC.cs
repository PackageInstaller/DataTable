using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OPEBHIMJCCC : global::LINLNMOMNGG<GFEPCPDPDCC>, IMessage<OPEBHIMJCCC>, IMessage, IEquatable<OPEBHIMJCCC>, IDeepCloneable<OPEBHIMJCCC>
{
	private static readonly MessageParser<OPEBHIMJCCC> MMNJJHHIGGP = new MessageParser<OPEBHIMJCCC>(() => new OPEBHIMJCCC());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<GFEPCPDPDCC> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, GFEPCPDPDCC.IDHIIDONIOL);

	private readonly RepeatedField<GFEPCPDPDCC> LOMMLHFDEBO = new RepeatedField<GFEPCPDPDCC>();

	[DebuggerNonUserCode]
	public static MessageParser<OPEBHIMJCCC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneQuestStepReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<GFEPCPDPDCC> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<GFEPCPDPDCC> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public OPEBHIMJCCC()
	{
	}

	[DebuggerNonUserCode]
	public OPEBHIMJCCC Clone()
	{
		return new OPEBHIMJCCC(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OPEBHIMJCCC);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OPEBHIMJCCC FAGMGGJEEDO)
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
	public bool Equals(OPEBHIMJCCC FAGMGGJEEDO)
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
	public OPEBHIMJCCC(OPEBHIMJCCC FAGMGGJEEDO)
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
