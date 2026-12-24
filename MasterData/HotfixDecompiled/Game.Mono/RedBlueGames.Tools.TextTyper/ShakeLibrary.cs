namespace RedBlueGames.Tools.TextTyper
{
	[CreateAssetMenu(fileName = "ShakeLibrary", menuName = "Text Typer/Shake Library", order = 1)]
	public class ShakeLibrary : ScriptableObject
	{
		public List<ShakePreset> ShakePresets;

		public ShakePreset this[string key]
		{
			get
			{
				switch (0)
				{
				default:
				{
					ShakePreset shakePreset = ((ShakeLibrary)(this)).FindPresetOrNull((string)(key));
					if (shakePreset == null)
					{
						throw new KeyNotFoundException();
					}
					return shakePreset;
				}
				}
			}
		}

		public bool ContainsKey(string key)
		{
			return ((ShakeLibrary)(this)).FindPresetOrNull((string)(key)) != null;
		}

		private ShakePreset FindPresetOrNull(string key)
		{
			switch (0)
			{
			default:
			{
				List<ShakePreset>.Enumerator enumerator = ShakePresets.GetEnumerator();
				try
				{
					ShakePreset current = default;
					while (true)
					{
						IL_007a:
						int num = 1;
						while (true)
						{
							switch (num)
							{
							case 0:
								return current;
							case 1:
								if (enumerator.MoveNext())
								{
									num = 2;
									continue;
								}
								goto end_IL_002e;
							}
							current = enumerator.Current;
							if (current.Name.ToUpper() == key.ToUpper())
							{
								num = 0;
								continue;
							}
							goto IL_007a;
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
				return null;
			}
			}
		}
	}
}
