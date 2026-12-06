using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KKDNOLDMLNM : global::LINLNMOMNGG<PENIFHEOPPG>, IMessage<KKDNOLDMLNM>, IMessage, IEquatable<KKDNOLDMLNM>, IDeepCloneable<KKDNOLDMLNM>
{
	private static readonly MessageParser<KKDNOLDMLNM> MMNJJHHIGGP = new MessageParser<KKDNOLDMLNM>(() => new KKDNOLDMLNM());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<PENIFHEOPPG> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, PENIFHEOPPG.IDHIIDONIOL);

	private readonly RepeatedField<PENIFHEOPPG> LOMMLHFDEBO = new RepeatedField<PENIFHEOPPG>();

	[DebuggerNonUserCode]
	public static MessageParser<KKDNOLDMLNM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AuditionMainReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<PENIFHEOPPG> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KKDNOLDMLNM);
	}

	[DebuggerNonUserCode]
	public KKDNOLDMLNM Clone()
	{
		return new KKDNOLDMLNM(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KKDNOLDMLNM FAGMGGJEEDO)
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
	public KKDNOLDMLNM(KKDNOLDMLNM FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public KKDNOLDMLNM()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(KKDNOLDMLNM FAGMGGJEEDO)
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

	public override RepeatedField<PENIFHEOPPG> GHMPEKMPECH()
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}
}
