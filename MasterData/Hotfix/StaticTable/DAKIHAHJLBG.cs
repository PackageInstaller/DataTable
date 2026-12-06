using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DAKIHAHJLBG : global::LINLNMOMNGG<IIBPPJJNLNI>, IMessage<DAKIHAHJLBG>, IMessage, IEquatable<DAKIHAHJLBG>, IDeepCloneable<DAKIHAHJLBG>
{
	private static readonly MessageParser<DAKIHAHJLBG> MMNJJHHIGGP = new MessageParser<DAKIHAHJLBG>(() => new DAKIHAHJLBG());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<IIBPPJJNLNI> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, IIBPPJJNLNI.IDHIIDONIOL);

	private readonly RepeatedField<IIBPPJJNLNI> LOMMLHFDEBO = new RepeatedField<IIBPPJJNLNI>();

	[DebuggerNonUserCode]
	public static MessageParser<DAKIHAHJLBG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SettingConfigReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<IIBPPJJNLNI> MDOEPDEILIN => LOMMLHFDEBO;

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
	public void MergeFrom(DAKIHAHJLBG FAGMGGJEEDO)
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

	public override RepeatedField<IIBPPJJNLNI> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public bool Equals(DAKIHAHJLBG FAGMGGJEEDO)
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
	public DAKIHAHJLBG Clone()
	{
		return new DAKIHAHJLBG(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DAKIHAHJLBG);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public DAKIHAHJLBG(DAKIHAHJLBG FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public DAKIHAHJLBG()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
