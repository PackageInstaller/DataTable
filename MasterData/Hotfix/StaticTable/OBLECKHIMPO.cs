using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OBLECKHIMPO : global::LINLNMOMNGG<IDJMPNOMEDE>, IMessage<OBLECKHIMPO>, IMessage, IEquatable<OBLECKHIMPO>, IDeepCloneable<OBLECKHIMPO>
{
	private static readonly MessageParser<OBLECKHIMPO> MMNJJHHIGGP = new MessageParser<OBLECKHIMPO>(() => new OBLECKHIMPO());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<IDJMPNOMEDE> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, IDJMPNOMEDE.IDHIIDONIOL);

	private readonly RepeatedField<IDJMPNOMEDE> LOMMLHFDEBO = new RepeatedField<IDJMPNOMEDE>();

	[DebuggerNonUserCode]
	public static MessageParser<OBLECKHIMPO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsAttributePanelAbstractReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<IDJMPNOMEDE> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public OBLECKHIMPO Clone()
	{
		return new OBLECKHIMPO(this);
	}

	[DebuggerNonUserCode]
	public OBLECKHIMPO(OBLECKHIMPO FAGMGGJEEDO)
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
	public void MergeFrom(OBLECKHIMPO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public OBLECKHIMPO()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(OBLECKHIMPO FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OBLECKHIMPO);
	}

	public override RepeatedField<IDJMPNOMEDE> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}
}
