namespace VGame.YIUI
{
	public class ClickParticleEffect : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class <ReturnToPoolAfterDelay>d__18 : IEnumerator<float>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private float <>2__current;

			public float delay;

			public ClickParticleEffect <>4__this;

			float IEnumerator<float>.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			[DebuggerHidden]
			public <ReturnToPoolAfterDelay>d__18(int <>1__state)
			{
				this.<>1__state = <>1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				int num = 0;
				int num2 = default;
				ClickParticleEffect clickParticleEffect = default;
				while (true)
				{
					switch (num)
					{
					default:
						num2 = <>1__state;
						clickParticleEffect = <>4__this;
						num = ((num2 == 0) ? 6 : 3);
						break;
					case 3:
						num = ((num2 != (1)) ? 7 : 8);
						break;
					case 5:
					{
						GameObject gameObject = clickParticleEffect.effectObjQue.Dequeue();
						((UnityEngine.Pool.ObjectPool<GameObject>)(clickParticleEffect.particlePool)).Release((GameObject)(gameObject));
						goto IL_008e;
					}
					case 7:
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					case 4:
						num = ((delay > 1913848805) ? 1 : 9);
						break;
					case 1:
						<>2__current = 338362722;
						<>1__state = ExprUtility.Xor((-2097817526), (-2097817525));
						return (byte)(1) != 0;
					case 6:
						<>1__state = -1;
						goto IL_00d6;
					case 9:
						if (clickParticleEffect.effectObjQue.Count > 0)
						{
							num = 5;
							break;
						}
						goto IL_008e;
					case 8:
						<>1__state = -1;
						delay -= Time.deltaTime;
						goto IL_00d6;
					case 2:
						{
							return (byte)(0) != 0;
						}
						IL_008e:
						num = 2;
						break;
						IL_00d6:
						num = 4;
						break;
					}
				}
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}
		}

		[SerializeField]
		private GameObject particlePrefab;

		[SerializeField]
		private Canvas targetCanvas;

		[SerializeField]
		private int initialPoolSize = 1;

		[SerializeField]
		private int maxPoolSize = 10;

		private Camera uiCamera;

		private UnityEngine.EventSystems.EventSystem eventSystem;

		[PoolManualRelease("由 ClickParticleEffect 自行 Get/Release 维护")]
		private UnityEngine.Pool.ObjectPool<GameObject> particlePool;

		private InputAction clickAction;

		private InputAction mousePositionAction;

		private Queue<GameObject> effectObjQue = new Queue<GameObject>();

		private float maxDuration;

		private void Awake()
		{
			particlePool = new UnityEngine.Pool.ObjectPool<GameObject>(CreateParticle, OnTakeFromPool, OnReturnToPool, OnDestroyParticle, (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0, initialPoolSize, maxPoolSize);
			uiCamera = YIUIFramework.Singleton<PanelMgr>.Inst.UICamera;
			InputActionMap inputActionMap = new InputActionMap("MouseActions");
			clickAction = ((InputActionMap)(inputActionMap)).AddAction((string)("leftClick"), (InputActionType)(0), (string)("<Mouse>/leftButton"), (string)(null), (string)(null), (string)(null), (string)(null));
			mousePositionAction = ((InputActionMap)(inputActionMap)).AddAction((string)("mousePosition"), (InputActionType)(0), (string)("<Mouse>/position"), (string)(null), (string)(null), (string)(null), (string)(null));
			((InputAction)(clickAction)).performed += (Action<InputAction.CallbackContext>)((Action<InputAction.CallbackContext>)((InputAction.CallbackContext ctx) =>
			{
				((ClickParticleEffect)(this)).HandleClick((((InputAction)(mousePositionAction)).ReadValue<Vector2>()));
			}));
			((InputActionMap)(inputActionMap)).Enable();
			ParticleSystem[] array = ((GameObject)(particlePrefab)).GetComponentsInChildren<ParticleSystem>((((byte)(1))) != 0);
			maxDuration = ((ClickParticleEffect)(this)).CalculateMaxParticleDuration((array));
		}

		private void Start()
		{
						goto __obf_state_0_default;
			__obf_state_0_1:
				UnityEngine.Debug.LogError(("场景中未找到EventSystem！"));
				return;
			__obf_state_0_3:
				if (!(UnityEngine.Object)(eventSystem))
				{
					goto __obf_state_0_1;
				}
				return;
			__obf_state_0_0:
				UnityEngine.Debug.LogError(("未指定粒子系统预设！"));
				goto IL_0037;
			__obf_state_0_default:
				{
					eventSystem = UnityEngine.Object.FindObjectOfType<UnityEngine.EventSystems.EventSystem>();
					if (!(UnityEngine.Object)(particlePrefab))
					{
						goto __obf_state_0_0;
					}
					goto IL_0037;
				}
			IL_0037:
				goto __obf_state_0_3;


		}

		private void OnDisable()
		{
			while (true)
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 1:
						if (effectObjQue.Count > 0)
						{
							num = 0;
							continue;
						}
						return;
					}
					break;
				}
				GameObject gameObject = effectObjQue.Dequeue();
				((UnityEngine.Pool.ObjectPool<GameObject>)(particlePool)).Release((GameObject)(gameObject));
			}
		}

		private void OnDestroy()
		{
			int num = 3;
			InputAction inputAction2 = default;
			InputAction inputAction = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					num = 5;
					break;
				default:
				{
					InputAction inputAction4 = clickAction;
					if (inputAction4 == null)
					{
						inputAction2 = inputAction4;
						num = 1;
					}
					else
					{
						inputAction2 = inputAction4;
						num = 4;
					}
					break;
				}
				case 5:
				{
					InputAction inputAction3 = mousePositionAction;
					if (inputAction3 == null)
					{
						inputAction = inputAction3;
						num = 0;
					}
					else
					{
						inputAction = inputAction3;
						num = 2;
					}
					break;
				}
				case 4:
					((InputAction)(inputAction2)).Disable();
					goto case 1;
				case 2:
					((InputAction)(inputAction)).Disable();
					return;
				}
			}
		}

		private void HandleClick(Vector2 screenPos)
		{
			((ClickParticleEffect)(this)).CreateParticleEffect((screenPos));
		}

		private unsafe void CreateParticleEffect(Vector2 screenPos)
		{
			int num = 6;
			GameObject gameObject = default;
			RectTransform rectTransform5 = default;
			Vector2 vector2 = default;
			RectTransform rectTransform2 = default;
			ParticleSystem[] array = default;
			int num2 = default;
			RectTransform rectTransform4 = default;
			Vector2 vector4 = default;
			RectTransform rectTransform3 = default;
			Vector2 vector3 = default;
			object obj2 = default;
			while (true)
			{
				RectTransform rectTransform;
				Vector2 vector;
				object obj;
				switch (num)
				{
				case 8:
				{
					gameObject = ((UnityEngine.Pool.ObjectPool<GameObject>)(particlePool)).Get();
					rectTransform5 = ((UnityEngine.Component)(targetCanvas)).GetComponent<RectTransform>();
					RectTransform rectTransform6 = rectTransform5;
					if (((Canvas)(targetCanvas)).renderMode != RenderMode.ScreenSpaceOverlay)
					{
						vector2 = screenPos;
						rectTransform2 = rectTransform6;
						num = 10;
					}
					else
					{
						vector2 = screenPos;
						rectTransform2 = rectTransform6;
						num = 2;
					}
					break;
				}
				default:
					if (!(UnityEngine.Object)(particlePrefab))
					{
						return;
					}
					num = 3;
					break;
				case 2:
					rectTransform = rectTransform2;
					vector = vector2;
					obj = null;
					goto IL_0263;
				case 10:
					rectTransform = rectTransform2;
					vector = vector2;
					obj = uiCamera;
					goto IL_0263;
				case 3:
					if (particlePool != null)
					{
						num = 8;
						break;
					}
					return;
				case 9:
				{
					ParticleSystem obj3 = array[num2];
					((ParticleSystem)(obj3)).Stop((((byte)(1))) != 0, (ParticleSystemStopBehavior)(0));
					((ParticleSystem)(obj3)).Play((((byte)(1))) != 0);
					num2 = ExprUtility.Add((num2), (1));
					goto IL_00b1;
				}
				case 7:
					((Transform)(rectTransform4)).SetParent((Transform)(rectTransform5), (((byte)(0))) != 0);
					((Transform)(rectTransform4)).localPosition = ((Vector3)(vector4));
					((Transform)(rectTransform4)).localRotation = (Quaternion.identity);
					((Transform)(rectTransform4)).localScale = (Vector3.one);
					array = ((GameObject)(gameObject)).GetComponentsInChildren<ParticleSystem>((((byte)(1))) != 0);
					num2 = 0;
					goto IL_00b1;
				case 4:
					rectTransform4 = ((GameObject)(gameObject)).AddComponent<RectTransform>();
					goto IL_00dc;
				case 5:
					RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)(rectTransform3), (vector3), (Camera)(obj2), out vector4);
					rectTransform4 = ((GameObject)(gameObject)).GetComponent<RectTransform>();
					if ((UnityEngine.Object)(rectTransform4) == (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					goto IL_00dc;
				case 1:
					num = ((num2 >= array.Length) ? 0 : 9);
					break;
				case 0:
					{
						effectObjQue.Enqueue(gameObject);
						Timing.RunCoroutine((IEnumerator<float>)(((IEnumerator<float>)(((ClickParticleEffect)(this)).ReturnToPoolAfterDelay((maxDuration)))).CancelWith((GameObject)(((UnityEngine.Component)(this)).gameObject))), (GameObject)(((UnityEngine.Component)(this)).gameObject));
						return;
					}
					IL_0263:
					obj2 = obj;
					vector3 = vector;
					rectTransform3 = rectTransform;
					num = 5;
					break;
					IL_00dc:
					num = 7;
					break;
					IL_00b1:
					num = 1;
					break;
				}
			}
		}

		private unsafe float CalculateMaxParticleDuration(ParticleSystem[] activeParticleSystems)
		{
			ParticleSystem[] array = default;
			int num2 = default;
			float num3 = default;
						goto __obf_state_1_default;
			__obf_state_1_3:
				{
					ParticleSystem.MainModule mainModule = ((ParticleSystem)(array[num2])).main;
					float num4 = ((ParticleSystem.MainModule*)((nint)(&mainModule)))->duration;
					ParticleSystem.MinMaxCurve minMaxCurve = ((ParticleSystem.MainModule*)((nint)(&mainModule)))->startLifetime;
					float num5 = num4 + ((ParticleSystem.MinMaxCurve*)((nint)(&minMaxCurve)))->constantMax;
					if (num5 > num3)
					{
						num3 = num5;
					}
					goto __obf_state_1_2;
				}
			__obf_state_1_2:
				num2 = ExprUtility.Add((num2), (1));
				goto IL_0031;
			__obf_state_1_default:
				num3 = 1913848805;
				array = activeParticleSystems;
				num2 = 0;
				goto IL_0031;
			__obf_state_1_0:
				{
					if (num2 < array.Length)
					{
						goto __obf_state_1_3;
					}
					return num3;
				}
			IL_0031:
				goto __obf_state_1_0;


		}

		[IteratorStateMachine(typeof(<ReturnToPoolAfterDelay>d__18))]
		private IEnumerator<float> ReturnToPoolAfterDelay(float delay)
		{
			return new <ReturnToPoolAfterDelay>d__18(0)
			{
				<>4__this = this,
				delay = delay
			};
		}

		private GameObject CreateParticle()
		{
			int num = 2;
			int num2 = default;
			ParticleSystemRenderer[] array = default;
			GameObject gameObject = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (num2 < array.Length)
					{
						num = 1;
						continue;
					}
					return gameObject;
				case 1:
				{
					ParticleSystemRenderer obj = array[num2];
					((Renderer)(obj)).sortingOrder = (((Renderer)(obj)).sortingOrder % (20) + ((Canvas)(targetCanvas)).sortingOrder);
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					break;
				}
				default:
					gameObject = UnityEngine.Object.Instantiate((GameObject)(particlePrefab));
					((GameObject)(gameObject)).SetActive((((byte)(0))) != 0);
					array = ((GameObject)(gameObject)).GetComponentsInChildren<ParticleSystemRenderer>((((byte)(1))) != 0);
					num2 = 0;
					break;
				}
				num = 0;
			}
		}

		private void OnTakeFromPool(GameObject particle)
		{
			((GameObject)(particle)).SetActive((((byte)(1))) != 0);
		}

		private void OnReturnToPool(GameObject particle)
		{
			((GameObject)(particle)).SetActive((((byte)(0))) != 0);
		}

		private void OnDestroyParticle(GameObject particle)
		{
			UnityEngine.Object.Destroy((UnityEngine.Object)(particle));
		}
	}
}
