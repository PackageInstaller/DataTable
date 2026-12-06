using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DHDPIBMFAAB : global::LINLNMOMNGG<LKABKKBJFDM>, IMessage<DHDPIBMFAAB>, IMessage, IEquatable<DHDPIBMFAAB>, IDeepCloneable<DHDPIBMFAAB>
{
	private static readonly MessageParser<DHDPIBMFAAB> MMNJJHHIGGP = new MessageParser<DHDPIBMFAAB>(() => new DHDPIBMFAAB());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<LKABKKBJFDM> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, LKABKKBJFDM.IDHIIDONIOL);

	private readonly RepeatedField<LKABKKBJFDM> LOMMLHFDEBO = new RepeatedField<LKABKKBJFDM>();

	[DebuggerNonUserCode]
	public static MessageParser<DHDPIBMFAAB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MasterEntryReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<LKABKKBJFDM> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public DHDPIBMFAAB(DHDPIBMFAAB FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DHDPIBMFAAB FAGMGGJEEDO)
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
	public bool Equals(DHDPIBMFAAB FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DHDPIBMFAAB);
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

	public override RepeatedField<LKABKKBJFDM> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public DHDPIBMFAAB Clone()
	{
		return new DHDPIBMFAAB(this);
	}

	[DebuggerNonUserCode]
	public DHDPIBMFAAB()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}
}
