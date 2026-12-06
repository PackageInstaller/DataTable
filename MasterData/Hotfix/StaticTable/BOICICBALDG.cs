using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BOICICBALDG : global::LINLNMOMNGG<DFDCPAIHJLI>, IMessage<BOICICBALDG>, IMessage, IEquatable<BOICICBALDG>, IDeepCloneable<BOICICBALDG>
{
	private static readonly MessageParser<BOICICBALDG> MMNJJHHIGGP = new MessageParser<BOICICBALDG>(() => new BOICICBALDG());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<DFDCPAIHJLI> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, DFDCPAIHJLI.IDHIIDONIOL);

	private readonly RepeatedField<DFDCPAIHJLI> LOMMLHFDEBO = new RepeatedField<DFDCPAIHJLI>();

	[DebuggerNonUserCode]
	public static MessageParser<BOICICBALDG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => InfrastructureBuffReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<DFDCPAIHJLI> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public BOICICBALDG Clone()
	{
		return new BOICICBALDG(this);
	}

	public override RepeatedField<DFDCPAIHJLI> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
	public BOICICBALDG()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(BOICICBALDG FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BOICICBALDG);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BOICICBALDG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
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
	public BOICICBALDG(BOICICBALDG FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}
}
