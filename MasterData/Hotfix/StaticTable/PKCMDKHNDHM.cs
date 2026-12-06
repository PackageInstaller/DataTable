using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PKCMDKHNDHM : global::LINLNMOMNGG<ALAAELICBID>, IMessage<PKCMDKHNDHM>, IMessage, IEquatable<PKCMDKHNDHM>, IDeepCloneable<PKCMDKHNDHM>
{
	private static readonly MessageParser<PKCMDKHNDHM> MMNJJHHIGGP = new MessageParser<PKCMDKHNDHM>(() => new PKCMDKHNDHM());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<ALAAELICBID> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, ALAAELICBID.IDHIIDONIOL);

	private readonly RepeatedField<ALAAELICBID> LOMMLHFDEBO = new RepeatedField<ALAAELICBID>();

	[DebuggerNonUserCode]
	public static MessageParser<PKCMDKHNDHM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SimCombatRunesReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<ALAAELICBID> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<ALAAELICBID> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(PKCMDKHNDHM FAGMGGJEEDO)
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
	public void MergeFrom(PKCMDKHNDHM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PKCMDKHNDHM);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public PKCMDKHNDHM()
	{
	}

	[DebuggerNonUserCode]
	public PKCMDKHNDHM Clone()
	{
		return new PKCMDKHNDHM(this);
	}

	[DebuggerNonUserCode]
	public PKCMDKHNDHM(PKCMDKHNDHM FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}
}
