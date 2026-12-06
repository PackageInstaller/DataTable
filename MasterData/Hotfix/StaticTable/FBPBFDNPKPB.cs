using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FBPBFDNPKPB : global::LINLNMOMNGG<NCLILAPECHC>, IMessage<FBPBFDNPKPB>, IMessage, IEquatable<FBPBFDNPKPB>, IDeepCloneable<FBPBFDNPKPB>
{
	private static readonly MessageParser<FBPBFDNPKPB> MMNJJHHIGGP = new MessageParser<FBPBFDNPKPB>(() => new FBPBFDNPKPB());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<NCLILAPECHC> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, NCLILAPECHC.IDHIIDONIOL);

	private readonly RepeatedField<NCLILAPECHC> LOMMLHFDEBO = new RepeatedField<NCLILAPECHC>();

	[DebuggerNonUserCode]
	public static MessageParser<FBPBFDNPKPB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ActivityCarLevelReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<NCLILAPECHC> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public FBPBFDNPKPB(FBPBFDNPKPB FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(FBPBFDNPKPB FAGMGGJEEDO)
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

	public override RepeatedField<NCLILAPECHC> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public FBPBFDNPKPB()
	{
	}

	[DebuggerNonUserCode]
	public FBPBFDNPKPB Clone()
	{
		return new FBPBFDNPKPB(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FBPBFDNPKPB FAGMGGJEEDO)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FBPBFDNPKPB);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}
}
