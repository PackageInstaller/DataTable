using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DGCJMLGAFEI : global::LINLNMOMNGG<DGNBLJCCFNF>, IMessage<DGCJMLGAFEI>, IMessage, IEquatable<DGCJMLGAFEI>, IDeepCloneable<DGCJMLGAFEI>
{
	private static readonly MessageParser<DGCJMLGAFEI> MMNJJHHIGGP = new MessageParser<DGCJMLGAFEI>(() => new DGCJMLGAFEI());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<DGNBLJCCFNF> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, DGNBLJCCFNF.IDHIIDONIOL);

	private readonly RepeatedField<DGNBLJCCFNF> LOMMLHFDEBO = new RepeatedField<DGNBLJCCFNF>();

	[DebuggerNonUserCode]
	public static MessageParser<DGCJMLGAFEI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BackActivityNavigationReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<DGNBLJCCFNF> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DGCJMLGAFEI);
	}

	[DebuggerNonUserCode]
	public DGCJMLGAFEI Clone()
	{
		return new DGCJMLGAFEI(this);
	}

	[DebuggerNonUserCode]
	public DGCJMLGAFEI()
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DGCJMLGAFEI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public bool Equals(DGCJMLGAFEI FAGMGGJEEDO)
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

	public override RepeatedField<DGNBLJCCFNF> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public DGCJMLGAFEI(DGCJMLGAFEI FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}
}
