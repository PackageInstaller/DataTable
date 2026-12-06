using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CBDCBDFAGAB : global::LINLNMOMNGG<MAKNBBCPLMP>, IMessage<CBDCBDFAGAB>, IMessage, IEquatable<CBDCBDFAGAB>, IDeepCloneable<CBDCBDFAGAB>
{
	private static readonly MessageParser<CBDCBDFAGAB> MMNJJHHIGGP = new MessageParser<CBDCBDFAGAB>(() => new CBDCBDFAGAB());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<MAKNBBCPLMP> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, MAKNBBCPLMP.IDHIIDONIOL);

	private readonly RepeatedField<MAKNBBCPLMP> LOMMLHFDEBO = new RepeatedField<MAKNBBCPLMP>();

	[DebuggerNonUserCode]
	public static MessageParser<CBDCBDFAGAB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsWeaponModDurReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<MAKNBBCPLMP> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void MergeFrom(CBDCBDFAGAB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public CBDCBDFAGAB(CBDCBDFAGAB FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CBDCBDFAGAB);
	}

	public override RepeatedField<MAKNBBCPLMP> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public CBDCBDFAGAB Clone()
	{
		return new CBDCBDFAGAB(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(CBDCBDFAGAB FAGMGGJEEDO)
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

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public CBDCBDFAGAB()
	{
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
}
