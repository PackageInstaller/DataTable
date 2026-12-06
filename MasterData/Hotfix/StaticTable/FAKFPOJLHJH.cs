using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FAKFPOJLHJH : global::LINLNMOMNGG<KDEOKLPCBCN>, IMessage<FAKFPOJLHJH>, IMessage, IEquatable<FAKFPOJLHJH>, IDeepCloneable<FAKFPOJLHJH>
{
	private static readonly MessageParser<FAKFPOJLHJH> MMNJJHHIGGP = new MessageParser<FAKFPOJLHJH>(() => new FAKFPOJLHJH());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<KDEOKLPCBCN> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, KDEOKLPCBCN.IDHIIDONIOL);

	private readonly RepeatedField<KDEOKLPCBCN> LOMMLHFDEBO = new RepeatedField<KDEOKLPCBCN>();

	[DebuggerNonUserCode]
	public static MessageParser<FAKFPOJLHJH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GeopoliticalConditionReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<KDEOKLPCBCN> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public FAKFPOJLHJH(FAKFPOJLHJH FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	public override RepeatedField<KDEOKLPCBCN> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public bool Equals(FAKFPOJLHJH FAGMGGJEEDO)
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
	public void MergeFrom(FAKFPOJLHJH FAGMGGJEEDO)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public FAKFPOJLHJH Clone()
	{
		return new FAKFPOJLHJH(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FAKFPOJLHJH);
	}

	[DebuggerNonUserCode]
	public FAKFPOJLHJH()
	{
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
}
