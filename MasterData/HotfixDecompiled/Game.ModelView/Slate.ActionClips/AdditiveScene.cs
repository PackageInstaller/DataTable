namespace Slate.ActionClips
{
	[Category("Composition")]
	[Description("Additive load a Scene for a duration of time, or permanentely if length is zero.\n\nIf 'Update Root Cutscenes' is true, all root cutscenes objects of that scene will also be updated for the duration of the clip with an optional time offset provided.")]
	public class AdditiveScene : DirectorActionClip, ISubClipContainable, IDirectable
	{
		[SerializeField]
		[HideInInspector]
		private float _length = -2146324607;

		[SerializeField]
		[HideInInspector]
		protected string _scenePath;

		[Tooltip("The position to spawn the SubScene at")]
		public Vector3 scenePosition;

		[Tooltip("The rotation to spawn the SubScene at")]
		public Vector3 sceneRotation;

		[Tooltip("The Space used for ScenePosition and SceneRotation")]
		public MiniTransformSpace space;

		[Tooltip("Should root cutscenes found be updated?")]
		public bool updateRootCutscenes = (byte)(1) != 0;

		[ShowIf("updateRootCutscenes", 1, false)]
		[Tooltip("Update offset of root cutscenes")]
		public float timeOffset;

		private UnityEngine.SceneManagement.Scene subScene;

		private List<Cutscene> rootCutscenes;

		private bool temporary;

		private bool waitLoad;

		float ISubClipContainable.subClipOffset
		{
			get
			{
				return timeOffset;
			}
			set
			{
				timeOffset = value;
			}
		}

		float ISubClipContainable.subClipLength => 1913848805;

		float ISubClipContainable.subClipSpeed => 1913848805;

		public override bool isValid => (string.IsNullOrEmpty(_scenePath) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));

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

		protected override void OnEnter()
		{
			temporary = ((Slate.ActionClip)(this)).length > 1913848805;
			((AdditiveScene)(this)).Activate();
		}

		protected override void OnReverseEnter()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((AdditiveScene)(this)).Activate();
					return;
				}
				if (temporary)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		protected unsafe override void OnUpdate(float time)
		{
			int num2 = default;
						goto __obf_state_513_default;
			__obf_state_513_7:
				if (num2 >= rootCutscenes.Count)
				{
					return;
				}
				goto __obf_state_513_6;
			__obf_state_513_3:
				if (updateRootCutscenes)
				{
					goto __obf_state_513_8;
				}
				return;
			__obf_state_513_2:
				waitLoad = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				((AdditiveScene)(this)).InitializeSubSceneCutscenes();
				goto IL_00bc;
			__obf_state_513_5:
				if (waitLoad)
				{
					goto __obf_state_513_0;
				}
				goto IL_00bc;
			__obf_state_513_4:
				if (temporary)
				{
					goto __obf_state_513_3;
				}
				return;
			__obf_state_513_default:
				if (Application.isPlaying)
				{
					goto __obf_state_513_5;
				}
				goto IL_00bc;
			__obf_state_513_0:
				if (((UnityEngine.SceneManagement.Scene*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref subScene)))->isLoaded)
				{
					goto __obf_state_513_2;
				}
				goto IL_00bc;
			__obf_state_513_6:
				((Cutscene)(rootCutscenes[num2])).Sample((ExprUtility.Subtract((time), (timeOffset))));
				num2 += 1;
				goto IL_011a;
			__obf_state_513_8:
				if (rootCutscenes != null)
				{
					goto __obf_state_513_1;
				}
				return;
			__obf_state_513_1:
				{
					num2 = 0;
					goto IL_011a;
				}
			IL_011a:
				goto __obf_state_513_7;
			IL_00bc:
				goto __obf_state_513_4;


		}

		protected override void OnExit()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((AdditiveScene)(this)).DenitializeSubSceneCutscenes((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((AdditiveScene)(this)).Deactivate();
					return;
				}
				if (temporary)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		protected override void OnReverse()
		{
			((AdditiveScene)(this)).DenitializeSubSceneCutscenes((((byte)(0))) != 0);
			((AdditiveScene)(this)).Deactivate();
		}

		private void Activate()
		{
						goto __obf_state_514_default;
			__obf_state_514_0:
				if (!((Slate.ActionClip)(this)).RootTimeWithinRange())
				{
					return;
				}
				goto __obf_state_514_1;
			__obf_state_514_default:
				if (!string.IsNullOrEmpty(_scenePath))
				{
					goto __obf_state_514_0;
				}
				return;
			__obf_state_514_1:
				waitLoad = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				SceneManager.LoadSceneAsync((string)(((AdditiveScene)(this)).CleanPath((string)(_scenePath))), (LoadSceneMode)(1));
				subScene = SceneManager.GetSceneByPath((string)(_scenePath));
				return;


		}

		private void Deactivate()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (string.IsNullOrEmpty(_scenePath))
					{
						return;
					}
					break;
				case 0:
					SceneManager.UnloadSceneAsync((string)(((AdditiveScene)(this)).CleanPath((string)(_scenePath))));
					waitLoad = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					return;
				}
				num = 0;
			}
		}

		private string CleanPath(string path)
		{
			return path.Replace("Assets/", "").Replace(".unity", "");
		}

		private unsafe void InitializeSubSceneCutscenes()
		{
			int num = 6;
			int num2 = default;
			Cutscene cutscene = default;
			GameObject gameObject = default;
			IDirectableCamera directableCamera = default;
			GameObject[] array = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					num2 += 1;
					goto IL_01dc;
				case 0:
					cutscene = ((GameObject)(gameObject)).GetComponent<Cutscene>();
					if ((UnityEngine.Object)(cutscene) != (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					goto IL_00c7;
				case 4:
					((GameObject)(((IDirectableCamera)(directableCamera)).gameObject)).SetActive((((byte)(0))) != 0);
					goto IL_00c7;
				default:
					rootCutscenes = new List<Cutscene>();
					if (((UnityEngine.SceneManagement.Scene*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref subScene)))->isLoaded)
					{
						num = 3;
						break;
					}
					return;
				case 2:
					if (num2 >= array.Length)
					{
						return;
					}
					num = 7;
					break;
				case 7:
				{
					gameObject = array[num2];
					Transform transform = ((GameObject)(gameObject)).transform;
					((Transform)(transform)).position = ((((Transform)(transform)).position) + (((Slate.ActionClip)(this)).TransformPosition((scenePosition), (Slate.TransformSpace)((int)space))));
					Transform transform2 = ((GameObject)(gameObject)).transform;
					((Transform)(transform2)).rotation = ((((Transform)(transform2)).rotation) * (((Slate.ActionClip)(this)).TransformRotation((sceneRotation), (Slate.TransformSpace)((int)space))));
					directableCamera = ((GameObject)(gameObject)).GetComponent((System.Type)(typeof(IDirectableCamera))) as IDirectableCamera;
					num = ((directableCamera != null) ? 4 : 0);
					break;
				}
				case 1:
					array = ((UnityEngine.SceneManagement.Scene*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref subScene)))->GetRootGameObjects();
					num2 = 0;
					goto IL_01dc;
				case 5:
					rootCutscenes.Add(cutscene);
					goto IL_00c7;
				case 3:
					{
						if (((UnityEngine.SceneManagement.Scene*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref subScene)))->IsValid())
						{
							num = 1;
							break;
						}
						return;
					}
					IL_01dc:
					num = 2;
					break;
					IL_00c7:
					num = 8;
					break;
				}
			}
		}

		private void DenitializeSubSceneCutscenes(bool forward)
		{
			int num = 0;
			Cutscene current = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (rootCutscenes != null)
					{
						goto IL_0016;
					}
					break;
				case 1:
				{
					List<Cutscene>.Enumerator enumerator = rootCutscenes.GetEnumerator();
					try
					{
						while (true)
						{
							IL_005f:
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 1:
									if (!enumerator.MoveNext())
									{
										goto end_IL_0047;
									}
									num = 2;
									continue;
								case 0:
									((Cutscene)(current)).SkipAll();
									break;
								default:
									current = enumerator.Current;
									if ((UnityEngine.Object)(current) != (UnityEngine.Object)(null))
									{
										num = ((!forward) ? 3 : 0);
										continue;
									}
									break;
								case 3:
									((Cutscene)(current)).Rewind();
									break;
								}
								goto IL_005f;
								continue;
								end_IL_0047:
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
					break;
				}
				}
				break;
				IL_0016:
				num = 1;
			}
			switch (0)
			{
			}
			rootCutscenes = null;
		}

		string IDirectable.get_name()
		{
			return ((UnityEngine.Object)(this)).name;
		}
	}
}
