using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PEKPJCHAKFB : global::LINLNMOMNGG<MNOMEGOLNPK>, IMessage<PEKPJCHAKFB>, IMessage, IEquatable<PEKPJCHAKFB>, IDeepCloneable<PEKPJCHAKFB>
{
	private static readonly MessageParser<PEKPJCHAKFB> MMNJJHHIGGP = new MessageParser<PEKPJCHAKFB>(() => new PEKPJCHAKFB());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<MNOMEGOLNPK> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, MNOMEGOLNPK.IDHIIDONIOL);

	private readonly RepeatedField<MNOMEGOLNPK> LOMMLHFDEBO = new RepeatedField<MNOMEGOLNPK>();

	[DebuggerNonUserCode]
	public static MessageParser<PEKPJCHAKFB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyVoiceReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<MNOMEGOLNPK> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public PEKPJCHAKFB Clone()
	{
		return new PEKPJCHAKFB(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(PEKPJCHAKFB FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PEKPJCHAKFB);
	}

	public override RepeatedField<MNOMEGOLNPK> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public PEKPJCHAKFB(PEKPJCHAKFB FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PEKPJCHAKFB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public PEKPJCHAKFB()
	{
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
}
