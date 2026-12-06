using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GHGAEJNEFOD : global::LINLNMOMNGG<HPLOMHJAPFK>, IMessage<GHGAEJNEFOD>, IMessage, IEquatable<GHGAEJNEFOD>, IDeepCloneable<GHGAEJNEFOD>
{
	private static readonly MessageParser<GHGAEJNEFOD> MMNJJHHIGGP = new MessageParser<GHGAEJNEFOD>(() => new GHGAEJNEFOD());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<HPLOMHJAPFK> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, HPLOMHJAPFK.IDHIIDONIOL);

	private readonly RepeatedField<HPLOMHJAPFK> LOMMLHFDEBO = new RepeatedField<HPLOMHJAPFK>();

	[DebuggerNonUserCode]
	public static MessageParser<GHGAEJNEFOD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LevelPressReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<HPLOMHJAPFK> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public GHGAEJNEFOD Clone()
	{
		return new GHGAEJNEFOD(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public GHGAEJNEFOD()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GHGAEJNEFOD FAGMGGJEEDO)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GHGAEJNEFOD);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public GHGAEJNEFOD(GHGAEJNEFOD FAGMGGJEEDO)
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

	public override RepeatedField<HPLOMHJAPFK> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public bool Equals(GHGAEJNEFOD FAGMGGJEEDO)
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
