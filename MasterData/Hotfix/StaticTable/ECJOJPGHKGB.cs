using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ECJOJPGHKGB : global::LINLNMOMNGG<EAGPBEKLDOI>, IMessage<ECJOJPGHKGB>, IMessage, IEquatable<ECJOJPGHKGB>, IDeepCloneable<ECJOJPGHKGB>
{
	private static readonly MessageParser<ECJOJPGHKGB> MMNJJHHIGGP = new MessageParser<ECJOJPGHKGB>(() => new ECJOJPGHKGB());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<EAGPBEKLDOI> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, EAGPBEKLDOI.IDHIIDONIOL);

	private readonly RepeatedField<EAGPBEKLDOI> LOMMLHFDEBO = new RepeatedField<EAGPBEKLDOI>();

	[DebuggerNonUserCode]
	public static MessageParser<ECJOJPGHKGB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BattleShieldReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<EAGPBEKLDOI> MDOEPDEILIN => LOMMLHFDEBO;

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
	public bool Equals(ECJOJPGHKGB FAGMGGJEEDO)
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

	public override RepeatedField<EAGPBEKLDOI> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ECJOJPGHKGB);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public ECJOJPGHKGB()
	{
	}

	[DebuggerNonUserCode]
	public ECJOJPGHKGB Clone()
	{
		return new ECJOJPGHKGB(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ECJOJPGHKGB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public ECJOJPGHKGB(ECJOJPGHKGB FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}
}
