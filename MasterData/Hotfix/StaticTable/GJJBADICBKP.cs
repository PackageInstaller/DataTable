using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GJJBADICBKP : global::LINLNMOMNGG<FEBJFBJDNHE>, IMessage<GJJBADICBKP>, IMessage, IEquatable<GJJBADICBKP>, IDeepCloneable<GJJBADICBKP>
{
	private static readonly MessageParser<GJJBADICBKP> MMNJJHHIGGP = new MessageParser<GJJBADICBKP>(() => new GJJBADICBKP());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<FEBJFBJDNHE> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, FEBJFBJDNHE.IDHIIDONIOL);

	private readonly RepeatedField<FEBJFBJDNHE> LOMMLHFDEBO = new RepeatedField<FEBJFBJDNHE>();

	[DebuggerNonUserCode]
	public static MessageParser<GJJBADICBKP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MNgameDoodlejumpItemReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<FEBJFBJDNHE> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public GJJBADICBKP Clone()
	{
		return new GJJBADICBKP(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(GJJBADICBKP FAGMGGJEEDO)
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

	[DebuggerNonUserCode]
	public GJJBADICBKP(GJJBADICBKP FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GJJBADICBKP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public GJJBADICBKP()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GJJBADICBKP);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	public override RepeatedField<FEBJFBJDNHE> GHMPEKMPECH()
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}
}
