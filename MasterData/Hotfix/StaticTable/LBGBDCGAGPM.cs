using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LBGBDCGAGPM : global::LINLNMOMNGG<OLNHKKBPACK>, IMessage<LBGBDCGAGPM>, IMessage, IEquatable<LBGBDCGAGPM>, IDeepCloneable<LBGBDCGAGPM>
{
	private static readonly MessageParser<LBGBDCGAGPM> MMNJJHHIGGP = new MessageParser<LBGBDCGAGPM>(() => new LBGBDCGAGPM());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<OLNHKKBPACK> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, OLNHKKBPACK.IDHIIDONIOL);

	private readonly RepeatedField<OLNHKKBPACK> LOMMLHFDEBO = new RepeatedField<OLNHKKBPACK>();

	[DebuggerNonUserCode]
	public static MessageParser<LBGBDCGAGPM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyMagnetObjectReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<OLNHKKBPACK> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void MergeFrom(LBGBDCGAGPM FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public LBGBDCGAGPM Clone()
	{
		return new LBGBDCGAGPM(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public LBGBDCGAGPM(LBGBDCGAGPM FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LBGBDCGAGPM);
	}

	[DebuggerNonUserCode]
	public bool Equals(LBGBDCGAGPM FAGMGGJEEDO)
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
	public LBGBDCGAGPM()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	public override RepeatedField<OLNHKKBPACK> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
