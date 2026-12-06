using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IDPJEEGIPNL : global::LINLNMOMNGG<EJDJPKPAIMI>, IMessage<IDPJEEGIPNL>, IMessage, IEquatable<IDPJEEGIPNL>, IDeepCloneable<IDPJEEGIPNL>
{
	private static readonly MessageParser<IDPJEEGIPNL> MMNJJHHIGGP = new MessageParser<IDPJEEGIPNL>(() => new IDPJEEGIPNL());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<EJDJPKPAIMI> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, EJDJPKPAIMI.IDHIIDONIOL);

	private readonly RepeatedField<EJDJPKPAIMI> LOMMLHFDEBO = new RepeatedField<EJDJPKPAIMI>();

	[DebuggerNonUserCode]
	public static MessageParser<IDPJEEGIPNL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => UniteRotateMissionReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<EJDJPKPAIMI> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IDPJEEGIPNL);
	}

	[DebuggerNonUserCode]
	public IDPJEEGIPNL Clone()
	{
		return new IDPJEEGIPNL(this);
	}

	[DebuggerNonUserCode]
	public IDPJEEGIPNL()
	{
	}

	[DebuggerNonUserCode]
	public IDPJEEGIPNL(IDPJEEGIPNL FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	public override RepeatedField<EJDJPKPAIMI> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
	public void MergeFrom(IDPJEEGIPNL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(IDPJEEGIPNL FAGMGGJEEDO)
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
}
