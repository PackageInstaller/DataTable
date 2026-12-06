using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GGMHOPIDBCC : global::LINLNMOMNGG<CELCLPAAJAN>, IMessage<GGMHOPIDBCC>, IMessage, IEquatable<GGMHOPIDBCC>, IDeepCloneable<GGMHOPIDBCC>
{
	private static readonly MessageParser<GGMHOPIDBCC> MMNJJHHIGGP = new MessageParser<GGMHOPIDBCC>(() => new GGMHOPIDBCC());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<CELCLPAAJAN> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, CELCLPAAJAN.IDHIIDONIOL);

	private readonly RepeatedField<CELCLPAAJAN> LOMMLHFDEBO = new RepeatedField<CELCLPAAJAN>();

	[DebuggerNonUserCode]
	public static MessageParser<GGMHOPIDBCC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ProductRecommendByProductReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<CELCLPAAJAN> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GGMHOPIDBCC);
	}

	[DebuggerNonUserCode]
	public GGMHOPIDBCC(GGMHOPIDBCC FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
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
	public bool Equals(GGMHOPIDBCC FAGMGGJEEDO)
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
	public GGMHOPIDBCC Clone()
	{
		return new GGMHOPIDBCC(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GGMHOPIDBCC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	public override RepeatedField<CELCLPAAJAN> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
	public GGMHOPIDBCC()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}
}
