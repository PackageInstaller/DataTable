using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IGKOBIDPGDO : global::LINLNMOMNGG<DPIALEGEHPC>, IMessage<IGKOBIDPGDO>, IMessage, IEquatable<IGKOBIDPGDO>, IDeepCloneable<IGKOBIDPGDO>
{
	private static readonly MessageParser<IGKOBIDPGDO> MMNJJHHIGGP = new MessageParser<IGKOBIDPGDO>(() => new IGKOBIDPGDO());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<DPIALEGEHPC> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, DPIALEGEHPC.IDHIIDONIOL);

	private readonly RepeatedField<DPIALEGEHPC> LOMMLHFDEBO = new RepeatedField<DPIALEGEHPC>();

	[DebuggerNonUserCode]
	public static MessageParser<IGKOBIDPGDO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RougeMapLayerReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<DPIALEGEHPC> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IGKOBIDPGDO);
	}

	[DebuggerNonUserCode]
	public IGKOBIDPGDO Clone()
	{
		return new IGKOBIDPGDO(this);
	}

	public override RepeatedField<DPIALEGEHPC> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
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
	public bool Equals(IGKOBIDPGDO FAGMGGJEEDO)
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IGKOBIDPGDO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public IGKOBIDPGDO()
	{
	}

	[DebuggerNonUserCode]
	public IGKOBIDPGDO(IGKOBIDPGDO FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}
}
