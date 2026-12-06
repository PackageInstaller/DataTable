using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NDDELPFLBGF : global::LINLNMOMNGG<GBOLMMHBEND>, IMessage<NDDELPFLBGF>, IMessage, IEquatable<NDDELPFLBGF>, IDeepCloneable<NDDELPFLBGF>
{
	private static readonly MessageParser<NDDELPFLBGF> MMNJJHHIGGP = new MessageParser<NDDELPFLBGF>(() => new NDDELPFLBGF());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<GBOLMMHBEND> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, GBOLMMHBEND.IDHIIDONIOL);

	private readonly RepeatedField<GBOLMMHBEND> LOMMLHFDEBO = new RepeatedField<GBOLMMHBEND>();

	[DebuggerNonUserCode]
	public static MessageParser<NDDELPFLBGF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ItemFastOpenGroupReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<GBOLMMHBEND> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NDDELPFLBGF);
	}

	public override RepeatedField<GBOLMMHBEND> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public bool Equals(NDDELPFLBGF FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public NDDELPFLBGF()
	{
	}

	[DebuggerNonUserCode]
	public NDDELPFLBGF Clone()
	{
		return new NDDELPFLBGF(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NDDELPFLBGF FAGMGGJEEDO)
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public NDDELPFLBGF(NDDELPFLBGF FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}
}
