namespace Slate.ActionClips
{
	[Category("特效专用")]
	[Name("特效数据播放")]
	[Attachable(new System.Type[] { typeof(EffectTrack) })]
	public class PlayEffectDataAction : ActorActionClip, ICutscenePreload
	{
		[SerializeField]
		private float _length = -649406715;

		[SerializeField]
		private string _dataPath;

		private readonly Dictionary<EffectClipData, (IEffectController, GameObject)> _cachedEffects = new Dictionary<EffectClipData, (IEffectController, GameObject)>();

		private Camera _camera;

		private int _characterId;

		private EffectInfo _effectInfo;

		private bool _effectReady;

		private readonly Dictionary<string, Transform> EffectVirtualPointsByName = new Dictionary<string, Transform>();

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

		public override string info => "特效数据节点";

		public void GetDependencies(List<string> lstRes)
		{
			string item = default;
						goto __obf_state_470_default;
			__obf_state_470_default:
				if (string.IsNullOrEmpty(_dataPath))
				{
					return;
				}
				goto __obf_state_470_1;
			__obf_state_470_2:
				lstRes.Add(item);
				return;
			__obf_state_470_1:
				item = PathUtil.ToRuntimeExt((string)(_dataPath));
				if (!lstRes.Contains(item))
				{
					goto __obf_state_470_2;
				}
				return;


		}

		protected override void OnEnter()
		{
			((PlayEffectDataAction)(this)).EnsureEffectReady();
		}

		protected override void OnUpdate(float time, float previousTime)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					((PlayEffectDataAction)(this)).EnsureEffectReady();
					if (Application.isPlaying)
					{
						break;
					}
					return;
				case 0:
					((PlayEffectDataAction)(this)).RuntimeUpdate();
					return;
				}
				num = 0;
			}
		}

		protected override void OnExit()
		{
		}

		protected override void OnReverseEnter()
		{
		}

		protected override void OnReverse()
		{
		}

		protected override void OnRootDisabled()
		{
			_effectReady = (byte)(0) != 0;
			((Slate.ActionClip)(this)).OnRootDisabled();
		}

		private void EnsureEffectReady()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (_effectReady)
					{
						return;
					}
					break;
				case 1:
				{
					_characterId = ((PlayEffectDataAction)(this)).GetCharacterId();
					string text = PathUtil.ToRuntimeExt((string)(_dataPath));
					TraceRt.ViewEnter((0x1B66BDD8 ^ 10268775));
					EffectInfo effectInfo = GameCfgDataCache.Load<EffectInfo>((string)(text));
					TraceRt.ViewExit();
					_effectInfo = effectInfo;
					GameObjectExt.GetOrAddComponent<CharacterEffect>((GameObject)(((Slate.ActionClip)(this)).actor)).effectInfo = _effectInfo;
					_camera = ((PlayEffectDataAction)(this)).FindCamera();
					((PlayEffectDataAction)(this)).InitVP();
					_effectReady = (byte)(1) != 0;
					return;
				}
				}
				num = 1;
			}
		}

		private int GetCharacterId()
		{
			try
			{
				return 0 switch
				{
					_ => int.Parse(((UnityEngine.Object)(((GameObject)(((Slate.ActionClip)(this)).actor)).gameObject)).name.Split("_", (StringSplitOptions)ExprUtility.Multiply((-1691519837), (0)))[ExprUtility.Xor((-2097817526), (-2097817525))]), 
				};
			}
			catch (Exception)
			{
				return 0 switch
				{
					_ => 0, 
				};
			}
		}

		private Camera FindCamera()
		{
			switch (0)
			{
			default:
			{
				List<IDirectable>.Enumerator enumerator = ((Cutscene)(((Slate.ActionClip)(this)).root as Cutscene)).directables.GetEnumerator();
				try
				{
					CameraPlayAnimationClip cameraPlayAnimationClip = default;
					while (true)
					{
						IL_0056:
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0042;
								}
								num = 2;
								continue;
							case 1:
								return ((GameObject)(((Slate.ActionClip)(cameraPlayAnimationClip)).actor)).GetComponentInChildren<Camera>();
							}
							cameraPlayAnimationClip = enumerator.Current as CameraPlayAnimationClip;
							if ((object)cameraPlayAnimationClip != null)
							{
								num = 1;
								continue;
							}
							goto IL_0056;
							continue;
							end_IL_0042:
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

		private void InitVP()
		{
			switch (0)
			{
			default:
			{
				GameObject gameObject = ((GameObject)(((Slate.ActionClip)(this)).actor)).gameObject;
				List<CCharacterEffectVP>.Enumerator enumerator = ((TbCharacterEffectVP)(((Tables)(CfgManager.tables)).TbCharacterEffectVP)).DataList.GetEnumerator();
				try
				{
					CCharacterEffectVP current = default;
					Transform transform = default;
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							default:
								current = enumerator.Current;
								transform = TransformFindHelper.FindDeepChild<Transform>((GameObject)(gameObject), (string)(((CCharacterEffectVP)(current)).Name));
								if ((UnityEngine.Object)(transform))
								{
									num = 2;
									continue;
								}
								break;
							case 0:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 1;
								continue;
							case 2:
								EffectVirtualPointsByName[((CCharacterEffectVP)(current)).Name] = transform;
								break;
							}
							break;
						}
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
			}
			}
		}

		public Transform GetEffectPointByName(string name)
		{
			return EffectVirtualPointsByName.GetValueOrDefault(name);
		}

		private void RuntimeUpdate()
		{
			int num = 1;
			Cutscene cutscene = default;
			CharacterPlayAnimationClip characterPlayAnimationClip = default;
			while (true)
			{
				switch (num)
				{
				default:
					cutscene = ((Slate.ActionClip)(this)).root as Cutscene;
					if ((UnityEngine.Object)(cutscene) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 0:
				{
					TerrainViewComponent terrainViewComponent = ((Entity)(SceneUtil.FirstCurrentScene())).GetComponent<TerrainViewComponent>();
					CharacterEffect characterEffect = ((GameObject)(((GameObject)(((Slate.ActionClip)(this)).actor)).gameObject)).GetComponent<CharacterEffect>();
					using IEnumerator<IDirectable> enumerator = ((Slate.IDirectable)(((Slate.IDirectable)(((Slate.ActionClip)(this)).parent)).parent)).children.GetEnumerator();
					while (true)
					{
						switch (0)
						{
						}
						if (!enumerator.MoveNext())
						{
							return;
						}
						switch (0)
						{
						}
						using IEnumerator<IDirectable> enumerator2 = ((Slate.IDirectable)(enumerator.Current)).children.GetEnumerator();
						while (true)
						{
							IL_0102:
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 2:
									((CharacterEffect)(characterEffect)).UpdateEffect((0), (string)(((UnityEngine.Object)(characterPlayAnimationClip.animationClip)).name), ((FP)(((Cutscene)(cutscene)).currentTime)), ((FP)(((Slate.ActionClip)(characterPlayAnimationClip)).startTime)), (0), (Transform)(((UnityEngine.Component)(Camera.main)).transform), (GameObject)(((TerrainViewComponent)(terrainViewComponent)).TerrainRoot), (Dictionary<string, Transform>)(EffectVirtualPointsByName), (string)(null), (null));
									break;
								case 1:
									if (enumerator2.MoveNext())
									{
										num = 0;
										continue;
									}
									goto end_IL_00ea;
								default:
									characterPlayAnimationClip = enumerator2.Current as CharacterPlayAnimationClip;
									if ((object)characterPlayAnimationClip != null)
									{
										num = 2;
										continue;
									}
									break;
								}
								goto IL_0102;
								continue;
								end_IL_00ea:
								break;
							}
							break;
						}
					}
				}
				}
				num = 0;
			}
		}
	}
}
