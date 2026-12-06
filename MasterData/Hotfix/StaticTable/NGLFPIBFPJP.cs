using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NGLFPIBFPJP : global::LINLNMOMNGG<LEKMLFBACAC>, IMessage<NGLFPIBFPJP>, IMessage, IEquatable<NGLFPIBFPJP>, IDeepCloneable<NGLFPIBFPJP>
{
	private static readonly MessageParser<NGLFPIBFPJP> MMNJJHHIGGP = new MessageParser<NGLFPIBFPJP>(() => new NGLFPIBFPJP());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<LEKMLFBACAC> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, LEKMLFBACAC.IDHIIDONIOL);

	private readonly RepeatedField<LEKMLFBACAC> LOMMLHFDEBO = new RepeatedField<LEKMLFBACAC>();

	[DebuggerNonUserCode]
	public static MessageParser<NGLFPIBFPJP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MotorcycleSkillReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<LEKMLFBACAC> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public NGLFPIBFPJP(NGLFPIBFPJP FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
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
	public bool Equals(NGLFPIBFPJP FAGMGGJEEDO)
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
		return Equals(FAGMGGJEEDO as NGLFPIBFPJP);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NGLFPIBFPJP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	public override RepeatedField<LEKMLFBACAC> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public NGLFPIBFPJP()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public NGLFPIBFPJP Clone()
	{
		return new NGLFPIBFPJP(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}
}
