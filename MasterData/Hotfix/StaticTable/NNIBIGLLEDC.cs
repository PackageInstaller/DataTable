using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NNIBIGLLEDC : global::LINLNMOMNGG<GCHLLOOIEBA>, IMessage<NNIBIGLLEDC>, IMessage, IEquatable<NNIBIGLLEDC>, IDeepCloneable<NNIBIGLLEDC>
{
	private static readonly MessageParser<NNIBIGLLEDC> MMNJJHHIGGP = new MessageParser<NNIBIGLLEDC>(() => new NNIBIGLLEDC());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<GCHLLOOIEBA> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, GCHLLOOIEBA.IDHIIDONIOL);

	private readonly RepeatedField<GCHLLOOIEBA> LOMMLHFDEBO = new RepeatedField<GCHLLOOIEBA>();

	[DebuggerNonUserCode]
	public static MessageParser<NNIBIGLLEDC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GachaClothesRewardReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<GCHLLOOIEBA> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public NNIBIGLLEDC(NNIBIGLLEDC FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override RepeatedField<GCHLLOOIEBA> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NNIBIGLLEDC);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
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
	public NNIBIGLLEDC Clone()
	{
		return new NNIBIGLLEDC(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NNIBIGLLEDC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public NNIBIGLLEDC()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(NNIBIGLLEDC FAGMGGJEEDO)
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}
}
