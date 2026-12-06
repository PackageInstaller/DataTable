using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class AEBAIJDMIDG : global::LINLNMOMNGG<OKIMLLFDIBM>, IMessage<AEBAIJDMIDG>, IMessage, IEquatable<AEBAIJDMIDG>, IDeepCloneable<AEBAIJDMIDG>
{
	private static readonly MessageParser<AEBAIJDMIDG> MMNJJHHIGGP = new MessageParser<AEBAIJDMIDG>(() => new AEBAIJDMIDG());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<OKIMLLFDIBM> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, OKIMLLFDIBM.IDHIIDONIOL);

	private readonly RepeatedField<OKIMLLFDIBM> LOMMLHFDEBO = new RepeatedField<OKIMLLFDIBM>();

	[DebuggerNonUserCode]
	public static MessageParser<AEBAIJDMIDG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Rouge2PreciousReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<OKIMLLFDIBM> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public AEBAIJDMIDG(AEBAIJDMIDG FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AEBAIJDMIDG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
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
	public bool Equals(AEBAIJDMIDG FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AEBAIJDMIDG);
	}

	public override RepeatedField<OKIMLLFDIBM> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public AEBAIJDMIDG Clone()
	{
		return new AEBAIJDMIDG(this);
	}

	[DebuggerNonUserCode]
	public AEBAIJDMIDG()
	{
	}
}
