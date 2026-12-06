using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HKDHCFEFMMM : global::LINLNMOMNGG<GFDAHGDBCJG>, IMessage<HKDHCFEFMMM>, IMessage, IEquatable<HKDHCFEFMMM>, IDeepCloneable<HKDHCFEFMMM>
{
	private static readonly MessageParser<HKDHCFEFMMM> MMNJJHHIGGP = new MessageParser<HKDHCFEFMMM>(() => new HKDHCFEFMMM());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<GFDAHGDBCJG> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, GFDAHGDBCJG.IDHIIDONIOL);

	private readonly RepeatedField<GFDAHGDBCJG> LOMMLHFDEBO = new RepeatedField<GFDAHGDBCJG>();

	[DebuggerNonUserCode]
	public static MessageParser<HKDHCFEFMMM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StageTaskReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<GFDAHGDBCJG> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public HKDHCFEFMMM()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public HKDHCFEFMMM(HKDHCFEFMMM FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HKDHCFEFMMM FAGMGGJEEDO)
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

	[DebuggerNonUserCode]
	public HKDHCFEFMMM Clone()
	{
		return new HKDHCFEFMMM(this);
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(HKDHCFEFMMM FAGMGGJEEDO)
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

	public override RepeatedField<GFDAHGDBCJG> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HKDHCFEFMMM);
	}
}
