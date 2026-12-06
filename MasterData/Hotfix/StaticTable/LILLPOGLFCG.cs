using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LILLPOGLFCG : global::LINLNMOMNGG<GOKGBMLBBKD>, IMessage<LILLPOGLFCG>, IMessage, IEquatable<LILLPOGLFCG>, IDeepCloneable<LILLPOGLFCG>
{
	private static readonly MessageParser<LILLPOGLFCG> MMNJJHHIGGP = new MessageParser<LILLPOGLFCG>(() => new LILLPOGLFCG());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<GOKGBMLBBKD> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, GOKGBMLBBKD.IDHIIDONIOL);

	private readonly RepeatedField<GOKGBMLBBKD> LOMMLHFDEBO = new RepeatedField<GOKGBMLBBKD>();

	[DebuggerNonUserCode]
	public static MessageParser<LILLPOGLFCG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PlayercardDarkovEndgameReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<GOKGBMLBBKD> MDOEPDEILIN => LOMMLHFDEBO;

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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public LILLPOGLFCG Clone()
	{
		return new LILLPOGLFCG(this);
	}

	[DebuggerNonUserCode]
	public LILLPOGLFCG(LILLPOGLFCG FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LILLPOGLFCG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	public override RepeatedField<GOKGBMLBBKD> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LILLPOGLFCG);
	}

	[DebuggerNonUserCode]
	public bool Equals(LILLPOGLFCG FAGMGGJEEDO)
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
	public LILLPOGLFCG()
	{
	}
}
