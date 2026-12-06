using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HBPDKHFODPJ : global::LINLNMOMNGG<DONAABFPGAM>, IMessage<HBPDKHFODPJ>, IMessage, IEquatable<HBPDKHFODPJ>, IDeepCloneable<HBPDKHFODPJ>
{
	private static readonly MessageParser<HBPDKHFODPJ> MMNJJHHIGGP = new MessageParser<HBPDKHFODPJ>(() => new HBPDKHFODPJ());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<DONAABFPGAM> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, DONAABFPGAM.IDHIIDONIOL);

	private readonly RepeatedField<DONAABFPGAM> LOMMLHFDEBO = new RepeatedField<DONAABFPGAM>();

	[DebuggerNonUserCode]
	public static MessageParser<HBPDKHFODPJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsMapConfigReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<DONAABFPGAM> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public HBPDKHFODPJ Clone()
	{
		return new HBPDKHFODPJ(this);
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
	public HBPDKHFODPJ()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(HBPDKHFODPJ FAGMGGJEEDO)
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
	public void MergeFrom(HBPDKHFODPJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public HBPDKHFODPJ(HBPDKHFODPJ FAGMGGJEEDO)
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

	public override RepeatedField<DONAABFPGAM> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HBPDKHFODPJ);
	}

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
}
