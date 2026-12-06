using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LAKEAMAKOLD : global::LINLNMOMNGG<GPIAEFBODDC>, IMessage<LAKEAMAKOLD>, IMessage, IEquatable<LAKEAMAKOLD>, IDeepCloneable<LAKEAMAKOLD>
{
	private static readonly MessageParser<LAKEAMAKOLD> MMNJJHHIGGP = new MessageParser<LAKEAMAKOLD>(() => new LAKEAMAKOLD());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<GPIAEFBODDC> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, GPIAEFBODDC.IDHIIDONIOL);

	private readonly RepeatedField<GPIAEFBODDC> LOMMLHFDEBO = new RepeatedField<GPIAEFBODDC>();

	[DebuggerNonUserCode]
	public static MessageParser<LAKEAMAKOLD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BackTaskStepReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<GPIAEFBODDC> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public LAKEAMAKOLD()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LAKEAMAKOLD);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	public override RepeatedField<GPIAEFBODDC> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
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
	public LAKEAMAKOLD Clone()
	{
		return new LAKEAMAKOLD(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LAKEAMAKOLD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(LAKEAMAKOLD FAGMGGJEEDO)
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
	public LAKEAMAKOLD(LAKEAMAKOLD FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
