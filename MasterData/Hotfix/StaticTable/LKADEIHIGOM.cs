using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LKADEIHIGOM : global::LINLNMOMNGG<JNGDHOCCLFB>, IMessage<LKADEIHIGOM>, IMessage, IEquatable<LKADEIHIGOM>, IDeepCloneable<LKADEIHIGOM>
{
	private static readonly MessageParser<LKADEIHIGOM> MMNJJHHIGGP = new MessageParser<LKADEIHIGOM>(() => new LKADEIHIGOM());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<JNGDHOCCLFB> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, JNGDHOCCLFB.IDHIIDONIOL);

	private readonly RepeatedField<JNGDHOCCLFB> LOMMLHFDEBO = new RepeatedField<JNGDHOCCLFB>();

	[DebuggerNonUserCode]
	public static MessageParser<LKADEIHIGOM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RogueStageCofigReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<JNGDHOCCLFB> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public LKADEIHIGOM Clone()
	{
		return new LKADEIHIGOM(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	public override RepeatedField<JNGDHOCCLFB> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
	public LKADEIHIGOM()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LKADEIHIGOM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LKADEIHIGOM);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public LKADEIHIGOM(LKADEIHIGOM FAGMGGJEEDO)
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
	public bool Equals(LKADEIHIGOM FAGMGGJEEDO)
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
