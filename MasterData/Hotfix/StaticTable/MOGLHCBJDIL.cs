using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MOGLHCBJDIL : global::LINLNMOMNGG<HJHIBHOGABO>, IMessage<MOGLHCBJDIL>, IMessage, IEquatable<MOGLHCBJDIL>, IDeepCloneable<MOGLHCBJDIL>
{
	private static readonly MessageParser<MOGLHCBJDIL> MMNJJHHIGGP = new MessageParser<MOGLHCBJDIL>(() => new MOGLHCBJDIL());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<HJHIBHOGABO> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, HJHIBHOGABO.IDHIIDONIOL);

	private readonly RepeatedField<HJHIBHOGABO> LOMMLHFDEBO = new RepeatedField<HJHIBHOGABO>();

	[DebuggerNonUserCode]
	public static MessageParser<MOGLHCBJDIL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovGunDurReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<HJHIBHOGABO> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MOGLHCBJDIL FAGMGGJEEDO)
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(MOGLHCBJDIL FAGMGGJEEDO)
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
		return Equals(FAGMGGJEEDO as MOGLHCBJDIL);
	}

	[DebuggerNonUserCode]
	public MOGLHCBJDIL()
	{
	}

	[DebuggerNonUserCode]
	public MOGLHCBJDIL(MOGLHCBJDIL FAGMGGJEEDO)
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
	public MOGLHCBJDIL Clone()
	{
		return new MOGLHCBJDIL(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override RepeatedField<HJHIBHOGABO> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
