using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class EIBHILKMGME : global::LINLNMOMNGG<PKCNNECNDJB>, IMessage<EIBHILKMGME>, IMessage, IEquatable<EIBHILKMGME>, IDeepCloneable<EIBHILKMGME>
{
	private static readonly MessageParser<EIBHILKMGME> MMNJJHHIGGP = new MessageParser<EIBHILKMGME>(() => new EIBHILKMGME());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<PKCNNECNDJB> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, PKCNNECNDJB.IDHIIDONIOL);

	private readonly RepeatedField<PKCNNECNDJB> LOMMLHFDEBO = new RepeatedField<PKCNNECNDJB>();

	[DebuggerNonUserCode]
	public static MessageParser<EIBHILKMGME> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovEnvConfigReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<PKCNNECNDJB> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public EIBHILKMGME()
	{
	}

	public override RepeatedField<PKCNNECNDJB> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public EIBHILKMGME Clone()
	{
		return new EIBHILKMGME(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EIBHILKMGME FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public EIBHILKMGME(EIBHILKMGME FAGMGGJEEDO)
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
	public bool Equals(EIBHILKMGME FAGMGGJEEDO)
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
		return Equals(FAGMGGJEEDO as EIBHILKMGME);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
