using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CKDCPBFNCML : global::LINLNMOMNGG<MFEFCINODBM>, IMessage<CKDCPBFNCML>, IMessage, IEquatable<CKDCPBFNCML>, IDeepCloneable<CKDCPBFNCML>
{
	private static readonly MessageParser<CKDCPBFNCML> MMNJJHHIGGP = new MessageParser<CKDCPBFNCML>(() => new CKDCPBFNCML());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<MFEFCINODBM> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, MFEFCINODBM.IDHIIDONIOL);

	private readonly RepeatedField<MFEFCINODBM> LOMMLHFDEBO = new RepeatedField<MFEFCINODBM>();

	[DebuggerNonUserCode]
	public static MessageParser<CKDCPBFNCML> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkTutorialGroupReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<MFEFCINODBM> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public CKDCPBFNCML Clone()
	{
		return new CKDCPBFNCML(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(CKDCPBFNCML FAGMGGJEEDO)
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
	public override string ToString()
	{
		return string.Empty;
	}

	public override RepeatedField<MFEFCINODBM> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CKDCPBFNCML);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CKDCPBFNCML FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public CKDCPBFNCML()
	{
	}

	[DebuggerNonUserCode]
	public CKDCPBFNCML(CKDCPBFNCML FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}
}
