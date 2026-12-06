using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MPCOKEIKMHB : global::LINLNMOMNGG<LGBEIKFFNKC>, IMessage<MPCOKEIKMHB>, IMessage, IEquatable<MPCOKEIKMHB>, IDeepCloneable<MPCOKEIKMHB>
{
	private static readonly MessageParser<MPCOKEIKMHB> MMNJJHHIGGP = new MessageParser<MPCOKEIKMHB>(() => new MPCOKEIKMHB());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<LGBEIKFFNKC> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, LGBEIKFFNKC.IDHIIDONIOL);

	private readonly RepeatedField<LGBEIKFFNKC> LOMMLHFDEBO = new RepeatedField<LGBEIKFFNKC>();

	[DebuggerNonUserCode]
	public static MessageParser<MPCOKEIKMHB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => UavAdvanceReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<LGBEIKFFNKC> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MPCOKEIKMHB);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public MPCOKEIKMHB(MPCOKEIKMHB FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public MPCOKEIKMHB()
	{
	}

	[DebuggerNonUserCode]
	public MPCOKEIKMHB Clone()
	{
		return new MPCOKEIKMHB(this);
	}

	public override RepeatedField<LGBEIKFFNKC> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public bool Equals(MPCOKEIKMHB FAGMGGJEEDO)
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
	public void MergeFrom(MPCOKEIKMHB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}
}
