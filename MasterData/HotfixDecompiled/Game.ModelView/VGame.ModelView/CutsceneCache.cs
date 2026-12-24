namespace VGame.ModelView
{
	public class CutsceneCache : ET.Singleton<CutsceneCache>
	{
		private Dictionary<string, Cutscene> _cachedCutscenes = new Dictionary<string, Cutscene>(16);

		public Cutscene GetCutscene(string cutsceneName)
		{
			int num = 0;
			Cutscene value = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if ((UnityEngine.Object)(value) != (UnityEngine.Object)(null))
					{
						return value;
					}
					num = 1;
					continue;
				default:
					if (_cachedCutscenes.TryGetValue(cutsceneName, out value))
					{
						num = 2;
						continue;
					}
					break;
				case 1:
					_cachedCutscenes.Remove(cutsceneName);
					break;
				}
				break;
			}
			return null;
		}

		public void AddCutscene(string cutsceneName, Cutscene cutscene)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					_cachedCutscenes.Add(cutsceneName, cutscene);
					return;
				}
				if (!_cachedCutscenes.ContainsKey(cutsceneName))
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		public Cutscene InstantiateAndCacheCutscene(string cutsceneName)
		{
			int num = 3;
			GameObject gameObject = default;
			Cutscene cutscene = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					Log.Error((string)(ZString.Format((string)("Cutscene未加载: {0}"), (string)(cutsceneName))));
					return null;
				case 4:
					_cachedCutscenes.Remove(cutsceneName);
					goto IL_0026;
				case 5:
					gameObject = AssetCache.GetCachedAssetAutoLoad<GameObject>((string)(cutsceneName));
					num = ((UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null) ? 1 : 2);
					break;
				case 0:
					if (!(UnityEngine.Object)(cutscene) != (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					return null;
				default:
					if (_cachedCutscenes.TryGetValue(cutsceneName, out cutscene))
					{
						num = 0;
						break;
					}
					goto IL_0026;
				case 2:
					{
						cutscene = ((GameObject)(UnityEngine.Object.Instantiate((GameObject)(gameObject), (Transform)(DialogueManager.Cutscenes)))).GetComponent<Cutscene>();
						((GameObject)(((UnityEngine.Component)(cutscene)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						((CutsceneCache)(this)).AddCutscene((string)(cutsceneName), (Cutscene)(cutscene));
						return cutscene;
					}
					IL_0026:
					num = 5;
					break;
				}
			}
		}

		public void Release(string cutsceneName)
		{
			Cutscene value = default;
						goto __obf_state_886_default;
			__obf_state_886_default:
				if (!_cachedCutscenes.TryGetValue(cutsceneName, out value))
				{
					return;
				}
				goto __obf_state_886_0;
			__obf_state_886_0:
				_cachedCutscenes.Remove(cutsceneName);
				if ((UnityEngine.Object)(value) != (UnityEngine.Object)(null))
				{
					goto __obf_state_886_1;
				}
				return;
			__obf_state_886_1:
				UnityEngine.Object.Destroy((UnityEngine.Object)(((UnityEngine.Component)(value)).gameObject));
				return;


		}

		public void Clear()
		{
			switch (0)
			{
			}
			Dictionary<string, Cutscene>.Enumerator enumerator = _cachedCutscenes.GetEnumerator();
			try
			{
				Cutscene value = default;
				while (true)
				{
					IL_0042:
					int num = 2;
					while (true)
					{
						switch (num)
						{
						default:
							value = enumerator.Current.Value;
							if ((UnityEngine.Object)(value) != (UnityEngine.Object)(null))
							{
								num = 0;
								continue;
							}
							break;
						case 0:
							UnityEngine.Object.Destroy((UnityEngine.Object)(((UnityEngine.Component)(value)).gameObject));
							break;
						case 2:
							if (!enumerator.MoveNext())
							{
								goto end_IL_002e;
							}
							num = 1;
							continue;
						}
						goto IL_0042;
						continue;
						end_IL_002e:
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
			_cachedCutscenes.Clear();
		}
	}
}
