using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BJMOCCEDDAK : global::LINLNMOMNGG<KCPJHJLMNHF>, IMessage<BJMOCCEDDAK>, IMessage, IEquatable<BJMOCCEDDAK>, IDeepCloneable<BJMOCCEDDAK>
{
	private static readonly MessageParser<BJMOCCEDDAK> MMNJJHHIGGP = new MessageParser<BJMOCCEDDAK>(() => new BJMOCCEDDAK());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<KCPJHJLMNHF> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, KCPJHJLMNHF.IDHIIDONIOL);

	private readonly RepeatedField<KCPJHJLMNHF> LOMMLHFDEBO = new RepeatedField<KCPJHJLMNHF>();

	[DebuggerNonUserCode]
	public static MessageParser<BJMOCCEDDAK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EventFreeSkinMainReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<KCPJHJLMNHF> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public BJMOCCEDDAK()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BJMOCCEDDAK);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BJMOCCEDDAK FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	public override RepeatedField<KCPJHJLMNHF> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public bool Equals(BJMOCCEDDAK FAGMGGJEEDO)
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
	public BJMOCCEDDAK(BJMOCCEDDAK FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public BJMOCCEDDAK Clone()
	{
		return new BJMOCCEDDAK(this);
	}
}
