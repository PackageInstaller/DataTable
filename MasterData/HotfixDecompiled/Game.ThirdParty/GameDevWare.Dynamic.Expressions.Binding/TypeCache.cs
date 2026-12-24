namespace GameDevWare.Dynamic.Expressions.Binding
{
	internal sealed class TypeCache
	{
		private readonly Dictionary<Type, TypeDescription> types;

		private readonly TypeCache parentCache;

		public Dictionary<Type, TypeDescription>.ValueCollection Values => types.Values;

		public TypeCache(TypeCache parentCache = null)
		{
			this.parentCache = parentCache;
			types = new Dictionary<Type, TypeDescription>();
		}

		public bool TryGetValue(Type type, out TypeDescription typeDescription)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			if (types.TryGetValue(type, out typeDescription))
			{
				return true;
			}
			if (parentCache == null)
			{
				return false;
			}
			lock (parentCache)
			{
				return parentCache.TryGetValue(type, out typeDescription);
			}
		}

		public bool TryAdd(Type type, ref TypeDescription typeDescription)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			if (typeDescription == null)
			{
				throw new ArgumentNullException("typeDescription");
			}
			TypeDescription typeDescription2 = null;
			if (TryGetValue(type, out typeDescription2))
			{
				typeDescription = typeDescription2;
				return false;
			}
			types[type] = typeDescription;
			return true;
		}

		public void Add(Type type, TypeDescription typeDescription)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			if (typeDescription == null)
			{
				throw new ArgumentNullException("typeDescription");
			}
			if (!TryAdd(type, ref typeDescription))
			{
				throw new ArgumentException($"TypeDescription for types '{typeDescription}' is already exists in cache.", "type");
			}
		}

		public TypeDescription GetOrCreateTypeDescription(Type type)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			TypeDescription typeDescription = null;
			if (TryGetValue(type, out typeDescription))
			{
				return typeDescription;
			}
			return new TypeDescription(type, this);
		}

		public void Merge(TypeCache otherCache)
		{
			if (otherCache == null)
			{
				throw new ArgumentNullException("otherCache");
			}
			foreach (KeyValuePair<Type, TypeDescription> type in otherCache.types)
			{
				types[type.Key] = type.Value;
			}
		}

		public override string ToString()
		{
			return types.ToString();
		}
	}
}
