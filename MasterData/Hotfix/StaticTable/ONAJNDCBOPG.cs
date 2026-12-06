using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ONAJNDCBOPG : global::LINLNMOMNGG<HACMDALHJLM>, IMessage<ONAJNDCBOPG>, IMessage, IEquatable<ONAJNDCBOPG>, IDeepCloneable<ONAJNDCBOPG>
{
	private static readonly MessageParser<ONAJNDCBOPG> MMNJJHHIGGP = new MessageParser<ONAJNDCBOPG>(() => new ONAJNDCBOPG());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<HACMDALHJLM> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, HACMDALHJLM.IDHIIDONIOL);

	private readonly RepeatedField<HACMDALHJLM> LOMMLHFDEBO = new RepeatedField<HACMDALHJLM>();

	[DebuggerNonUserCode]
	public static MessageParser<ONAJNDCBOPG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DzIobjCostReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<HACMDALHJLM> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void MergeFrom(ONAJNDCBOPG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	public override RepeatedField<HACMDALHJLM> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ONAJNDCBOPG);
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

	[DebuggerNonUserCode]
	public bool Equals(ONAJNDCBOPG FAGMGGJEEDO)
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public ONAJNDCBOPG Clone()
	{
		return new ONAJNDCBOPG(this);
	}

	[DebuggerNonUserCode]
	public ONAJNDCBOPG()
	{
	}

	[DebuggerNonUserCode]
	public ONAJNDCBOPG(ONAJNDCBOPG FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}
}
