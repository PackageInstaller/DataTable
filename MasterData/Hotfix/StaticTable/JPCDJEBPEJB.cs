using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JPCDJEBPEJB : global::LINLNMOMNGG<BNOJCLFBGHP>, IMessage<JPCDJEBPEJB>, IMessage, IEquatable<JPCDJEBPEJB>, IDeepCloneable<JPCDJEBPEJB>
{
	private static readonly MessageParser<JPCDJEBPEJB> MMNJJHHIGGP = new MessageParser<JPCDJEBPEJB>(() => new JPCDJEBPEJB());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<BNOJCLFBGHP> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, BNOJCLFBGHP.IDHIIDONIOL);

	private readonly RepeatedField<BNOJCLFBGHP> LOMMLHFDEBO = new RepeatedField<BNOJCLFBGHP>();

	[DebuggerNonUserCode]
	public static MessageParser<JPCDJEBPEJB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BackTaskGroupReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<BNOJCLFBGHP> MDOEPDEILIN => LOMMLHFDEBO;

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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	public override RepeatedField<BNOJCLFBGHP> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JPCDJEBPEJB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public JPCDJEBPEJB(JPCDJEBPEJB FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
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
	public JPCDJEBPEJB()
	{
	}

	[DebuggerNonUserCode]
	public JPCDJEBPEJB Clone()
	{
		return new JPCDJEBPEJB(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(JPCDJEBPEJB FAGMGGJEEDO)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JPCDJEBPEJB);
	}
}
