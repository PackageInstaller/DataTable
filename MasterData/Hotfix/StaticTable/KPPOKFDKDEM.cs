using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KPPOKFDKDEM : global::LINLNMOMNGG<KIGAJFGFHCJ>, IMessage<KPPOKFDKDEM>, IMessage, IEquatable<KPPOKFDKDEM>, IDeepCloneable<KPPOKFDKDEM>
{
	private static readonly MessageParser<KPPOKFDKDEM> MMNJJHHIGGP = new MessageParser<KPPOKFDKDEM>(() => new KPPOKFDKDEM());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<KIGAJFGFHCJ> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, KIGAJFGFHCJ.IDHIIDONIOL);

	private readonly RepeatedField<KIGAJFGFHCJ> LOMMLHFDEBO = new RepeatedField<KIGAJFGFHCJ>();

	[DebuggerNonUserCode]
	public static MessageParser<KPPOKFDKDEM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RougeMapNameReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<KIGAJFGFHCJ> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public KPPOKFDKDEM(KPPOKFDKDEM FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(KPPOKFDKDEM FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	public override RepeatedField<KIGAJFGFHCJ> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public KPPOKFDKDEM Clone()
	{
		return new KPPOKFDKDEM(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KPPOKFDKDEM);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KPPOKFDKDEM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public KPPOKFDKDEM()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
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
}
