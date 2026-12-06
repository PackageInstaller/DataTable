using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DFMHGEIGNLG : global::LINLNMOMNGG<MEMGECJLELN>, IMessage<DFMHGEIGNLG>, IMessage, IEquatable<DFMHGEIGNLG>, IDeepCloneable<DFMHGEIGNLG>
{
	private static readonly MessageParser<DFMHGEIGNLG> MMNJJHHIGGP = new MessageParser<DFMHGEIGNLG>(() => new DFMHGEIGNLG());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<MEMGECJLELN> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, MEMGECJLELN.IDHIIDONIOL);

	private readonly RepeatedField<MEMGECJLELN> LOMMLHFDEBO = new RepeatedField<MEMGECJLELN>();

	[DebuggerNonUserCode]
	public static MessageParser<DFMHGEIGNLG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => WeaponSkinEffectReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<MEMGECJLELN> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public DFMHGEIGNLG()
	{
	}

	[DebuggerNonUserCode]
	public DFMHGEIGNLG(DFMHGEIGNLG FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public DFMHGEIGNLG Clone()
	{
		return new DFMHGEIGNLG(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(DFMHGEIGNLG FAGMGGJEEDO)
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

	public override RepeatedField<MEMGECJLELN> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DFMHGEIGNLG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DFMHGEIGNLG);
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
}
