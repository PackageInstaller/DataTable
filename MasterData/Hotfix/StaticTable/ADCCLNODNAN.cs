using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ADCCLNODNAN : global::LINLNMOMNGG<IMDEJPDABIO>, IMessage<ADCCLNODNAN>, IMessage, IEquatable<ADCCLNODNAN>, IDeepCloneable<ADCCLNODNAN>
{
	private static readonly MessageParser<ADCCLNODNAN> MMNJJHHIGGP = new MessageParser<ADCCLNODNAN>(() => new ADCCLNODNAN());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<IMDEJPDABIO> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, IMDEJPDABIO.IDHIIDONIOL);

	private readonly RepeatedField<IMDEJPDABIO> LOMMLHFDEBO = new RepeatedField<IMDEJPDABIO>();

	[DebuggerNonUserCode]
	public static MessageParser<ADCCLNODNAN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => TpsshootRecoilReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<IMDEJPDABIO> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void MergeFrom(ADCCLNODNAN FAGMGGJEEDO)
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
		return Equals(FAGMGGJEEDO as ADCCLNODNAN);
	}

	[DebuggerNonUserCode]
	public ADCCLNODNAN(ADCCLNODNAN FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	public override RepeatedField<IMDEJPDABIO> GHMPEKMPECH()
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

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public ADCCLNODNAN Clone()
	{
		return new ADCCLNODNAN(this);
	}

	[DebuggerNonUserCode]
	public ADCCLNODNAN()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(ADCCLNODNAN FAGMGGJEEDO)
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
}
