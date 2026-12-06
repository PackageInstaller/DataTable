using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class EKBIEJEAKDC : global::LINLNMOMNGG<ICDFCOGBEKM>, IMessage<EKBIEJEAKDC>, IMessage, IEquatable<EKBIEJEAKDC>, IDeepCloneable<EKBIEJEAKDC>
{
	private static readonly MessageParser<EKBIEJEAKDC> MMNJJHHIGGP = new MessageParser<EKBIEJEAKDC>(() => new EKBIEJEAKDC());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<ICDFCOGBEKM> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, ICDFCOGBEKM.IDHIIDONIOL);

	private readonly RepeatedField<ICDFCOGBEKM> LOMMLHFDEBO = new RepeatedField<ICDFCOGBEKM>();

	[DebuggerNonUserCode]
	public static MessageParser<EKBIEJEAKDC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StspStageReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<ICDFCOGBEKM> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public bool Equals(EKBIEJEAKDC FAGMGGJEEDO)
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

	public override RepeatedField<ICDFCOGBEKM> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EKBIEJEAKDC);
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
	public EKBIEJEAKDC()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EKBIEJEAKDC FAGMGGJEEDO)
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

	[DebuggerNonUserCode]
	public EKBIEJEAKDC Clone()
	{
		return new EKBIEJEAKDC(this);
	}

	[DebuggerNonUserCode]
	public EKBIEJEAKDC(EKBIEJEAKDC FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}
}
