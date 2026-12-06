using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HKHIIJOKKOA : global::LINLNMOMNGG<CABKEENHMCD>, IMessage<HKHIIJOKKOA>, IMessage, IEquatable<HKHIIJOKKOA>, IDeepCloneable<HKHIIJOKKOA>
{
	private static readonly MessageParser<HKHIIJOKKOA> MMNJJHHIGGP = new MessageParser<HKHIIJOKKOA>(() => new HKHIIJOKKOA());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<CABKEENHMCD> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, CABKEENHMCD.IDHIIDONIOL);

	private readonly RepeatedField<CABKEENHMCD> LOMMLHFDEBO = new RepeatedField<CABKEENHMCD>();

	[DebuggerNonUserCode]
	public static MessageParser<HKHIIJOKKOA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyInterLimitedReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<CABKEENHMCD> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public HKHIIJOKKOA(HKHIIJOKKOA FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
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
	public void MergeFrom(HKHIIJOKKOA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public HKHIIJOKKOA Clone()
	{
		return new HKHIIJOKKOA(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(HKHIIJOKKOA FAGMGGJEEDO)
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

	public override RepeatedField<CABKEENHMCD> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HKHIIJOKKOA);
	}

	[DebuggerNonUserCode]
	public HKHIIJOKKOA()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
