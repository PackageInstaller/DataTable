using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GMPCMLEJBAI : global::LINLNMOMNGG<DHFFBIKGGHF>, IMessage<GMPCMLEJBAI>, IMessage, IEquatable<GMPCMLEJBAI>, IDeepCloneable<GMPCMLEJBAI>
{
	private static readonly MessageParser<GMPCMLEJBAI> MMNJJHHIGGP = new MessageParser<GMPCMLEJBAI>(() => new GMPCMLEJBAI());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<DHFFBIKGGHF> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, DHFFBIKGGHF.IDHIIDONIOL);

	private readonly RepeatedField<DHFFBIKGGHF> LOMMLHFDEBO = new RepeatedField<DHFFBIKGGHF>();

	[DebuggerNonUserCode]
	public static MessageParser<GMPCMLEJBAI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildwarMonsterReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<DHFFBIKGGHF> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void MergeFrom(GMPCMLEJBAI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GMPCMLEJBAI);
	}

	[DebuggerNonUserCode]
	public GMPCMLEJBAI()
	{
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(GMPCMLEJBAI FAGMGGJEEDO)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public GMPCMLEJBAI Clone()
	{
		return new GMPCMLEJBAI(this);
	}

	[DebuggerNonUserCode]
	public GMPCMLEJBAI(GMPCMLEJBAI FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	public override RepeatedField<DHFFBIKGGHF> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
