using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NBCOOLFDLGG : global::LINLNMOMNGG<HIDAINNGJCG>, IMessage<NBCOOLFDLGG>, IMessage, IEquatable<NBCOOLFDLGG>, IDeepCloneable<NBCOOLFDLGG>
{
	private static readonly MessageParser<NBCOOLFDLGG> MMNJJHHIGGP = new MessageParser<NBCOOLFDLGG>(() => new NBCOOLFDLGG());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<HIDAINNGJCG> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, HIDAINNGJCG.IDHIIDONIOL);

	private readonly RepeatedField<HIDAINNGJCG> LOMMLHFDEBO = new RepeatedField<HIDAINNGJCG>();

	[DebuggerNonUserCode]
	public static MessageParser<NBCOOLFDLGG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LoveGiftReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<HIDAINNGJCG> MDOEPDEILIN => LOMMLHFDEBO;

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
	public NBCOOLFDLGG(NBCOOLFDLGG FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override RepeatedField<HIDAINNGJCG> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NBCOOLFDLGG);
	}

	[DebuggerNonUserCode]
	public NBCOOLFDLGG Clone()
	{
		return new NBCOOLFDLGG(this);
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
	public bool Equals(NBCOOLFDLGG FAGMGGJEEDO)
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
	public NBCOOLFDLGG()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NBCOOLFDLGG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}
}
