using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class EIFCEPDMNBE : global::LINLNMOMNGG<LJOJLOHLMOB>, IMessage<EIFCEPDMNBE>, IMessage, IEquatable<EIFCEPDMNBE>, IDeepCloneable<EIFCEPDMNBE>
{
	private static readonly MessageParser<EIFCEPDMNBE> MMNJJHHIGGP = new MessageParser<EIFCEPDMNBE>(() => new EIFCEPDMNBE());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<LJOJLOHLMOB> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, LJOJLOHLMOB.IDHIIDONIOL);

	private readonly RepeatedField<LJOJLOHLMOB> LOMMLHFDEBO = new RepeatedField<LJOJLOHLMOB>();

	[DebuggerNonUserCode]
	public static MessageParser<EIFCEPDMNBE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ErrorcodeHintNewReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<LJOJLOHLMOB> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override RepeatedField<LJOJLOHLMOB> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(EIFCEPDMNBE FAGMGGJEEDO)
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
	public EIFCEPDMNBE(EIFCEPDMNBE FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public EIFCEPDMNBE()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EIFCEPDMNBE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EIFCEPDMNBE);
	}

	[DebuggerNonUserCode]
	public EIFCEPDMNBE Clone()
	{
		return new EIFCEPDMNBE(this);
	}
}
