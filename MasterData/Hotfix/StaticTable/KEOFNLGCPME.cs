using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KEOFNLGCPME : global::LINLNMOMNGG<JGGABICAJGB>, IMessage<KEOFNLGCPME>, IMessage, IEquatable<KEOFNLGCPME>, IDeepCloneable<KEOFNLGCPME>
{
	private static readonly MessageParser<KEOFNLGCPME> MMNJJHHIGGP = new MessageParser<KEOFNLGCPME>(() => new KEOFNLGCPME());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<JGGABICAJGB> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, JGGABICAJGB.IDHIIDONIOL);

	private readonly RepeatedField<JGGABICAJGB> LOMMLHFDEBO = new RepeatedField<JGGABICAJGB>();

	[DebuggerNonUserCode]
	public static MessageParser<KEOFNLGCPME> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => CardflipStageReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<JGGABICAJGB> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public KEOFNLGCPME(KEOFNLGCPME FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public KEOFNLGCPME()
	{
	}

	public override RepeatedField<JGGABICAJGB> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KEOFNLGCPME FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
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
	public KEOFNLGCPME Clone()
	{
		return new KEOFNLGCPME(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KEOFNLGCPME);
	}

	[DebuggerNonUserCode]
	public bool Equals(KEOFNLGCPME FAGMGGJEEDO)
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
