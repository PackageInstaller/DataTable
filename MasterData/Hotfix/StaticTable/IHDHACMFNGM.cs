using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IHDHACMFNGM : global::LINLNMOMNGG<PNLFMPHBADK>, IMessage<IHDHACMFNGM>, IMessage, IEquatable<IHDHACMFNGM>, IDeepCloneable<IHDHACMFNGM>
{
	private static readonly MessageParser<IHDHACMFNGM> MMNJJHHIGGP = new MessageParser<IHDHACMFNGM>(() => new IHDHACMFNGM());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<PNLFMPHBADK> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, PNLFMPHBADK.IDHIIDONIOL);

	private readonly RepeatedField<PNLFMPHBADK> LOMMLHFDEBO = new RepeatedField<PNLFMPHBADK>();

	[DebuggerNonUserCode]
	public static MessageParser<IHDHACMFNGM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Rouge2ChipBuildShowReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<PNLFMPHBADK> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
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

	[DebuggerNonUserCode]
	public IHDHACMFNGM Clone()
	{
		return new IHDHACMFNGM(this);
	}

	[DebuggerNonUserCode]
	public IHDHACMFNGM()
	{
	}

	[DebuggerNonUserCode]
	public IHDHACMFNGM(IHDHACMFNGM FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	public override RepeatedField<PNLFMPHBADK> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public bool Equals(IHDHACMFNGM FAGMGGJEEDO)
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
		return Equals(FAGMGGJEEDO as IHDHACMFNGM);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IHDHACMFNGM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}
}
