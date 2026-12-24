namespace Sirenix.Serialization
{
	public sealed class UnityReferenceResolver : IExternalIndexReferenceResolver, ICacheNotificationReceiver
	{
		private Dictionary<UnityEngine.Object, int> referenceIndexMapping = new Dictionary<UnityEngine.Object, int>(32, Sirenix.Serialization.Utilities.ReferenceEqualityComparer<UnityEngine.Object>.Default);

		private List<UnityEngine.Object> referencedUnityObjects;

		public UnityReferenceResolver()
		{
			referencedUnityObjects = new List<UnityEngine.Object>();
		}

		public UnityReferenceResolver(List<UnityEngine.Object> referencedUnityObjects)
		{
			SetReferencedUnityObjects(referencedUnityObjects);
		}

		public List<UnityEngine.Object> GetReferencedUnityObjects()
		{
			return referencedUnityObjects;
		}

		public void SetReferencedUnityObjects(List<UnityEngine.Object> referencedUnityObjects)
		{
			if (referencedUnityObjects == null)
			{
				referencedUnityObjects = new List<UnityEngine.Object>();
			}
			this.referencedUnityObjects = referencedUnityObjects;
			referenceIndexMapping.Clear();
			for (int i = 0; i < this.referencedUnityObjects.Count; i++)
			{
				if ((object)this.referencedUnityObjects[i] != null && !referenceIndexMapping.ContainsKey(this.referencedUnityObjects[i]))
				{
					referenceIndexMapping.Add(this.referencedUnityObjects[i], i);
				}
			}
		}

		public bool CanReference(object value, out int index)
		{
			if (referencedUnityObjects == null)
			{
				referencedUnityObjects = new List<UnityEngine.Object>(32);
			}
			if (value is UnityEngine.Object obj)
			{
				if (!referenceIndexMapping.TryGetValue(obj, out index))
				{
					index = referencedUnityObjects.Count;
					referenceIndexMapping.Add(obj, index);
					referencedUnityObjects.Add(obj);
				}
				return true;
			}
			index = -1;
			return false;
		}

		public bool TryResolveReference(int index, out object value)
		{
			if (referencedUnityObjects == null || index < 0 || index >= referencedUnityObjects.Count)
			{
				value = null;
				return true;
			}
			value = referencedUnityObjects[index];
			return true;
		}

		public void Reset()
		{
			referencedUnityObjects = null;
			referenceIndexMapping.Clear();
		}

		void ICacheNotificationReceiver.OnFreed()
		{
			Reset();
		}

		void ICacheNotificationReceiver.OnClaimed()
		{
		}
	}
}
