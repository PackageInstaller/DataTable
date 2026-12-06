using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CACAAOLCKLK : global::LINLNMOMNGG<MKJFLAFLMDG>, IMessage<CACAAOLCKLK>, IMessage, IEquatable<CACAAOLCKLK>, IDeepCloneable<CACAAOLCKLK>
{
	private static readonly MessageParser<CACAAOLCKLK> MMNJJHHIGGP = new MessageParser<CACAAOLCKLK>(() => new CACAAOLCKLK());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<MKJFLAFLMDG> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, MKJFLAFLMDG.IDHIIDONIOL);

	private readonly RepeatedField<MKJFLAFLMDG> LOMMLHFDEBO = new RepeatedField<MKJFLAFLMDG>();

	[DebuggerNonUserCode]
	public static MessageParser<CACAAOLCKLK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ActivityChessConfigReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<MKJFLAFLMDG> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void MergeFrom(CACAAOLCKLK FAGMGGJEEDO)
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

	[DebuggerNonUserCode]
	public CACAAOLCKLK()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(CACAAOLCKLK FAGMGGJEEDO)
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
	public CACAAOLCKLK(CACAAOLCKLK FAGMGGJEEDO)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public CACAAOLCKLK Clone()
	{
		return new CACAAOLCKLK(this);
	}

	public override RepeatedField<MKJFLAFLMDG> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CACAAOLCKLK);
	}
}
