using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KFKLGBBCMFP : global::LINLNMOMNGG<OGOOFJDBDJC>, IMessage<KFKLGBBCMFP>, IMessage, IEquatable<KFKLGBBCMFP>, IDeepCloneable<KFKLGBBCMFP>
{
	private static readonly MessageParser<KFKLGBBCMFP> MMNJJHHIGGP = new MessageParser<KFKLGBBCMFP>(() => new KFKLGBBCMFP());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<OGOOFJDBDJC> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, OGOOFJDBDJC.IDHIIDONIOL);

	private readonly RepeatedField<OGOOFJDBDJC> LOMMLHFDEBO = new RepeatedField<OGOOFJDBDJC>();

	[DebuggerNonUserCode]
	public static MessageParser<KFKLGBBCMFP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BingoRewardReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<OGOOFJDBDJC> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public bool Equals(KFKLGBBCMFP FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KFKLGBBCMFP FAGMGGJEEDO)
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public KFKLGBBCMFP()
	{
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
	public KFKLGBBCMFP(KFKLGBBCMFP FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public KFKLGBBCMFP Clone()
	{
		return new KFKLGBBCMFP(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KFKLGBBCMFP);
	}

	public override RepeatedField<OGOOFJDBDJC> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
