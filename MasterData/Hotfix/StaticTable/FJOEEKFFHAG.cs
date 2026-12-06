using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FJOEEKFFHAG : global::LINLNMOMNGG<DPDLFJPGOEA>, IMessage<FJOEEKFFHAG>, IMessage, IEquatable<FJOEEKFFHAG>, IDeepCloneable<FJOEEKFFHAG>
{
	private static readonly MessageParser<FJOEEKFFHAG> MMNJJHHIGGP = new MessageParser<FJOEEKFFHAG>(() => new FJOEEKFFHAG());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<DPDLFJPGOEA> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, DPDLFJPGOEA.IDHIIDONIOL);

	private readonly RepeatedField<DPDLFJPGOEA> LOMMLHFDEBO = new RepeatedField<DPDLFJPGOEA>();

	[DebuggerNonUserCode]
	public static MessageParser<FJOEEKFFHAG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyCompositeActionReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<DPDLFJPGOEA> MDOEPDEILIN => LOMMLHFDEBO;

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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public FJOEEKFFHAG(FJOEEKFFHAG FAGMGGJEEDO)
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
	public FJOEEKFFHAG Clone()
	{
		return new FJOEEKFFHAG(this);
	}

	public override RepeatedField<DPDLFJPGOEA> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FJOEEKFFHAG FAGMGGJEEDO)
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
	public bool Equals(FJOEEKFFHAG FAGMGGJEEDO)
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
		return Equals(FAGMGGJEEDO as FJOEEKFFHAG);
	}

	[DebuggerNonUserCode]
	public FJOEEKFFHAG()
	{
	}
}
