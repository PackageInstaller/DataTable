namespace VGame.FunctionView
{
	public abstract class StageActor
	{
		public string Key;

		public GameObject Go;

		public Animator Animator;

		public string ControllerPath;

		private bool _origApplyRootMotion;

		private AnimatorCullingMode _origCullingMode;

		private bool _origAnimatorEnabled;

		public abstract bool Setup(StageActorConfig config, Transform parent);

		public abstract void Release();

		public virtual bool Matches(StageActorConfig config)
		{
			return (byte)(1) != 0;
		}

		protected Animator SetupAnimator(GameObject go)
		{
			Animator animator = default;
						goto __obf_state_259_default;
			__obf_state_259_default:
				animator = ((GameObject)(go)).GetComponent<Animator>();
				if ((UnityEngine.Object)(animator) == (UnityEngine.Object)(null))
				{
					goto __obf_state_259_0;
				}
				goto IL_0046;
			__obf_state_259_0:
				animator = ((GameObject)(go)).AddComponent<Animator>();
				goto IL_0046;
			__obf_state_259_1:
				{
					_origApplyRootMotion = ((Animator)(animator)).applyRootMotion;
					_origCullingMode = ((Animator)(animator)).cullingMode;
					_origAnimatorEnabled = ((Behaviour)(animator)).enabled;
					((Behaviour)(animator)).enabled = (((byte)(1))) != 0;
					((Animator)(animator)).applyRootMotion = (((byte)(0))) != 0;
					((Animator)(animator)).cullingMode = (AnimatorCullingMode)(0);
					Animator = animator;
					return animator;
				}
			IL_0046:
				goto __obf_state_259_1;


		}

		protected void RestoreAnimator()
		{
			int num = 2;
			Animator animator = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((Animator)(animator)).WriteDefaultValues();
					goto IL_0056;
				case 0:
					if ((UnityEngine.Object)(((Animator)(animator)).runtimeAnimatorController) != (UnityEngine.Object)(null))
					{
						num = 3;
						continue;
					}
					goto IL_0056;
				case 1:
					{
						((Animator)(animator)).runtimeAnimatorController = (RuntimeAnimatorController)(null);
						((Animator)(animator)).applyRootMotion = ((_origApplyRootMotion ? ((byte)1) : ((byte)0))) != 0;
						((Animator)(animator)).cullingMode = (AnimatorCullingMode)((int)_origCullingMode);
						((Behaviour)(animator)).enabled = ((_origAnimatorEnabled ? ((byte)1) : ((byte)0))) != 0;
						return;
					}
					IL_0056:
					num = 1;
					continue;
				}
				animator = Animator;
				if ((UnityEngine.Object)(animator) == (UnityEngine.Object)(null))
				{
					return;
				}
				num = 0;
			}
		}

		public unsafe static string DescribeAnimator(Animator animator)
		{
			int num = 5;
			AnimatorClipInfo[] array = default;
			object obj7 = default;
			object obj17 = default;
			object obj15 = default;
			object obj13 = default;
			object obj11 = default;
			object obj9 = default;
			object obj = default;
			object obj2 = default;
			object obj3 = default;
			object obj4 = default;
			object obj5 = default;
			object obj6 = default;
			while (true)
			{
				string text;
				object obj8;
				object obj10;
				object obj12;
				object obj14;
				object obj16;
				string text2;
				switch (num)
				{
				case 3:
					text = ((UnityEngine.Object)(((AnimatorClipInfo*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref array[ExprUtility.Multiply((-1691519837), (0))])))->clip)).name;
					goto IL_01a1;
				case 2:
				{
					string text3 = (string)obj7;
					string text4 = ((Transform)(((UnityEngine.Component)(animator)).transform)).position.z.ToString("F0");
					if (!((GameObject)(((UnityEngine.Component)(animator)).gameObject)).activeInHierarchy)
					{
						obj17 = " active=";
						obj15 = text4;
						obj13 = " z=";
						obj11 = text3;
						obj9 = "clip=";
						num = 8;
					}
					else
					{
						obj17 = " active=";
						obj15 = text4;
						obj13 = " z=";
						obj11 = text3;
						obj9 = "clip=";
						num = 0;
					}
					break;
				}
				case 1:
					array = ((Animator)(animator)).GetCurrentAnimatorClipInfo((0));
					if (array.Length != 0)
					{
						num = 7;
						break;
					}
					goto IL_0131;
				case 7:
					if ((UnityEngine.Object)(((AnimatorClipInfo*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref array[0])))->clip) != (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					goto IL_0131;
				case 8:
					obj8 = obj9;
					obj10 = obj11;
					obj12 = obj13;
					obj14 = obj15;
					obj16 = obj17;
					text2 = "0";
					goto IL_01d8;
				case 6:
					if (!(UnityEngine.Object)(((Animator)(animator)).runtimeAnimatorController) == (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					return "noController";
				case 0:
					obj8 = obj9;
					obj10 = obj11;
					obj12 = obj13;
					obj14 = obj15;
					obj16 = obj17;
					text2 = "1";
					goto IL_01d8;
				default:
					if (!(UnityEngine.Object)(animator) == (UnityEngine.Object)(null))
					{
						num = 6;
						break;
					}
					return "noAnimator";
				case 4:
					{
						return ZString.Concat((string)(obj), (string)(obj2), (string)(obj3), (string)(obj4), (string)(obj5), (string)(obj6));
					}
					IL_01a1:
					obj7 = text;
					num = 2;
					break;
					IL_0131:
					text = "none";
					goto IL_01a1;
					IL_01d8:
					obj6 = text2;
					obj5 = obj16;
					obj4 = obj14;
					obj3 = obj12;
					obj2 = obj10;
					obj = obj8;
					num = 4;
					break;
				}
			}
		}

		protected static void SetLayerRecursive(GameObject go, int layer, List<KeyValuePair<GameObject, int>> record = null)
		{
			int num;
			if (record != null)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_003e;
			IL_003e:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				((GameObject)(go)).layer = (layer);
				IEnumerator enumerator = ((GameObject)(go)).transform.GetEnumerator();
				try
				{
					while (true)
					{
						num = 1;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								return;
							}
							break;
						}
						StageActor.SetLayerRecursive((GameObject)(((UnityEngine.Component)((Transform)enumerator.Current)).gameObject), (layer), (List<KeyValuePair<GameObject, int>>)(record));
					}
				}
				finally
				{
					switch (0)
					{
					default:
						if (enumerator is IDisposable disposable)
						{
							disposable.Dispose();
						}
						break;
					}
				}
			}
			}
			record.Add(new KeyValuePair<GameObject, int>(go, ((GameObject)(go)).layer));
			goto IL_003e;
		}
	}
}
