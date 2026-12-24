namespace Slate.ActionClips
{
	[Category("Composition")]
	[Description("SubCutscenes are used for organization. Notice that the CameraTrack of the SubCutscene is ignored if this Cutscene already has an active CameraTrack.")]
	public class SubCutscene : DirectorActionClip, ISubClipContainable, IDirectable, IKeepLastFrameHandler
	{
		[SerializeField]
		[HideInInspector]
		private float _length = 1908845755;

		[Required]
		public Cutscene subCutscene;

		private Cutscene subCutsceneInst;

		public float subCutsceneTimeOffset;

		private bool wasCamTrackActive;

		private bool sceneUnloadRegistered;

		public Cutscene SubCutsceneInst => subCutsceneInst;

		public override string info
		{
			get
			{
								goto __obf_state_516_default;
				__obf_state_516_default:
					if (subCutscene != ((Slate.ActionClip)(this)).root)
					{
						goto __obf_state_516_1;
					}
					return "            SubCutscene can't be same as this cutscene";
				__obf_state_516_1:
					if (!(UnityEngine.Object)(subCutscene) != (UnityEngine.Object)(null))
					{
						return "No Cutscene Selected";
					}
					goto __obf_state_516_0;
				__obf_state_516_0:
					return $"            SubCutscene\n            '{((UnityEngine.Object)(subCutscene)).name}'";


			}
		}

		public override bool isValid
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						return ((subCutscene == ((Slate.ActionClip)(this)).root) ? 1 : 0) == 0;
					case 2:
						return (byte)(0) != 0;
					}
					num = ((!(UnityEngine.Object)(subCutscene) != (UnityEngine.Object)(null)) ? 2 : 0);
				}
			}
		}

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

		public new GameObject actor
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 2:
						return ((Slate.ActionClip)(this)).actor;
					case 0:
						return ((UnityEngine.Component)(subCutscene)).gameObject;
					}
					num = ((!((Slate.ActionClip)(this)).isValid) ? 2 : 0);
				}
			}
		}

		float ISubClipContainable.subClipOffset
		{
			get
			{
				return subCutsceneTimeOffset;
			}
			set
			{
				subCutsceneTimeOffset = value;
			}
		}

		float ISubClipContainable.subClipLength
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if (!((Slate.ActionClip)(this)).isValid)
						{
							return 1913848805;
						}
						break;
					case 1:
						return ((Cutscene)(subCutscene)).length;
					}
					num = 1;
				}
			}
		}

		float ISubClipContainable.subClipSpeed
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (!((Slate.ActionClip)(this)).isValid)
						{
							return 1913848805;
						}
						break;
					case 0:
						return ((Cutscene)(subCutscene)).playbackSpeed;
					}
					num = 0;
				}
			}
		}

		protected override void OnEnter()
		{
						goto __obf_state_517_default;
			__obf_state_517_default:
				((Slate.ActionClip)(this)).root;
				if ((UnityEngine.Object)(subCutsceneInst) == (UnityEngine.Object)(null))
				{
					goto __obf_state_517_2;
				}
				goto IL_00ca;
			__obf_state_517_2:
				subCutsceneInst = ((GameObject)(UnityEngine.Object.Instantiate((GameObject)(((UnityEngine.Component)(subCutscene)).gameObject)))).GetComponent<Cutscene>();
				goto IL_00ca;
			__obf_state_517_0:
				((Cutscene)(subCutsceneInst)).OnCutsceneStartedFunc();
				((Cutscene)(subCutsceneInst)).Sample((1913848805));
				if ((UnityEngine.Object)(((Cutscene)(subCutsceneInst)).cameraTrack) != (UnityEngine.Object)(null))
				{
					goto __obf_state_517_1;
				}
				return;
			__obf_state_517_1:
				{
					wasCamTrackActive = ((CutsceneTrack)(((Cutscene)(subCutsceneInst)).cameraTrack)).isActive;
					((CutsceneTrack)(((Cutscene)(subCutsceneInst)).cameraTrack)).isActive = (((byte)(0))) != 0;
					return;
				}
			IL_00ca:
				goto __obf_state_517_0;


		}

		protected override void OnReverseEnter()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					((Cutscene)(subCutsceneInst)).Sample((((Cutscene)(subCutsceneInst)).length));
					if ((UnityEngine.Object)(((Cutscene)(subCutsceneInst)).cameraTrack) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 1:
					wasCamTrackActive = ((CutsceneTrack)(((Cutscene)(subCutsceneInst)).cameraTrack)).isActive;
					((CutsceneTrack)(((Cutscene)(subCutsceneInst)).cameraTrack)).isActive = (((byte)(0))) != 0;
					return;
				}
				num = 1;
			}
		}

		protected override void OnExit()
		{
						goto __obf_state_518_default;
			__obf_state_518_0:
				((CutsceneTrack)(((Cutscene)(subCutsceneInst)).cameraTrack)).isActive = ((wasCamTrackActive ? ((byte)1) : ((byte)0))) != 0;
				goto IL_001a;
			__obf_state_518_default:
				if ((UnityEngine.Object)(((Cutscene)(subCutsceneInst)).cameraTrack) != (UnityEngine.Object)(null))
				{
					goto __obf_state_518_0;
				}
				goto IL_001a;
			__obf_state_518_2:
				{
					((Cutscene)(subCutsceneInst)).Sample((((Cutscene)(subCutsceneInst)).length));
					((Cutscene)(subCutsceneInst)).OnCutsceneStoppedFunc();
					return;
				}
			IL_001a:
				goto __obf_state_518_2;


		}

		protected override void OnReverse()
		{
						goto __obf_state_519_default;
			__obf_state_519_0:
				if ((UnityEngine.Object)(((Cutscene)(subCutsceneInst)).cameraTrack) != (UnityEngine.Object)(null))
				{
					goto __obf_state_519_1;
				}
				goto IL_0090;
			__obf_state_519_default:
				if ((UnityEngine.Object)(subCutsceneInst) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_519_0;
			__obf_state_519_1:
				((CutsceneTrack)(((Cutscene)(subCutsceneInst)).cameraTrack)).isActive = ((wasCamTrackActive ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0090;
			__obf_state_519_2:
				{
					((Cutscene)(subCutsceneInst)).Sample((1913848805));
					return;
				}
			IL_0090:
				goto __obf_state_519_2;


		}

		protected override void OnUpdate(float time, float previousTime)
		{
			float num2 = default;
						goto __obf_state_520_default;
			__obf_state_520_2:
				num2 = time - subCutsceneTimeOffset;
				if (!(num2 < 1913848805))
				{
					goto __obf_state_520_0;
				}
				return;
			__obf_state_520_default:
				if ((UnityEngine.Object)(subCutsceneInst) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_520_2;
			__obf_state_520_0:
				{
					time = ExprUtility.Multiply((num2), (((Cutscene)(subCutsceneInst)).playbackSpeed));
					float num3 = ExprUtility.Subtract((time), (previousTime));
					((Cutscene)(subCutsceneInst)).Sample((Mathf.Repeat((time), (((Cutscene)(subCutsceneInst)).length + num3))));
					return;
				}


		}

		protected override void OnRootDisabled()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					int num2 = 0;
					while (true)
					{
						num = 1;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (num2 >= ((Cutscene)(subCutsceneInst)).directables.Count)
								{
									return;
								}
								try
								{
									switch (0)
									{
									default:
										((Slate.IDirectable)(((Cutscene)(subCutsceneInst)).directables[num2])).RootDisabled();
										break;
									}
								}
								catch (Exception ex)
								{
									switch (0)
									{
									default:
										UnityEngine.Debug.LogException((Exception)(ex), (UnityEngine.Object)(((UnityEngine.Component)(this)).gameObject));
										break;
									}
								}
								num = 0;
								continue;
							}
							break;
						}
						num2 += 1;
					}
				}
				default:
					if ((UnityEngine.Object)(subCutsceneInst) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 0;
					break;
				}
			}
		}

		void IKeepLastFrameHandler.OnKeepLastFrame()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(subCutsceneInst) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 1:
					((Cutscene)(subCutsceneInst)).OnKeepLastFrame();
					return;
				}
				num = 1;
			}
		}

		protected override void OnRootPreDisabled()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					int num2 = ExprUtility.Multiply((-1691519837), (0));
					while (true)
					{
						num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (num2 >= ((Cutscene)(subCutsceneInst)).directables.Count)
								{
									return;
								}
								try
								{
									switch (0)
									{
									default:
										((Slate.IDirectable)(((Cutscene)(subCutsceneInst)).directables[num2])).RootPreDisabled();
										break;
									}
								}
								catch (Exception ex)
								{
									switch (0)
									{
									default:
										UnityEngine.Debug.LogException((Exception)(ex), (UnityEngine.Object)(((UnityEngine.Component)(this)).gameObject));
										break;
									}
								}
								num = 1;
								continue;
							}
							break;
						}
						num2 += 1;
					}
				}
				default:
					if ((UnityEngine.Object)(subCutsceneInst) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 1;
					break;
				}
			}
		}

		public new void Validate(IDirector root, IDirectable parent, IDirector parentCutscene)
		{
			int num = 0;
			CutsceneTrack cutsceneTrack = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (((CutsceneTrack)(cutsceneTrack)).isTrackActive)
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					((SubCutscene)(this)).InstSubCutscene();
					return;
				}
				((Slate.ActionClip)(this)).Validate((Slate.IDirector)(root), (Slate.IDirectable)(parent), (Slate.IDirector)(parentCutscene));
				cutsceneTrack = parent as CutsceneTrack;
				if ((object)cutsceneTrack != null)
				{
					num = 2;
					continue;
				}
				return;
			}
		}

		private void InstSubCutscene()
		{
						goto __obf_state_521_default;
			__obf_state_521_default:
				if ((UnityEngine.Object)(subCutscene) != (UnityEngine.Object)(null))
				{
					goto __obf_state_521_4;
				}
				goto IL_00ce;
			__obf_state_521_4:
				((Slate.ActionClip)(this)).root;
				if ((UnityEngine.Object)(subCutsceneInst) == (UnityEngine.Object)(null))
				{
					goto __obf_state_521_5;
				}
				goto IL_0091;
			__obf_state_521_5:
				subCutsceneInst = ((SubCutscene)(this)).InstantiateRuntimeSubCutscene();
				((SubCutscene)(this)).RegisterSceneChangeEvents();
				goto IL_0091;
			__obf_state_521_1:
				if ((UnityEngine.Object)(subCutsceneInst) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_521_3;
			__obf_state_521_3:
				((Cutscene)(subCutsceneInst)).Validate((Slate.IDirector)(((Slate.ActionClip)(this)).root));
				goto IL_00ce;
			__obf_state_521_0:
				{
					((SubCutscene)(this)).SetSubCutsceneType();
					return;
				}
			IL_00ce:
				goto __obf_state_521_0;
			IL_0091:
				goto __obf_state_521_1;


		}

		private void SetSubCutsceneType()
		{
						goto __obf_state_522_default;
			__obf_state_522_4:
				subCutsceneInst.SubCutsceneType = (ESubCutsceneType)(4);
				goto IL_011d;
			__obf_state_522_2:
				if (((UnityEngine.Object)(subCutscene)).name.Contains("Model"))
				{
					goto __obf_state_522_3;
				}
				goto IL_00e6;
			__obf_state_522_1:
				subCutsceneInst.SubCutsceneType = (ESubCutsceneType)5;
				return;
			__obf_state_522_8:
				subCutsceneInst.SubCutsceneType = (ESubCutsceneType)(1);
				goto IL_00c9;
			__obf_state_522_3:
				subCutsceneInst.SubCutsceneType = (ESubCutsceneType)3;
				goto IL_00e6;
			__obf_state_522_5:
				if (((UnityEngine.Object)(subCutscene)).name.Contains("Scene"))
				{
					goto __obf_state_522_4;
				}
				goto IL_011d;
			__obf_state_522_7:
				if (((UnityEngine.Object)(subCutscene)).name.Contains("Anim"))
				{
					goto __obf_state_522_8;
				}
				goto IL_00c9;
			__obf_state_522_0:
				if (((UnityEngine.Object)(subCutscene)).name.Contains("Effect"))
				{
					goto __obf_state_522_1;
				}
				return;
			__obf_state_522_default:
				{
					if (!(UnityEngine.Object)(subCutscene) == (UnityEngine.Object)(null))
					{
						goto __obf_state_522_7;
					}
					return;
				}
			IL_011d:
				goto __obf_state_522_0;
			IL_00e6:
				goto __obf_state_522_5;
			IL_00c9:
				goto __obf_state_522_2;


		}

		private Cutscene InstantiateRuntimeSubCutscene()
		{
			int num = 5;
			Transform transform2 = default;
			object obj3 = default;
			Transform transform = default;
			Cutscene cutscene = default;
			Cutscene cutscene2 = default;
			object obj = default;
			while (true)
			{
				object obj2;
				object obj4;
				switch (num)
				{
				case 2:
					transform2 = (Transform)obj3;
					num = ((UnityEngine.Object)(transform2) != (UnityEngine.Object)(null) ? 7 : 4);
					break;
				case 6:
					obj2 = ((Transform)(transform)).parent;
					goto IL_0150;
				case 7:
					cutscene = DialogueManager.InstantiateCutscene((GameObject)(((UnityEngine.Component)(subCutscene)).gameObject), (Transform)(transform2));
					if ((UnityEngine.Object)(cutscene) == (UnityEngine.Object)(null))
					{
						return null;
					}
					num = 1;
					break;
				case 3:
					obj4 = ((UnityEngine.Component)(cutscene2)).transform;
					goto IL_0142;
				default:
					cutscene2 = ((Slate.ActionClip)(this)).root as Cutscene;
					if ((UnityEngine.Object)(cutscene2) != (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					obj4 = null;
					goto IL_0142;
				case 0:
					transform = (Transform)obj;
					if ((UnityEngine.Object)(transform) != (UnityEngine.Object)(null))
					{
						num = 6;
						break;
					}
					obj2 = null;
					goto IL_0150;
				case 1:
					((GameObject)(((UnityEngine.Component)(cutscene)).gameObject)).SetActive(((((GameObject)(((UnityEngine.Component)(transform)).gameObject)).activeSelf ? ((byte)1) : ((byte)0))) != 0);
					return cutscene;
				case 4:
					{
						return DialogueManager.InstantiateCutscene((GameObject)(((UnityEngine.Component)(subCutscene)).gameObject), (Transform)(null));
					}
					IL_0150:
					obj3 = obj2;
					num = 2;
					break;
					IL_0142:
					obj = obj4;
					num = 0;
					break;
				}
			}
		}

		private void RegisterSceneChangeEvents()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (sceneUnloadRegistered)
					{
						return;
					}
					break;
				case 0:
					sceneUnloadRegistered = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					return;
				}
				num = 0;
			}
		}

		private void UnregisterSceneChangeEvents()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!sceneUnloadRegistered)
					{
						return;
					}
					break;
				case 1:
					sceneUnloadRegistered = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					return;
				}
				num = 1;
			}
		}

		private void OnActiveSceneChanged(UnityEngine.SceneManagement.Scene oldScene, UnityEngine.SceneManagement.Scene newScene)
		{
			((SubCutscene)(this)).CleanupSubCutsceneInst();
		}

		private void CleanupSubCutsceneInst()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					((SubCutscene)(this)).UnregisterSceneChangeEvents();
					if ((UnityEngine.Object)(subCutsceneInst) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 0:
					DialogueManager.DestroyCutscene((Cutscene)(subCutsceneInst));
					subCutsceneInst = null;
					return;
				}
				num = 0;
			}
		}

		protected override void OnRootDestroyed()
		{
			((Slate.ActionClip)(this)).OnRootDestroyed();
			((SubCutscene)(this)).CleanupSubCutsceneInst();
		}

		string IDirectable.get_name()
		{
			return ((UnityEngine.Object)(this)).name;
		}
	}
}
