using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MAKJGAGGHBG : global::LINLNMOMNGG<AIDKCKHFICG>, IMessage<MAKJGAGGHBG>, IMessage, IEquatable<MAKJGAGGHBG>, IDeepCloneable<MAKJGAGGHBG>
{
	private static readonly MessageParser<MAKJGAGGHBG> MMNJJHHIGGP = new MessageParser<MAKJGAGGHBG>(() => new MAKJGAGGHBG());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<AIDKCKHFICG> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, AIDKCKHFICG.IDHIIDONIOL);

	private readonly RepeatedField<AIDKCKHFICG> LOMMLHFDEBO = new RepeatedField<AIDKCKHFICG>();

	[DebuggerNonUserCode]
	public static MessageParser<MAKJGAGGHBG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => TpsshootEnemyWaveReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<AIDKCKHFICG> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MAKJGAGGHBG);
	}

	[DebuggerNonUserCode]
	public MAKJGAGGHBG Clone()
	{
		return new MAKJGAGGHBG(this);
	}

	[DebuggerNonUserCode]
	public MAKJGAGGHBG()
	{
	}

	public override RepeatedField<AIDKCKHFICG> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public bool Equals(MAKJGAGGHBG FAGMGGJEEDO)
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
	public MAKJGAGGHBG(MAKJGAGGHBG FAGMGGJEEDO)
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
	public void MergeFrom(MAKJGAGGHBG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}
}
