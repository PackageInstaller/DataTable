using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OHJKCLFNJKK : global::LINLNMOMNGG<LNBPNCBKEPI>, IMessage<OHJKCLFNJKK>, IMessage, IEquatable<OHJKCLFNJKK>, IDeepCloneable<OHJKCLFNJKK>
{
	private static readonly MessageParser<OHJKCLFNJKK> MMNJJHHIGGP = new MessageParser<OHJKCLFNJKK>(() => new OHJKCLFNJKK());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<LNBPNCBKEPI> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, LNBPNCBKEPI.IDHIIDONIOL);

	private readonly RepeatedField<LNBPNCBKEPI> LOMMLHFDEBO = new RepeatedField<LNBPNCBKEPI>();

	[DebuggerNonUserCode]
	public static MessageParser<OHJKCLFNJKK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LotteryV2MainReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<LNBPNCBKEPI> MDOEPDEILIN => LOMMLHFDEBO;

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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OHJKCLFNJKK);
	}

	[DebuggerNonUserCode]
	public OHJKCLFNJKK()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OHJKCLFNJKK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public OHJKCLFNJKK Clone()
	{
		return new OHJKCLFNJKK(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public bool Equals(OHJKCLFNJKK FAGMGGJEEDO)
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

	public override RepeatedField<LNBPNCBKEPI> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public OHJKCLFNJKK(OHJKCLFNJKK FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}
}
