using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MPNFOIMJGBG : global::LINLNMOMNGG<BDCFJKENPMP>, IMessage<MPNFOIMJGBG>, IMessage, IEquatable<MPNFOIMJGBG>, IDeepCloneable<MPNFOIMJGBG>
{
	private static readonly MessageParser<MPNFOIMJGBG> MMNJJHHIGGP = new MessageParser<MPNFOIMJGBG>(() => new MPNFOIMJGBG());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<BDCFJKENPMP> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, BDCFJKENPMP.IDHIIDONIOL);

	private readonly RepeatedField<BDCFJKENPMP> LOMMLHFDEBO = new RepeatedField<BDCFJKENPMP>();

	[DebuggerNonUserCode]
	public static MessageParser<MPNFOIMJGBG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RougeRandomPoolReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<BDCFJKENPMP> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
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
	public bool Equals(MPNFOIMJGBG FAGMGGJEEDO)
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
	public MPNFOIMJGBG()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MPNFOIMJGBG);
	}

	[DebuggerNonUserCode]
	public MPNFOIMJGBG Clone()
	{
		return new MPNFOIMJGBG(this);
	}

	[DebuggerNonUserCode]
	public MPNFOIMJGBG(MPNFOIMJGBG FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	public override RepeatedField<BDCFJKENPMP> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MPNFOIMJGBG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}
}
