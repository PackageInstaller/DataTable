using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FGHBLIBLALB : global::LINLNMOMNGG<AHJIMGAIABH>, IMessage<FGHBLIBLALB>, IMessage, IEquatable<FGHBLIBLALB>, IDeepCloneable<FGHBLIBLALB>
{
	private static readonly MessageParser<FGHBLIBLALB> MMNJJHHIGGP = new MessageParser<FGHBLIBLALB>(() => new FGHBLIBLALB());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<AHJIMGAIABH> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, AHJIMGAIABH.IDHIIDONIOL);

	private readonly RepeatedField<AHJIMGAIABH> LOMMLHFDEBO = new RepeatedField<AHJIMGAIABH>();

	[DebuggerNonUserCode]
	public static MessageParser<FGHBLIBLALB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BattleDictionaryReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<AHJIMGAIABH> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FGHBLIBLALB);
	}

	[DebuggerNonUserCode]
	public bool Equals(FGHBLIBLALB FAGMGGJEEDO)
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
	public FGHBLIBLALB()
	{
	}

	[DebuggerNonUserCode]
	public FGHBLIBLALB Clone()
	{
		return new FGHBLIBLALB(this);
	}

	[DebuggerNonUserCode]
	public FGHBLIBLALB(FGHBLIBLALB FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FGHBLIBLALB FAGMGGJEEDO)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override RepeatedField<AHJIMGAIABH> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
