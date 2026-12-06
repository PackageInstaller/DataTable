using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MPOEHNIOAEF : global::LINLNMOMNGG<LCLKOPLIJMF>, IMessage<MPOEHNIOAEF>, IMessage, IEquatable<MPOEHNIOAEF>, IDeepCloneable<MPOEHNIOAEF>
{
	private static readonly MessageParser<MPOEHNIOAEF> MMNJJHHIGGP = new MessageParser<MPOEHNIOAEF>(() => new MPOEHNIOAEF());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<LCLKOPLIJMF> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, LCLKOPLIJMF.IDHIIDONIOL);

	private readonly RepeatedField<LCLKOPLIJMF> LOMMLHFDEBO = new RepeatedField<LCLKOPLIJMF>();

	[DebuggerNonUserCode]
	public static MessageParser<MPOEHNIOAEF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SummaryBaseReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<LCLKOPLIJMF> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MPOEHNIOAEF);
	}

	[DebuggerNonUserCode]
	public bool Equals(MPOEHNIOAEF FAGMGGJEEDO)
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
	public MPOEHNIOAEF(MPOEHNIOAEF FAGMGGJEEDO)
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
	public MPOEHNIOAEF Clone()
	{
		return new MPOEHNIOAEF(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public MPOEHNIOAEF()
	{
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
	public void MergeFrom(MPOEHNIOAEF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	public override RepeatedField<LCLKOPLIJMF> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
