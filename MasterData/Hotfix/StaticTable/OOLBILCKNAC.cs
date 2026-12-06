using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OOLBILCKNAC : global::LINLNMOMNGG<PBFNPOOBGGK>, IMessage<OOLBILCKNAC>, IMessage, IEquatable<OOLBILCKNAC>, IDeepCloneable<OOLBILCKNAC>
{
	private static readonly MessageParser<OOLBILCKNAC> MMNJJHHIGGP = new MessageParser<OOLBILCKNAC>(() => new OOLBILCKNAC());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<PBFNPOOBGGK> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, PBFNPOOBGGK.IDHIIDONIOL);

	private readonly RepeatedField<PBFNPOOBGGK> LOMMLHFDEBO = new RepeatedField<PBFNPOOBGGK>();

	[DebuggerNonUserCode]
	public static MessageParser<OOLBILCKNAC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyCookDineTypeCReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<PBFNPOOBGGK> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public bool Equals(OOLBILCKNAC FAGMGGJEEDO)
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
	public OOLBILCKNAC(OOLBILCKNAC FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OOLBILCKNAC);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OOLBILCKNAC FAGMGGJEEDO)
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public OOLBILCKNAC Clone()
	{
		return new OOLBILCKNAC(this);
	}

	[DebuggerNonUserCode]
	public OOLBILCKNAC()
	{
	}

	public override RepeatedField<PBFNPOOBGGK> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
