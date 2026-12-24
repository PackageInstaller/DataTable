namespace Slate.ActionClips
{
	[Name("父子约束挂载")]
	public class ParentConstraintClip : ActorActionClip
	{
		[Serializable]
		public struct ConstraintSourceData
		{
			public Transform sourceTransform;

			public int characterId;

			public string sourcePath;

			public float weight;

			private static readonly Regex CloneRegex = new Regex("_(\\d+)\\(Clone\\)$", (RegexOptions)8);

			public unsafe void UpdatePath(Transform root = null)
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if ((UnityEngine.Object)(sourceTransform) == (UnityEngine.Object)(null))
						{
							return;
						}
						break;
					case 1:
						sourcePath = ((ParentConstraintClip.ConstraintSourceData*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->GetPath((Transform)(sourceTransform), (Transform)(root));
						return;
					}
					num = 1;
				}
			}

			private unsafe string GetPath(Transform target, Transform root)
			{
				int num = 7;
				Transform transform = default;
				int num2 = default;
				string text = default;
				while (true)
				{
					switch (num)
					{
					case 5:
						num = ((!ParentConstraintClip.ConstraintSourceData.TryGetCloneIndex((string)(((UnityEngine.Object)(transform)).name), out *(int*)((UIntPtr)(&num2)))) ? 0 : 4);
						continue;
					case 3:
						if ((UnityEngine.Object)(root) == (UnityEngine.Object)(null))
						{
							num = 1;
							continue;
						}
						goto IL_0086;
					default:
						if (!(UnityEngine.Object)(target) == (UnityEngine.Object)(null))
						{
							num = 3;
							continue;
						}
						return string.Empty;
					case 0:
						text = ((UnityEngine.Object)(transform)).name + "/" + text;
						transform = ((Transform)(transform)).parent;
						goto IL_0091;
					case 6:
						if ((UnityEngine.Object)(transform) != (UnityEngine.Object)(null))
						{
							num = 8;
							continue;
						}
						break;
					case 2:
						text = ((UnityEngine.Object)(target)).name;
						transform = ((Transform)(target)).parent;
						goto IL_0091;
					case 4:
						characterId = num2;
						break;
					case 8:
						if ((UnityEngine.Object)(transform) != (UnityEngine.Object)(root))
						{
							num = 5;
							continue;
						}
						break;
					case 1:
						{
							root = ((Transform)(target)).root;
							goto IL_0086;
						}
						IL_0086:
						num = 2;
						continue;
						IL_0091:
						num = 6;
						continue;
					}
					break;
				}
				return text;
			}

			public static bool TryGetCloneIndex(string name, out int index)
			{
				Match match = default;
								goto __obf_state_487_default;
				__obf_state_487_1:
					return (byte)(1) != 0;
				__obf_state_487_default:
					match = ((Regex)(CloneRegex)).Match((string)(name));
					if (((Group)(match)).Success)
					{
						goto __obf_state_487_3;
					}
					goto IL_0097;
				__obf_state_487_3:
					if (int.TryParse(((Capture)(((GroupCollection)(((Match)(match)).Groups))[(ExprUtility.Xor((-2097817526), (-2097817525)))])).Value, out index))
					{
						goto __obf_state_487_1;
					}
					goto IL_0097;
				__obf_state_487_0:
					{
						index = -1;
						return (byte)(0) != 0;
					}
				IL_0097:
					goto __obf_state_487_0;


			}
		}

		public bool IsActive;

		public float Weight = 1908845755;

		public bool Lock;

		public Vector3 PositionAtRest = Vector3.zero;

		public Vector3 RotationAtRest = Vector3.zero;

		public Axis FreezePositionAxes = (Axis)7;

		public Axis FreezeRotationAxes = (Axis)7;

		public List<ConstraintSourceData> Sources = new List<ConstraintSourceData>();

		[SerializeField]
		[HideInInspector]
		private float _length = 1908845755;

		private ParentConstraint parentConstraint;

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
			((ParentConstraintClip)(this)).AddParentConstraint();
		}

		protected override void OnExit()
		{
			((ParentConstraintClip)(this)).RemoveParentConstraint();
		}

		protected override void OnRootDestroyed()
		{
			((ParentConstraintClip)(this)).RemoveParentConstraint();
		}

		private void AddParentConstraint()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(((Slate.ActionClip)(this)).actor) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 1:
					parentConstraint = GameObjectExt.GetOrAddComponent<ParentConstraint>((GameObject)(((Slate.ActionClip)(this)).actor));
					((ParentConstraintClip)(this)).InitData((ParentConstraint)(parentConstraint));
					return;
				}
				num = 1;
			}
		}

		private unsafe void InitData(ParentConstraint parentConstraint)
		{
			int num = 1;
			int num2 = default;
			Transform transform = default;
			ConstraintSourceData value = default;
			Cutscene cutscene = default;
			GameObject gameObject = default;
			List<ConstraintSource> list = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					num = ((num2 >= Sources.Count) ? 4 : 6);
					break;
				case 0:
					if (!(UnityEngine.Object)(transform) == (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					goto IL_028e;
				case 8:
					transform = ((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).Find((string)(value.sourcePath));
					goto IL_00c4;
				case 10:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00ac;
				case 2:
					if (((Cutscene)(cutscene)).TryGetRuntimeActorCache((value.characterId), out *(GameObject*)((UIntPtr)(&gameObject)), (0), (((byte)(0))) != 0))
					{
						num = 3;
						break;
					}
					goto IL_00c4;
				case 3:
					transform = ((Transform)(((GameObject)(gameObject)).transform)).Find((string)(value.sourcePath));
					goto IL_00c4;
				case 5:
				{
					value.sourceTransform = transform;
					Sources[num2] = value;
					List<ConstraintSource> list2 = list;
					ConstraintSource item = default;
					((ConstraintSource*)((nint)(&item)))->sourceTransform = (Transform)(transform);
					((ConstraintSource*)((nint)(&item)))->weight = (value.weight);
					list2.Add(item);
					goto IL_028e;
				}
				case 11:
					cutscene = ((Slate.ActionClip)(this)).root as Cutscene;
					if ((UnityEngine.Object)(cutscene) != (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_00c4;
				case 9:
					num = ((value.characterId != 0) ? 11 : 8);
					break;
				default:
					((ParentConstraint)(parentConstraint)).constraintActive = ((IsActive ? ((byte)1) : ((byte)0))) != 0;
					((ParentConstraint)(parentConstraint)).weight = (Weight);
					((ParentConstraint)(parentConstraint)).locked = ((Lock ? ((byte)1) : ((byte)0))) != 0;
					((ParentConstraint)(parentConstraint)).translationAtRest = (PositionAtRest);
					((ParentConstraint)(parentConstraint)).rotationAtRest = (RotationAtRest);
					((ParentConstraint)(parentConstraint)).translationAxis = (Axis)((int)FreezePositionAxes);
					((ParentConstraint)(parentConstraint)).rotationAxis = (Axis)((int)FreezeRotationAxes);
					list = new List<ConstraintSource>();
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00ac;
				case 6:
					value = Sources[num2];
					transform = value.sourceTransform;
					if ((UnityEngine.Object)(transform) == (UnityEngine.Object)(null))
					{
						num = 9;
						break;
					}
					goto IL_00c4;
				case 4:
					{
						((ParentConstraint)(parentConstraint)).SetSources((List<ConstraintSource>)(list));
						return;
					}
					IL_00c4:
					num = 0;
					break;
					IL_028e:
					num = 10;
					break;
					IL_00ac:
					num = 7;
					break;
				}
			}
		}

		private void RemoveParentConstraint()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					UnityEngine.Object.DestroyImmediate((UnityEngine.Object)(parentConstraint));
					return;
				case 3:
					num = (Application.isPlaying ? 2 : 1);
					continue;
				case 2:
					UnityEngine.Object.Destroy((UnityEngine.Object)(parentConstraint));
					return;
				}
				if ((UnityEngine.Object)(parentConstraint) != (UnityEngine.Object)(null))
				{
					num = 3;
					continue;
				}
				return;
			}
		}
	}
}
