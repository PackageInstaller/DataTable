namespace YIUIFramework
{
	public static class TransformExtensions
	{
		public static void SetPosition(this Transform transform, float x, float y, float z)
		{
			if (WrappersManagerImpl.IsPatched(2395))
			{
				WrappersManagerImpl.GetPatch(2395).__Gen_Wrap_443(transform, x, y, z);
			}
			else
			{
				transform.position = new Vector3(x, y, z);
			}
		}

		public static void SetLocalPosition(this Transform transform, float x, float y, float z)
		{
			if (WrappersManagerImpl.IsPatched(2396))
			{
				WrappersManagerImpl.GetPatch(2396).__Gen_Wrap_443(transform, x, y, z);
			}
			else
			{
				transform.localPosition = new Vector3(x, y, z);
			}
		}

		public static void SetLocalScale(this Transform transform, float x, float y, float z)
		{
			if (WrappersManagerImpl.IsPatched(2397))
			{
				WrappersManagerImpl.GetPatch(2397).__Gen_Wrap_443(transform, x, y, z);
			}
			else
			{
				transform.localScale = new Vector3(x, y, z);
			}
		}

		public static Transform FindHard(this Transform trans, string path)
		{
			if (WrappersManagerImpl.IsPatched(2398))
			{
				return WrappersManagerImpl.GetPatch(2398).__Gen_Wrap_277(trans, path);
			}
			if (path == string.Empty)
			{
				return trans;
			}
			Transform transform = trans;
			string[] array = path.Split('/');
			foreach (string text in array)
			{
				bool flag = false;
				foreach (Transform item in transform)
				{
					if (item.name == text)
					{
						transform = item;
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					transform = null;
					break;
				}
			}
			return transform;
		}

		[IDTag(0)]
		public static Transform FindByName(this Transform trans, string name1, string name2)
		{
			if (WrappersManagerImpl.IsPatched(2399))
			{
				return WrappersManagerImpl.GetPatch(2399).__Gen_Wrap_444(trans, name1, name2);
			}
			if (trans.name.Equals(name1) || trans.name.Equals(name2))
			{
				return trans;
			}
			for (int i = 0; i < trans.childCount; i++)
			{
				Transform transform = trans.GetChild(i).FindByName(name1, name2);
				if (transform != null)
				{
					return transform;
				}
			}
			return null;
		}

		[IDTag(1)]
		public static Transform FindByName(this Transform trans, string name1, string name2, string name3)
		{
			if (WrappersManagerImpl.IsPatched(2400))
			{
				return WrappersManagerImpl.GetPatch(2400).__Gen_Wrap_445(trans, name1, name2, name3);
			}
			if (trans.name.Equals(name1) || trans.name.Equals(name2) || trans.name.Equals(name3))
			{
				return trans;
			}
			for (int i = 0; i < trans.childCount; i++)
			{
				Transform transform = trans.GetChild(i).FindByName(name1, name2, name3);
				if (transform != null)
				{
					return transform;
				}
			}
			return null;
		}

		[IDTag(2)]
		public static Transform FindByName(this Transform trans, string name)
		{
			if (WrappersManagerImpl.IsPatched(2401))
			{
				return WrappersManagerImpl.GetPatch(2401).__Gen_Wrap_277(trans, name);
			}
			if (trans.name == name)
			{
				return trans;
			}
			for (int i = 0; i < trans.childCount; i++)
			{
				Transform transform = trans.GetChild(i).FindByName(name);
				if (transform != null)
				{
					return transform;
				}
			}
			return null;
		}

		public static Transform FindChildByName(this Transform trans, string childName)
		{
			if (WrappersManagerImpl.IsPatched(1759))
			{
				return WrappersManagerImpl.GetPatch(1759).__Gen_Wrap_277(trans, childName);
			}
			Transform transform = trans.Find(childName);
			if (transform != null)
			{
				return transform;
			}
			for (int i = 0; i < trans.childCount; i++)
			{
				transform = trans.GetChild(i).FindChildByName(childName);
				if (transform != null)
				{
					return transform;
				}
			}
			return null;
		}
	}
}
