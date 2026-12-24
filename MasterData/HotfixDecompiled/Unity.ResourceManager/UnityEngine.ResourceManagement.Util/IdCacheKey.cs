namespace UnityEngine.ResourceManagement.Util
{
	internal sealed class IdCacheKey : IOperationCacheKey, IEquatable<IOperationCacheKey>
	{
		public string ID;

		public IdCacheKey(string id)
		{
			ID = id;
		}

		private bool Equals(IdCacheKey other)
		{
			if (this == other)
			{
				return true;
			}
			if (other == null)
			{
				return false;
			}
			return other.ID == ID;
		}

		public override int GetHashCode()
		{
			return ID.GetHashCode();
		}

		public override bool Equals(object obj)
		{
			return Equals(obj as IdCacheKey);
		}

		public bool Equals(IOperationCacheKey other)
		{
			return Equals(other as IdCacheKey);
		}
	}
}
