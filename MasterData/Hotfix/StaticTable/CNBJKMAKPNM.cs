using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CNBJKMAKPNM : global::LINLNMOMNGG<AEOPEBNGJPC>, IMessage<CNBJKMAKPNM>, IMessage, IEquatable<CNBJKMAKPNM>, IDeepCloneable<CNBJKMAKPNM>
{
	private static readonly MessageParser<CNBJKMAKPNM> MMNJJHHIGGP = new MessageParser<CNBJKMAKPNM>(() => new CNBJKMAKPNM());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<AEOPEBNGJPC> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, AEOPEBNGJPC.IDHIIDONIOL);

	private readonly RepeatedField<AEOPEBNGJPC> LOMMLHFDEBO = new RepeatedField<AEOPEBNGJPC>();

	[DebuggerNonUserCode]
	public static MessageParser<CNBJKMAKPNM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => FightingAddsReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<AEOPEBNGJPC> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public bool Equals(CNBJKMAKPNM FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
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
	public CNBJKMAKPNM Clone()
	{
		return new CNBJKMAKPNM(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CNBJKMAKPNM);
	}

	[DebuggerNonUserCode]
	public CNBJKMAKPNM(CNBJKMAKPNM FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CNBJKMAKPNM FAGMGGJEEDO)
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
	public CNBJKMAKPNM()
	{
	}

	public override RepeatedField<AEOPEBNGJPC> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
