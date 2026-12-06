using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NNOEJCOAGAK : global::LINLNMOMNGG<KOBPNDINKPM>, IMessage<NNOEJCOAGAK>, IMessage, IEquatable<NNOEJCOAGAK>, IDeepCloneable<NNOEJCOAGAK>
{
	private static readonly MessageParser<NNOEJCOAGAK> MMNJJHHIGGP = new MessageParser<NNOEJCOAGAK>(() => new NNOEJCOAGAK());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<KOBPNDINKPM> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, KOBPNDINKPM.IDHIIDONIOL);

	private readonly RepeatedField<KOBPNDINKPM> LOMMLHFDEBO = new RepeatedField<KOBPNDINKPM>();

	[DebuggerNonUserCode]
	public static MessageParser<NNOEJCOAGAK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneModeScheduleReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<KOBPNDINKPM> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public NNOEJCOAGAK()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NNOEJCOAGAK);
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	public override RepeatedField<KOBPNDINKPM> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public bool Equals(NNOEJCOAGAK FAGMGGJEEDO)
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
	public NNOEJCOAGAK(NNOEJCOAGAK FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public NNOEJCOAGAK Clone()
	{
		return new NNOEJCOAGAK(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NNOEJCOAGAK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}
}
