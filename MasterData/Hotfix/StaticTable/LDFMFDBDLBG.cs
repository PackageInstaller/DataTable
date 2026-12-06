using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LDFMFDBDLBG : global::LINLNMOMNGG<EHNKCJFKNHE>, IMessage<LDFMFDBDLBG>, IMessage, IEquatable<LDFMFDBDLBG>, IDeepCloneable<LDFMFDBDLBG>
{
	private static readonly MessageParser<LDFMFDBDLBG> MMNJJHHIGGP = new MessageParser<LDFMFDBDLBG>(() => new LDFMFDBDLBG());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<EHNKCJFKNHE> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, EHNKCJFKNHE.IDHIIDONIOL);

	private readonly RepeatedField<EHNKCJFKNHE> LOMMLHFDEBO = new RepeatedField<EHNKCJFKNHE>();

	[DebuggerNonUserCode]
	public static MessageParser<LDFMFDBDLBG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PartsTypeListReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<EHNKCJFKNHE> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<EHNKCJFKNHE> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LDFMFDBDLBG);
	}

	[DebuggerNonUserCode]
	public LDFMFDBDLBG Clone()
	{
		return new LDFMFDBDLBG(this);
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
	public void MergeFrom(LDFMFDBDLBG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public LDFMFDBDLBG()
	{
	}

	[DebuggerNonUserCode]
	public LDFMFDBDLBG(LDFMFDBDLBG FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(LDFMFDBDLBG FAGMGGJEEDO)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}
}
