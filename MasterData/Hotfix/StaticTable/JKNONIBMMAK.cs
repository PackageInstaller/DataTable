using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JKNONIBMMAK : global::LINLNMOMNGG<NMBNLIDCPBE>, IMessage<JKNONIBMMAK>, IMessage, IEquatable<JKNONIBMMAK>, IDeepCloneable<JKNONIBMMAK>
{
	private static readonly MessageParser<JKNONIBMMAK> MMNJJHHIGGP = new MessageParser<JKNONIBMMAK>(() => new JKNONIBMMAK());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<NMBNLIDCPBE> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, NMBNLIDCPBE.IDHIIDONIOL);

	private readonly RepeatedField<NMBNLIDCPBE> LOMMLHFDEBO = new RepeatedField<NMBNLIDCPBE>();

	[DebuggerNonUserCode]
	public static MessageParser<JKNONIBMMAK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SimCombatMythicHardSpBuffTypeReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<NMBNLIDCPBE> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public JKNONIBMMAK Clone()
	{
		return new JKNONIBMMAK(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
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
	public JKNONIBMMAK()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(JKNONIBMMAK FAGMGGJEEDO)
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JKNONIBMMAK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	public override RepeatedField<NMBNLIDCPBE> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JKNONIBMMAK);
	}

	[DebuggerNonUserCode]
	public JKNONIBMMAK(JKNONIBMMAK FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}
}
