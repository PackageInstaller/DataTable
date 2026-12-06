using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JNBGDEFFHIK : global::LINLNMOMNGG<DJFBOPHHNGG>, IMessage<JNBGDEFFHIK>, IMessage, IEquatable<JNBGDEFFHIK>, IDeepCloneable<JNBGDEFFHIK>
{
	private static readonly MessageParser<JNBGDEFFHIK> MMNJJHHIGGP = new MessageParser<JNBGDEFFHIK>(() => new JNBGDEFFHIK());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<DJFBOPHHNGG> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, DJFBOPHHNGG.IDHIIDONIOL);

	private readonly RepeatedField<DJFBOPHHNGG> LOMMLHFDEBO = new RepeatedField<DJFBOPHHNGG>();

	[DebuggerNonUserCode]
	public static MessageParser<JNBGDEFFHIK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovTeamAttributeGroupReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<DJFBOPHHNGG> MDOEPDEILIN => LOMMLHFDEBO;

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
	public JNBGDEFFHIK()
	{
	}

	public override RepeatedField<DJFBOPHHNGG> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public JNBGDEFFHIK Clone()
	{
		return new JNBGDEFFHIK(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(JNBGDEFFHIK FAGMGGJEEDO)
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JNBGDEFFHIK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JNBGDEFFHIK);
	}

	[DebuggerNonUserCode]
	public JNBGDEFFHIK(JNBGDEFFHIK FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}
}
