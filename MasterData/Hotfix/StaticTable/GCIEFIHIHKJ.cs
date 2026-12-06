using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GCIEFIHIHKJ : global::LINLNMOMNGG<LMGGHNEBIOA>, IMessage<GCIEFIHIHKJ>, IMessage, IEquatable<GCIEFIHIHKJ>, IDeepCloneable<GCIEFIHIHKJ>
{
	private static readonly MessageParser<GCIEFIHIHKJ> MMNJJHHIGGP = new MessageParser<GCIEFIHIHKJ>(() => new GCIEFIHIHKJ());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<LMGGHNEBIOA> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, LMGGHNEBIOA.IDHIIDONIOL);

	private readonly RepeatedField<LMGGHNEBIOA> LOMMLHFDEBO = new RepeatedField<LMGGHNEBIOA>();

	[DebuggerNonUserCode]
	public static MessageParser<GCIEFIHIHKJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MultiWaveRewardReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<LMGGHNEBIOA> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<LMGGHNEBIOA> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GCIEFIHIHKJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GCIEFIHIHKJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public GCIEFIHIHKJ Clone()
	{
		return new GCIEFIHIHKJ(this);
	}

	[DebuggerNonUserCode]
	public GCIEFIHIHKJ(GCIEFIHIHKJ FAGMGGJEEDO)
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(GCIEFIHIHKJ FAGMGGJEEDO)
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
	public GCIEFIHIHKJ()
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}
}
