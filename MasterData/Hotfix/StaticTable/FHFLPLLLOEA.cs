using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FHFLPLLLOEA : global::LINLNMOMNGG<PMEKFDPHGHF>, IMessage<FHFLPLLLOEA>, IMessage, IEquatable<FHFLPLLLOEA>, IDeepCloneable<FHFLPLLLOEA>
{
	private static readonly MessageParser<FHFLPLLLOEA> MMNJJHHIGGP = new MessageParser<FHFLPLLLOEA>(() => new FHFLPLLLOEA());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<PMEKFDPHGHF> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, PMEKFDPHGHF.IDHIIDONIOL);

	private readonly RepeatedField<PMEKFDPHGHF> LOMMLHFDEBO = new RepeatedField<PMEKFDPHGHF>();

	[DebuggerNonUserCode]
	public static MessageParser<FHFLPLLLOEA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EventSigninAnniversaryRewardsReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<PMEKFDPHGHF> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public FHFLPLLLOEA()
	{
	}

	[DebuggerNonUserCode]
	public FHFLPLLLOEA(FHFLPLLLOEA FAGMGGJEEDO)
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(FHFLPLLLOEA FAGMGGJEEDO)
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
	public FHFLPLLLOEA Clone()
	{
		return new FHFLPLLLOEA(this);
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
	public void MergeFrom(FHFLPLLLOEA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FHFLPLLLOEA);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	public override RepeatedField<PMEKFDPHGHF> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
