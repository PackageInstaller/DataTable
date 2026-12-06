using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PNKGOOOOFAI : global::LINLNMOMNGG<KNHDIKECPPB>, IMessage<PNKGOOOOFAI>, IMessage, IEquatable<PNKGOOOOFAI>, IDeepCloneable<PNKGOOOOFAI>
{
	private static readonly MessageParser<PNKGOOOOFAI> MMNJJHHIGGP = new MessageParser<PNKGOOOOFAI>(() => new PNKGOOOOFAI());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<KNHDIKECPPB> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, KNHDIKECPPB.IDHIIDONIOL);

	private readonly RepeatedField<KNHDIKECPPB> LOMMLHFDEBO = new RepeatedField<KNHDIKECPPB>();

	[DebuggerNonUserCode]
	public static MessageParser<PNKGOOOOFAI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SystemDarkovReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<KNHDIKECPPB> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public bool Equals(PNKGOOOOFAI FAGMGGJEEDO)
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

	public override RepeatedField<KNHDIKECPPB> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public PNKGOOOOFAI(PNKGOOOOFAI FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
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

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PNKGOOOOFAI);
	}

	[DebuggerNonUserCode]
	public PNKGOOOOFAI()
	{
	}

	[DebuggerNonUserCode]
	public PNKGOOOOFAI Clone()
	{
		return new PNKGOOOOFAI(this);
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
	public void MergeFrom(PNKGOOOOFAI FAGMGGJEEDO)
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
