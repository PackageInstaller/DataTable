using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class EBDCFJLKABO : global::LINLNMOMNGG<NCPKAGPBLCC>, IMessage<EBDCFJLKABO>, IMessage, IEquatable<EBDCFJLKABO>, IDeepCloneable<EBDCFJLKABO>
{
	private static readonly MessageParser<EBDCFJLKABO> MMNJJHHIGGP = new MessageParser<EBDCFJLKABO>(() => new EBDCFJLKABO());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<NCPKAGPBLCC> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, NCPKAGPBLCC.IDHIIDONIOL);

	private readonly RepeatedField<NCPKAGPBLCC> LOMMLHFDEBO = new RepeatedField<NCPKAGPBLCC>();

	[DebuggerNonUserCode]
	public static MessageParser<EBDCFJLKABO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyStorePushReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<NCPKAGPBLCC> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public EBDCFJLKABO Clone()
	{
		return new EBDCFJLKABO(this);
	}

	[DebuggerNonUserCode]
	public EBDCFJLKABO(EBDCFJLKABO FAGMGGJEEDO)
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
	public bool Equals(EBDCFJLKABO FAGMGGJEEDO)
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
	public EBDCFJLKABO()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EBDCFJLKABO);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EBDCFJLKABO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	public override RepeatedField<NCPKAGPBLCC> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
