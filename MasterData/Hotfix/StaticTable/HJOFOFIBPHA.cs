using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HJOFOFIBPHA : global::LINLNMOMNGG<KNOFINHNLHO>, IMessage<HJOFOFIBPHA>, IMessage, IEquatable<HJOFOFIBPHA>, IDeepCloneable<HJOFOFIBPHA>
{
	private static readonly MessageParser<HJOFOFIBPHA> MMNJJHHIGGP = new MessageParser<HJOFOFIBPHA>(() => new HJOFOFIBPHA());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<KNOFINHNLHO> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, KNOFINHNLHO.IDHIIDONIOL);

	private readonly RepeatedField<KNOFINHNLHO> LOMMLHFDEBO = new RepeatedField<KNOFINHNLHO>();

	[DebuggerNonUserCode]
	public static MessageParser<HJOFOFIBPHA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StspWarningReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<KNOFINHNLHO> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public HJOFOFIBPHA(HJOFOFIBPHA FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HJOFOFIBPHA);
	}

	[DebuggerNonUserCode]
	public HJOFOFIBPHA Clone()
	{
		return new HJOFOFIBPHA(this);
	}

	[DebuggerNonUserCode]
	public HJOFOFIBPHA()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(HJOFOFIBPHA FAGMGGJEEDO)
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
	public void MergeFrom(HJOFOFIBPHA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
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

	public override RepeatedField<KNOFINHNLHO> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
