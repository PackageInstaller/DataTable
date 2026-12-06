using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BFLJAOIEPIH : global::LINLNMOMNGG<IFDFNKDPLIN>, IMessage<BFLJAOIEPIH>, IMessage, IEquatable<BFLJAOIEPIH>, IDeepCloneable<BFLJAOIEPIH>
{
	private static readonly MessageParser<BFLJAOIEPIH> MMNJJHHIGGP = new MessageParser<BFLJAOIEPIH>(() => new BFLJAOIEPIH());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<IFDFNKDPLIN> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, IFDFNKDPLIN.IDHIIDONIOL);

	private readonly RepeatedField<IFDFNKDPLIN> LOMMLHFDEBO = new RepeatedField<IFDFNKDPLIN>();

	[DebuggerNonUserCode]
	public static MessageParser<BFLJAOIEPIH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => WeeklyBStoryReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<IFDFNKDPLIN> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BFLJAOIEPIH);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BFLJAOIEPIH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public BFLJAOIEPIH(BFLJAOIEPIH FAGMGGJEEDO)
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
	public BFLJAOIEPIH Clone()
	{
		return new BFLJAOIEPIH(this);
	}

	[DebuggerNonUserCode]
	public BFLJAOIEPIH()
	{
	}

	public override RepeatedField<IFDFNKDPLIN> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(BFLJAOIEPIH FAGMGGJEEDO)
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
}
