namespace VGame.Mono
{
	[Il2CppSetOption(Option.NullChecks, false)]
	public class PlayableDirectorSerializer : PrefabSerializerDelayBindReference<PlayableDirector>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass9_0
		{
			[StructLayout(LayoutKind.Auto)]
			private struct <<DeSerialize>b__0>d : IAsyncStateMachine
			{
				public int <>1__state;

				public ETAsyncTaskMethodBuilder <>t__builder;

				public <>c__DisplayClass9_0 <>4__this;

				private PlayableDirector <>7__wrap1;

				private object <>u__1;

				private unsafe void MoveNext()
				{
					switch (0)
					{
					}
					int num = <>1__state;
					<>c__DisplayClass9_0 obj = <>4__this;
					try
					{
						int num2 = ((num == 0) ? 0 : 3);
						ETTask<PlayableAsset> eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 0:
								eTTask = (ETTask<PlayableAsset>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_006f;
							case 2:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<PlayableAsset>*)((UIntPtr)(&eTTask)), ref this);
								return;
							default:
								<>7__wrap1 = obj.script;
								eTTask = ((ETTask<PlayableAsset>)(((PrefabSerializerBase)(obj.<>4__this)).DeserializeAndLoadAsset<PlayableAsset>((FastBinaryReader)(obj.reader), (GameObject)(obj.data.RootObject)))).GetAwaiter();
								if (!((ETTask<PlayableAsset>)(eTTask)).IsCompleted)
								{
									num2 = 2;
									continue;
								}
								goto IL_006f;
							case 1:
								{
									PlayableAsset playableAsset = ((ETTask<PlayableAsset>)(eTTask)).GetResult();
									((PlayableDirector)(<>7__wrap1)).playableAsset = (PlayableAsset)(playableAsset);
									<>7__wrap1 = null;
									break;
								}
								IL_006f:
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
						((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
						return;
					}
					switch (0)
					{
					}
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult();
				}

				void IAsyncStateMachine.MoveNext()
				{
					//ILSpy generated this explicit interface implementation from .override directive in MoveNext
					this.MoveNext();
				}

				[DebuggerHidden]
				private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
				{
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
				}

				void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
				{
					//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
					this.SetStateMachine(stateMachine);
				}
			}

			public PlayableDirector script;

			public PlayableDirectorSerializer <>4__this;

			public FastBinaryReader reader;

			public DeSerializeData data;

			[AsyncStateMachine(typeof(<<DeSerialize>b__0>d))]
			internal unsafe ETTask <DeSerialize>b__0()
			{
				<<DeSerialize>b__0>d obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.<>4__this = this;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(PlayableDirectorSerializer.<>c__DisplayClass9_0.<<DeSerialize>b__0>d*)((UIntPtr)(&obj)));
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}
		}

		private static Stack<List<string>> _listPool = new Stack<List<string>>();

		private static Dictionary<PlayableDirector, List<string>> _objReferenceDatas = new Dictionary<PlayableDirector, List<string>>();

		public PlayableDirectorSerializer()
		{
			((PrefabSerializerBase)(this)).SerializerType = (EPrefabSerializerType)(12);
			((PrefabSerializerBase)(this)).ComponentType = (Type)(typeof(PlayableDirector));
		}

		private List<string> GetObjReferenceData(PlayableDirector script)
		{
			switch (0)
			{
			default:
			{
				if (_objReferenceDatas.TryGetValue(script, out var value))
				{
					return value;
				}
				return null;
			}
			}
		}

		private void AddObjReferenceData(PlayableDirector script, string data)
		{
			List<string> value = default;
						goto __obf_state_129_default;
			__obf_state_129_default:
				if (!_objReferenceDatas.TryGetValue(script, out value))
				{
					goto __obf_state_129_1;
				}
				goto IL_0055;
			__obf_state_129_1:
				value = ((PlayableDirectorSerializer)(this)).GetFromPool();
				_objReferenceDatas[script] = value;
				goto IL_0055;
			__obf_state_129_2:
				{
					value.Add(data);
					return;
				}
			IL_0055:
				goto __obf_state_129_2;


		}

		private void RemoveObjReferenceData(PlayableDirector script)
		{
			int num = 0;
			List<string> value = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((PlayableDirectorSerializer)(this)).ReleaseToPool((List<string>)(value));
					_objReferenceDatas.Remove(script);
					return;
				}
				if (_objReferenceDatas.TryGetValue(script, out value))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		private List<string> GetFromPool()
		{
			int num2 = default;
						goto __obf_state_130_default;
			__obf_state_130_default:
				if (_listPool.Count == 0)
				{
					goto __obf_state_130_2;
				}
				goto IL_0038;
			__obf_state_130_1:
				_listPool.Push(new List<string>());
				num2 += 1;
				goto IL_0096;
			__obf_state_130_4:
				if (num2 < ExprUtility.Add((-201418147), (201418157)))
				{
					goto __obf_state_130_1;
				}
				goto IL_0038;
			__obf_state_130_2:
				num2 = 0;
				goto IL_0096;
			__obf_state_130_0:
				{
					return _listPool.Pop();
				}
			IL_0038:
				goto __obf_state_130_0;
			IL_0096:
				goto __obf_state_130_4;


		}

		private void ReleaseToPool(List<string> list)
		{
			list.Clear();
			_listPool.Push(list);
		}

		protected override void OnSerialize(BinaryWriter writer, GameObject obj, List<GameObject> gameObjects)
		{
			int num = 6;
			IEnumerator<TrackAsset> enumerator = default;
			TimelineAsset timelineAsset = default;
			PlayableDirector playableDirector = default;
			List<GameObject> list = default;
			UnityEngine.Object obj2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					enumerator = ((TimelineAsset)(timelineAsset)).GetRootTracks().GetEnumerator();
					goto IL_003f;
				case 4:
					if (!enumerator.MoveNext())
					{
						goto IL_005b;
					}
					num = 5;
					break;
				default:
					playableDirector = ((GameObject)(obj)).GetComponent<PlayableDirector>();
					((PrefabSerializerBase)(this)).SerializeAsset((UnityEngine.Object)(((PlayableDirector)(playableDirector)).playableAsset), (BinaryWriter)(writer), (((byte)(0))) != 0);
					list = new List<GameObject>();
					timelineAsset = (TimelineAsset)((PlayableDirector)(playableDirector)).playableAsset;
					if ((UnityEngine.Object)(timelineAsset) != (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					goto IL_005b;
				case 5:
					obj2 = ((PlayableDirector)(playableDirector)).GetGenericBinding((UnityEngine.Object)(enumerator.Current));
					num = ((UnityEngine.Object)(obj2) != (UnityEngine.Object)(null) ? 0 : 2);
					break;
				case 0:
					list.Add(((UnityEngine.Component)((UnityEngine.Component)obj2)).gameObject);
					goto IL_003f;
				case 2:
					list.Add(null);
					goto IL_003f;
				case 3:
					{
						UnityEngine.Object[] array = list.ToArray();
						((PrefabSerializerDelayBindReference<PlayableDirector>)(this)).SerializeReference((BinaryWriter)(writer), (List<GameObject>)(gameObjects), (array));
						writer.Write((byte)((PlayableDirector)(playableDirector)).timeUpdateMode);
						writer.Write(((PlayableDirector)(playableDirector)).playOnAwake);
						writer.Write((byte)((PlayableDirector)(playableDirector)).extrapolationMode);
						writer.Write((float)((PlayableDirector)(playableDirector)).initialTime);
						writer.Write(((Behaviour)(playableDirector)).enabled);
						return;
					}
					IL_005b:
					num = 3;
					break;
					IL_003f:
					num = 4;
					break;
				}
			}
		}

		public override void DeSerialize(FastBinaryReader reader, GameObject obj, DeSerializeData data)
		{
			<>c__DisplayClass9_0 obj2 = default;
			int num2 = default;
			int num3 = default;
						goto __obf_state_131_default;
			__obf_state_131_0:
				((PlayableDirectorSerializer)(this)).AddObjReferenceData((PlayableDirector)(obj2.script), (string)(((FastBinaryReader)(obj2.reader)).ReadString()));
				((PrefabSerializerDelayBindReference<PlayableDirector>)(this)).ReadReferences((PlayableDirector)(obj2.script), (FastBinaryReader)(obj2.reader), (DeSerializeData)(obj2.data));
				num2 += 1;
				goto IL_013b;
			__obf_state_131_default:
				obj2 = new <>c__DisplayClass9_0();
				obj2.<>4__this = this;
				obj2.reader = reader;
				obj2.data = data;
				obj2.script = ((GameObject)(obj)).GetComponent<PlayableDirector>();
				obj2.data.Tasks.Add(ETTask.Create((Func<ETTask>)(new Func<ETTask>(obj2.<DeSerialize>b__0))));
				((PrefabSerializerDelayBindReference<PlayableDirector>)(this)).ReadReferences((PlayableDirector)(obj2.script), (FastBinaryReader)(obj2.reader), (DeSerializeData)(obj2.data));
				num3 = ((FastBinaryReader)(obj2.reader)).ReadInt();
				if (num3 > 0)
				{
					goto __obf_state_131_4;
				}
				goto IL_0073;
			__obf_state_131_4:
				num2 = 0;
				goto IL_013b;
			__obf_state_131_2:
				if (num2 < num3)
				{
					goto __obf_state_131_0;
				}
				goto IL_0073;
			__obf_state_131_3:
				{
					((PlayableDirector)(obj2.script)).timeUpdateMode = (DirectorUpdateMode)(((FastBinaryReader)(obj2.reader)).ReadByte());
					((PlayableDirector)(obj2.script)).playOnAwake = ((((FastBinaryReader)(obj2.reader)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
					((PlayableDirector)(obj2.script)).extrapolationMode = (DirectorWrapMode)(((FastBinaryReader)(obj2.reader)).ReadByte());
					((PlayableDirector)(obj2.script)).initialTime = (((FastBinaryReader)(obj2.reader)).ReadSingle());
					((Behaviour)(obj2.script)).enabled = ((((FastBinaryReader)(obj2.reader)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
					return;
				}
			IL_013b:
				goto __obf_state_131_2;
			IL_0073:
				goto __obf_state_131_3;


		}

		protected override void DelayBindReference(PlayableDirector obj, DelayBindReferenceDatas referenceDatas, DeSerializeData data)
		{
			int num = 12;
			IEnumerator<TrackAsset> enumerator = default;
			List<string> value = default;
			short num3 = default;
			TimelineAsset timelineAsset = default;
			int num4 = default;
			short num2 = default;
			while (true)
			{
				switch (num)
				{
				case 13:
					((PlayableDirector)(obj)).ClearGenericBinding((UnityEngine.Object)(enumerator.Current));
					num = ((!(enumerator.Current is AnimationTrack)) ? 2 : 9);
					break;
				case 0:
					if (_objReferenceDatas.TryGetValue(obj, out value))
					{
						num = 14;
						break;
					}
					goto IL_01c9;
				case 10:
					num3 = ((PrefabSerializerDelayBindReference<PlayableDirector>.DelayBindReferenceDatas)(referenceDatas)).Dequeue();
					if (num3 >= 0)
					{
						num = 3;
						break;
					}
					goto IL_01f7;
				default:
					((PrefabSerializerDelayBindReference<PlayableDirector>)(this)).DelayBindReference((PlayableDirector)(obj), (PrefabSerializerDelayBindReference<PlayableDirector>.DelayBindReferenceDatas)(referenceDatas), (DeSerializeData)(data));
					timelineAsset = (TimelineAsset)((PlayableDirector)(obj)).playableAsset;
					if ((UnityEngine.Object)(timelineAsset) != (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					goto IL_009d;
				case 1:
					if (num4 < value.Count)
					{
						num = 10;
						break;
					}
					goto IL_01c9;
				case 16:
					if (((PlayableDirector)(obj)).playOnAwake)
					{
						num = 6;
						break;
					}
					return;
				case 5:
					enumerator = ((TimelineAsset)(timelineAsset)).GetRootTracks().GetEnumerator();
					goto IL_0057;
				case 8:
					if (!enumerator.MoveNext())
					{
						goto IL_009d;
					}
					num = 7;
					break;
				case 14:
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_026e;
				case 4:
					((PlayableDirector)(obj)).SetGenericBinding((UnityEngine.Object)(enumerator.Current), (UnityEngine.Object)(((GameObject)(data.GameObjectMap[num2])).GetComponent<SignalReceiver>()));
					goto IL_0057;
				case 11:
					((PlayableDirector)(obj)).SetGenericBinding((UnityEngine.Object)(enumerator.Current), (UnityEngine.Object)(data.GameObjectMap[num2]));
					goto IL_0057;
				case 15:
					num4 = ExprUtility.Add((num4), (1));
					goto IL_026e;
				case 3:
					((PlayableDirector)(obj)).SetReferenceValue(((PropertyName)(string)(value[num4])), (UnityEngine.Object)(data.GameObjectMap[num3]));
					goto IL_01f7;
				case 9:
					((PlayableDirector)(obj)).SetGenericBinding((UnityEngine.Object)(enumerator.Current), (UnityEngine.Object)(((GameObject)(data.GameObjectMap[num2])).GetComponent<Animator>()));
					goto IL_0057;
				case 2:
					num = ((!(enumerator.Current is SignalTrack)) ? 11 : 4);
					break;
				case 6:
					((PlayableDirector)(obj)).Play();
					return;
				case 7:
					{
						num2 = ((PrefabSerializerDelayBindReference<PlayableDirector>.DelayBindReferenceDatas)(referenceDatas)).Dequeue();
						if (num2 >= 0)
						{
							num = 13;
							break;
						}
						goto IL_0057;
					}
					IL_009d:
					num = 0;
					break;
					IL_026e:
					num = 1;
					break;
					IL_01c9:
					num = 16;
					break;
					IL_0057:
					num = 8;
					break;
					IL_01f7:
					num = 15;
					break;
				}
			}
		}

		protected override void OnRelease(UnityEngine.Component component)
		{
			int num = 0;
			IEnumerator<TrackAsset> enumerator = default;
			TimelineAsset timelineAsset = default;
			PlayableDirector playableDirector = default;
			List<string> value = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					enumerator = ((TimelineAsset)(timelineAsset)).GetRootTracks().GetEnumerator();
					goto IL_008b;
				case 5:
					if (_objReferenceDatas.TryGetValue(playableDirector, out value))
					{
						num = 8;
						break;
					}
					return;
				case 7:
					num = ((num2 >= value.Count) ? 3 : 6);
					break;
				case 3:
					((PlayableDirectorSerializer)(this)).RemoveObjReferenceData((PlayableDirector)(playableDirector));
					return;
				case 1:
					((PlayableDirector)(playableDirector)).ClearGenericBinding((UnityEngine.Object)(enumerator.Current));
					goto IL_008b;
				case 6:
					((PlayableDirector)(playableDirector)).ClearReferenceValue(((PropertyName)(string)(value[num2])));
					num2 += 1;
					goto IL_0097;
				default:
					((PrefabSerializerBase)(this)).OnRelease((UnityEngine.Component)(component));
					playableDirector = (PlayableDirector)component;
					timelineAsset = (TimelineAsset)((PlayableDirector)(playableDirector)).playableAsset;
					if ((UnityEngine.Object)(timelineAsset) != (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					goto IL_007f;
				case 2:
					if (enumerator.MoveNext())
					{
						num = 1;
						break;
					}
					goto IL_007f;
				case 8:
					{
						num2 = 0;
						goto IL_0097;
					}
					IL_007f:
					num = 5;
					break;
					IL_0097:
					num = 7;
					break;
					IL_008b:
					num = 2;
					break;
				}
			}
		}
	}
}
