using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class EAJICFAFDMB : global::LINLNMOMNGG<OIFHFMNFNNJ>, IMessage<EAJICFAFDMB>, IMessage, IEquatable<EAJICFAFDMB>, IDeepCloneable<EAJICFAFDMB>
{
	private static readonly MessageParser<EAJICFAFDMB> MMNJJHHIGGP = new MessageParser<EAJICFAFDMB>(() => new EAJICFAFDMB());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<OIFHFMNFNNJ> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, OIFHFMNFNNJ.IDHIIDONIOL);

	private readonly RepeatedField<OIFHFMNFNNJ> LOMMLHFDEBO = new RepeatedField<OIFHFMNFNNJ>();

	[DebuggerNonUserCode]
	public static MessageParser<EAJICFAFDMB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsAttributeFloatingReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<OIFHFMNFNNJ> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public EAJICFAFDMB(EAJICFAFDMB FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EAJICFAFDMB);
	}

	[DebuggerNonUserCode]
	public EAJICFAFDMB Clone()
	{
		return new EAJICFAFDMB(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(EAJICFAFDMB FAGMGGJEEDO)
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public EAJICFAFDMB()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EAJICFAFDMB FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	public override RepeatedField<OIFHFMNFNNJ> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
