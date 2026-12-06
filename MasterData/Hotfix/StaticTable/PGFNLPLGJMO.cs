using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PGFNLPLGJMO : global::LINLNMOMNGG<FKDNMALGPJJ>, IMessage<PGFNLPLGJMO>, IMessage, IEquatable<PGFNLPLGJMO>, IDeepCloneable<PGFNLPLGJMO>
{
	private static readonly MessageParser<PGFNLPLGJMO> MMNJJHHIGGP = new MessageParser<PGFNLPLGJMO>(() => new PGFNLPLGJMO());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<FKDNMALGPJJ> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, FKDNMALGPJJ.IDHIIDONIOL);

	private readonly RepeatedField<FKDNMALGPJJ> LOMMLHFDEBO = new RepeatedField<FKDNMALGPJJ>();

	[DebuggerNonUserCode]
	public static MessageParser<PGFNLPLGJMO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => CharacterAvgReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<FKDNMALGPJJ> MDOEPDEILIN => LOMMLHFDEBO;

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
	public PGFNLPLGJMO()
	{
	}

	[DebuggerNonUserCode]
	public PGFNLPLGJMO(PGFNLPLGJMO FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public PGFNLPLGJMO Clone()
	{
		return new PGFNLPLGJMO(this);
	}

	public override RepeatedField<FKDNMALGPJJ> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PGFNLPLGJMO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PGFNLPLGJMO);
	}

	[DebuggerNonUserCode]
	public bool Equals(PGFNLPLGJMO FAGMGGJEEDO)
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
}
