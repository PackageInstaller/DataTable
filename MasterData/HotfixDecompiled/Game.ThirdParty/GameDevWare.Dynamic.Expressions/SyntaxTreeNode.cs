namespace GameDevWare.Dynamic.Expressions
{
	public class SyntaxTreeNode : IDictionary<string, object>, ICollection<KeyValuePair<string, object>>, IEnumerable<KeyValuePair<string, object>>, IEnumerable, ILineInfo
	{
		private readonly Dictionary<string, object> innerDictionary;

		public ICollection<string> Keys => innerDictionary.Keys;

		public ICollection<object> Values => innerDictionary.Values;

		public object this[string key]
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

		public int Count => innerDictionary.Count;

		bool ICollection<KeyValuePair<string, object>>.IsReadOnly => ((ICollection<KeyValuePair<string, object>>)innerDictionary).IsReadOnly;

		public SyntaxTreeNode(IDictionary<string, object> node)
		{
			innerDictionary = PrepareNode(node);
		}

		private static Dictionary<string, object> PrepareNode(IDictionary<string, object> node)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>(node.Count);
			foreach (KeyValuePair<string, object> item in node)
			{
				if (item.Value is IDictionary<string, object> && !(item.Value is SyntaxTreeNode))
				{
					dictionary[item.Key] = new SyntaxTreeNode((IDictionary<string, object>)item.Value);
				}
				else
				{
					dictionary[item.Key] = item.Value;
				}
			}
			return dictionary;
		}

		public T GetValueOrDefault<T>(string key, T defaultValue = default(T))
		{
			object value = null;
			T val = default;
			if (!TryGetValue(key, out value) || !(value is T result))
			{
				return defaultValue;
			}
			return result;
		}

		internal string GetExpressionType(bool throwOnError)
		{
			object value = null;
			if (!TryGetValue("expressionType", out value) || !(value is string))
			{
				if (throwOnError)
				{
					throw new ExpressionParserException(string.Format(Resources.EXCEPTION_BIND_MISSINGATTRONNODE, "expressionType", GetExpressionType(throwOnError: true)), this);
				}
				return null;
			}
			return (string)value;
		}

		internal object GetTypeName(bool throwOnError)
		{
			object value = null;
			if (!TryGetValue("type", out value) || (!(value is string) && !(value is SyntaxTreeNode)))
			{
				throw new ExpressionParserException(string.Format(Resources.EXCEPTION_BIND_MISSINGATTRONNODE, "type", GetExpressionType(throwOnError: true)), this);
			}
			return value;
		}

		internal object GetValue(bool throwOnError)
		{
			object value = null;
			if (!TryGetValue("value", out value))
			{
				throw new ExpressionParserException(string.Format(Resources.EXCEPTION_BIND_MISSINGATTRONNODE, "value", GetExpressionType(throwOnError: true), this));
			}
			return value;
		}

		internal SyntaxTreeNode GetExpression(bool throwOnError)
		{
			return GetExpression("expression", throwOnError);
		}

		private SyntaxTreeNode GetExpression(string attributeName, bool throwOnError)
		{
			object value = null;
			if (!TryGetValue(attributeName, out value) || value == null || !(value is SyntaxTreeNode))
			{
				if (throwOnError)
				{
					throw new ExpressionParserException(string.Format(Resources.EXCEPTION_BIND_MISSINGATTRONNODE, attributeName, GetExpressionType(throwOnError: true)), this);
				}
				return null;
			}
			return (SyntaxTreeNode)value;
		}

		internal SyntaxTreeNode GetLeftExpression(bool throwOnError)
		{
			return GetExpression("left", throwOnError);
		}

		internal SyntaxTreeNode GetRightExpression(bool throwOnError)
		{
			return GetExpression("right", throwOnError);
		}

		internal SyntaxTreeNode GetTestExpression(bool throwOnError)
		{
			return GetExpression("test", throwOnError);
		}

		internal SyntaxTreeNode GetIfTrueExpression(bool throwOnError)
		{
			return GetExpression("ifTrue", throwOnError);
		}

		internal SyntaxTreeNode GetIfFalseExpression(bool throwOnError)
		{
			return GetExpression("ifFalse", throwOnError);
		}

		internal ArgumentsTree GetArguments(bool throwOnError)
		{
			object value = null;
			if (!TryGetValue("arguments", out value) || value == null || !(value is SyntaxTreeNode))
			{
				if (throwOnError)
				{
					throw new ExpressionParserException(string.Format(Resources.EXCEPTION_BIND_MISSINGATTRONNODE, "arguments", GetExpressionType(throwOnError: true)), this);
				}
				return ArgumentsTree.Empty;
			}
			Dictionary<string, SyntaxTreeNode> dictionary = new Dictionary<string, SyntaxTreeNode>(((SyntaxTreeNode)value).Count);
			foreach (KeyValuePair<string, object> item in (IEnumerable<KeyValuePair<string, object>>)(SyntaxTreeNode)value)
			{
				if (!(item.Value is SyntaxTreeNode value2))
				{
					throw new ExpressionParserException(string.Format(Resources.EXCEPTION_BIND_MISSINGORWRONGARGUMENT, item.Key), this);
				}
				dictionary.Add(item.Key, value2);
			}
			if (dictionary.Count > 100)
			{
				throw new ExpressionParserException(string.Format(Resources.EXCEPTION_BIND_TOOMANYARGUMENTS, 100.ToString()), this);
			}
			return new ArgumentsTree(dictionary);
		}

		internal string GetPropertyOrFieldName(bool throwOnError)
		{
			object value = null;
			if (!TryGetValue("propertyOrFieldName", out value) || !(value is string))
			{
				if (throwOnError)
				{
					throw new ExpressionParserException(string.Format(Resources.EXCEPTION_BIND_MISSINGATTRONNODE, "propertyOrFieldName", GetExpressionType(throwOnError: true)), this);
				}
				return null;
			}
			return (string)value;
		}

		internal object GetMethodName(bool throwOnError)
		{
			object value = null;
			if (!TryGetValue("method", out value) || value == null)
			{
				if (throwOnError)
				{
					throw new ExpressionParserException(string.Format(Resources.EXCEPTION_BIND_MISSINGATTRONNODE, "method", GetExpressionType(throwOnError: true)), this);
				}
				return null;
			}
			return value;
		}

		internal bool GetUseNullPropagation(bool throwOnError)
		{
			object value = null;
			if (!TryGetValue("useNullPropagation", out value) || value == null)
			{
				if (throwOnError)
				{
					throw new ExpressionParserException(string.Format(Resources.EXCEPTION_BIND_MISSINGATTRONNODE, "useNullPropagation", GetExpressionType(throwOnError: true)), this);
				}
				return false;
			}
			return Convert.ToBoolean(value, Constants.DefaultFormatProvider);
		}

		internal int GetLineNumber(bool throwOnError)
		{
			object value = null;
			int result = 0;
			if (!TryGetValue("$lineNum", out value))
			{
				if (throwOnError)
				{
					throw new ExpressionParserException(string.Format(Resources.EXCEPTION_BIND_MISSINGATTRONNODE, "$lineNum", GetExpressionType(throwOnError: true)), this);
				}
				return result;
			}
			if (!int.TryParse(Convert.ToString(value, Constants.DefaultFormatProvider), out result) & throwOnError)
			{
				throw new ExpressionParserException(string.Format(Resources.EXCEPTION_BIND_MISSINGATTRONNODE, "$lineNum", GetExpressionType(throwOnError: true)), this);
			}
			return result;
		}

		internal int GetColumnNumber(bool throwOnError)
		{
			object value = null;
			int result = 0;
			if (!TryGetValue("$columnNum", out value))
			{
				if (throwOnError)
				{
					throw new ExpressionParserException(string.Format(Resources.EXCEPTION_BIND_MISSINGATTRONNODE, "$columnNum", GetExpressionType(throwOnError: true)), this);
				}
				return result;
			}
			if (!int.TryParse(Convert.ToString(value, Constants.DefaultFormatProvider), out result) & throwOnError)
			{
				throw new ExpressionParserException(string.Format(Resources.EXCEPTION_BIND_MISSINGATTRONNODE, "$columnNum", GetExpressionType(throwOnError: true)), this);
			}
			return result;
		}

		internal int GetTokenLength(bool throwOnError)
		{
			object value = null;
			int result = 0;
			if (!TryGetValue("$tokenLength", out value))
			{
				if (throwOnError)
				{
					throw new ExpressionParserException(string.Format(Resources.EXCEPTION_BIND_MISSINGATTRONNODE, "$tokenLength", GetExpressionType(throwOnError: true)), this);
				}
				return result;
			}
			if (!int.TryParse(Convert.ToString(value, Constants.DefaultFormatProvider), out result) & throwOnError)
			{
				throw new ExpressionParserException(string.Format(Resources.EXCEPTION_BIND_MISSINGATTRONNODE, "$tokenLength", GetExpressionType(throwOnError: true)), this);
			}
			return result;
		}

		internal string GetPosition(bool throwOnError)
		{
			return string.Format(Constants.DefaultFormatProvider, "[{0}:{1}+{2}]", GetLineNumber(throwOnError).ToString(), GetColumnNumber(throwOnError).ToString(), GetTokenLength(throwOnError).ToString());
		}

		internal string GetOriginalExpression(bool throwOnError)
		{
			object value = null;
			string result = null;
			if (!TryGetValue("$originalExpression", out value))
			{
				if (throwOnError)
				{
					throw new ExpressionParserException(string.Format(Resources.EXCEPTION_BIND_MISSINGATTRONNODE, "$originalExpression", GetExpressionType(throwOnError: true)), this);
				}
				return result;
			}
			return Convert.ToString(value, Constants.DefaultFormatProvider);
		}

		int ILineInfo.GetLineNumber()
		{
			return GetLineNumber(throwOnError: false);
		}

		int ILineInfo.GetColumnNumber()
		{
			return GetColumnNumber(throwOnError: false);
		}

		int ILineInfo.GetTokenLength()
		{
			return GetTokenLength(throwOnError: false);
		}

		void IDictionary<string, object>.Add(string key, object value)
		{
			throw new NotSupportedException();
		}

		public bool ContainsKey(string key)
		{
			return innerDictionary.ContainsKey(key);
		}

		bool IDictionary<string, object>.Remove(string key)
		{
			throw new NotSupportedException();
		}

		public bool TryGetValue(string key, out object value)
		{
			return innerDictionary.TryGetValue(key, out value);
		}

		void ICollection<KeyValuePair<string, object>>.Add(KeyValuePair<string, object> item)
		{
			throw new NotSupportedException();
		}

		void ICollection<KeyValuePair<string, object>>.Clear()
		{
			throw new NotSupportedException();
		}

		bool ICollection<KeyValuePair<string, object>>.Contains(KeyValuePair<string, object> item)
		{
			return ((ICollection<KeyValuePair<string, object>>)innerDictionary).Contains(item);
		}

		void ICollection<KeyValuePair<string, object>>.CopyTo(KeyValuePair<string, object>[] array, int arrayIndex)
		{
			((ICollection<KeyValuePair<string, object>>)innerDictionary).CopyTo(array, arrayIndex);
		}

		bool ICollection<KeyValuePair<string, object>>.Remove(KeyValuePair<string, object> item)
		{
			return ((ICollection<KeyValuePair<string, object>>)innerDictionary).Remove(item);
		}

		IEnumerator<KeyValuePair<string, object>> IEnumerable<KeyValuePair<string, object>>.GetEnumerator()
		{
			return ((IEnumerable<KeyValuePair<string, object>>)innerDictionary).GetEnumerator();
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
			string text = GetOriginalExpression(throwOnError: false);
			try
			{
				if (string.IsNullOrEmpty(text))
				{
					text = this.Render();
				}
			}
			catch (Exception ex)
			{
				text = "/failed to render expression '" + ex.Message + "'/";
			}
			return text;
		}
	}
}
