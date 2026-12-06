using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JKGCDGCACHH : global::LINLNMOMNGG<ANBOEHADODB>, IMessage<JKGCDGCACHH>, IMessage, IEquatable<JKGCDGCACHH>, IDeepCloneable<JKGCDGCACHH>
{
	private static readonly MessageParser<JKGCDGCACHH> MMNJJHHIGGP = new MessageParser<JKGCDGCACHH>(() => new JKGCDGCACHH());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<ANBOEHADODB> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, ANBOEHADODB.IDHIIDONIOL);

	private readonly RepeatedField<ANBOEHADODB> LOMMLHFDEBO = new RepeatedField<ANBOEHADODB>();

	[DebuggerNonUserCode]
	public static MessageParser<JKGCDGCACHH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Rouge2EventUnlockReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<ANBOEHADODB> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public JKGCDGCACHH(JKGCDGCACHH FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JKGCDGCACHH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	public override RepeatedField<ANBOEHADODB> GHMPEKMPECH()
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
	public JKGCDGCACHH()
	{
	}

	[DebuggerNonUserCode]
	public JKGCDGCACHH Clone()
	{
		return new JKGCDGCACHH(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JKGCDGCACHH);
	}

	[DebuggerNonUserCode]
	public bool Equals(JKGCDGCACHH FAGMGGJEEDO)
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
}
