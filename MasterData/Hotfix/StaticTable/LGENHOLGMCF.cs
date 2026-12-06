using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LGENHOLGMCF : global::LINLNMOMNGG<KOKMIIMEEHO>, IMessage<LGENHOLGMCF>, IMessage, IEquatable<LGENHOLGMCF>, IDeepCloneable<LGENHOLGMCF>
{
	private static readonly MessageParser<LGENHOLGMCF> MMNJJHHIGGP = new MessageParser<LGENHOLGMCF>(() => new LGENHOLGMCF());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<KOKMIIMEEHO> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, KOKMIIMEEHO.IDHIIDONIOL);

	private readonly RepeatedField<KOKMIIMEEHO> LOMMLHFDEBO = new RepeatedField<KOKMIIMEEHO>();

	[DebuggerNonUserCode]
	public static MessageParser<LGENHOLGMCF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AuditionParameterReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<KOKMIIMEEHO> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public LGENHOLGMCF()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LGENHOLGMCF);
	}

	[DebuggerNonUserCode]
	public bool Equals(LGENHOLGMCF FAGMGGJEEDO)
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

	public override RepeatedField<KOKMIIMEEHO> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public LGENHOLGMCF(LGENHOLGMCF FAGMGGJEEDO)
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
	public LGENHOLGMCF Clone()
	{
		return new LGENHOLGMCF(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LGENHOLGMCF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}
}
