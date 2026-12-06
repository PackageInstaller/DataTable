using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NMIDAIHGBMD : global::LINLNMOMNGG<BPHOCOGDIAA>, IMessage<NMIDAIHGBMD>, IMessage, IEquatable<NMIDAIHGBMD>, IDeepCloneable<NMIDAIHGBMD>
{
	private static readonly MessageParser<NMIDAIHGBMD> MMNJJHHIGGP = new MessageParser<NMIDAIHGBMD>(() => new NMIDAIHGBMD());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<BPHOCOGDIAA> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, BPHOCOGDIAA.IDHIIDONIOL);

	private readonly RepeatedField<BPHOCOGDIAA> LOMMLHFDEBO = new RepeatedField<BPHOCOGDIAA>();

	[DebuggerNonUserCode]
	public static MessageParser<NMIDAIHGBMD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsMapNameReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<BPHOCOGDIAA> MDOEPDEILIN => LOMMLHFDEBO;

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
	public NMIDAIHGBMD Clone()
	{
		return new NMIDAIHGBMD(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NMIDAIHGBMD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public NMIDAIHGBMD(NMIDAIHGBMD FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NMIDAIHGBMD);
	}

	[DebuggerNonUserCode]
	public NMIDAIHGBMD()
	{
	}

	public override RepeatedField<BPHOCOGDIAA> GHMPEKMPECH()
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(NMIDAIHGBMD FAGMGGJEEDO)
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
