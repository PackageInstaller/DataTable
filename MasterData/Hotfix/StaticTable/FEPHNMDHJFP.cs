using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FEPHNMDHJFP : global::LINLNMOMNGG<JMINGAJMBJK>, IMessage<FEPHNMDHJFP>, IMessage, IEquatable<FEPHNMDHJFP>, IDeepCloneable<FEPHNMDHJFP>
{
	private static readonly MessageParser<FEPHNMDHJFP> MMNJJHHIGGP = new MessageParser<FEPHNMDHJFP>(() => new FEPHNMDHJFP());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<JMINGAJMBJK> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, JMINGAJMBJK.IDHIIDONIOL);

	private readonly RepeatedField<JMINGAJMBJK> LOMMLHFDEBO = new RepeatedField<JMINGAJMBJK>();

	[DebuggerNonUserCode]
	public static MessageParser<FEPHNMDHJFP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StspEffectReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<JMINGAJMBJK> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public FEPHNMDHJFP()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FEPHNMDHJFP);
	}

	[DebuggerNonUserCode]
	public FEPHNMDHJFP Clone()
	{
		return new FEPHNMDHJFP(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public FEPHNMDHJFP(FEPHNMDHJFP FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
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
	public void MergeFrom(FEPHNMDHJFP FAGMGGJEEDO)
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(FEPHNMDHJFP FAGMGGJEEDO)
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

	public override RepeatedField<JMINGAJMBJK> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
