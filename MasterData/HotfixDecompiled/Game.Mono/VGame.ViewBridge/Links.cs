namespace VGame.ViewBridge
{
	public class Links : MonoBehaviour
	{
		[SerializeField]
		public SerializableDictionary<string, GameObject> links;

		public unsafe GameObject Get(string name)
		{
			switch (0)
			{
			default:
			{
				GameObject result = default;
				if (!((SerializableDictionaryBase<string, GameObject, GameObject>)(links)).TryGetValue((string)(name), out *(GameObject*)((UIntPtr)(&result))))
				{
					return null;
				}
				return result;
			}
			}
		}

		public T Get<T>(string name) where T : UnityEngine.Component
		{
			GameObject gameObject = ((Links)(this)).Get((string)(name));
			if ((UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
			{
				return null;
			}
			return gameObject.GetComponent<T>();
		}
	}
}
