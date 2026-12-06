using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PGHGHMGFJLL : global::LINLNMOMNGG<BEJOBBHMBNI>, IMessage<PGHGHMGFJLL>, IMessage, IEquatable<PGHGHMGFJLL>, IDeepCloneable<PGHGHMGFJLL>
{
	private static readonly MessageParser<PGHGHMGFJLL> MMNJJHHIGGP = new MessageParser<PGHGHMGFJLL>(() => new PGHGHMGFJLL());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<BEJOBBHMBNI> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, BEJOBBHMBNI.IDHIIDONIOL);

	private readonly RepeatedField<BEJOBBHMBNI> LOMMLHFDEBO = new RepeatedField<BEJOBBHMBNI>();

	[DebuggerNonUserCode]
	public static MessageParser<PGHGHMGFJLL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyCustomwallReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<BEJOBBHMBNI> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<BEJOBBHMBNI> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PGHGHMGFJLL FAGMGGJEEDO)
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
	public PGHGHMGFJLL()
	{
	}

	[DebuggerNonUserCode]
	public PGHGHMGFJLL Clone()
	{
		return new PGHGHMGFJLL(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(PGHGHMGFJLL FAGMGGJEEDO)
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PGHGHMGFJLL);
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
	public PGHGHMGFJLL(PGHGHMGFJLL FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}
}
