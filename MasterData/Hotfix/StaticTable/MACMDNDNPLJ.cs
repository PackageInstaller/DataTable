using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MACMDNDNPLJ : global::LINLNMOMNGG<BGHLHDGGANB>, IMessage<MACMDNDNPLJ>, IMessage, IEquatable<MACMDNDNPLJ>, IDeepCloneable<MACMDNDNPLJ>
{
	private static readonly MessageParser<MACMDNDNPLJ> MMNJJHHIGGP = new MessageParser<MACMDNDNPLJ>(() => new MACMDNDNPLJ());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<BGHLHDGGANB> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, BGHLHDGGANB.IDHIIDONIOL);

	private readonly RepeatedField<BGHLHDGGANB> LOMMLHFDEBO = new RepeatedField<BGHLHDGGANB>();

	[DebuggerNonUserCode]
	public static MessageParser<MACMDNDNPLJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => CharacterDailyReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<BGHLHDGGANB> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<BGHLHDGGANB> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
	public MACMDNDNPLJ()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MACMDNDNPLJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public MACMDNDNPLJ Clone()
	{
		return new MACMDNDNPLJ(this);
	}

	[DebuggerNonUserCode]
	public MACMDNDNPLJ(MACMDNDNPLJ FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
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
	public bool Equals(MACMDNDNPLJ FAGMGGJEEDO)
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
		return Equals(FAGMGGJEEDO as MACMDNDNPLJ);
	}
}
