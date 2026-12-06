using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LNBBEGCMBFF : global::LINLNMOMNGG<KCHHBJBMPMF>, IMessage<LNBBEGCMBFF>, IMessage, IEquatable<LNBBEGCMBFF>, IDeepCloneable<LNBBEGCMBFF>
{
	private static readonly MessageParser<LNBBEGCMBFF> MMNJJHHIGGP = new MessageParser<LNBBEGCMBFF>(() => new LNBBEGCMBFF());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<KCHHBJBMPMF> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, KCHHBJBMPMF.IDHIIDONIOL);

	private readonly RepeatedField<KCHHBJBMPMF> LOMMLHFDEBO = new RepeatedField<KCHHBJBMPMF>();

	[DebuggerNonUserCode]
	public static MessageParser<LNBBEGCMBFF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneExploreLevelReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<KCHHBJBMPMF> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<KCHHBJBMPMF> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public LNBBEGCMBFF Clone()
	{
		return new LNBBEGCMBFF(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LNBBEGCMBFF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public LNBBEGCMBFF(LNBBEGCMBFF FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LNBBEGCMBFF);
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
	public bool Equals(LNBBEGCMBFF FAGMGGJEEDO)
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
	public LNBBEGCMBFF()
	{
	}
}
