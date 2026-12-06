using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DCJCDAEHHHJ : global::LINLNMOMNGG<AMJGKNLEDFP>, IMessage<DCJCDAEHHHJ>, IMessage, IEquatable<DCJCDAEHHHJ>, IDeepCloneable<DCJCDAEHHHJ>
{
	private static readonly MessageParser<DCJCDAEHHHJ> MMNJJHHIGGP = new MessageParser<DCJCDAEHHHJ>(() => new DCJCDAEHHHJ());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<AMJGKNLEDFP> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, AMJGKNLEDFP.IDHIIDONIOL);

	private readonly RepeatedField<AMJGKNLEDFP> LOMMLHFDEBO = new RepeatedField<AMJGKNLEDFP>();

	[DebuggerNonUserCode]
	public static MessageParser<DCJCDAEHHHJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildwarRankReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<AMJGKNLEDFP> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<AMJGKNLEDFP> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DCJCDAEHHHJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(DCJCDAEHHHJ FAGMGGJEEDO)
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
	public DCJCDAEHHHJ()
	{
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
		return Equals(FAGMGGJEEDO as DCJCDAEHHHJ);
	}

	[DebuggerNonUserCode]
	public DCJCDAEHHHJ(DCJCDAEHHHJ FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public DCJCDAEHHHJ Clone()
	{
		return new DCJCDAEHHHJ(this);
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
	public override string ToString()
	{
		return string.Empty;
	}
}
