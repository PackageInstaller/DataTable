using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IBGHKFFMEKJ : global::LINLNMOMNGG<NAAGMKOFNOD>, IMessage<IBGHKFFMEKJ>, IMessage, IEquatable<IBGHKFFMEKJ>, IDeepCloneable<IBGHKFFMEKJ>
{
	private static readonly MessageParser<IBGHKFFMEKJ> MMNJJHHIGGP = new MessageParser<IBGHKFFMEKJ>(() => new IBGHKFFMEKJ());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<NAAGMKOFNOD> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, NAAGMKOFNOD.IDHIIDONIOL);

	private readonly RepeatedField<NAAGMKOFNOD> LOMMLHFDEBO = new RepeatedField<NAAGMKOFNOD>();

	[DebuggerNonUserCode]
	public static MessageParser<IBGHKFFMEKJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EventTaskReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<NAAGMKOFNOD> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public IBGHKFFMEKJ(IBGHKFFMEKJ FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(IBGHKFFMEKJ FAGMGGJEEDO)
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
	public void MergeFrom(IBGHKFFMEKJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public IBGHKFFMEKJ Clone()
	{
		return new IBGHKFFMEKJ(this);
	}

	[DebuggerNonUserCode]
	public IBGHKFFMEKJ()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IBGHKFFMEKJ);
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

	public override RepeatedField<NAAGMKOFNOD> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}
}
