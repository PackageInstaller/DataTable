using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OPKILFHPAFC : global::LINLNMOMNGG<BBGIGIOKOGF>, IMessage<OPKILFHPAFC>, IMessage, IEquatable<OPKILFHPAFC>, IDeepCloneable<OPKILFHPAFC>
{
	private static readonly MessageParser<OPKILFHPAFC> MMNJJHHIGGP = new MessageParser<OPKILFHPAFC>(() => new OPKILFHPAFC());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<BBGIGIOKOGF> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, BBGIGIOKOGF.IDHIIDONIOL);

	private readonly RepeatedField<BBGIGIOKOGF> LOMMLHFDEBO = new RepeatedField<BBGIGIOKOGF>();

	[DebuggerNonUserCode]
	public static MessageParser<OPKILFHPAFC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EventRoleTrialReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<BBGIGIOKOGF> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public OPKILFHPAFC Clone()
	{
		return new OPKILFHPAFC(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OPKILFHPAFC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public OPKILFHPAFC(OPKILFHPAFC FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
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

	public override RepeatedField<BBGIGIOKOGF> GHMPEKMPECH()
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
	public OPKILFHPAFC()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(OPKILFHPAFC FAGMGGJEEDO)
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
		return Equals(FAGMGGJEEDO as OPKILFHPAFC);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}
}
