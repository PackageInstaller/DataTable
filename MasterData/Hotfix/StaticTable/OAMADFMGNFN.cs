using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OAMADFMGNFN : global::LINLNMOMNGG<BPKFPDPPKMO>, IMessage<OAMADFMGNFN>, IMessage, IEquatable<OAMADFMGNFN>, IDeepCloneable<OAMADFMGNFN>
{
	private static readonly MessageParser<OAMADFMGNFN> MMNJJHHIGGP = new MessageParser<OAMADFMGNFN>(() => new OAMADFMGNFN());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<BPKFPDPPKMO> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, BPKFPDPPKMO.IDHIIDONIOL);

	private readonly RepeatedField<BPKFPDPPKMO> LOMMLHFDEBO = new RepeatedField<BPKFPDPPKMO>();

	[DebuggerNonUserCode]
	public static MessageParser<OAMADFMGNFN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GunWeaponTipsReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<BPKFPDPPKMO> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(OAMADFMGNFN FAGMGGJEEDO)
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
	public OAMADFMGNFN()
	{
	}

	[DebuggerNonUserCode]
	public OAMADFMGNFN Clone()
	{
		return new OAMADFMGNFN(this);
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OAMADFMGNFN);
	}

	[DebuggerNonUserCode]
	public OAMADFMGNFN(OAMADFMGNFN FAGMGGJEEDO)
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
	public void MergeFrom(OAMADFMGNFN FAGMGGJEEDO)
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

	public override RepeatedField<BPKFPDPPKMO> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
