using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GBFHMOLCMAI : global::LINLNMOMNGG<IKACDEAPLHP>, IMessage<GBFHMOLCMAI>, IMessage, IEquatable<GBFHMOLCMAI>, IDeepCloneable<GBFHMOLCMAI>
{
	private static readonly MessageParser<GBFHMOLCMAI> MMNJJHHIGGP = new MessageParser<GBFHMOLCMAI>(() => new GBFHMOLCMAI());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<IKACDEAPLHP> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, IKACDEAPLHP.IDHIIDONIOL);

	private readonly RepeatedField<IKACDEAPLHP> LOMMLHFDEBO = new RepeatedField<IKACDEAPLHP>();

	[DebuggerNonUserCode]
	public static MessageParser<GBFHMOLCMAI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RichmanAbilityReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<IKACDEAPLHP> MDOEPDEILIN => LOMMLHFDEBO;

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

	public override RepeatedField<IKACDEAPLHP> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public GBFHMOLCMAI Clone()
	{
		return new GBFHMOLCMAI(this);
	}

	[DebuggerNonUserCode]
	public GBFHMOLCMAI()
	{
	}

	[DebuggerNonUserCode]
	public GBFHMOLCMAI(GBFHMOLCMAI FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public bool Equals(GBFHMOLCMAI FAGMGGJEEDO)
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GBFHMOLCMAI);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GBFHMOLCMAI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}
}
