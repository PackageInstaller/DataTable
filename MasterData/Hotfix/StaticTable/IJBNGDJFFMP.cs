using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IJBNGDJFFMP : global::LINLNMOMNGG<HNJNMENHBOP>, IMessage<IJBNGDJFFMP>, IMessage, IEquatable<IJBNGDJFFMP>, IDeepCloneable<IJBNGDJFFMP>
{
	private static readonly MessageParser<IJBNGDJFFMP> MMNJJHHIGGP = new MessageParser<IJBNGDJFFMP>(() => new IJBNGDJFFMP());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<HNJNMENHBOP> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, HNJNMENHBOP.IDHIIDONIOL);

	private readonly RepeatedField<HNJNMENHBOP> LOMMLHFDEBO = new RepeatedField<HNJNMENHBOP>();

	[DebuggerNonUserCode]
	public static MessageParser<IJBNGDJFFMP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => NpcReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<HNJNMENHBOP> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public IJBNGDJFFMP()
	{
	}

	[DebuggerNonUserCode]
	public IJBNGDJFFMP(IJBNGDJFFMP FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public IJBNGDJFFMP Clone()
	{
		return new IJBNGDJFFMP(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(IJBNGDJFFMP FAGMGGJEEDO)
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
		return Equals(FAGMGGJEEDO as IJBNGDJFFMP);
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

	public override RepeatedField<HNJNMENHBOP> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IJBNGDJFFMP FAGMGGJEEDO)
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
	public override string ToString()
	{
		return string.Empty;
	}
}
