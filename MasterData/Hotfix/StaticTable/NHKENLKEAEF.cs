using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NHKENLKEAEF : global::LINLNMOMNGG<CFMCIDKJKGP>, IMessage<NHKENLKEAEF>, IMessage, IEquatable<NHKENLKEAEF>, IDeepCloneable<NHKENLKEAEF>
{
	private static readonly MessageParser<NHKENLKEAEF> MMNJJHHIGGP = new MessageParser<NHKENLKEAEF>(() => new NHKENLKEAEF());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<CFMCIDKJKGP> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, CFMCIDKJKGP.IDHIIDONIOL);

	private readonly RepeatedField<CFMCIDKJKGP> LOMMLHFDEBO = new RepeatedField<CFMCIDKJKGP>();

	[DebuggerNonUserCode]
	public static MessageParser<NHKENLKEAEF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GunPresetGroupPropertyReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<CFMCIDKJKGP> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public NHKENLKEAEF Clone()
	{
		return new NHKENLKEAEF(this);
	}

	[DebuggerNonUserCode]
	public NHKENLKEAEF(NHKENLKEAEF FAGMGGJEEDO)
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NHKENLKEAEF);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public NHKENLKEAEF()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NHKENLKEAEF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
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
	public bool Equals(NHKENLKEAEF FAGMGGJEEDO)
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

	public override RepeatedField<CFMCIDKJKGP> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
