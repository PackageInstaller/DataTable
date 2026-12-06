using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MGJELBEPEJB : global::LINLNMOMNGG<LEBGNEDFBJE>, IMessage<MGJELBEPEJB>, IMessage, IEquatable<MGJELBEPEJB>, IDeepCloneable<MGJELBEPEJB>
{
	private static readonly MessageParser<MGJELBEPEJB> MMNJJHHIGGP = new MessageParser<MGJELBEPEJB>(() => new MGJELBEPEJB());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<LEBGNEDFBJE> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, LEBGNEDFBJE.IDHIIDONIOL);

	private readonly RepeatedField<LEBGNEDFBJE> LOMMLHFDEBO = new RepeatedField<LEBGNEDFBJE>();

	[DebuggerNonUserCode]
	public static MessageParser<MGJELBEPEJB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EventWorldbossValueReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<LEBGNEDFBJE> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public bool Equals(MGJELBEPEJB FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MGJELBEPEJB);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MGJELBEPEJB FAGMGGJEEDO)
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

	public override RepeatedField<LEBGNEDFBJE> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public MGJELBEPEJB(MGJELBEPEJB FAGMGGJEEDO)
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

	[DebuggerNonUserCode]
	public MGJELBEPEJB()
	{
	}

	[DebuggerNonUserCode]
	public MGJELBEPEJB Clone()
	{
		return new MGJELBEPEJB(this);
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
