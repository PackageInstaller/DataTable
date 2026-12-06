using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FNGMOKGIOAI : global::LINLNMOMNGG<HABJNDEDFKO>, IMessage<FNGMOKGIOAI>, IMessage, IEquatable<FNGMOKGIOAI>, IDeepCloneable<FNGMOKGIOAI>
{
	private static readonly MessageParser<FNGMOKGIOAI> MMNJJHHIGGP = new MessageParser<FNGMOKGIOAI>(() => new FNGMOKGIOAI());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<HABJNDEDFKO> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, HABJNDEDFKO.IDHIIDONIOL);

	private readonly RepeatedField<HABJNDEDFKO> LOMMLHFDEBO = new RepeatedField<HABJNDEDFKO>();

	[DebuggerNonUserCode]
	public static MessageParser<FNGMOKGIOAI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => TpsshootBaseReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<HABJNDEDFKO> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	public override RepeatedField<HABJNDEDFKO> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public FNGMOKGIOAI()
	{
	}

	[DebuggerNonUserCode]
	public FNGMOKGIOAI Clone()
	{
		return new FNGMOKGIOAI(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FNGMOKGIOAI FAGMGGJEEDO)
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

	[DebuggerNonUserCode]
	public FNGMOKGIOAI(FNGMOKGIOAI FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(FNGMOKGIOAI FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FNGMOKGIOAI);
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
