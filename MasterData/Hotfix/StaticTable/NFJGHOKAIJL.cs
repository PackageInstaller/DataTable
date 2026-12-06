using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NFJGHOKAIJL : global::LINLNMOMNGG<HAGNNMGHIFE>, IMessage<NFJGHOKAIJL>, IMessage, IEquatable<NFJGHOKAIJL>, IDeepCloneable<NFJGHOKAIJL>
{
	private static readonly MessageParser<NFJGHOKAIJL> MMNJJHHIGGP = new MessageParser<NFJGHOKAIJL>(() => new NFJGHOKAIJL());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<HAGNNMGHIFE> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, HAGNNMGHIFE.IDHIIDONIOL);

	private readonly RepeatedField<HAGNNMGHIFE> LOMMLHFDEBO = new RepeatedField<HAGNNMGHIFE>();

	[DebuggerNonUserCode]
	public static MessageParser<NFJGHOKAIJL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SimulationAutoReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<HAGNNMGHIFE> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public NFJGHOKAIJL Clone()
	{
		return new NFJGHOKAIJL(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(NFJGHOKAIJL FAGMGGJEEDO)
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
	public NFJGHOKAIJL()
	{
	}

	public override RepeatedField<HAGNNMGHIFE> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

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
	public NFJGHOKAIJL(NFJGHOKAIJL FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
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
	public void MergeFrom(NFJGHOKAIJL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NFJGHOKAIJL);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
