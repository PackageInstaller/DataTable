using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HOHFPGJIDJN : global::LINLNMOMNGG<JHODECBDOIH>, IMessage<HOHFPGJIDJN>, IMessage, IEquatable<HOHFPGJIDJN>, IDeepCloneable<HOHFPGJIDJN>
{
	private static readonly MessageParser<HOHFPGJIDJN> MMNJJHHIGGP = new MessageParser<HOHFPGJIDJN>(() => new HOHFPGJIDJN());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<JHODECBDOIH> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, JHODECBDOIH.IDHIIDONIOL);

	private readonly RepeatedField<JHODECBDOIH> LOMMLHFDEBO = new RepeatedField<JHODECBDOIH>();

	[DebuggerNonUserCode]
	public static MessageParser<HOHFPGJIDJN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ControlRoomExamineRewardReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<JHODECBDOIH> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public HOHFPGJIDJN Clone()
	{
		return new HOHFPGJIDJN(this);
	}

	public override RepeatedField<JHODECBDOIH> GHMPEKMPECH()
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
	public HOHFPGJIDJN(HOHFPGJIDJN FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(HOHFPGJIDJN FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HOHFPGJIDJN);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HOHFPGJIDJN FAGMGGJEEDO)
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
	public HOHFPGJIDJN()
	{
	}
}
