using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OMCHNGPAFFJ : global::LINLNMOMNGG<PFAGGKHJGMB>, IMessage<OMCHNGPAFFJ>, IMessage, IEquatable<OMCHNGPAFFJ>, IDeepCloneable<OMCHNGPAFFJ>
{
	private static readonly MessageParser<OMCHNGPAFFJ> MMNJJHHIGGP = new MessageParser<OMCHNGPAFFJ>(() => new OMCHNGPAFFJ());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<PFAGGKHJGMB> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, PFAGGKHJGMB.IDHIIDONIOL);

	private readonly RepeatedField<PFAGGKHJGMB> LOMMLHFDEBO = new RepeatedField<PFAGGKHJGMB>();

	[DebuggerNonUserCode]
	public static MessageParser<OMCHNGPAFFJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AdvancedTrainingReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<PFAGGKHJGMB> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public OMCHNGPAFFJ()
	{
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

	public override RepeatedField<PFAGGKHJGMB> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public bool Equals(OMCHNGPAFFJ FAGMGGJEEDO)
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
	public OMCHNGPAFFJ Clone()
	{
		return new OMCHNGPAFFJ(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OMCHNGPAFFJ);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OMCHNGPAFFJ FAGMGGJEEDO)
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
	public OMCHNGPAFFJ(OMCHNGPAFFJ FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}
}
