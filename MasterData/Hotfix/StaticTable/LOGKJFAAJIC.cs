using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LOGKJFAAJIC : global::LINLNMOMNGG<OHDGMEALJJP>, IMessage<LOGKJFAAJIC>, IMessage, IEquatable<LOGKJFAAJIC>, IDeepCloneable<LOGKJFAAJIC>
{
	private static readonly MessageParser<LOGKJFAAJIC> MMNJJHHIGGP = new MessageParser<LOGKJFAAJIC>(() => new LOGKJFAAJIC());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<OHDGMEALJJP> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, OHDGMEALJJP.IDHIIDONIOL);

	private readonly RepeatedField<OHDGMEALJJP> LOMMLHFDEBO = new RepeatedField<OHDGMEALJJP>();

	[DebuggerNonUserCode]
	public static MessageParser<LOGKJFAAJIC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MerchantBaseReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<OHDGMEALJJP> MDOEPDEILIN => LOMMLHFDEBO;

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
	public LOGKJFAAJIC Clone()
	{
		return new LOGKJFAAJIC(this);
	}

	[DebuggerNonUserCode]
	public LOGKJFAAJIC()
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
	public LOGKJFAAJIC(LOGKJFAAJIC FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LOGKJFAAJIC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LOGKJFAAJIC);
	}

	[DebuggerNonUserCode]
	public bool Equals(LOGKJFAAJIC FAGMGGJEEDO)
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

	public override RepeatedField<OHDGMEALJJP> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
