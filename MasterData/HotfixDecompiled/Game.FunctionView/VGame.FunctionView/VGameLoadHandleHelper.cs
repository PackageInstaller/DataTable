namespace VGame.FunctionView
{
	public static class VGameLoadHandleHelper
	{
		private static Dictionary<string, VGameUILoadHandle> m_AllLoad = new Dictionary<string, VGameUILoadHandle>();

		private static Dictionary<UnityEngine.Object, VGameUILoadHandle> m_ObjLoadHandle = new Dictionary<UnityEngine.Object, VGameUILoadHandle>();

		internal static VGameUILoadHandle GetLoad(string resLoadPath)
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 2:
					Log.Error((string)(ZString.Format((string)("GetLoad {0}: resLoadPath is null or empty"), (string)("VGameLoadHandleHelper"))));
					return null;
				default:
					num = (string.IsNullOrEmpty(resLoadPath) ? 2 : 1);
					break;
				case 0:
				{
					VGameUILoadHandle vGameUILoadHandle = RefPool.Get<VGameUILoadHandle>();
					((VGameUILoadHandle)(vGameUILoadHandle)).SetGroupHandle((string)(resLoadPath));
					m_AllLoad[resLoadPath] = vGameUILoadHandle;
					goto IL_0062;
				}
				case 1:
					if (!m_AllLoad.ContainsKey(resLoadPath))
					{
						num = 0;
						break;
					}
					goto IL_0062;
				case 3:
					{
						return m_AllLoad[resLoadPath];
					}
					IL_0062:
					num = 3;
					break;
				}
			}
		}

		internal static bool PutLoad(string resloadPath)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((!m_AllLoad.ContainsKey(resloadPath)) ? 0 : 4);
					break;
				case 0:
					return (byte)(0) != 0;
				case 3:
					Log.Error((string)(ZString.Format((string)("PutLoad {0}: resloadPath is null or empty"), (string)("VGameLoadHandleHelper"))));
					return (byte)(0) != 0;
				default:
					num = (string.IsNullOrEmpty(resloadPath) ? 3 : 2);
					break;
				case 4:
				{
					VGameUILoadHandle vGameUILoadHandle = m_AllLoad[resloadPath];
					m_AllLoad.Remove(resloadPath);
					VGameLoadHandleHelper.RemoveLoadHandle((VGameUILoadHandle)(vGameUILoadHandle));
					RefPool.Put((IRefPool)(vGameUILoadHandle));
					return (byte)(1) != 0;
				}
				}
			}
		}

		internal static void PutAll()
		{
			switch (0)
			{
			}
			Dictionary<string, VGameUILoadHandle>.ValueCollection.Enumerator enumerator = m_AllLoad.Values.GetEnumerator();
			try
			{
				while (true)
				{
					IL_0060:
					int num = 0;
					while (true)
					{
						switch (num)
						{
						case 0:
							if (enumerator.MoveNext())
							{
								num = 1;
								continue;
							}
							goto end_IL_0032;
						}
						RefPool.Put((IRefPool)(enumerator.Current));
						goto IL_0060;
						continue;
						end_IL_0032:
						break;
					}
					break;
				}
			}
			finally
			{
				switch (0)
				{
				default:
					((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					break;
				}
			}
			switch (0)
			{
			}
			m_AllLoad.Clear();
			m_ObjLoadHandle.Clear();
		}

		internal static bool AddLoadHandle(UnityEngine.Object obj, VGameUILoadHandle handle)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					UnityEngine.Debug.LogError((ZString.Format((string)("此obj {0} Handle 已存在 且前后不一致 请检查 请勿创建多个"), (string)(((UnityEngine.Object)(obj)).name))));
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					num = ((!m_ObjLoadHandle.ContainsKey(obj)) ? 3 : 2);
					break;
				case 2:
					num = ((m_ObjLoadHandle[obj] != handle) ? 0 : 4);
					break;
				case 4:
					return (byte)(1) != 0;
				case 3:
					m_ObjLoadHandle.Add(obj, handle);
					return (byte)(1) != 0;
				}
			}
		}

		private static bool RemoveLoadHandle(VGameUILoadHandle handle)
		{
			int num = 0;
			UnityEngine.Object obj = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(0) != 0;
				case 1:
					return VGameLoadHandleHelper.RemoveLoadHandle((UnityEngine.Object)(obj));
				}
				obj = ((VGameUILoadHandle)(handle)).Object;
				num = ((UnityEngine.Object)(obj) == (UnityEngine.Object)(null) ? 2 : 1);
			}
		}

		private static bool RemoveLoadHandle(UnityEngine.Object obj)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					UnityEngine.Debug.LogError((ZString.Format((string)("此obj {0} Handle 不存在 请检查 请先创建设置"), (string)(((UnityEngine.Object)(obj)).name))));
					return (byte)(0) != 0;
				default:
					num = (m_ObjLoadHandle.ContainsKey(obj) ? 2 : 0);
					break;
				case 2:
					return m_ObjLoadHandle.Remove(obj);
				}
			}
		}

		internal static VGameUILoadHandle GetLoadHandle(UnityEngine.Object obj)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					UnityEngine.Debug.LogError((ZString.Format((string)("此obj {0} Handle 不存在 请检查 请先创建设置"), (string)(((UnityEngine.Object)(obj)).name))));
					return null;
				default:
					num = (m_ObjLoadHandle.ContainsKey(obj) ? 1 : 0);
					break;
				case 1:
					return m_ObjLoadHandle[obj];
				}
			}
		}
	}
}
