using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class COOPGBIKDHC : global::LINLNMOMNGG<MEPCGBPLBCN>, IMessage<COOPGBIKDHC>, IMessage, IEquatable<COOPGBIKDHC>, IDeepCloneable<COOPGBIKDHC>
{
	private static readonly MessageParser<COOPGBIKDHC> MMNJJHHIGGP = new MessageParser<COOPGBIKDHC>(() => new COOPGBIKDHC());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<MEPCGBPLBCN> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, MEPCGBPLBCN.IDHIIDONIOL);

	private readonly RepeatedField<MEPCGBPLBCN> LOMMLHFDEBO = new RepeatedField<MEPCGBPLBCN>();

	[DebuggerNonUserCode]
	public static MessageParser<COOPGBIKDHC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildBattleDairybuffReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<MEPCGBPLBCN> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public bool Equals(COOPGBIKDHC FAGMGGJEEDO)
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
	public COOPGBIKDHC Clone()
	{
		return new COOPGBIKDHC(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(COOPGBIKDHC FAGMGGJEEDO)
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

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as COOPGBIKDHC);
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

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public COOPGBIKDHC(COOPGBIKDHC FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public COOPGBIKDHC()
	{
	}

	public override RepeatedField<MEPCGBPLBCN> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
