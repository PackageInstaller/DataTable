using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NMJNHDNBEOG : global::LINLNMOMNGG<MJFKAMLINCE>, IMessage<NMJNHDNBEOG>, IMessage, IEquatable<NMJNHDNBEOG>, IDeepCloneable<NMJNHDNBEOG>
{
	private static readonly MessageParser<NMJNHDNBEOG> MMNJJHHIGGP = new MessageParser<NMJNHDNBEOG>(() => new NMJNHDNBEOG());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<MJFKAMLINCE> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, MJFKAMLINCE.IDHIIDONIOL);

	private readonly RepeatedField<MJFKAMLINCE> LOMMLHFDEBO = new RepeatedField<MJFKAMLINCE>();

	[DebuggerNonUserCode]
	public static MessageParser<NMJNHDNBEOG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => TutorialPageReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<MJFKAMLINCE> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public NMJNHDNBEOG(NMJNHDNBEOG FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NMJNHDNBEOG);
	}

	[DebuggerNonUserCode]
	public NMJNHDNBEOG()
	{
	}

	public override RepeatedField<MJFKAMLINCE> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public NMJNHDNBEOG Clone()
	{
		return new NMJNHDNBEOG(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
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
	public void MergeFrom(NMJNHDNBEOG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(NMJNHDNBEOG FAGMGGJEEDO)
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
}
