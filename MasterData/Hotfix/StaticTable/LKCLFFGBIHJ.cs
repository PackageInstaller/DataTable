using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LKCLFFGBIHJ : global::LINLNMOMNGG<GPJHOIEDJGH>, IMessage<LKCLFFGBIHJ>, IMessage, IEquatable<LKCLFFGBIHJ>, IDeepCloneable<LKCLFFGBIHJ>
{
	private static readonly MessageParser<LKCLFFGBIHJ> MMNJJHHIGGP = new MessageParser<LKCLFFGBIHJ>(() => new LKCLFFGBIHJ());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<GPJHOIEDJGH> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, GPJHOIEDJGH.IDHIIDONIOL);

	private readonly RepeatedField<GPJHOIEDJGH> LOMMLHFDEBO = new RepeatedField<GPJHOIEDJGH>();

	[DebuggerNonUserCode]
	public static MessageParser<LKCLFFGBIHJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ItemTypeDescReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<GPJHOIEDJGH> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public bool Equals(LKCLFFGBIHJ FAGMGGJEEDO)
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
	public LKCLFFGBIHJ(LKCLFFGBIHJ FAGMGGJEEDO)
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
	public LKCLFFGBIHJ Clone()
	{
		return new LKCLFFGBIHJ(this);
	}

	[DebuggerNonUserCode]
	public LKCLFFGBIHJ()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LKCLFFGBIHJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LKCLFFGBIHJ FAGMGGJEEDO)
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

	public override RepeatedField<GPJHOIEDJGH> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
