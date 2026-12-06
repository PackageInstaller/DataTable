using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ANEOGKDCHMI : global::LINLNMOMNGG<LGBMNMMHLLL>, IMessage<ANEOGKDCHMI>, IMessage, IEquatable<ANEOGKDCHMI>, IDeepCloneable<ANEOGKDCHMI>
{
	private static readonly MessageParser<ANEOGKDCHMI> MMNJJHHIGGP = new MessageParser<ANEOGKDCHMI>(() => new ANEOGKDCHMI());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<LGBMNMMHLLL> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, LGBMNMMHLLL.IDHIIDONIOL);

	private readonly RepeatedField<LGBMNMMHLLL> LOMMLHFDEBO = new RepeatedField<LGBMNMMHLLL>();

	[DebuggerNonUserCode]
	public static MessageParser<ANEOGKDCHMI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ActivitySpReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<LGBMNMMHLLL> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public bool Equals(ANEOGKDCHMI FAGMGGJEEDO)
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
	public void MergeFrom(ANEOGKDCHMI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	public override RepeatedField<LGBMNMMHLLL> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ANEOGKDCHMI);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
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
	public ANEOGKDCHMI Clone()
	{
		return new ANEOGKDCHMI(this);
	}

	[DebuggerNonUserCode]
	public ANEOGKDCHMI()
	{
	}

	[DebuggerNonUserCode]
	public ANEOGKDCHMI(ANEOGKDCHMI FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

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
}
