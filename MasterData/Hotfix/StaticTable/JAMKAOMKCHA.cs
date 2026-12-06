using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JAMKAOMKCHA : global::LINLNMOMNGG<GAFMNKPDBBB>, IMessage<JAMKAOMKCHA>, IMessage, IEquatable<JAMKAOMKCHA>, IDeepCloneable<JAMKAOMKCHA>
{
	private static readonly MessageParser<JAMKAOMKCHA> MMNJJHHIGGP = new MessageParser<JAMKAOMKCHA>(() => new JAMKAOMKCHA());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<GAFMNKPDBBB> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, GAFMNKPDBBB.IDHIIDONIOL);

	private readonly RepeatedField<GAFMNKPDBBB> LOMMLHFDEBO = new RepeatedField<GAFMNKPDBBB>();

	[DebuggerNonUserCode]
	public static MessageParser<JAMKAOMKCHA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyGunStoryReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<GAFMNKPDBBB> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public JAMKAOMKCHA Clone()
	{
		return new JAMKAOMKCHA(this);
	}

	[DebuggerNonUserCode]
	public JAMKAOMKCHA(JAMKAOMKCHA FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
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
		return Equals(FAGMGGJEEDO as JAMKAOMKCHA);
	}

	public override RepeatedField<GAFMNKPDBBB> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public JAMKAOMKCHA()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(JAMKAOMKCHA FAGMGGJEEDO)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JAMKAOMKCHA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}
}
