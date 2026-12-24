namespace Slate.ActionClips
{
	public class CCameraClipParent : DirectorActionClip
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<StationTemplatePicker, string> <>9__6_0;

			internal string <CamPickerConfig>b__6_0(StationTemplatePicker x)
			{
				return ((UnityEngine.Object)(x)).name;
			}
		}

		[SerializeField]
		public string CamPickerName = "";

		[HideInInspector]
		public int orderInTrack;

		[SerializeField]
		[HideInInspector]
		private float _length = 1657413863;

		public override float length
		{
			get
			{
				return _length;
			}
			set
			{
				_length = value;
			}
		}

		private IEnumerable CamPickerConfig()
		{
			int num = 1;
			Cutscene cutscene = default;
			GameObject current = default;
			List<StationTemplatePicker> list2 = default;
			Func<StationTemplatePicker, string> func = default;
			while (true)
			{
				switch (num)
				{
				default:
					cutscene = ((Slate.ActionClip)(this)).root as Cutscene;
					if ((UnityEngine.Object)(cutscene) == (UnityEngine.Object)(null))
					{
						return null;
					}
					num = 0;
					break;
				case 0:
					if (!(UnityEngine.Object)(cutscene.StoryScene) == (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					return null;
				case 2:
				{
					List<StationTemplatePicker> list = new List<StationTemplatePicker>();
					list = ((IEnumerable<StationTemplatePicker>)(((GameObject)(cutscene.StoryScene)).GetComponentsInChildren<StationTemplatePicker>())).ToList();
					List<GameObject>.Enumerator enumerator = cutscene.AdditiveScenes.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00bc:
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 0:
									list.AddRange(((GameObject)(current)).GetComponentsInChildren<StationTemplatePicker>());
									break;
								case 1:
									if (enumerator.MoveNext())
									{
										num = 2;
										continue;
									}
									goto end_IL_00a7;
								default:
									current = enumerator.Current;
									if ((UnityEngine.Object)(current) != (UnityEngine.Object)(null))
									{
										num = 0;
										continue;
									}
									break;
								}
								goto IL_00bc;
								continue;
								end_IL_00a7:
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
					num = 1;
					while (true)
					{
						List<StationTemplatePicker> list3;
						Func<StationTemplatePicker, string> func2;
						switch (num)
						{
						case 2:
							list3 = list2;
							func2 = (<>c.<>9__6_0 = (StationTemplatePicker x) => ((UnityEngine.Object)(x)).name);
							goto IL_0196;
						default:
							list3 = list;
							func2 = <>c.<>9__6_0;
							if (func2 == null)
							{
								func = func2;
								list2 = list3;
								num = 2;
								break;
							}
							goto IL_0196;
						case 0:
							{
								return ((IEnumerable<string>)(((IEnumerable<StationTemplatePicker>)(list2)).Select((Func<StationTemplatePicker, string>)(func)))).ToList();
							}
							IL_0196:
							func = func2;
							list2 = list3;
							num = 0;
							break;
						}
					}
				}
				}
			}
		}

		private void Start()
		{
		}

		private void Update()
		{
		}
	}
}
