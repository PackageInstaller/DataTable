using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class EDHEJAGGNBB : global::LINLNMOMNGG<NOMFJDKAGIJ>, IMessage<EDHEJAGGNBB>, IMessage, IEquatable<EDHEJAGGNBB>, IDeepCloneable<EDHEJAGGNBB>
{
	private static readonly MessageParser<EDHEJAGGNBB> MMNJJHHIGGP = new MessageParser<EDHEJAGGNBB>(() => new EDHEJAGGNBB());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<NOMFJDKAGIJ> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, NOMFJDKAGIJ.IDHIIDONIOL);

	private readonly RepeatedField<NOMFJDKAGIJ> LOMMLHFDEBO = new RepeatedField<NOMFJDKAGIJ>();

	[DebuggerNonUserCode]
	public static MessageParser<EDHEJAGGNBB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BattleSummonCoverReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<NOMFJDKAGIJ> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public EDHEJAGGNBB(EDHEJAGGNBB FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	public override RepeatedField<NOMFJDKAGIJ> GHMPEKMPECH()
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EDHEJAGGNBB);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EDHEJAGGNBB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public EDHEJAGGNBB Clone()
	{
		return new EDHEJAGGNBB(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public bool Equals(EDHEJAGGNBB FAGMGGJEEDO)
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
	public EDHEJAGGNBB()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}
}
