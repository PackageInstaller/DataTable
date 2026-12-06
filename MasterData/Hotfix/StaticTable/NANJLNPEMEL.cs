using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NANJLNPEMEL : global::LINLNMOMNGG<CHICGOEJHIL>, IMessage<NANJLNPEMEL>, IMessage, IEquatable<NANJLNPEMEL>, IDeepCloneable<NANJLNPEMEL>
{
	private static readonly MessageParser<NANJLNPEMEL> MMNJJHHIGGP = new MessageParser<NANJLNPEMEL>(() => new NANJLNPEMEL());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<CHICGOEJHIL> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, CHICGOEJHIL.IDHIIDONIOL);

	private readonly RepeatedField<CHICGOEJHIL> LOMMLHFDEBO = new RepeatedField<CHICGOEJHIL>();

	[DebuggerNonUserCode]
	public static MessageParser<NANJLNPEMEL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => TargetFailureConditionReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<CHICGOEJHIL> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<CHICGOEJHIL> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public NANJLNPEMEL()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NANJLNPEMEL);
	}

	[DebuggerNonUserCode]
	public bool Equals(NANJLNPEMEL FAGMGGJEEDO)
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
	public NANJLNPEMEL(NANJLNPEMEL FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public NANJLNPEMEL Clone()
	{
		return new NANJLNPEMEL(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NANJLNPEMEL FAGMGGJEEDO)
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
}
