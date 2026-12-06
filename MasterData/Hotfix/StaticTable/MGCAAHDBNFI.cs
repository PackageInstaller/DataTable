using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MGCAAHDBNFI : global::LINLNMOMNGG<FOMBHEMMJGG>, IMessage<MGCAAHDBNFI>, IMessage, IEquatable<MGCAAHDBNFI>, IDeepCloneable<MGCAAHDBNFI>
{
	private static readonly MessageParser<MGCAAHDBNFI> MMNJJHHIGGP = new MessageParser<MGCAAHDBNFI>(() => new MGCAAHDBNFI());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<FOMBHEMMJGG> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, FOMBHEMMJGG.IDHIIDONIOL);

	private readonly RepeatedField<FOMBHEMMJGG> LOMMLHFDEBO = new RepeatedField<FOMBHEMMJGG>();

	[DebuggerNonUserCode]
	public static MessageParser<MGCAAHDBNFI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AttackLineReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<FOMBHEMMJGG> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public MGCAAHDBNFI Clone()
	{
		return new MGCAAHDBNFI(this);
	}

	public override RepeatedField<FOMBHEMMJGG> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MGCAAHDBNFI);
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

	[DebuggerNonUserCode]
	public MGCAAHDBNFI()
	{
	}

	[DebuggerNonUserCode]
	public MGCAAHDBNFI(MGCAAHDBNFI FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(MGCAAHDBNFI FAGMGGJEEDO)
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
	public void MergeFrom(MGCAAHDBNFI FAGMGGJEEDO)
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
}
