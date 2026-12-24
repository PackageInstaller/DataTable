namespace VGame.Mono
{
	[Il2CppSetOption(Option.NullChecks, false)]
	public abstract class PrefabSerializerBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <DeserializeAndLoadAsset>d__27<T> : IAsyncStateMachine where T : UnityEngine.Object
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<T> <>t__builder;

			public FastBinaryReader reader;

			public GameObject root;

			public PrefabSerializerBase <>4__this;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				PrefabSerializerBase prefabSerializerBase = <>4__this;
				T result;
				try
				{
					ETTask<T> awaiter;
					if (num == 0)
					{
						awaiter = (ETTask<T>)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
						goto IL_00b7;
					}
					if (((FastBinaryReader)(reader)).ReadBool())
					{
						awaiter = SerializedAssetsManager.LoadAssetAsync<T>(((FastBinaryReader)(reader)).ReadStringDecryption(), root, prefabSerializerBase.IsAsync, (byte)(1) != 0).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (<>1__state = 0);
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_00b7;
					}
					result = null;
					goto end_IL_000e;
					IL_00b7:
					result = awaiter.GetResult();
					end_IL_000e:;
				}
				catch (Exception exception)
				{
					<>1__state = -2;
					<>t__builder.SetException(exception);
					return;
				}
				<>1__state = -2;
				<>t__builder.SetResult(result);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				<>t__builder.SetStateMachine(stateMachine);
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <DeserializeAndLoadSprite>d__28 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<Sprite> <>t__builder;

			public FastBinaryReader reader;

			public PrefabSerializerBase <>4__this;

			public GameObject root;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PrefabSerializerBase prefabSerializerBase = <>4__this;
				Sprite sprite;
				try
				{
					int num2 = ((num == 0) ? 4 : 7);
					ETTask<Sprite> eTTask = default;
					string text = default;
					while (true)
					{
						switch (num2)
						{
						case 6:
							sprite = ((ETTask<Sprite>)(eTTask)).GetResult();
							break;
						case 11:
							num2 = ((!((FastBinaryReader)(reader)).ReadBool()) ? 5 : 3);
							continue;
						case 0:
							eTTask = ((ETTask<Sprite>)(((PrefabSerializerBase)(prefabSerializerBase)).LoadAssetAsync<Sprite>((string)(text), (GameObject)(root)))).GetAwaiter();
							if (!((ETTask<Sprite>)(eTTask)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_01d5;
						case 5:
							sprite = null;
							break;
						case 8:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<Sprite>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<Sprite>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 10:
						{
							string text2 = ((FastBinaryReader)(reader)).ReadStringDecryption();
							eTTask = ((ETTask<Sprite>)(((PrefabSerializerBase)(prefabSerializerBase)).LoadSpriteFromAtlasAsync((string)(text), (string)(text2), (GameObject)(root)))).GetAwaiter();
							if (!((ETTask<Sprite>)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_00a2;
						}
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<Sprite>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<Sprite>*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
							num2 = ((num == ExprUtility.Xor((-2097817526), (-2097817525))) ? 2 : 11);
							continue;
						case 3:
							text = ((FastBinaryReader)(reader)).ReadStringDecryption();
							num2 = ((!((FastBinaryReader)(reader)).ReadBool()) ? 0 : 10);
							continue;
						case 2:
							eTTask = (ETTask<Sprite>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01d5;
						case 4:
							eTTask = (ETTask<Sprite>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00a2;
						case 9:
							{
								sprite = ((ETTask<Sprite>)(eTTask)).GetResult();
								break;
							}
							IL_01d5:
							num2 = 9;
							continue;
							IL_00a2:
							num2 = 6;
							continue;
						}
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder<Sprite>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder<Sprite>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((Sprite)(sprite));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<Sprite>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <DeserializeRawImageTexture>d__25 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<Texture> <>t__builder;

			public FastBinaryReader reader;

			public PrefabSerializerBase <>4__this;

			public GameObject rootObject;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PrefabSerializerBase prefabSerializerBase = <>4__this;
				Texture texture;
				try
				{
					int num2 = ((num == 0) ? 6 : 11);
					ETTask<Texture> eTTask = default;
					ETTask<Sprite> eTTask2 = default;
					Sprite sprite = default;
					while (true)
					{
						switch (num2)
						{
						case 10:
							eTTask = ((ETTask<Texture>)(((PrefabSerializerBase)(prefabSerializerBase)).DeserializeAndLoadAsset<Texture>((FastBinaryReader)(reader), (GameObject)(rootObject)))).GetAwaiter();
							if (!((ETTask<Texture>)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_00bb;
						case 9:
							eTTask2 = ((ETTask<Sprite>)(((PrefabSerializerBase)(prefabSerializerBase)).DeserializeAndLoadAsset<Sprite>((FastBinaryReader)(reader), (GameObject)(rootObject)))).GetAwaiter();
							if (!((ETTask<Sprite>)(eTTask2)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0149;
						case 6:
							eTTask2 = (ETTask<Sprite>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0149;
						case 8:
							num2 = ((!((FastBinaryReader)(reader)).ReadBool()) ? 10 : 9);
							continue;
						default:
							num2 = ((num == (1)) ? 3 : 8);
							continue;
						case 2:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder<Texture>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<Sprite>*)((UIntPtr)(&eTTask2)), ref this);
							return;
						case 4:
							texture = ((ETTask<Texture>)(eTTask)).GetResult();
							break;
						case 7:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<Texture>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<Texture>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 5:
							sprite = ((ETTask<Sprite>)(eTTask2)).GetResult();
							num2 = ((!(UnityEngine.Object)(sprite) != (UnityEngine.Object)(null)) ? 0 : 1);
							continue;
						case 3:
							eTTask = (ETTask<Texture>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00bb;
						case 1:
							texture = ((Sprite)(sprite)).texture;
							break;
						case 0:
							{
								texture = null;
								break;
							}
							IL_00bb:
							num2 = 4;
							continue;
							IL_0149:
							num2 = 5;
							continue;
						}
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					((ETAsyncTaskMethodBuilder<Texture>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				((ETAsyncTaskMethodBuilder<Texture>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((Texture)(texture));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<Texture>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <InstantiateAsync>d__22 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<GameObject> <>t__builder;

			public string key;

			public Transform parent;

			private TaskAwaiter<GameObject> <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				GameObject gameObject;
				try
				{
					int num2 = ((num != 0) ? 0 : 1);
					TaskAwaiter<GameObject> taskAwaiter = default;
					while (true)
					{
						switch (num2)
						{
						default:
						{
							AsyncOperationHandle<GameObject> asyncOperationHandle = Addressables.InstantiateAsync((key), (Transform)(parent), (((byte)(0))) != 0, (((byte)(1))) != 0);
							taskAwaiter = ((AsyncOperationHandle<GameObject>*)((nint)(&asyncOperationHandle)))->Task.GetAwaiter();
							if (!taskAwaiter.IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_00a5;
						}
						case 1:
							taskAwaiter = <>u__1;
							<>u__1 = default;
							num = (<>1__state = -1);
							goto IL_00a5;
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = taskAwaiter;
							((ETAsyncTaskMethodBuilder<GameObject>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(TaskAwaiter<GameObject>*)((UIntPtr)(&taskAwaiter)), ref this);
							return;
						case 2:
							{
								GameObject result = taskAwaiter.GetResult();
								SerializedAssetsManager.RegistInstantiatedObject((GameObject)(result));
								gameObject = result;
								break;
							}
							IL_00a5:
							num2 = 2;
							continue;
						}
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder<GameObject>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder<GameObject>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((GameObject)(gameObject));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<GameObject>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <LoadAssetAsync>d__20<T> : IAsyncStateMachine where T : UnityEngine.Object
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<T> <>t__builder;

			public string key;

			public GameObject rootObject;

			public PrefabSerializerBase <>4__this;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				PrefabSerializerBase prefabSerializerBase = <>4__this;
				T result;
				try
				{
					ETTask<T> awaiter;
					if (num != 0)
					{
						awaiter = SerializedAssetsManager.LoadAssetAsync<T>(key, rootObject, prefabSerializerBase.IsAsync, (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (<>1__state = 0);
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
					}
					else
					{
						awaiter = (ETTask<T>)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
					}
					result = awaiter.GetResult();
				}
				catch (Exception exception)
				{
					<>1__state = -2;
					<>t__builder.SetException(exception);
					return;
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<>t__builder.SetResult(result);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				<>t__builder.SetStateMachine(stateMachine);
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <LoadSpriteFromAtlasAsync>d__21 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<Sprite> <>t__builder;

			public string spriteAtlasKey;

			public string spriteKey;

			public GameObject rootObject;

			public PrefabSerializerBase <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PrefabSerializerBase prefabSerializerBase = <>4__this;
				Sprite sprite;
				try
				{
					int num2 = ((num != 0) ? 3 : 2);
					ETTask<Sprite> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							eTTask = (ETTask<Sprite>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00eb;
						default:
							eTTask = ((ETTask<Sprite>)(SerializedAssetsManager.LoadSprite((string)(spriteAtlasKey), (string)(spriteKey), (GameObject)(rootObject), ((prefabSerializerBase.IsAsync ? ((byte)1) : ((byte)0))) != 0))).GetAwaiter();
							if (!((ETTask<Sprite>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00eb;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<Sprite>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<Sprite>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 1:
							{
								sprite = ((ETTask<Sprite>)(eTTask)).GetResult();
								break;
							}
							IL_00eb:
							num2 = 1;
							continue;
						}
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder<Sprite>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				((ETAsyncTaskMethodBuilder<Sprite>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((Sprite)(sprite));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<Sprite>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <SerializeRawImageTexture>d__24 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncVoidMethodBuilder <>t__builder;

			private void MoveNext()
			{
				try
				{
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception exception = ex;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<>t__builder.SetException(exception);
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<>t__builder.SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				<>t__builder.SetStateMachine(stateMachine);
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		protected const string _nullString = "null";

		public bool IsAsync = (byte)(1) != 0;

		private static List<Type> _ignorCheckType = new List<Type>
		{
			typeof(GameObject),
			typeof(Transform),
			typeof(RectTransform),
			typeof(Canvas),
			typeof(CanvasRenderer),
			typeof(Animator),
			typeof(Camera),
			typeof(SpriteRenderer),
			typeof(BoxCollider2D),
			typeof(ParticleSystem),
			typeof(ParticleSystemRenderer),
			typeof(PlayableDirector),
			typeof(SignalReceiver),
			typeof(Image),
			typeof(RawImage),
			typeof(Text),
			typeof(Button),
			typeof(Toggle),
			typeof(ToggleGroup),
			typeof(InputField),
			typeof(Slider),
			typeof(Scrollbar),
			typeof(ScrollRect),
			typeof(CanvasGroup),
			typeof(VerticalLayoutGroup),
			typeof(HorizontalLayoutGroup),
			typeof(GridLayoutGroup),
			typeof(LayoutElement),
			typeof(ContentSizeFitter),
			typeof(RectMask2D),
			typeof(Mask),
			typeof(GraphicRaycaster)
		};

		private static GameObject _checkObj = null;

		public EPrefabSerializerType SerializerType { get; protected set; }

		public Type ComponentType { get; protected set; }

		public void Serialize(BinaryWriter writer, GameObject obj, List<GameObject> gameObjects)
		{
			((PrefabSerializerBase)(this)).SerializeType((BinaryWriter)(writer));
			((PrefabSerializerBase)(this)).OnSerialize((BinaryWriter)(writer), (GameObject)(obj), (List<GameObject>)(gameObjects));
		}

		private void SerializeType(BinaryWriter writer)
		{
			writer.Write((int)((PrefabSerializerBase)(this)).SerializerType);
		}

		protected virtual void OnSerialize(BinaryWriter writer, GameObject obj, List<GameObject> gameObjects)
		{
		}

		public virtual void DeSerialize(FastBinaryReader reader, GameObject obj, DeSerializeData data)
		{
		}

		public virtual void AfterDeSerialize(DeSerializeData data)
		{
		}

		public void Release(UnityEngine.Component component)
		{
			((PrefabSerializerBase)(this)).OnRelease((UnityEngine.Component)(component));
		}

		protected virtual void OnRelease(UnityEngine.Component component)
		{
		}

		private void CheckComponentRelease(UnityEngine.Component component)
		{
		}

		[AsyncStateMachine(typeof(<LoadAssetAsync>d__20<>))]
		private ETTask<T> LoadAssetAsync<T>(string key, GameObject rootObject) where T : UnityEngine.Object
		{
			<LoadAssetAsync>d__20<T> stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder<T>.Create();
			stateMachine.<>4__this = this;
			stateMachine.key = key;
			stateMachine.rootObject = rootObject;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		[AsyncStateMachine(typeof(<LoadSpriteFromAtlasAsync>d__21))]
		private unsafe ETTask<Sprite> LoadSpriteFromAtlasAsync(string spriteAtlasKey, string spriteKey, GameObject rootObject)
		{
			<LoadSpriteFromAtlasAsync>d__21 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<Sprite>.Create();
			obj.<>4__this = this;
			obj.spriteAtlasKey = spriteAtlasKey;
			obj.spriteKey = spriteKey;
			obj.rootObject = rootObject;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<Sprite>*)((nint)(&obj.<>t__builder)))->Start(ref *(PrefabSerializerBase.<LoadSpriteFromAtlasAsync>d__21*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<Sprite>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<InstantiateAsync>d__22))]
		protected unsafe ETTask<GameObject> InstantiateAsync(string key, Transform parent)
		{
			<InstantiateAsync>d__22 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<GameObject>.Create();
			obj.key = key;
			obj.parent = parent;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<GameObject>*)((nint)(&obj.<>t__builder)))->Start(ref *(PrefabSerializerBase.<InstantiateAsync>d__22*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<GameObject>*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected void SerializeAsset(UnityEngine.Object asset, BinaryWriter writer, bool createAsset = false)
		{
		}

		[AsyncStateMachine(typeof(<SerializeRawImageTexture>d__24))]
		protected void SerializeRawImageTexture(UnityEngine.Object asset, BinaryWriter writer)
		{
			<SerializeRawImageTexture>d__24 stateMachine = default;
			stateMachine.<>t__builder = AsyncVoidMethodBuilder.Create();
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
		}

		[AsyncStateMachine(typeof(<DeserializeRawImageTexture>d__25))]
		protected unsafe ETTask<Texture> DeserializeRawImageTexture(FastBinaryReader reader, GameObject rootObject)
		{
			<DeserializeRawImageTexture>d__25 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<Texture>.Create();
			obj.<>4__this = this;
			obj.reader = reader;
			obj.rootObject = rootObject;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<Texture>*)((nint)(&obj.<>t__builder)))->Start(ref *(PrefabSerializerBase.<DeserializeRawImageTexture>d__25*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<Texture>*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected void SerializeSpriteAsset(Sprite asset, BinaryWriter writer)
		{
		}

		[AsyncStateMachine(typeof(<DeserializeAndLoadAsset>d__27<>))]
		protected ETTask<T> DeserializeAndLoadAsset<T>(FastBinaryReader reader, GameObject root) where T : UnityEngine.Object
		{
			<DeserializeAndLoadAsset>d__27<T> stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder<T>.Create();
			stateMachine.<>4__this = this;
			stateMachine.reader = reader;
			stateMachine.root = root;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		[AsyncStateMachine(typeof(<DeserializeAndLoadSprite>d__28))]
		protected unsafe ETTask<Sprite> DeserializeAndLoadSprite(FastBinaryReader reader, GameObject root)
		{
			<DeserializeAndLoadSprite>d__28 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<Sprite>.Create();
			obj.<>4__this = this;
			obj.reader = reader;
			obj.root = root;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<Sprite>*)((nint)(&obj.<>t__builder)))->Start(ref *(PrefabSerializerBase.<DeserializeAndLoadSprite>d__28*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<Sprite>*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected void SetParentOptimize(Transform t, Transform parent, bool worldPositionStays)
		{
			((Transform)(t)).SetParent((Transform)(parent), ((worldPositionStays ? ((byte)1) : ((byte)0))) != 0);
		}

		protected List<GameObject> GetInstantiatedObjectFromCache(DeSerializeData data, out int instantiateCacheId)
		{
			instantiateCacheId = SerializedAssetsManager.GetInstantiatedObjCacheId((data.PrefabId), (data.InstantiateSerializerId));
			List<GameObject> result = SerializedAssetsManager.GetInstantiatedObjectsFromCache((instantiateCacheId));
			data.InstantiateSerializerId += 1;
			return result;
		}
	}
}
