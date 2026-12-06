using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IMLGMMOCPCL : global::LINLNMOMNGG<JCCMMKKEOCC>, IMessage<IMLGMMOCPCL>, IMessage, IEquatable<IMLGMMOCPCL>, IDeepCloneable<IMLGMMOCPCL>
{
	private static readonly MessageParser<IMLGMMOCPCL> MMNJJHHIGGP = new MessageParser<IMLGMMOCPCL>(() => new IMLGMMOCPCL());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<JCCMMKKEOCC> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, JCCMMKKEOCC.IDHIIDONIOL);

	private readonly RepeatedField<JCCMMKKEOCC> LOMMLHFDEBO = new RepeatedField<JCCMMKKEOCC>();

	[DebuggerNonUserCode]
	public static MessageParser<IMLGMMOCPCL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SpBuffReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<JCCMMKKEOCC> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public bool Equals(IMLGMMOCPCL FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	public override RepeatedField<JCCMMKKEOCC> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public IMLGMMOCPCL(IMLGMMOCPCL FAGMGGJEEDO)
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
	public IMLGMMOCPCL()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IMLGMMOCPCL);
	}

	[DebuggerNonUserCode]
	public IMLGMMOCPCL Clone()
	{
		return new IMLGMMOCPCL(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IMLGMMOCPCL FAGMGGJEEDO)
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

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}
}
