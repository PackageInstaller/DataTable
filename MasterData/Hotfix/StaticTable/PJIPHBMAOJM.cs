using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PJIPHBMAOJM : global::LINLNMOMNGG<LNBJJEKLKHM>, IMessage<PJIPHBMAOJM>, IMessage, IEquatable<PJIPHBMAOJM>, IDeepCloneable<PJIPHBMAOJM>
{
	private static readonly MessageParser<PJIPHBMAOJM> MMNJJHHIGGP = new MessageParser<PJIPHBMAOJM>(() => new PJIPHBMAOJM());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<LNBJJEKLKHM> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, LNBJJEKLKHM.IDHIIDONIOL);

	private readonly RepeatedField<LNBJJEKLKHM> LOMMLHFDEBO = new RepeatedField<LNBJJEKLKHM>();

	[DebuggerNonUserCode]
	public static MessageParser<PJIPHBMAOJM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DormFormationReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<LNBJJEKLKHM> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public PJIPHBMAOJM()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PJIPHBMAOJM);
	}

	public override RepeatedField<LNBJJEKLKHM> GHMPEKMPECH()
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

	[DebuggerNonUserCode]
	public PJIPHBMAOJM Clone()
	{
		return new PJIPHBMAOJM(this);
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

	[DebuggerNonUserCode]
	public bool Equals(PJIPHBMAOJM FAGMGGJEEDO)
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
	public PJIPHBMAOJM(PJIPHBMAOJM FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PJIPHBMAOJM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}
}
