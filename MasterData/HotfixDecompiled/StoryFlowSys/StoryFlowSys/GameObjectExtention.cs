namespace StoryFlowSys
{
	public static class GameObjectExtention
	{
		public static T GetOrAddComponent<T>(this GameObject gameObject, bool active = true) where T : UnityEngine.Component
		{
			if ((UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
			{
				return null;
			}
			T val = gameObject.GetComponent<T>();
			if ((UnityEngine.Object)(val) == (UnityEngine.Object)(null))
			{
				val = gameObject.AddComponent<T>();
			}
			if (val is Behaviour behaviour)
			{
				((Behaviour)(behaviour)).enabled = ((active ? ((byte)1) : ((byte)0))) != 0;
			}
			return val;
		}

		public static void ResetLocalTransform(this GameObject gameObject)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 1:
					((Transform)(((GameObject)(gameObject)).transform)).localPosition = (Vector3.zero);
					((Transform)(((GameObject)(gameObject)).transform)).localRotation = (Quaternion.identity);
					((Transform)(((GameObject)(gameObject)).transform)).localScale = (Vector3.one);
					return;
				}
				num = 1;
			}
		}
	}
}
