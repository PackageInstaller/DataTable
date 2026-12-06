using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NLPFDPJGAGJ : global::LINLNMOMNGG<DCHCJCDFFBN>, IMessage<NLPFDPJGAGJ>, IMessage, IEquatable<NLPFDPJGAGJ>, IDeepCloneable<NLPFDPJGAGJ>
{
	private static readonly MessageParser<NLPFDPJGAGJ> MMNJJHHIGGP = new MessageParser<NLPFDPJGAGJ>(() => new NLPFDPJGAGJ());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<DCHCJCDFFBN> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, DCHCJCDFFBN.IDHIIDONIOL);

	private readonly RepeatedField<DCHCJCDFFBN> LOMMLHFDEBO = new RepeatedField<DCHCJCDFFBN>();

	[DebuggerNonUserCode]
	public static MessageParser<NLPFDPJGAGJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => FeatureTargetFilterReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<DCHCJCDFFBN> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public NLPFDPJGAGJ()
	{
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

	public override RepeatedField<DCHCJCDFFBN> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NLPFDPJGAGJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(NLPFDPJGAGJ FAGMGGJEEDO)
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
	public NLPFDPJGAGJ Clone()
	{
		return new NLPFDPJGAGJ(this);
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NLPFDPJGAGJ);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public NLPFDPJGAGJ(NLPFDPJGAGJ FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}
}
