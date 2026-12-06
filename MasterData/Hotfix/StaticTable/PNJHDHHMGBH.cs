using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PNJHDHHMGBH : global::LINLNMOMNGG<CJLKJKECION>, IMessage<PNJHDHHMGBH>, IMessage, IEquatable<PNJHDHHMGBH>, IDeepCloneable<PNJHDHHMGBH>
{
	private static readonly MessageParser<PNJHDHHMGBH> MMNJJHHIGGP = new MessageParser<PNJHDHHMGBH>(() => new PNJHDHHMGBH());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<CJLKJKECION> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, CJLKJKECION.IDHIIDONIOL);

	private readonly RepeatedField<CJLKJKECION> LOMMLHFDEBO = new RepeatedField<CJLKJKECION>();

	[DebuggerNonUserCode]
	public static MessageParser<PNJHDHHMGBH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyDurabilityLevelReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<CJLKJKECION> MDOEPDEILIN => LOMMLHFDEBO;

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

	public override RepeatedField<CJLKJKECION> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(PNJHDHHMGBH FAGMGGJEEDO)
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
	public PNJHDHHMGBH()
	{
	}

	[DebuggerNonUserCode]
	public PNJHDHHMGBH(PNJHDHHMGBH FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PNJHDHHMGBH);
	}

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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public PNJHDHHMGBH Clone()
	{
		return new PNJHDHHMGBH(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PNJHDHHMGBH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}
}
