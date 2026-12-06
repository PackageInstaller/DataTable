using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ONDEIBACFCL : global::LINLNMOMNGG<MHEOFOFLCLO>, IMessage<ONDEIBACFCL>, IMessage, IEquatable<ONDEIBACFCL>, IDeepCloneable<ONDEIBACFCL>
{
	private static readonly MessageParser<ONDEIBACFCL> MMNJJHHIGGP = new MessageParser<ONDEIBACFCL>(() => new ONDEIBACFCL());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<MHEOFOFLCLO> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, MHEOFOFLCLO.IDHIIDONIOL);

	private readonly RepeatedField<MHEOFOFLCLO> LOMMLHFDEBO = new RepeatedField<MHEOFOFLCLO>();

	[DebuggerNonUserCode]
	public static MessageParser<ONDEIBACFCL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AiGlobalReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<MHEOFOFLCLO> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ONDEIBACFCL);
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public ONDEIBACFCL()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ONDEIBACFCL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public ONDEIBACFCL(ONDEIBACFCL FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(ONDEIBACFCL FAGMGGJEEDO)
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
	public ONDEIBACFCL Clone()
	{
		return new ONDEIBACFCL(this);
	}

	public override RepeatedField<MHEOFOFLCLO> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
