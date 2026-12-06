using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ADFMMONNNLL : global::LINLNMOMNGG<GPOMODJAMLF>, IMessage<ADFMMONNNLL>, IMessage, IEquatable<ADFMMONNNLL>, IDeepCloneable<ADFMMONNNLL>
{
	private static readonly MessageParser<ADFMMONNNLL> MMNJJHHIGGP = new MessageParser<ADFMMONNNLL>(() => new ADFMMONNNLL());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<GPOMODJAMLF> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, GPOMODJAMLF.IDHIIDONIOL);

	private readonly RepeatedField<GPOMODJAMLF> LOMMLHFDEBO = new RepeatedField<GPOMODJAMLF>();

	[DebuggerNonUserCode]
	public static MessageParser<ADFMMONNNLL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbySelfieFaceReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<GPOMODJAMLF> MDOEPDEILIN => LOMMLHFDEBO;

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
	public void MergeFrom(ADFMMONNNLL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public ADFMMONNNLL(ADFMMONNNLL FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ADFMMONNNLL);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public ADFMMONNNLL Clone()
	{
		return new ADFMMONNNLL(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public bool Equals(ADFMMONNNLL FAGMGGJEEDO)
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
	public ADFMMONNNLL()
	{
	}

	public override RepeatedField<GPOMODJAMLF> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
