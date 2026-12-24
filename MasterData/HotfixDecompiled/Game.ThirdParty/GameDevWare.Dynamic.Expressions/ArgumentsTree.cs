namespace GameDevWare.Dynamic.Expressions
{
	public class ArgumentsTree : IDictionary<string, SyntaxTreeNode>, ICollection<KeyValuePair<string, SyntaxTreeNode>>, IEnumerable<KeyValuePair<string, SyntaxTreeNode>>, IEnumerable
	{
		public static readonly ArgumentsTree Empty = new ArgumentsTree();

		private readonly Dictionary<string, SyntaxTreeNode> innerDictionary;

		public ICollection<string> Keys => innerDictionary.Keys;

		public ICollection<SyntaxTreeNode> Values => innerDictionary.Values;

		public SyntaxTreeNode this[string key]
		{
			get
			{
				return innerDictionary[key];
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		public SyntaxTreeNode this[int position]
		{
			get
			{
				return innerDictionary[Constants.GetIndexAsString(position)];
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		public int Count => innerDictionary.Count;

		bool ICollection<KeyValuePair<string, SyntaxTreeNode>>.IsReadOnly => ((ICollection<KeyValuePair<string, SyntaxTreeNode>>)innerDictionary).IsReadOnly;

		private ArgumentsTree()
		{
			innerDictionary = new Dictionary<string, SyntaxTreeNode>();
		}

		public ArgumentsTree(Dictionary<string, SyntaxTreeNode> innerDictionary)
		{
			if (innerDictionary == null)
			{
				throw new ArgumentNullException("innerDictionary");
			}
			this.innerDictionary = innerDictionary;
		}

		void IDictionary<string, SyntaxTreeNode>.Add(string key, SyntaxTreeNode value)
		{
			throw new NotSupportedException();
		}

		public bool ContainsKey(string key)
		{
			return innerDictionary.ContainsKey(key);
		}

		public bool ContainsKey(int position)
		{
			return innerDictionary.ContainsKey(Constants.GetIndexAsString(position));
		}

		bool IDictionary<string, SyntaxTreeNode>.Remove(string key)
		{
			throw new NotSupportedException();
		}

		public bool TryGetValue(string key, out SyntaxTreeNode value)
		{
			return innerDictionary.TryGetValue(key, out value);
		}

		public bool TryGetValue(int position, out SyntaxTreeNode value)
		{
			return innerDictionary.TryGetValue(Constants.GetIndexAsString(position), out value);
		}

		void ICollection<KeyValuePair<string, SyntaxTreeNode>>.Add(KeyValuePair<string, SyntaxTreeNode> item)
		{
			throw new NotSupportedException();
		}

		void ICollection<KeyValuePair<string, SyntaxTreeNode>>.Clear()
		{
			throw new NotSupportedException();
		}

		bool ICollection<KeyValuePair<string, SyntaxTreeNode>>.Contains(KeyValuePair<string, SyntaxTreeNode> item)
		{
			return ((ICollection<KeyValuePair<string, SyntaxTreeNode>>)innerDictionary).Contains(item);
		}

		void ICollection<KeyValuePair<string, SyntaxTreeNode>>.CopyTo(KeyValuePair<string, SyntaxTreeNode>[] array, int arrayIndex)
		{
			((ICollection<KeyValuePair<string, SyntaxTreeNode>>)innerDictionary).CopyTo(array, arrayIndex);
		}

		bool ICollection<KeyValuePair<string, SyntaxTreeNode>>.Remove(KeyValuePair<string, SyntaxTreeNode> item)
		{
			return ((ICollection<KeyValuePair<string, SyntaxTreeNode>>)innerDictionary).Remove(item);
		}

		IEnumerator<KeyValuePair<string, SyntaxTreeNode>> IEnumerable<KeyValuePair<string, SyntaxTreeNode>>.GetEnumerator()
		{
			return ((IEnumerable<KeyValuePair<string, SyntaxTreeNode>>)innerDictionary).GetEnumerator();
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable)innerDictionary).GetEnumerator();
		}

		public override bool Equals(object obj)
		{
			return innerDictionary.Equals(obj);
		}

		public override int GetHashCode()
		{
			return innerDictionary.GetHashCode();
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (KeyValuePair<string, SyntaxTreeNode> item in innerDictionary)
			{
				stringBuilder.Append(item.Key).Append(": ").Append(item.Value.ToString())
					.Append(", ");
			}
			if (stringBuilder.Length > 2)
			{
				stringBuilder.Length -= 2;
			}
			return stringBuilder.ToString();
		}
	}
}
