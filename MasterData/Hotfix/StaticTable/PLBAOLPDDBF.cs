using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PLBAOLPDDBF : global::LINLNMOMNGG<BPICCFGLBGJ>, IMessage<PLBAOLPDDBF>, IMessage, IEquatable<PLBAOLPDDBF>, IDeepCloneable<PLBAOLPDDBF>
{
	private static readonly MessageParser<PLBAOLPDDBF> MMNJJHHIGGP = new MessageParser<PLBAOLPDDBF>(() => new PLBAOLPDDBF());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<BPICCFGLBGJ> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, BPICCFGLBGJ.IDHIIDONIOL);

	private readonly RepeatedField<BPICCFGLBGJ> LOMMLHFDEBO = new RepeatedField<BPICCFGLBGJ>();

	[DebuggerNonUserCode]
	public static MessageParser<PLBAOLPDDBF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => TreasureRewardReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<BPICCFGLBGJ> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public PLBAOLPDDBF(PLBAOLPDDBF FAGMGGJEEDO)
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

	[DebuggerNonUserCode]
	public bool Equals(PLBAOLPDDBF FAGMGGJEEDO)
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
		return Equals(FAGMGGJEEDO as PLBAOLPDDBF);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public PLBAOLPDDBF()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PLBAOLPDDBF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public PLBAOLPDDBF Clone()
	{
		return new PLBAOLPDDBF(this);
	}

	public override RepeatedField<BPICCFGLBGJ> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
