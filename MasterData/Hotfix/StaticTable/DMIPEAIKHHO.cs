using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DMIPEAIKHHO : global::LINLNMOMNGG<CFEAMNMAPBE>, IMessage<DMIPEAIKHHO>, IMessage, IEquatable<DMIPEAIKHHO>, IDeepCloneable<DMIPEAIKHHO>
{
	private static readonly MessageParser<DMIPEAIKHHO> MMNJJHHIGGP = new MessageParser<DMIPEAIKHHO>(() => new DMIPEAIKHHO());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<CFEAMNMAPBE> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, CFEAMNMAPBE.IDHIIDONIOL);

	private readonly RepeatedField<CFEAMNMAPBE> LOMMLHFDEBO = new RepeatedField<CFEAMNMAPBE>();

	[DebuggerNonUserCode]
	public static MessageParser<DMIPEAIKHHO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Rouge2NodeTypeReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<CFEAMNMAPBE> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<CFEAMNMAPBE> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public DMIPEAIKHHO Clone()
	{
		return new DMIPEAIKHHO(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(DMIPEAIKHHO FAGMGGJEEDO)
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
		return Equals(FAGMGGJEEDO as DMIPEAIKHHO);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public DMIPEAIKHHO(DMIPEAIKHHO FAGMGGJEEDO)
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
	public DMIPEAIKHHO()
	{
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
	public void MergeFrom(DMIPEAIKHHO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}
}
