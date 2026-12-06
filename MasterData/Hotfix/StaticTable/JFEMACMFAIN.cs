using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JFEMACMFAIN : global::LINLNMOMNGG<MLDHCDDLGCG>, IMessage<JFEMACMFAIN>, IMessage, IEquatable<JFEMACMFAIN>, IDeepCloneable<JFEMACMFAIN>
{
	private static readonly MessageParser<JFEMACMFAIN> MMNJJHHIGGP = new MessageParser<JFEMACMFAIN>(() => new JFEMACMFAIN());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<MLDHCDDLGCG> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, MLDHCDDLGCG.IDHIIDONIOL);

	private readonly RepeatedField<MLDHCDDLGCG> LOMMLHFDEBO = new RepeatedField<MLDHCDDLGCG>();

	[DebuggerNonUserCode]
	public static MessageParser<JFEMACMFAIN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => KittyCafeAvatarTypeReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<MLDHCDDLGCG> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public JFEMACMFAIN()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JFEMACMFAIN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public JFEMACMFAIN(JFEMACMFAIN FAGMGGJEEDO)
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

	public override RepeatedField<MLDHCDDLGCG> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public JFEMACMFAIN Clone()
	{
		return new JFEMACMFAIN(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JFEMACMFAIN);
	}

	[DebuggerNonUserCode]
	public bool Equals(JFEMACMFAIN FAGMGGJEEDO)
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
}
