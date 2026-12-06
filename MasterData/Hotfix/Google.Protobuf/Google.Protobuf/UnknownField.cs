using System;
using System.Collections.Generic;
using Google.Protobuf.Collections;

namespace Google.Protobuf;

internal sealed class UnknownField : Object
{
	private List<ulong> varintList;

	private List<uint> fixed32List;

	private List<ulong> fixed64List;

	private List<ByteString> lengthDelimitedList;

	private List<UnknownFieldSet> groupList;

	public UnknownField()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0x78*/;
	}

	public override bool Equals(object other)
	{
		if (this == other)
		{
			return true;
		}
		if (other is UnknownField unknownField && Lists.Equals<ulong>(varintList, unknownField.varintList) && Lists.Equals<uint>(fixed32List, unknownField.fixed32List) && Lists.Equals<ulong>(fixed64List, unknownField.fixed64List) && Lists.Equals<ByteString>(lengthDelimitedList, unknownField.lengthDelimitedList))
		{
			return Lists.Equals<UnknownFieldSet>(groupList, unknownField.groupList);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return ((((43 * 47 + Lists.GetHashCode<ulong>(varintList)) * 47 + Lists.GetHashCode<uint>(fixed32List)) * 47 + Lists.GetHashCode<ulong>(fixed64List)) * 47 + Lists.GetHashCode<ByteString>(lengthDelimitedList)) * 47 + Lists.GetHashCode<UnknownFieldSet>(groupList);
	}

	internal void WriteTo(int fieldNumber, ref WriteContext output)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		if (varintList != null)
		{
			Enumerator<ulong> enumerator = varintList.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					ulong current = enumerator.Current;
					output.WriteTag(fieldNumber, WireFormat.WireType.Varint);
					output.WriteUInt64(current);
				}
			}
			finally
			{
				((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
			}
		}
		if (fixed32List != null)
		{
			Enumerator<uint> enumerator2 = fixed32List.GetEnumerator();
			try
			{
				while (enumerator2.MoveNext())
				{
					uint current2 = enumerator2.Current;
					output.WriteTag(fieldNumber, WireFormat.WireType.Fixed32);
					output.WriteFixed32(current2);
				}
			}
			finally
			{
				((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
			}
		}
		if (fixed64List != null)
		{
			Enumerator<ulong> enumerator = fixed64List.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					ulong current3 = enumerator.Current;
					output.WriteTag(fieldNumber, WireFormat.WireType.Fixed64);
					output.WriteFixed64(current3);
				}
			}
			finally
			{
				((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
			}
		}
		if (lengthDelimitedList != null)
		{
			Enumerator<ByteString> enumerator3 = lengthDelimitedList.GetEnumerator();
			try
			{
				while (enumerator3.MoveNext())
				{
					ByteString current4 = enumerator3.Current;
					output.WriteTag(fieldNumber, WireFormat.WireType.LengthDelimited);
					output.WriteBytes(current4);
				}
			}
			finally
			{
				((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
			}
		}
		if (groupList == null)
		{
			return;
		}
		Enumerator<UnknownFieldSet> enumerator4 = groupList.GetEnumerator();
		try
		{
			while (enumerator4.MoveNext())
			{
				UnknownFieldSet current5 = enumerator4.Current;
				output.WriteTag(fieldNumber, WireFormat.WireType.StartGroup);
				current5.WriteTo(ref output);
				output.WriteTag(fieldNumber, WireFormat.WireType.EndGroup);
			}
		}
		finally
		{
			((IDisposable)enumerator4/*cast due to constrained. prefix*/).Dispose();
		}
	}

	internal int GetSerializedSize(int fieldNumber)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		if (varintList != null)
		{
			num += CodedOutputStream.ComputeTagSize(fieldNumber) * varintList.Count;
			Enumerator<ulong> enumerator = varintList.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					ulong current = enumerator.Current;
					num += CodedOutputStream.ComputeUInt64Size(current);
				}
			}
			finally
			{
				((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
			}
		}
		if (fixed32List != null)
		{
			num += CodedOutputStream.ComputeTagSize(fieldNumber) * fixed32List.Count;
			num += CodedOutputStream.ComputeFixed32Size(1u) * fixed32List.Count;
		}
		if (fixed64List != null)
		{
			num += CodedOutputStream.ComputeTagSize(fieldNumber) * fixed64List.Count;
			num += CodedOutputStream.ComputeFixed64Size(1uL) * fixed64List.Count;
		}
		if (lengthDelimitedList != null)
		{
			num += CodedOutputStream.ComputeTagSize(fieldNumber) * lengthDelimitedList.Count;
			Enumerator<ByteString> enumerator2 = lengthDelimitedList.GetEnumerator();
			try
			{
				while (enumerator2.MoveNext())
				{
					ByteString current2 = enumerator2.Current;
					num += CodedOutputStream.ComputeBytesSize(current2);
				}
			}
			finally
			{
				((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
			}
		}
		if (groupList != null)
		{
			num += CodedOutputStream.ComputeTagSize(fieldNumber) * 2 * groupList.Count;
			Enumerator<UnknownFieldSet> enumerator3 = groupList.GetEnumerator();
			try
			{
				while (enumerator3.MoveNext())
				{
					UnknownFieldSet current3 = enumerator3.Current;
					num += current3.CalculateSize();
				}
			}
			finally
			{
				((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
			}
		}
		return num;
	}

	internal UnknownField MergeFrom(UnknownField other)
	{
		varintList = AddAll<ulong>(varintList, (IList<ulong>)(object)other.varintList);
		fixed32List = AddAll<uint>(fixed32List, (IList<uint>)(object)other.fixed32List);
		fixed64List = AddAll<ulong>(fixed64List, (IList<ulong>)(object)other.fixed64List);
		lengthDelimitedList = AddAll<ByteString>(lengthDelimitedList, (IList<ByteString>)(object)other.lengthDelimitedList);
		groupList = AddAll<UnknownFieldSet>(groupList, (IList<UnknownFieldSet>)(object)other.groupList);
		return this;
	}

	private static List<T> AddAll<T>(List<T> current, IList<T> extras)
	{
		if (extras == null || ((ICollection<T>)(object)extras).Count == 0)
		{
			return current;
		}
		if (current == null)
		{
			current = new List<T>((IEnumerable<T>)(object)extras);
		}
		else
		{
			current.AddRange((IEnumerable<T>)(object)extras);
		}
		return current;
	}

	internal UnknownField AddVarint(ulong value)
	{
		varintList = Add(varintList, value);
		return this;
	}

	internal UnknownField AddFixed32(uint value)
	{
		fixed32List = Add(fixed32List, value);
		return this;
	}

	internal UnknownField AddFixed64(ulong value)
	{
		fixed64List = Add(fixed64List, value);
		return this;
	}

	internal UnknownField AddLengthDelimited(ByteString value)
	{
		lengthDelimitedList = Add(lengthDelimitedList, value);
		return this;
	}

	internal UnknownField AddGroup(UnknownFieldSet value)
	{
		groupList = Add(groupList, value);
		return this;
	}

	private static List<T> Add<T>(List<T> list, T value)
	{
		if (list == null)
		{
			list = new List<T>();
		}
		list.Add(value);
		return list;
	}
}
