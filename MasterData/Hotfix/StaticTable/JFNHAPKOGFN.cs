using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JFNHAPKOGFN : global::LINLNMOMNGG<EJBPLFHNFGL>, IMessage<JFNHAPKOGFN>, IMessage, IEquatable<JFNHAPKOGFN>, IDeepCloneable<JFNHAPKOGFN>
{
	private static readonly MessageParser<JFNHAPKOGFN> MMNJJHHIGGP = new MessageParser<JFNHAPKOGFN>(() => new JFNHAPKOGFN());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<EJBPLFHNFGL> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, EJBPLFHNFGL.IDHIIDONIOL);

	private readonly RepeatedField<EJBPLFHNFGL> LOMMLHFDEBO = new RepeatedField<EJBPLFHNFGL>();

	[DebuggerNonUserCode]
	public static MessageParser<JFNHAPKOGFN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneEthnicRewardGroupReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<EJBPLFHNFGL> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public JFNHAPKOGFN()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JFNHAPKOGFN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JFNHAPKOGFN);
	}

	[DebuggerNonUserCode]
	public JFNHAPKOGFN(JFNHAPKOGFN FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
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
	public JFNHAPKOGFN Clone()
	{
		return new JFNHAPKOGFN(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(JFNHAPKOGFN FAGMGGJEEDO)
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

	public override RepeatedField<EJBPLFHNFGL> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
