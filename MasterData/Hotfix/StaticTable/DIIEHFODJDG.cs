using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DIIEHFODJDG : global::LINLNMOMNGG<BLBBKFACMCG>, IMessage<DIIEHFODJDG>, IMessage, IEquatable<DIIEHFODJDG>, IDeepCloneable<DIIEHFODJDG>
{
	private static readonly MessageParser<DIIEHFODJDG> MMNJJHHIGGP = new MessageParser<DIIEHFODJDG>(() => new DIIEHFODJDG());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<BLBBKFACMCG> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, BLBBKFACMCG.IDHIIDONIOL);

	private readonly RepeatedField<BLBBKFACMCG> LOMMLHFDEBO = new RepeatedField<BLBBKFACMCG>();

	[DebuggerNonUserCode]
	public static MessageParser<DIIEHFODJDG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BarrackFormationReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<BLBBKFACMCG> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public DIIEHFODJDG Clone()
	{
		return new DIIEHFODJDG(this);
	}

	[DebuggerNonUserCode]
	public DIIEHFODJDG(DIIEHFODJDG FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	public override RepeatedField<BLBBKFACMCG> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DIIEHFODJDG);
	}

	[DebuggerNonUserCode]
	public DIIEHFODJDG()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DIIEHFODJDG FAGMGGJEEDO)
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
	public bool Equals(DIIEHFODJDG FAGMGGJEEDO)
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
}
