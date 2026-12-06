using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class POBBBEIFFNI : global::LINLNMOMNGG<ANMNJLEFDIB>, IMessage<POBBBEIFFNI>, IMessage, IEquatable<POBBBEIFFNI>, IDeepCloneable<POBBBEIFFNI>
{
	private static readonly MessageParser<POBBBEIFFNI> MMNJJHHIGGP = new MessageParser<POBBBEIFFNI>(() => new POBBBEIFFNI());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<ANMNJLEFDIB> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, ANMNJLEFDIB.IDHIIDONIOL);

	private readonly RepeatedField<ANMNJLEFDIB> LOMMLHFDEBO = new RepeatedField<ANMNJLEFDIB>();

	[DebuggerNonUserCode]
	public static MessageParser<POBBBEIFFNI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MissionAffixReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<ANMNJLEFDIB> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<ANMNJLEFDIB> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public POBBBEIFFNI Clone()
	{
		return new POBBBEIFFNI(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(POBBBEIFFNI FAGMGGJEEDO)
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
	public POBBBEIFFNI(POBBBEIFFNI FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public POBBBEIFFNI()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as POBBBEIFFNI);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
	public void MergeFrom(POBBBEIFFNI FAGMGGJEEDO)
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
}
