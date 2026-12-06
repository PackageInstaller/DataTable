using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FKGINLPEMPI : global::LINLNMOMNGG<ADBJHPNIGOK>, IMessage<FKGINLPEMPI>, IMessage, IEquatable<FKGINLPEMPI>, IDeepCloneable<FKGINLPEMPI>
{
	private static readonly MessageParser<FKGINLPEMPI> MMNJJHHIGGP = new MessageParser<FKGINLPEMPI>(() => new FKGINLPEMPI());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<ADBJHPNIGOK> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, ADBJHPNIGOK.IDHIIDONIOL);

	private readonly RepeatedField<ADBJHPNIGOK> LOMMLHFDEBO = new RepeatedField<ADBJHPNIGOK>();

	[DebuggerNonUserCode]
	public static MessageParser<FKGINLPEMPI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GeopoliticalTaskParameterReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<ADBJHPNIGOK> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public FKGINLPEMPI(FKGINLPEMPI FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public FKGINLPEMPI()
	{
	}

	[DebuggerNonUserCode]
	public FKGINLPEMPI Clone()
	{
		return new FKGINLPEMPI(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FKGINLPEMPI FAGMGGJEEDO)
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
	public bool Equals(FKGINLPEMPI FAGMGGJEEDO)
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
		return Equals(FAGMGGJEEDO as FKGINLPEMPI);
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

	public override RepeatedField<ADBJHPNIGOK> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}
}
