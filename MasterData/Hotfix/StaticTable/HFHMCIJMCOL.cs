using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HFHMCIJMCOL : global::LINLNMOMNGG<AIDOIOPOLOD>, IMessage<HFHMCIJMCOL>, IMessage, IEquatable<HFHMCIJMCOL>, IDeepCloneable<HFHMCIJMCOL>
{
	private static readonly MessageParser<HFHMCIJMCOL> MMNJJHHIGGP = new MessageParser<HFHMCIJMCOL>(() => new HFHMCIJMCOL());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<AIDOIOPOLOD> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, AIDOIOPOLOD.IDHIIDONIOL);

	private readonly RepeatedField<AIDOIOPOLOD> LOMMLHFDEBO = new RepeatedField<AIDOIOPOLOD>();

	[DebuggerNonUserCode]
	public static MessageParser<HFHMCIJMCOL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ChessSkillFunctionReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<AIDOIOPOLOD> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void MergeFrom(HFHMCIJMCOL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public HFHMCIJMCOL(HFHMCIJMCOL FAGMGGJEEDO)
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

	public override RepeatedField<AIDOIOPOLOD> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HFHMCIJMCOL);
	}

	[DebuggerNonUserCode]
	public HFHMCIJMCOL Clone()
	{
		return new HFHMCIJMCOL(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public HFHMCIJMCOL()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(HFHMCIJMCOL FAGMGGJEEDO)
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
