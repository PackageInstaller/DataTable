using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CPCINICKEDO : global::LINLNMOMNGG<EELCEOMCCKL>, IMessage<CPCINICKEDO>, IMessage, IEquatable<CPCINICKEDO>, IDeepCloneable<CPCINICKEDO>
{
	private static readonly MessageParser<CPCINICKEDO> MMNJJHHIGGP = new MessageParser<CPCINICKEDO>(() => new CPCINICKEDO());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<EELCEOMCCKL> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, EELCEOMCCKL.IDHIIDONIOL);

	private readonly RepeatedField<EELCEOMCCKL> LOMMLHFDEBO = new RepeatedField<EELCEOMCCKL>();

	[DebuggerNonUserCode]
	public static MessageParser<CPCINICKEDO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ControlRoomConfigReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<EELCEOMCCKL> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public CPCINICKEDO Clone()
	{
		return new CPCINICKEDO(this);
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

	[DebuggerNonUserCode]
	public CPCINICKEDO(CPCINICKEDO FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CPCINICKEDO);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CPCINICKEDO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	public override RepeatedField<EELCEOMCCKL> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public bool Equals(CPCINICKEDO FAGMGGJEEDO)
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
	public CPCINICKEDO()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}
}
