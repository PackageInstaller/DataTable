using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IBOBMBIPKBH : global::LINLNMOMNGG<DFPDMCLOOPC>, IMessage<IBOBMBIPKBH>, IMessage, IEquatable<IBOBMBIPKBH>, IDeepCloneable<IBOBMBIPKBH>
{
	private static readonly MessageParser<IBOBMBIPKBH> MMNJJHHIGGP = new MessageParser<IBOBMBIPKBH>(() => new IBOBMBIPKBH());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<DFPDMCLOOPC> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, DFPDMCLOOPC.IDHIIDONIOL);

	private readonly RepeatedField<DFPDMCLOOPC> LOMMLHFDEBO = new RepeatedField<DFPDMCLOOPC>();

	[DebuggerNonUserCode]
	public static MessageParser<IBOBMBIPKBH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildIndividualrewardCReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<DFPDMCLOOPC> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void MergeFrom(IBOBMBIPKBH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(IBOBMBIPKBH FAGMGGJEEDO)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public IBOBMBIPKBH(IBOBMBIPKBH FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IBOBMBIPKBH);
	}

	[DebuggerNonUserCode]
	public IBOBMBIPKBH()
	{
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
	public IBOBMBIPKBH Clone()
	{
		return new IBOBMBIPKBH(this);
	}

	public override RepeatedField<DFPDMCLOOPC> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
