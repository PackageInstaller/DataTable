using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KLHOGFNFPIO : global::LINLNMOMNGG<JICGIGMKPMM>, IMessage<KLHOGFNFPIO>, IMessage, IEquatable<KLHOGFNFPIO>, IDeepCloneable<KLHOGFNFPIO>
{
	private static readonly MessageParser<KLHOGFNFPIO> MMNJJHHIGGP = new MessageParser<KLHOGFNFPIO>(() => new KLHOGFNFPIO());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<JICGIGMKPMM> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, JICGIGMKPMM.IDHIIDONIOL);

	private readonly RepeatedField<JICGIGMKPMM> LOMMLHFDEBO = new RepeatedField<JICGIGMKPMM>();

	[DebuggerNonUserCode]
	public static MessageParser<KLHOGFNFPIO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ButtgameConfigReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<JICGIGMKPMM> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public KLHOGFNFPIO()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KLHOGFNFPIO);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KLHOGFNFPIO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(KLHOGFNFPIO FAGMGGJEEDO)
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
	public KLHOGFNFPIO(KLHOGFNFPIO FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public KLHOGFNFPIO Clone()
	{
		return new KLHOGFNFPIO(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	public override RepeatedField<JICGIGMKPMM> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}
}
