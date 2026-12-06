using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KPOKMMFAGBK : global::LINLNMOMNGG<JBENCNCGOHK>, IMessage<KPOKMMFAGBK>, IMessage, IEquatable<KPOKMMFAGBK>, IDeepCloneable<KPOKMMFAGBK>
{
	private static readonly MessageParser<KPOKMMFAGBK> MMNJJHHIGGP = new MessageParser<KPOKMMFAGBK>(() => new KPOKMMFAGBK());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<JBENCNCGOHK> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, JBENCNCGOHK.IDHIIDONIOL);

	private readonly RepeatedField<JBENCNCGOHK> LOMMLHFDEBO = new RepeatedField<JBENCNCGOHK>();

	[DebuggerNonUserCode]
	public static MessageParser<KPOKMMFAGBK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BattleBuffPerformShaderReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<JBENCNCGOHK> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<JBENCNCGOHK> GHMPEKMPECH()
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KPOKMMFAGBK);
	}

	[DebuggerNonUserCode]
	public KPOKMMFAGBK Clone()
	{
		return new KPOKMMFAGBK(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KPOKMMFAGBK FAGMGGJEEDO)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public KPOKMMFAGBK(KPOKMMFAGBK FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public KPOKMMFAGBK()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(KPOKMMFAGBK FAGMGGJEEDO)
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
}
