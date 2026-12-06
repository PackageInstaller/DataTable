using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PCDNAOFCIAM : global::LINLNMOMNGG<OJNEHPBJOMA>, IMessage<PCDNAOFCIAM>, IMessage, IEquatable<PCDNAOFCIAM>, IDeepCloneable<PCDNAOFCIAM>
{
	private static readonly MessageParser<PCDNAOFCIAM> MMNJJHHIGGP = new MessageParser<PCDNAOFCIAM>(() => new PCDNAOFCIAM());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<OJNEHPBJOMA> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, OJNEHPBJOMA.IDHIIDONIOL);

	private readonly RepeatedField<OJNEHPBJOMA> LOMMLHFDEBO = new RepeatedField<OJNEHPBJOMA>();

	[DebuggerNonUserCode]
	public static MessageParser<PCDNAOFCIAM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EventWorldbossDpsScoreRewardsReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<OJNEHPBJOMA> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public bool Equals(PCDNAOFCIAM FAGMGGJEEDO)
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public PCDNAOFCIAM Clone()
	{
		return new PCDNAOFCIAM(this);
	}

	[DebuggerNonUserCode]
	public PCDNAOFCIAM(PCDNAOFCIAM FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PCDNAOFCIAM);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public PCDNAOFCIAM()
	{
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
	public void MergeFrom(PCDNAOFCIAM FAGMGGJEEDO)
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

	public override RepeatedField<OJNEHPBJOMA> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
