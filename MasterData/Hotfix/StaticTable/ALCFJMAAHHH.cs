using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ALCFJMAAHHH : global::LINLNMOMNGG<ILDCJLNHCAE>, IMessage<ALCFJMAAHHH>, IMessage, IEquatable<ALCFJMAAHHH>, IDeepCloneable<ALCFJMAAHHH>
{
	private static readonly MessageParser<ALCFJMAAHHH> MMNJJHHIGGP = new MessageParser<ALCFJMAAHHH>(() => new ALCFJMAAHHH());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<ILDCJLNHCAE> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, ILDCJLNHCAE.IDHIIDONIOL);

	private readonly RepeatedField<ILDCJLNHCAE> LOMMLHFDEBO = new RepeatedField<ILDCJLNHCAE>();

	[DebuggerNonUserCode]
	public static MessageParser<ALCFJMAAHHH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyMapzoomReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<ILDCJLNHCAE> MDOEPDEILIN => LOMMLHFDEBO;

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
	public ALCFJMAAHHH()
	{
	}

	public override RepeatedField<ILDCJLNHCAE> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public bool Equals(ALCFJMAAHHH FAGMGGJEEDO)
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
	public ALCFJMAAHHH Clone()
	{
		return new ALCFJMAAHHH(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ALCFJMAAHHH);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ALCFJMAAHHH FAGMGGJEEDO)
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public ALCFJMAAHHH(ALCFJMAAHHH FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}
}
