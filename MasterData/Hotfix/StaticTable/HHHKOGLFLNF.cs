using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HHHKOGLFLNF : global::LINLNMOMNGG<KPCANHPENPG>, IMessage<HHHKOGLFLNF>, IMessage, IEquatable<HHHKOGLFLNF>, IDeepCloneable<HHHKOGLFLNF>
{
	private static readonly MessageParser<HHHKOGLFLNF> MMNJJHHIGGP = new MessageParser<HHHKOGLFLNF>(() => new HHHKOGLFLNF());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<KPCANHPENPG> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, KPCANHPENPG.IDHIIDONIOL);

	private readonly RepeatedField<KPCANHPENPG> LOMMLHFDEBO = new RepeatedField<KPCANHPENPG>();

	[DebuggerNonUserCode]
	public static MessageParser<HHHKOGLFLNF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => TpsshootEnemyExtraUpReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<KPCANHPENPG> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<KPCANHPENPG> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public HHHKOGLFLNF Clone()
	{
		return new HHHKOGLFLNF(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HHHKOGLFLNF);
	}

	[DebuggerNonUserCode]
	public bool Equals(HHHKOGLFLNF FAGMGGJEEDO)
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

	[DebuggerNonUserCode]
	public HHHKOGLFLNF()
	{
	}

	[DebuggerNonUserCode]
	public HHHKOGLFLNF(HHHKOGLFLNF FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HHHKOGLFLNF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
