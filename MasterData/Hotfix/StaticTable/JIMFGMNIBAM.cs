using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JIMFGMNIBAM : global::LINLNMOMNGG<GIOEHLHFHJL>, IMessage<JIMFGMNIBAM>, IMessage, IEquatable<JIMFGMNIBAM>, IDeepCloneable<JIMFGMNIBAM>
{
	private static readonly MessageParser<JIMFGMNIBAM> MMNJJHHIGGP = new MessageParser<JIMFGMNIBAM>(() => new JIMFGMNIBAM());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<GIOEHLHFHJL> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, GIOEHLHFHJL.IDHIIDONIOL);

	private readonly RepeatedField<GIOEHLHFHJL> LOMMLHFDEBO = new RepeatedField<GIOEHLHFHJL>();

	[DebuggerNonUserCode]
	public static MessageParser<JIMFGMNIBAM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EventEndlessTowerValueReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<GIOEHLHFHJL> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JIMFGMNIBAM FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public JIMFGMNIBAM()
	{
	}

	[DebuggerNonUserCode]
	public JIMFGMNIBAM Clone()
	{
		return new JIMFGMNIBAM(this);
	}

	[DebuggerNonUserCode]
	public JIMFGMNIBAM(JIMFGMNIBAM FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JIMFGMNIBAM);
	}

	public override RepeatedField<GIOEHLHFHJL> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public bool Equals(JIMFGMNIBAM FAGMGGJEEDO)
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
