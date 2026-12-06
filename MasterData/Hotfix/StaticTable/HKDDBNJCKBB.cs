using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HKDDBNJCKBB : global::LINLNMOMNGG<GLFPIJOPDDF>, IMessage<HKDDBNJCKBB>, IMessage, IEquatable<HKDDBNJCKBB>, IDeepCloneable<HKDDBNJCKBB>
{
	private static readonly MessageParser<HKDDBNJCKBB> MMNJJHHIGGP = new MessageParser<HKDDBNJCKBB>(() => new HKDDBNJCKBB());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<GLFPIJOPDDF> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, GLFPIJOPDDF.IDHIIDONIOL);

	private readonly RepeatedField<GLFPIJOPDDF> LOMMLHFDEBO = new RepeatedField<GLFPIJOPDDF>();

	[DebuggerNonUserCode]
	public static MessageParser<HKDDBNJCKBB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Rouge2PreciousPoolReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<GLFPIJOPDDF> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HKDDBNJCKBB);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HKDDBNJCKBB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public HKDDBNJCKBB()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(HKDDBNJCKBB FAGMGGJEEDO)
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
	public override string ToString()
	{
		return string.Empty;
	}

	public override RepeatedField<GLFPIJOPDDF> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public HKDDBNJCKBB Clone()
	{
		return new HKDDBNJCKBB(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public HKDDBNJCKBB(HKDDBNJCKBB FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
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
