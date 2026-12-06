using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MGPMGDCOJBG : global::LINLNMOMNGG<GPHNCAAAFNL>, IMessage<MGPMGDCOJBG>, IMessage, IEquatable<MGPMGDCOJBG>, IDeepCloneable<MGPMGDCOJBG>
{
	private static readonly MessageParser<MGPMGDCOJBG> MMNJJHHIGGP = new MessageParser<MGPMGDCOJBG>(() => new MGPMGDCOJBG());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<GPHNCAAAFNL> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, GPHNCAAAFNL.IDHIIDONIOL);

	private readonly RepeatedField<GPHNCAAAFNL> LOMMLHFDEBO = new RepeatedField<GPHNCAAAFNL>();

	[DebuggerNonUserCode]
	public static MessageParser<MGPMGDCOJBG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsTrainingChaptersReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<GPHNCAAAFNL> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	public override RepeatedField<GPHNCAAAFNL> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public MGPMGDCOJBG Clone()
	{
		return new MGPMGDCOJBG(this);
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
	public bool Equals(MGPMGDCOJBG FAGMGGJEEDO)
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
	public MGPMGDCOJBG()
	{
	}

	[DebuggerNonUserCode]
	public MGPMGDCOJBG(MGPMGDCOJBG FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MGPMGDCOJBG);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MGPMGDCOJBG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}
}
