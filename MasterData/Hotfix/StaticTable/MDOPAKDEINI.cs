using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MDOPAKDEINI : global::LINLNMOMNGG<ONNGICEPHKK>, IMessage<MDOPAKDEINI>, IMessage, IEquatable<MDOPAKDEINI>, IDeepCloneable<MDOPAKDEINI>
{
	private static readonly MessageParser<MDOPAKDEINI> MMNJJHHIGGP = new MessageParser<MDOPAKDEINI>(() => new MDOPAKDEINI());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<ONNGICEPHKK> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, ONNGICEPHKK.IDHIIDONIOL);

	private readonly RepeatedField<ONNGICEPHKK> LOMMLHFDEBO = new RepeatedField<ONNGICEPHKK>();

	[DebuggerNonUserCode]
	public static MessageParser<MDOPAKDEINI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => WeaponPartAffixBankReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<ONNGICEPHKK> MDOEPDEILIN => LOMMLHFDEBO;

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
	public bool Equals(MDOPAKDEINI FAGMGGJEEDO)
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public MDOPAKDEINI()
	{
	}

	[DebuggerNonUserCode]
	public MDOPAKDEINI Clone()
	{
		return new MDOPAKDEINI(this);
	}

	public override RepeatedField<ONNGICEPHKK> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MDOPAKDEINI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public MDOPAKDEINI(MDOPAKDEINI FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MDOPAKDEINI);
	}
}
