using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MOGBIJFOOAD : global::LINLNMOMNGG<LIGJMEELLJJ>, IMessage<MOGBIJFOOAD>, IMessage, IEquatable<MOGBIJFOOAD>, IDeepCloneable<MOGBIJFOOAD>
{
	private static readonly MessageParser<MOGBIJFOOAD> MMNJJHHIGGP = new MessageParser<MOGBIJFOOAD>(() => new MOGBIJFOOAD());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<LIGJMEELLJJ> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, LIGJMEELLJJ.IDHIIDONIOL);

	private readonly RepeatedField<LIGJMEELLJJ> LOMMLHFDEBO = new RepeatedField<LIGJMEELLJJ>();

	[DebuggerNonUserCode]
	public static MessageParser<MOGBIJFOOAD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ControlFightTaskReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<LIGJMEELLJJ> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MOGBIJFOOAD);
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
	public MOGBIJFOOAD Clone()
	{
		return new MOGBIJFOOAD(this);
	}

	public override RepeatedField<LIGJMEELLJJ> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public MOGBIJFOOAD(MOGBIJFOOAD FAGMGGJEEDO)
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
	public void MergeFrom(MOGBIJFOOAD FAGMGGJEEDO)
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
	public MOGBIJFOOAD()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(MOGBIJFOOAD FAGMGGJEEDO)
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
}
