using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LMBINECPOCM : global::LINLNMOMNGG<CAEPGJEPBDH>, IMessage<LMBINECPOCM>, IMessage, IEquatable<LMBINECPOCM>, IDeepCloneable<LMBINECPOCM>
{
	private static readonly MessageParser<LMBINECPOCM> MMNJJHHIGGP = new MessageParser<LMBINECPOCM>(() => new LMBINECPOCM());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<CAEPGJEPBDH> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, CAEPGJEPBDH.IDHIIDONIOL);

	private readonly RepeatedField<CAEPGJEPBDH> LOMMLHFDEBO = new RepeatedField<CAEPGJEPBDH>();

	[DebuggerNonUserCode]
	public static MessageParser<LMBINECPOCM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsEnemyPatrolPathReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<CAEPGJEPBDH> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public LMBINECPOCM(LMBINECPOCM FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	public override RepeatedField<CAEPGJEPBDH> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public bool Equals(LMBINECPOCM FAGMGGJEEDO)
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
	public LMBINECPOCM()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LMBINECPOCM FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LMBINECPOCM);
	}

	[DebuggerNonUserCode]
	public LMBINECPOCM Clone()
	{
		return new LMBINECPOCM(this);
	}
}
