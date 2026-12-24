namespace Slate
{
	[Name("C类编辑器_镜头轨道")]
	[Attachable(new System.Type[] { typeof(DirectorGroup) })]
	[Category("C类编辑器")]
	public class CCameraTransTrack : DirectorActionTrack
	{
		[SerializeField]
		public int CamTemplateID;

		public override string info => "camera trans track info";

		private static ValueDropdownList<int> CamTemplateGroupDropdown()
		{
			return CamTemplateGroupUtility.GroupDropdown();
		}

		protected override void OnCreate()
		{
			((CutsceneTrack)(this)).OnCreate();
			((CutsceneTrack)(this)).name = (string)(ZString.Format((string)("C类编辑器_镜头轨道[{0}]"), (CamTemplateID)));
		}

		protected override void OnSceneGUI()
		{
			((CutsceneTrack)(this)).OnSceneGUI();
			((CutsceneTrack)(this)).name = (string)(ZString.Format((string)("C类编辑器_镜头轨道[{0}]"), (CamTemplateID)));
		}

		protected override void OnEnter()
		{
			((CutsceneTrack)(this)).OnEnter();
		}

		public void InitStationTemplateOriginalTransform(string CamPickerName)
		{
			int num = 2;
			StationTemplatePicker stationTemplatePicker = default;
			Cutscene cutscene = default;
			GameObject current = default;
			StationTemplatePicker current2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					stationTemplatePicker = null;
					cutscene = ((CutsceneTrack)(this)).root as Cutscene;
					if ((UnityEngine.Object)(cutscene) != (UnityEngine.Object)(null))
					{
						num = 0;
						continue;
					}
					break;
				case 0:
					if ((UnityEngine.Object)(cutscene.StoryScene) != (UnityEngine.Object)(null))
					{
						num = 1;
						continue;
					}
					break;
				case 4:
					((StorySceneManager)(StationTemplateManager.instance)).SetStationTemplateOriginalTransform((Vector3.zero), (Quaternion.identity));
					return;
				default:
					StoryDebug.Log((string)(ZString.Concat((string)("InitStationTemplateOriginalTransform ["), (string)(CamPickerName), (string)("]"))), (((byte)(0))) != 0);
					num = ((!string.IsNullOrEmpty(CamPickerName)) ? 3 : 4);
					continue;
				case 1:
				{
					List<StationTemplatePicker> list = new List<StationTemplatePicker>();
					list = ((IEnumerable<StationTemplatePicker>)(((GameObject)(cutscene.StoryScene)).GetComponentsInChildren<StationTemplatePicker>())).ToList();
					List<GameObject>.Enumerator enumerator = cutscene.AdditiveScenes.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0162:
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 1:
									if (enumerator.MoveNext())
									{
										num = 2;
										continue;
									}
									goto end_IL_012e;
								default:
									current = enumerator.Current;
									if ((UnityEngine.Object)(current) != (UnityEngine.Object)(null))
									{
										num = 0;
										continue;
									}
									break;
								case 0:
									list.AddRange(((GameObject)(current)).GetComponentsInChildren<StationTemplatePicker>());
									break;
								}
								goto IL_0162;
								continue;
								end_IL_012e:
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
					List<StationTemplatePicker>.Enumerator enumerator2 = list.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0209:
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 1:
									if (!enumerator2.MoveNext())
									{
										goto end_IL_01f4;
									}
									num = 2;
									continue;
								case 0:
									stationTemplatePicker = current2;
									goto end_IL_01f4;
								}
								current2 = enumerator2.Current;
								if (((UnityEngine.Object)(current2)).name.Equals(CamPickerName))
								{
									num = 0;
									continue;
								}
								goto IL_0209;
								continue;
								end_IL_01f4:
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
							((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
					break;
				}
				}
				break;
			}
			num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					((StorySceneManager)(StationTemplateManager.instance)).SetStationTemplateOriginalTransform((Transform)(((UnityEngine.Component)(stationTemplatePicker)).transform));
					return;
				default:
					num = ((!(UnityEngine.Object)(stationTemplatePicker) != (UnityEngine.Object)(null)) ? 0 : 2);
					break;
				case 0:
					((StorySceneManager)(StationTemplateManager.instance)).SetStationTemplateOriginalTransform((Vector3.zero), (Quaternion.identity));
					return;
				}
			}
		}

		public CSingleCameraTransClip FindFirstCameraTransClip()
		{
			switch (0)
			{
			default:
			{
				List<ActionClip>.Enumerator enumerator = ((CutsceneTrack)(this)).clips.GetEnumerator();
				try
				{
					CSingleCameraTransClip cSingleCameraTransClip = default;
					while (true)
					{
						IL_0047:
						int num = 2;
						while (true)
						{
							switch (num)
							{
							case 0:
								return cSingleCameraTransClip;
							case 2:
								if (enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								goto end_IL_0033;
							}
							cSingleCameraTransClip = enumerator.Current as CSingleCameraTransClip;
							if ((object)cSingleCameraTransClip != null)
							{
								num = 0;
								continue;
							}
							goto IL_0047;
							continue;
							end_IL_0033:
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
