using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HBNODAFDAOO : global::LINLNMOMNGG<HOOKCBGHHLC>, IMessage<HBNODAFDAOO>, IMessage, IEquatable<HBNODAFDAOO>, IDeepCloneable<HBNODAFDAOO>
{
	private static readonly MessageParser<HBNODAFDAOO> MMNJJHHIGGP = new MessageParser<HBNODAFDAOO>(() => new HBNODAFDAOO());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<HOOKCBGHHLC> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, HOOKCBGHHLC.IDHIIDONIOL);

	private readonly RepeatedField<HOOKCBGHHLC> LOMMLHFDEBO = new RepeatedField<HOOKCBGHHLC>();

	[DebuggerNonUserCode]
	public static MessageParser<HBNODAFDAOO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BattleSkillReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<HOOKCBGHHLC> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<HOOKCBGHHLC> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public HBNODAFDAOO()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HBNODAFDAOO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HBNODAFDAOO);
	}

	[DebuggerNonUserCode]
	public HBNODAFDAOO(HBNODAFDAOO FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(HBNODAFDAOO FAGMGGJEEDO)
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
	public HBNODAFDAOO Clone()
	{
		return new HBNODAFDAOO(this);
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
