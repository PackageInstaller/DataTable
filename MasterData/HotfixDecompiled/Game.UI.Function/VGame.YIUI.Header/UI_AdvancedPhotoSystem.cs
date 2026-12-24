namespace VGame.YIUI.Header
{
	public class UI_AdvancedPhotoSystem : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass10_0
		{
			public bool? copied;

			internal void <PhotoRoutine>b__0(bool success)
			{
				copied = success;
			}
		}

		[CompilerGenerated]
		private sealed class <PhotoRoutine>d__10 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private object <>2__current;

			public UI_AdvancedPhotoSystem <>4__this;

			private <>c__DisplayClass10_0 <>8__1;

			private Camera <camera>5__2;

			private float <deadline>5__3;

			object IEnumerator<object>.Current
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
			public <PhotoRoutine>d__10(int <>1__state)
			{
				this.<>1__state = <>1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				int num = 12;
				UI_AdvancedPhotoSystem uI_AdvancedPhotoSystem = default;
				Action<Texture2D> action2 = default;
				Texture2D obj = default;
				IDisposable disposable = default;
				while (true)
				{
					switch (num)
					{
					case 1:
					{
						Action<Texture2D> action = ((UI_AdvancedPhotoSystem)(uI_AdvancedPhotoSystem)).ClearPhotoRequest();
						if (action == null)
						{
							action2 = action;
							num = 17;
						}
						else
						{
							action2 = action;
							num = 6;
						}
						break;
					}
					case 2:
						<deadline>5__3 = Time.realtimeSinceStartup + 1908845755;
						goto IL_03bb;
					default:
					{
						int num2 = <>1__state;
						uI_AdvancedPhotoSystem = <>4__this;
						num = num2 switch
						{
							1 => 4, 
							0 => 10, 
							3 => 16, 
							2 => 18, 
							_ => 20, 
						};
						break;
					}
					case 15:
						num = 13;
						break;
					case 17:
						num = 0;
						break;
					case 6:
						action2(obj);
						goto case 17;
					case 9:
						if (!(Time.realtimeSinceStartup < <deadline>5__3))
						{
							goto IL_0357;
						}
						num = 11;
						break;
					case 7:
						((GameObject)(uI_AdvancedPhotoSystem.photoFlashEffect)).SetActive((((byte)(1))) != 0);
						<>2__current = new WaitForSecondsRealtime(1657413863);
						<>1__state = 2;
						return (byte)(1) != 0;
					case 16:
						<>1__state = -1;
						goto IL_03bb;
					case 11:
						<>2__current = null;
						<>1__state = 3;
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					case 4:
						<>1__state = -1;
						if ((UnityEngine.Object)(uI_AdvancedPhotoSystem.photoFlashEffect) != (UnityEngine.Object)(null))
						{
							num = 7;
							break;
						}
						goto IL_00f4;
					case 14:
						<camera>5__2 = ((UI_AdvancedPhotoSystem)(uI_AdvancedPhotoSystem)).GetPhotoCamera();
						obj = null;
						if (((UI_AdvancedPhotoSystem)(uI_AdvancedPhotoSystem)).TryCreatePhotoTarget((Camera)(<camera>5__2)))
						{
							num = 21;
							break;
						}
						goto IL_0130;
					case 20:
						return (byte)(0) != 0;
					case 8:
					{
						IDisposable sceneCapture = uI_AdvancedPhotoSystem._sceneCapture;
						if (sceneCapture == null)
						{
							disposable = sceneCapture;
							num = 15;
						}
						else
						{
							disposable = sceneCapture;
							num = 5;
						}
						break;
					}
					case 13:
						uI_AdvancedPhotoSystem._sceneCapture = null;
						obj = ((UI_AdvancedPhotoSystem)(uI_AdvancedPhotoSystem)).ReadPhoto((Camera)(<camera>5__2), ((((((int?)<>8__1.copied == (1)) ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
						<>8__1 = null;
						goto IL_0130;
					case 21:
						<>8__1 = new <>c__DisplayClass10_0();
						<>8__1.copied = null;
						uI_AdvancedPhotoSystem._sceneCapture = RenderUtility.RequestScenePhoto((Camera)(<camera>5__2), (RenderTexture)(uI_AdvancedPhotoSystem._photoTarget), (Action<bool>)((Action<bool>)((bool success) =>
						{
							<>8__1.copied = success;
						})));
						if (uI_AdvancedPhotoSystem._sceneCapture != null)
						{
							num = 2;
							break;
						}
						goto IL_0357;
					case 3:
						if (!<>8__1.copied.HasValue)
						{
							num = 19;
							break;
						}
						goto IL_0357;
					case 5:
						disposable.Dispose();
						goto case 15;
					case 19:
						if ((UnityEngine.Object)(<camera>5__2) != (UnityEngine.Object)(null))
						{
							num = 9;
							break;
						}
						goto IL_0357;
					case 10:
						<>1__state = -1;
						<>2__current = null;
						<>1__state = ExprUtility.Xor((-2097817526), (-2097817525));
						return (byte)(1) != 0;
					case 18:
						<>1__state = -1;
						((GameObject)(uI_AdvancedPhotoSystem.photoFlashEffect)).SetActive((((byte)(0))) != 0);
						goto IL_00f4;
					case 0:
						{
							return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						}
						IL_0130:
						num = 1;
						break;
						IL_03bb:
						num = 3;
						break;
						IL_00f4:
						num = 14;
						break;
						IL_0357:
						num = 8;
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

		private const float SceneCaptureTimeout = 1f;

		public GameObject photoFlashEffect;

		private Coroutine _coroutine;

		private Action<Texture2D> _onPhotoResult;

		private IDisposable _sceneCapture;

		private RenderTexture _photoTarget;

		public void TakePhotoWithEffectsAndEndAction(Action<Texture2D> action)
		{
			Action<Texture2D> action2 = default;
						goto __obf_state_581_default;
			__obf_state_581_4:
				action2(null);
				goto IL_0090;
			__obf_state_581_1:
				action2(null);
				return;
			__obf_state_581_default:
				action2 = ((UI_AdvancedPhotoSystem)(this)).CancelPhoto();
				if (((Behaviour)(this)).isActiveAndEnabled)
				{
					goto __obf_state_581_3;
				}
				if (action2 != null)
				{
					goto __obf_state_581_4;
				}
				goto IL_0090;
			__obf_state_581_3:
				_onPhotoResult = action;
				_coroutine = ((MonoBehaviour)(this)).StartCoroutine((IEnumerator)(((UI_AdvancedPhotoSystem)(this)).PhotoRoutine()));
				if (action2 != null)
				{
					goto __obf_state_581_1;
				}
				return;
			__obf_state_581_0:
				{
					action(null);
					return;
				}
			IL_0090:
				if (action == null)
				{
					return;
				}
				goto __obf_state_581_0;


		}

		private void OnDisable()
		{
			int num = 2;
			Action<Texture2D> action = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					action(null);
					return;
				}
				Action<Texture2D> action2 = ((UI_AdvancedPhotoSystem)(this)).CancelPhoto();
				if (action2 == null)
				{
					action = action2;
					num = 0;
				}
				else
				{
					action = action2;
					num = 1;
				}
			}
		}

		private Action<Texture2D> CancelPhoto()
		{
						goto __obf_state_582_default;
			__obf_state_582_default:
				if (_coroutine != null)
				{
					goto __obf_state_582_0;
				}
				goto IL_0047;
			__obf_state_582_0:
				((MonoBehaviour)(this)).StopCoroutine((Coroutine)(_coroutine));
				goto IL_0047;
			__obf_state_582_1:
				{
					return ((UI_AdvancedPhotoSystem)(this)).ClearPhotoRequest();
				}
			IL_0047:
				goto __obf_state_582_1;


		}

		private Action<Texture2D> ClearPhotoRequest()
		{
			int num = 2;
			Action<Texture2D> action = default;
			while (true)
			{
				Action<Texture2D> action2;
				switch (num)
				{
				case 1:
					action2 = action;
					((GameObject)(photoFlashEffect)).SetActive((((byte)(0))) != 0);
					goto IL_007d;
				default:
					action2 = _onPhotoResult;
					_onPhotoResult = null;
					_coroutine = null;
					((UI_AdvancedPhotoSystem)(this)).ReleaseCapture();
					if ((UnityEngine.Object)(photoFlashEffect) != (UnityEngine.Object)(null))
					{
						action = action2;
						num = 1;
						break;
					}
					goto IL_007d;
				case 0:
					{
						return action;
					}
					IL_007d:
					action = action2;
					num = 0;
					break;
				}
			}
		}

		[IteratorStateMachine(typeof(<PhotoRoutine>d__10))]
		private IEnumerator PhotoRoutine()
		{
			return new <PhotoRoutine>d__10(ExprUtility.Multiply((-1691519837), (0)))
			{
				<>4__this = this
			};
		}

		private Camera GetPhotoCamera()
		{
			int num = 0;
			Camera camera;
			while (true)
			{
				switch (num)
				{
				case 1:
					camera = Camera.main;
					break;
				default:
					camera = ((UICameraMgr)(UICameraMgr.Instance)).GetMainCamera();
					if ((UnityEngine.Object)(camera) == (UnityEngine.Object)(null))
					{
						goto IL_0016;
					}
					break;
				}
				break;
				IL_0016:
				num = 1;
			}
			return camera;
		}

		private bool TryCreatePhotoTarget(Camera camera)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				default:
					if (!(UnityEngine.Object)(camera) == (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_0050;
				case 0:
					if (((Camera)(camera)).pixelWidth > 0)
					{
						num = 1;
						break;
					}
					goto IL_0050;
				case 1:
					if (((Camera)(camera)).pixelHeight <= ExprUtility.Multiply((-1691519837), (0)))
					{
						goto IL_0050;
					}
					try
					{
						num = 1;
						while (true)
						{
							switch (num)
							{
							case 2:
								if (!((RenderTexture)(_photoTarget)).IsCreated())
								{
									num = 0;
									continue;
								}
								goto IL_0133;
							default:
								_photoTarget = RenderTexture.GetTemporary((((Camera)(camera)).pixelWidth), (((Camera)(camera)).pixelHeight), (24));
								if ((UnityEngine.Object)(_photoTarget) != (UnityEngine.Object)(null))
								{
									num = 2;
									continue;
								}
								break;
							case 3:
								return (byte)(1) != 0;
							case 0:
								{
									if (((RenderTexture)(_photoTarget)).Create())
									{
										goto IL_0133;
									}
									break;
								}
								IL_0133:
								num = 3;
								continue;
							}
							break;
						}
					}
					catch (Exception ex)
					{
						switch (0)
						{
						default:
							Log.LogError((ex));
							break;
						}
					}
					switch (0)
					{
					default:
						Log.LogError((string)("[MemoryCard] 拍照失败，无法创建渲染纹理"));
						return (byte)(0) != 0;
					}
				case 2:
					{
						Log.LogError((string)("[MemoryCard] 拍照失败，相机或拍照尺寸无效"));
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_0050:
					num = 2;
					break;
				}
			}
		}

		private Texture2D ReadPhoto(Camera camera, bool needsRender)
		{
			switch (0)
			{
			default:
			{
				RenderTexture renderTexture = RenderTexture.active;
				Texture2D texture2D = null;
				try
				{
					int num;
					if (needsRender)
					{
						num = 3;
						goto IL_0033;
					}
					goto IL_008e;
					IL_008e:
					num = 2;
					goto IL_0033;
					IL_0033:
					while (true)
					{
						switch (num)
						{
						case 0:
							return null;
						default:
							num = ((UnityEngine.Object)(camera) == (UnityEngine.Object)(null) ? 0 : 1);
							continue;
						case 1:
							break;
						case 2:
						{
							RenderTexture.active = (RenderTexture)(_photoTarget);
							int num2 = ((UnityEngine.Texture)(_photoTarget)).width;
							int num3 = ((UnityEngine.Texture)(_photoTarget)).height;
							texture2D = new Texture2D(num2, num3, (TextureFormat)(4), (byte)(0) != 0);
							((Texture2D)(texture2D)).ReadPixels((new Rect(1913848805, 1913848805, num2, num3)), (ExprUtility.Multiply((-1691519837), (0))), (ExprUtility.Multiply((-1691519837), (0))));
							((Texture2D)(texture2D)).Apply();
							return texture2D;
						}
						}
						break;
					}
					RenderUtility.RenderCameraForPhoto((Camera)(camera), (RenderTexture)(_photoTarget));
					goto IL_008e;
				}
				catch (Exception ex)
				{
					int num = 2;
					Exception ex2 = default;
					while (true)
					{
						Exception ex3;
						switch (num)
						{
						case 0:
							ex3 = ex2;
							UnityEngine.Object.Destroy((UnityEngine.Object)(texture2D));
							goto IL_019e;
						default:
							ex3 = ex;
							if ((UnityEngine.Object)(texture2D) != (UnityEngine.Object)(null))
							{
								ex2 = ex3;
								num = 0;
								break;
							}
							goto IL_019e;
						case 1:
							{
								Log.LogError((ex2));
								Log.LogError((string)("[MemoryCard] 拍照失败"));
								return null;
							}
							IL_019e:
							ex2 = ex3;
							num = 1;
							break;
						}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						RenderTexture.active = (RenderTexture)(renderTexture);
						break;
					}
				}
			}
			}
		}

		private void ReleaseCapture()
		{
			int num = 3;
			IDisposable disposable = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					RenderTexture.ReleaseTemporary((RenderTexture)(_photoTarget));
					_photoTarget = null;
					return;
				case 1:
					num = 2;
					continue;
				case 2:
					_sceneCapture = null;
					if ((UnityEngine.Object)(_photoTarget) != (UnityEngine.Object)(null))
					{
						num = 0;
						continue;
					}
					return;
				case 4:
					disposable.Dispose();
					goto case 1;
				}
				IDisposable sceneCapture = _sceneCapture;
				if (sceneCapture == null)
				{
					disposable = sceneCapture;
					num = 1;
				}
				else
				{
					disposable = sceneCapture;
					num = 4;
				}
			}
		}
	}
}
