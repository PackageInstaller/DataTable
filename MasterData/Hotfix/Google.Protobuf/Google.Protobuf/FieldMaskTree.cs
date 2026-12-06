using System;
using System.Collections;
using System.Collections.Generic;
using Google.Protobuf.Reflection;
using Google.Protobuf.WellKnownTypes;

namespace Google.Protobuf;

internal sealed class FieldMaskTree : Object
{
	internal sealed class Node : Object
	{
		public Dictionary<string, Node> Children { get; } = new Dictionary<string, Node>();
	}

	private const char FIELD_PATH_SEPARATOR = '.';

	private readonly Node root = new Node();

	public FieldMaskTree()
	{
	}

	public FieldMaskTree(FieldMask mask)
	{
		MergeFromFieldMask(mask);
	}

	public override string ToString()
	{
		return ((Object)ToFieldMask()).ToString();
	}

	public FieldMaskTree AddFieldPath(string path)
	{
		string[] array = path.Split((char[])(object)new Char[1] { (Char)46 });
		if (array.Length == 0)
		{
			return this;
		}
		Node node = root;
		bool flag = false;
		string[] array2 = array;
		Node node2 = default;
		foreach (string text in array2)
		{
			if (!flag && node != root && node.Children.Count == 0)
			{
				return this;
			}
			if (!node.Children.TryGetValue(text, ref node2))
			{
				flag = true;
				node2 = new Node();
				node.Children.Add(text, node2);
			}
			node = node2;
		}
		node.Children.Clear();
		return this;
	}

	public FieldMaskTree MergeFromFieldMask(FieldMask mask)
	{
		IEnumerator<string> enumerator = mask.Paths.GetEnumerator();
		try
		{
			while (((IEnumerator)enumerator).MoveNext())
			{
				string current = enumerator.Current;
				AddFieldPath(current);
			}
			return this;
		}
		finally
		{
			if (enumerator != null)
			{
				((IDisposable)enumerator).Dispose();
			}
		}
	}

	public FieldMask ToFieldMask()
	{
		FieldMask fieldMask = new FieldMask();
		if (root.Children.Count != 0)
		{
			List<string> val = new List<string>();
			GetFieldPaths(root, "", val);
			fieldMask.Paths.AddRange((IEnumerable<string>)(object)val);
		}
		return fieldMask;
	}

	private void GetFieldPaths(Node node, string path, List<string> paths)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		if (node.Children.Count == 0)
		{
			paths.Add(path);
			return;
		}
		Enumerator<string, Node> enumerator = node.Children.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				KeyValuePair<string, Node> current = enumerator.Current;
				string path2 = ((path.Length == 0) ? current.Key : String.Concat(path, ".", current.Key));
				GetFieldPaths(current.Value, path2, paths);
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
	}

	public void IntersectFieldPath(string path, FieldMaskTree output)
	{
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		if (root.Children.Count == 0)
		{
			return;
		}
		string[] array = path.Split((char[])(object)new Char[1] { (Char)46 });
		if (array.Length == 0)
		{
			return;
		}
		Node node = root;
		string[] array2 = array;
		foreach (string text in array2)
		{
			if (node != root && node.Children.Count == 0)
			{
				output.AddFieldPath(path);
				return;
			}
			if (!node.Children.TryGetValue(text, ref node))
			{
				return;
			}
		}
		List<string> val = new List<string>();
		GetFieldPaths(node, path, val);
		Enumerator<string> enumerator = val.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				string current = enumerator.Current;
				output.AddFieldPath(current);
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
	}

	public void Merge(IMessage source, IMessage destination, FieldMask.MergeOptions options)
	{
		if (source.Descriptor != destination.Descriptor)
		{
			throw new InvalidProtocolBufferException("Cannot merge messages of different types.");
		}
		if (root.Children.Count != 0)
		{
			Merge(root, "", source, destination, options);
		}
	}

	private void Merge(Node node, string path, IMessage source, IMessage destination, FieldMask.MergeOptions options)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Expected Obj, but got Unknown
		if (source.Descriptor != destination.Descriptor)
		{
			throw new InvalidProtocolBufferException(String.Format("source ({0}) and destination ({1}) descriptor must be equal", (object)source.Descriptor, (object)destination.Descriptor));
		}
		MessageDescriptor descriptor = source.Descriptor;
		Enumerator<string, Node> enumerator = node.Children.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				KeyValuePair<string, Node> current = enumerator.Current;
				FieldDescriptor fieldDescriptor = descriptor.FindFieldByName(current.Key);
				if (fieldDescriptor == null)
				{
					continue;
				}
				if (current.Value.Children.Count != 0)
				{
					if (fieldDescriptor.IsRepeated || fieldDescriptor.FieldType != FieldType.Message)
					{
						continue;
					}
					object value = fieldDescriptor.Accessor.GetValue(source);
					object obj = fieldDescriptor.Accessor.GetValue(destination);
					if (value != null || obj != null)
					{
						if (obj == null)
						{
							obj = fieldDescriptor.MessageType.Parser.CreateTemplate();
							fieldDescriptor.Accessor.SetValue(destination, obj);
						}
						string path2 = ((path.Length == 0) ? current.Key : String.Concat(path, ".", current.Key));
						Merge(current.Value, path2, (IMessage)value, (IMessage)obj, options);
					}
					continue;
				}
				if (fieldDescriptor.IsRepeated)
				{
					if (options.ReplaceRepeatedFields)
					{
						fieldDescriptor.Accessor.Clear(destination);
					}
					IList val = (IList)fieldDescriptor.Accessor.GetValue(source);
					IList val2 = (IList)fieldDescriptor.Accessor.GetValue(destination);
					IEnumerator enumerator2 = ((IEnumerable)val).GetEnumerator();
					try
					{
						while (enumerator2.MoveNext())
						{
							object current2 = enumerator2.Current;
							val2.Add(current2);
						}
					}
					finally
					{
						IDisposable val3 = (IDisposable)(object)((enumerator2 is IDisposable) ? enumerator2 : null);
						if (val3 != null)
						{
							val3.Dispose();
						}
					}
					continue;
				}
				object value2 = fieldDescriptor.Accessor.GetValue(source);
				if (fieldDescriptor.FieldType == FieldType.Message)
				{
					if (options.ReplaceMessageFields)
					{
						if (value2 == null)
						{
							fieldDescriptor.Accessor.Clear(destination);
						}
						else
						{
							fieldDescriptor.Accessor.SetValue(destination, value2);
						}
					}
					else if (value2 != null)
					{
						ByteString data = ((IMessage)value2).ToByteString();
						IMessage message = (IMessage)fieldDescriptor.Accessor.GetValue(destination);
						if (message != null)
						{
							message.MergeFrom(data);
						}
						else
						{
							fieldDescriptor.Accessor.SetValue(destination, fieldDescriptor.MessageType.Parser.ParseFrom(data));
						}
					}
				}
				else if (value2 != null || !options.ReplacePrimitiveFields)
				{
					fieldDescriptor.Accessor.SetValue(destination, value2);
				}
				else
				{
					fieldDescriptor.Accessor.Clear(destination);
				}
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
	}
}
