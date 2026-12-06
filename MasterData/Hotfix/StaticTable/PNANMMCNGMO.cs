using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PNANMMCNGMO : global::LINLNMOMNGG<HALIBMEIGFH>, IMessage<PNANMMCNGMO>, IMessage, IEquatable<PNANMMCNGMO>, IDeepCloneable<PNANMMCNGMO>
{
	private static readonly MessageParser<PNANMMCNGMO> MMNJJHHIGGP = new MessageParser<PNANMMCNGMO>(() => new PNANMMCNGMO());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<HALIBMEIGFH> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, HALIBMEIGFH.IDHIIDONIOL);

	private readonly RepeatedField<HALIBMEIGFH> LOMMLHFDEBO = new RepeatedField<HALIBMEIGFH>();

	[DebuggerNonUserCode]
	public static MessageParser<PNANMMCNGMO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyOutfitGroupComboReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<HALIBMEIGFH> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public PNANMMCNGMO()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PNANMMCNGMO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public PNANMMCNGMO(PNANMMCNGMO FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(PNANMMCNGMO FAGMGGJEEDO)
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
	public PNANMMCNGMO Clone()
	{
		return new PNANMMCNGMO(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	public override RepeatedField<HALIBMEIGFH> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PNANMMCNGMO);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}
}
