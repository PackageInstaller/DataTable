using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DHFJEJBKCFG : global::LINLNMOMNGG<BPIILPDNIFM>, IMessage<DHFJEJBKCFG>, IMessage, IEquatable<DHFJEJBKCFG>, IDeepCloneable<DHFJEJBKCFG>
{
	private static readonly MessageParser<DHFJEJBKCFG> MMNJJHHIGGP = new MessageParser<DHFJEJBKCFG>(() => new DHFJEJBKCFG());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<BPIILPDNIFM> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, BPIILPDNIFM.IDHIIDONIOL);

	private readonly RepeatedField<BPIILPDNIFM> LOMMLHFDEBO = new RepeatedField<BPIILPDNIFM>();

	[DebuggerNonUserCode]
	public static MessageParser<DHFJEJBKCFG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Rouge2PresetReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<BPIILPDNIFM> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public DHFJEJBKCFG()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(DHFJEJBKCFG FAGMGGJEEDO)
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
	public void MergeFrom(DHFJEJBKCFG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DHFJEJBKCFG);
	}

	public override RepeatedField<BPIILPDNIFM> GHMPEKMPECH()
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
	public DHFJEJBKCFG(DHFJEJBKCFG FAGMGGJEEDO)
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public DHFJEJBKCFG Clone()
	{
		return new DHFJEJBKCFG(this);
	}
}
