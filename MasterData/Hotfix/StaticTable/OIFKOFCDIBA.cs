using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OIFKOFCDIBA : global::LINLNMOMNGG<BBLLKHMFOHM>, IMessage<OIFKOFCDIBA>, IMessage, IEquatable<OIFKOFCDIBA>, IDeepCloneable<OIFKOFCDIBA>
{
	private static readonly MessageParser<OIFKOFCDIBA> MMNJJHHIGGP = new MessageParser<OIFKOFCDIBA>(() => new OIFKOFCDIBA());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<BBLLKHMFOHM> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, BBLLKHMFOHM.IDHIIDONIOL);

	private readonly RepeatedField<BBLLKHMFOHM> LOMMLHFDEBO = new RepeatedField<BBLLKHMFOHM>();

	[DebuggerNonUserCode]
	public static MessageParser<OIFKOFCDIBA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GachaClothesRewardReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<BBLLKHMFOHM> MDOEPDEILIN => LOMMLHFDEBO;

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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OIFKOFCDIBA);
	}

	[DebuggerNonUserCode]
	public OIFKOFCDIBA()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	public override RepeatedField<BBLLKHMFOHM> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public OIFKOFCDIBA Clone()
	{
		return new OIFKOFCDIBA(this);
	}

	[DebuggerNonUserCode]
	public OIFKOFCDIBA(OIFKOFCDIBA FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OIFKOFCDIBA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(OIFKOFCDIBA FAGMGGJEEDO)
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
