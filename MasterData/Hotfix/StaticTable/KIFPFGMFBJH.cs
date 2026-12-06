using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KIFPFGMFBJH : global::LINLNMOMNGG<NCPAKDMLEAM>, IMessage<KIFPFGMFBJH>, IMessage, IEquatable<KIFPFGMFBJH>, IDeepCloneable<KIFPFGMFBJH>
{
	private static readonly MessageParser<KIFPFGMFBJH> MMNJJHHIGGP = new MessageParser<KIFPFGMFBJH>(() => new KIFPFGMFBJH());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<NCPAKDMLEAM> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, NCPAKDMLEAM.IDHIIDONIOL);

	private readonly RepeatedField<NCPAKDMLEAM> LOMMLHFDEBO = new RepeatedField<NCPAKDMLEAM>();

	[DebuggerNonUserCode]
	public static MessageParser<KIFPFGMFBJH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => TpsshootGunAbilityReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<NCPAKDMLEAM> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public KIFPFGMFBJH Clone()
	{
		return new KIFPFGMFBJH(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KIFPFGMFBJH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	public override RepeatedField<NCPAKDMLEAM> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KIFPFGMFBJH);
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public KIFPFGMFBJH(KIFPFGMFBJH FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public KIFPFGMFBJH()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public bool Equals(KIFPFGMFBJH FAGMGGJEEDO)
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
