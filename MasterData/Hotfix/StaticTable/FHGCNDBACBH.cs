using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FHGCNDBACBH : global::LINLNMOMNGG<LKPNLJGDFAE>, IMessage<FHGCNDBACBH>, IMessage, IEquatable<FHGCNDBACBH>, IDeepCloneable<FHGCNDBACBH>
{
	private static readonly MessageParser<FHGCNDBACBH> MMNJJHHIGGP = new MessageParser<FHGCNDBACBH>(() => new FHGCNDBACBH());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<LKPNLJGDFAE> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, LKPNLJGDFAE.IDHIIDONIOL);

	private readonly RepeatedField<LKPNLJGDFAE> LOMMLHFDEBO = new RepeatedField<LKPNLJGDFAE>();

	[DebuggerNonUserCode]
	public static MessageParser<FHGCNDBACBH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SkillGroupReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<LKPNLJGDFAE> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public FHGCNDBACBH Clone()
	{
		return new FHGCNDBACBH(this);
	}

	[DebuggerNonUserCode]
	public FHGCNDBACBH()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FHGCNDBACBH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public FHGCNDBACBH(FHGCNDBACBH FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(FHGCNDBACBH FAGMGGJEEDO)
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
		return Equals(FAGMGGJEEDO as FHGCNDBACBH);
	}

	public override RepeatedField<LKPNLJGDFAE> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
}
