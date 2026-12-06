using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BIIHPGNJMMP : global::LINLNMOMNGG<MCBADPAOMJF>, IMessage<BIIHPGNJMMP>, IMessage, IEquatable<BIIHPGNJMMP>, IDeepCloneable<BIIHPGNJMMP>
{
	private static readonly MessageParser<BIIHPGNJMMP> MMNJJHHIGGP = new MessageParser<BIIHPGNJMMP>(() => new BIIHPGNJMMP());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<MCBADPAOMJF> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, MCBADPAOMJF.IDHIIDONIOL);

	private readonly RepeatedField<MCBADPAOMJF> LOMMLHFDEBO = new RepeatedField<MCBADPAOMJF>();

	[DebuggerNonUserCode]
	public static MessageParser<BIIHPGNJMMP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Kittycafe2LevelReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<MCBADPAOMJF> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public BIIHPGNJMMP Clone()
	{
		return new BIIHPGNJMMP(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BIIHPGNJMMP);
	}

	[DebuggerNonUserCode]
	public BIIHPGNJMMP()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(BIIHPGNJMMP FAGMGGJEEDO)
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
	public BIIHPGNJMMP(BIIHPGNJMMP FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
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
	public void MergeFrom(BIIHPGNJMMP FAGMGGJEEDO)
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

	public override RepeatedField<MCBADPAOMJF> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
