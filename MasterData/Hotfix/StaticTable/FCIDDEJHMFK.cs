using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FCIDDEJHMFK : global::LINLNMOMNGG<CIIAEPABMND>, IMessage<FCIDDEJHMFK>, IMessage, IEquatable<FCIDDEJHMFK>, IDeepCloneable<FCIDDEJHMFK>
{
	private static readonly MessageParser<FCIDDEJHMFK> MMNJJHHIGGP = new MessageParser<FCIDDEJHMFK>(() => new FCIDDEJHMFK());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<CIIAEPABMND> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, CIIAEPABMND.IDHIIDONIOL);

	private readonly RepeatedField<CIIAEPABMND> LOMMLHFDEBO = new RepeatedField<CIIAEPABMND>();

	[DebuggerNonUserCode]
	public static MessageParser<FCIDDEJHMFK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StoryLevelChangeReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<CIIAEPABMND> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public FCIDDEJHMFK(FCIDDEJHMFK FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FCIDDEJHMFK);
	}

	[DebuggerNonUserCode]
	public FCIDDEJHMFK Clone()
	{
		return new FCIDDEJHMFK(this);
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
	public void MergeFrom(FCIDDEJHMFK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	public override RepeatedField<CIIAEPABMND> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public bool Equals(FCIDDEJHMFK FAGMGGJEEDO)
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
	public FCIDDEJHMFK()
	{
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
}
