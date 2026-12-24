namespace System.Diagnostics
{
	internal class ValueTupleResolvedParameter : ResolvedParameter
	{
		public IList<string> TupleNames { get; }

		public ValueTupleResolvedParameter(Type resolvedType, IList<string> tupleNames)
			: base(resolvedType)
		{
			TupleNames = tupleNames;
		}

		protected override void AppendTypeName(StringBuilder sb)
		{
			if ((object)ResolvedType != null)
			{
				if (ResolvedType.IsValueTuple())
				{
					AppendValueTupleParameterName(sb, ResolvedType);
					return;
				}
				sb.Append(TypeNameHelper.GetTypeNameForGenericType(ResolvedType));
				sb.Append("<");
				AppendValueTupleParameterName(sb, ResolvedType.GetGenericArguments()[0]);
				sb.Append(">");
			}
		}

		private void AppendValueTupleParameterName(StringBuilder sb, Type parameterType)
		{
			sb.Append("(");
			Type[] genericArguments = parameterType.GetGenericArguments();
			for (int i = 0; i < genericArguments.Length; i++)
			{
				if (i > 0)
				{
					sb.Append(", ");
				}
				sb.AppendTypeDisplayName(genericArguments[i], fullName: false, includeGenericParameterNames: true);
				if (i < TupleNames.Count)
				{
					string text = TupleNames[i];
					if (text != null)
					{
						sb.Append(" ");
						sb.Append(text);
					}
				}
			}
			sb.Append(")");
		}
	}
}
