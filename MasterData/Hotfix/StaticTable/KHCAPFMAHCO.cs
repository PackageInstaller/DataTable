using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KHCAPFMAHCO : global::LINLNMOMNGG<MLEIPKLLCGO>, IMessage<KHCAPFMAHCO>, IMessage, IEquatable<KHCAPFMAHCO>, IDeepCloneable<KHCAPFMAHCO>
{
	private static readonly MessageParser<KHCAPFMAHCO> MMNJJHHIGGP = new MessageParser<KHCAPFMAHCO>(() => new KHCAPFMAHCO());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<MLEIPKLLCGO> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, MLEIPKLLCGO.IDHIIDONIOL);

	private readonly RepeatedField<MLEIPKLLCGO> LOMMLHFDEBO = new RepeatedField<MLEIPKLLCGO>();

	[DebuggerNonUserCode]
	public static MessageParser<KHCAPFMAHCO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BattleClothesReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<MLEIPKLLCGO> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public KHCAPFMAHCO Clone()
	{
		return new KHCAPFMAHCO(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public KHCAPFMAHCO(KHCAPFMAHCO FAGMGGJEEDO)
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

	public override RepeatedField<MLEIPKLLCGO> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KHCAPFMAHCO);
	}

	[DebuggerNonUserCode]
	public bool Equals(KHCAPFMAHCO FAGMGGJEEDO)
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
	public KHCAPFMAHCO()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KHCAPFMAHCO FAGMGGJEEDO)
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
