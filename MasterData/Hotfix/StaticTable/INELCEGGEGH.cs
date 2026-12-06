using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class INELCEGGEGH : global::LINLNMOMNGG<HBNAENDIDKG>, IMessage<INELCEGGEGH>, IMessage, IEquatable<INELCEGGEGH>, IDeepCloneable<INELCEGGEGH>
{
	private static readonly MessageParser<INELCEGGEGH> MMNJJHHIGGP = new MessageParser<INELCEGGEGH>(() => new INELCEGGEGH());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<HBNAENDIDKG> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, HBNAENDIDKG.IDHIIDONIOL);

	private readonly RepeatedField<HBNAENDIDKG> LOMMLHFDEBO = new RepeatedField<HBNAENDIDKG>();

	[DebuggerNonUserCode]
	public static MessageParser<INELCEGGEGH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ModelConfigReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<HBNAENDIDKG> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public INELCEGGEGH(INELCEGGEGH FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(INELCEGGEGH FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as INELCEGGEGH);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(INELCEGGEGH FAGMGGJEEDO)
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
	public INELCEGGEGH Clone()
	{
		return new INELCEGGEGH(this);
	}

	[DebuggerNonUserCode]
	public INELCEGGEGH()
	{
	}

	public override RepeatedField<HBNAENDIDKG> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}
}
