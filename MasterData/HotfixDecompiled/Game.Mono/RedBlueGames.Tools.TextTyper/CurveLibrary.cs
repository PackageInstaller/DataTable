namespace RedBlueGames.Tools.TextTyper
{
	[CreateAssetMenu(fileName = "CurveLibrary", menuName = "Text Typer/Curve Library", order = 1)]
	public class CurveLibrary : ScriptableObject
	{
		public List<CurvePreset> CurvePresets;

		public CurvePreset this[string key]
		{
			get
			{
				switch (0)
				{
				default:
				{
					CurvePreset curvePreset = ((CurveLibrary)(this)).FindPresetOrNull((string)(key));
					if (curvePreset == null)
					{
						throw new KeyNotFoundException();
					}
					return curvePreset;
				}
				}
			}
		}

		public bool ContainsKey(string key)
		{
			return ((CurveLibrary)(this)).FindPresetOrNull((string)(key)) != null;
		}

		private CurvePreset FindPresetOrNull(string key)
		{
			switch (0)
			{
			default:
			{
				List<CurvePreset>.Enumerator enumerator = CurvePresets.GetEnumerator();
				try
				{
					CurvePreset current = default;
					while (true)
					{
						IL_007d:
						int num = 2;
						while (true)
						{
							switch (num)
							{
							case 0:
								return current;
							case 2:
								if (enumerator.MoveNext())
								{
									num = 1;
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
							goto IL_007d;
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
