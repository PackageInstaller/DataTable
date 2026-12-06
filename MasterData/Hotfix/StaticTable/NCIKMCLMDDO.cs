using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NCIKMCLMDDO : global::LINLNMOMNGG<AKMLCAIGNKN>, IMessage<NCIKMCLMDDO>, IMessage, IEquatable<NCIKMCLMDDO>, IDeepCloneable<NCIKMCLMDDO>
{
	private static readonly MessageParser<NCIKMCLMDDO> MMNJJHHIGGP = new MessageParser<NCIKMCLMDDO>(() => new NCIKMCLMDDO());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<AKMLCAIGNKN> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, AKMLCAIGNKN.IDHIIDONIOL);

	private readonly RepeatedField<AKMLCAIGNKN> LOMMLHFDEBO = new RepeatedField<AKMLCAIGNKN>();

	[DebuggerNonUserCode]
	public static MessageParser<NCIKMCLMDDO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SpecialHintReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<AKMLCAIGNKN> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public NCIKMCLMDDO(NCIKMCLMDDO FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NCIKMCLMDDO);
	}

	[DebuggerNonUserCode]
	public bool Equals(NCIKMCLMDDO FAGMGGJEEDO)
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
	public NCIKMCLMDDO Clone()
	{
		return new NCIKMCLMDDO(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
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
	public NCIKMCLMDDO()
	{
	}

	public override RepeatedField<AKMLCAIGNKN> GHMPEKMPECH()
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NCIKMCLMDDO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}
}
