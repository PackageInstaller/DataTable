namespace Animancer
{
	public static class AnimancerUtilities
	{
		public const bool IsAnimancerPro = true;

		public static string ToStringOrNull(object obj)
		{
			if (obj == null)
			{
				return "Null";
			}
			if (obj is UnityEngine.Object obj2 && obj2 == null)
			{
				return $"Null ({obj.GetType()})";
			}
			return obj.ToString();
		}

		public static bool IsValid(this AnimancerNode node)
		{
			return node?.Playable.IsValid() ?? false;
		}

		public static AnimancerState CreateStateAndApply(this ITransition transition, AnimancerGraph graph = null)
		{
			AnimancerState animancerState = transition.CreateState();
			animancerState.SetGraph(graph);
			transition.Apply(animancerState);
			return animancerState;
		}

		public static object GetRootKey(object key)
		{
			while (key is AnimancerState { Key: { } key2 })
			{
				key = key2;
			}
			return key;
		}

		public static object GetLastKey(AnimancerStateDictionary states, object key)
		{
			AnimancerState state;
			while (states.TryGet(key, out state))
			{
				key = state;
			}
			return key;
		}

		[MethodImpl((MethodImplOptions)256)]
		public static void Connect<TParent, TChild>(this PlayableGraph graph, TParent parent, TChild child, int parentInputIndex, float weight) where TParent : struct, IPlayable where TChild : struct, IPlayable
		{
			graph.Connect(child, 0, parent, parentInputIndex);
			parent.SetInputWeight(parentInputIndex, weight);
		}

		public static void ApplyChildWeight(this Playable parent, AnimancerNode child)
		{
			parent.SetInputWeight(child.Index, child.Weight);
		}

		public static void SetChildWeight(this Playable parent, AnimancerState child, float weight)
		{
			if (child._Weight != weight)
			{
				child._Weight = weight;
				child.ShouldBeActive = weight > 0f || child.IsPlaying;
				parent.SetInputWeight(child.Index, weight);
			}
		}

		public static void RemovePlayable(Playable playable, bool destroy = true)
		{
			if (!playable.IsValid())
			{
				return;
			}
			Playable input = playable.GetInput(0);
			if (!input.IsValid())
			{
				if (destroy)
				{
					playable.Destroy();
				}
				return;
			}
			PlayableGraph graph = playable.GetGraph();
			Playable output = playable.GetOutput(0);
			if (output.IsValid())
			{
				if (destroy)
				{
					playable.Destroy();
				}
				else
				{
					graph.Disconnect(output, 0);
					graph.Disconnect(playable, 0);
				}
				graph.Connect(input, 0, output, 0);
				return;
			}
			PlayableOutput output2 = graph.FindOutput(playable);
			if (output2.IsOutputValid())
			{
				output2.SetSourcePlayable(input);
			}
			if (destroy)
			{
				playable.Destroy();
			}
			else
			{
				graph.Disconnect(playable, 0);
			}
		}

		public static PlayableOutput FindOutput(this PlayableGraph graph, Playable sourcePlayable)
		{
			PlayableHandle handle = sourcePlayable.GetHandle();
			for (int num = graph.GetOutputCount() - 1; num >= 0; num--)
			{
				PlayableOutput output = graph.GetOutput(num);
				if (output.GetSourcePlayable().GetHandle() == handle)
				{
					return output;
				}
			}
			return default;
		}

		public static bool HasEvent(IAnimationClipCollection source, string functionName)
		{
			HashSet<AnimationClip> hashSet = SetPool.Acquire<AnimationClip>();
			source.GatherAnimationClips(hashSet);
			foreach (AnimationClip item in hashSet)
			{
				if (HasEvent(item, functionName))
				{
					SetPool.Release(hashSet);
					return true;
				}
			}
			SetPool.Release(hashSet);
			return false;
		}

		public static bool HasEvent(AnimationClip clip, string functionName)
		{
			AnimationEvent[] events = clip.events;
			for (int num = events.Length - 1; num >= 0; num--)
			{
				if (events[num].functionName == functionName)
				{
					return true;
				}
			}
			return false;
		}

		public static void CalculateThresholdsFromAverageVelocityXZ(this MixerState<Vector2> mixer)
		{
			mixer.ValidateThresholdCount();
			for (int num = mixer.ChildCount - 1; num >= 0; num--)
			{
				AnimancerState child = mixer.GetChild(num);
				if (child != null)
				{
					Vector3 averageVelocity = child.AverageVelocity;
					mixer.SetThreshold(num, new Vector2(averageVelocity.x, averageVelocity.z));
				}
			}
		}

		public static NativeArray<T> CreateNativeReference<T>() where T : struct
		{
			return new NativeArray<T>(1, Allocator.Persistent);
		}

		public static NativeArray<TransformStreamHandle> ConvertToTransformStreamHandles(IList<Transform> transforms, Animator animator)
		{
			int count = transforms.Count;
			NativeArray<TransformStreamHandle> result = new NativeArray<TransformStreamHandle>(count, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			for (int i = 0; i < count; i++)
			{
				result[i] = animator.BindStreamTransform(transforms[i]);
			}
			return result;
		}

		public static string GetUnsupportedMessage<T>(T value)
		{
			return $"Unsupported {typeof(T).FullName}: {value}";
		}

		public static ArgumentException CreateUnsupportedArgumentException<T>(T value)
		{
			return new ArgumentException(GetUnsupportedMessage(value));
		}

		public static bool TryGet<T>(this IList<T> list, int index, out T item)
		{
			if ((uint)index < (uint)list.Count)
			{
				item = list[index];
				return true;
			}
			item = default;
			return false;
		}

		public static bool TryGetObject<T>(this IList<T> list, int index, out T item) where T : UnityEngine.Object
		{
			if (list.TryGet(index, out item) && item != null)
			{
				return true;
			}
			item = null;
			return false;
		}

		public static bool TryGetTransform(UnityEngine.Object obj, out Transform transform)
		{
			if (obj is UnityEngine.Component component)
			{
				transform = component.transform;
				return true;
			}
			if (obj is GameObject gameObject)
			{
				transform = gameObject.transform;
				return true;
			}
			transform = null;
			return false;
		}

		public static void CopyExactArray<T>(T[] copyFrom, ref T[] copyTo)
		{
			if (copyFrom == null)
			{
				copyTo = null;
				return;
			}
			int length = copyFrom.Length;
			SetLength(ref copyTo, length);
			Array.Copy(copyFrom, copyTo, length);
		}

		public static void Swap<T>(this T[] array, int a, int b)
		{
			T val = array[a];
			T val2 = array[b];
			array[b] = val;
			array[a] = val2;
		}

		public static bool ContentsAreEqual<T>(IList<T> a, IList<T> b)
		{
			if (a == null)
			{
				return b == null;
			}
			if (b == null)
			{
				return false;
			}
			int count = a.Count;
			int count2 = b.Count;
			if (count != count2)
			{
				return false;
			}
			for (int i = 0; i < count; i++)
			{
				if (!EqualityComparer<T>.Default.Equals(a[i], b[i]))
				{
					return false;
				}
			}
			return true;
		}

		public static bool IsNullOrEmpty<T>(this T[] array)
		{
			if (array != null)
			{
				return array.Length == 0;
			}
			return true;
		}

		public static bool SetLength<T>(ref T[] array, int length)
		{
			if (array != null && array.Length == length)
			{
				return false;
			}
			array = new T[length];
			return true;
		}

		public static void InsertAt<T>(ref T[] array, int index, T item)
		{
			if (array == null)
			{
				array = new T[1] { item };
				return;
			}
			if (index >= array.Length)
			{
				Array.Resize(ref array, index + 1);
				array[index] = item;
				return;
			}
			T[] array2 = new T[array.Length + 1];
			Array.Copy(array, 0, array2, 0, index);
			Array.Copy(array, index, array2, index + 1, array.Length - index);
			array2[index] = item;
			array = array2;
		}

		public static void RemoveAt<T>(ref T[] array, int index)
		{
			if (array != null && array.Length != 0)
			{
				T[] array2 = new T[array.Length - 1];
				Array.Copy(array, 0, array2, 0, index);
				Array.Copy(array, index + 1, array2, index, array.Length - index - 1);
				array = array2;
			}
		}

		public static T[] NullIsEmpty<T>(this T[] array)
		{
			return array ?? Array.Empty<T>();
		}

		public static string DeepToString(this IEnumerable collection, string separator, Func<object, object> toString = null)
		{
			if (collection == null)
			{
				return "null";
			}
			return collection.GetEnumerator().DeepToString(separator, toString);
		}

		public static string DeepToString(this IEnumerable collection, Func<object, object> toString = null)
		{
			return collection.DeepToString(Environment.NewLine, toString);
		}

		public static string DeepToString(this IEnumerator enumerator, string separator, Func<object, object> toString = null)
		{
			StringBuilder text = StringBuilderPool.Instance.Acquire();
			AppendDeepToString(text, enumerator, separator, toString);
			return text.ReleaseToString();
		}

		public static string DeepToString(this IEnumerator enumerator, Func<object, object> toString = null)
		{
			return enumerator.DeepToString(Environment.NewLine, toString);
		}

		public static void AppendDeepToString(StringBuilder text, IEnumerator enumerator, string separator, Func<object, object> toString = null)
		{
			text.Append("[]");
			int index = text.Length - 1;
			int num = 0;
			while (enumerator.MoveNext())
			{
				text.Append(separator);
				text.Append('[');
				text.Append(num);
				text.Append("] = ");
				object obj = enumerator.Current;
				if (toString != null)
				{
					obj = toString(obj);
				}
				text.Append(ToStringOrNull(obj));
				num++;
			}
			text.Insert(index, num);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static TValue Get<TKey, TValue>(this Dictionary<TKey, TValue> dictionary, TKey key)
		{
			dictionary.TryGetValue(key, out var value);
			return value;
		}

		[MethodImpl((MethodImplOptions)256)]
		public static void Set<TKey, TValue>(this Dictionary<TKey, TValue> dictionary, TKey key, TValue value)
		{
			dictionary[key] = value;
		}

		public static void RemoveDestroyedObjects<TKey, TValue>(Dictionary<TKey, TValue> dictionary) where TKey : UnityEngine.Object
		{
			List<TKey> item;
			using (ListPool<TKey>.Instance.Acquire(out item))
			{
				foreach (TKey key in dictionary.Keys)
				{
					if (key == null)
					{
						item.Add(key);
					}
				}
				for (int i = 0; i < item.Count; i++)
				{
					dictionary.Remove(item[i]);
				}
			}
		}

		public static bool InitializeCleanDictionary<TKey, TValue>(ref Dictionary<TKey, TValue> dictionary) where TKey : UnityEngine.Object
		{
			if (dictionary == null)
			{
				dictionary = new Dictionary<TKey, TValue>();
				return true;
			}
			RemoveDestroyedObjects(dictionary);
			return false;
		}

		public static void CopyParameterValue(Animator copyFrom, Animator copyTo, AnimatorControllerParameter parameter)
		{
			switch (parameter.type)
			{
			case AnimatorControllerParameterType.Float:
				copyTo.SetFloat(parameter.nameHash, copyFrom.GetFloat(parameter.nameHash));
				break;
			case AnimatorControllerParameterType.Int:
				copyTo.SetInteger(parameter.nameHash, copyFrom.GetInteger(parameter.nameHash));
				break;
			case AnimatorControllerParameterType.Bool:
			case AnimatorControllerParameterType.Trigger:
				copyTo.SetBool(parameter.nameHash, copyFrom.GetBool(parameter.nameHash));
				break;
			default:
				throw CreateUnsupportedArgumentException(parameter.type);
			}
		}

		public static void CopyParameterValue(AnimatorControllerPlayable copyFrom, AnimatorControllerPlayable copyTo, AnimatorControllerParameter parameter)
		{
			switch (parameter.type)
			{
			case AnimatorControllerParameterType.Float:
				copyTo.SetFloat(parameter.nameHash, copyFrom.GetFloat(parameter.nameHash));
				break;
			case AnimatorControllerParameterType.Int:
				copyTo.SetInteger(parameter.nameHash, copyFrom.GetInteger(parameter.nameHash));
				break;
			case AnimatorControllerParameterType.Bool:
			case AnimatorControllerParameterType.Trigger:
				copyTo.SetBool(parameter.nameHash, copyFrom.GetBool(parameter.nameHash));
				break;
			default:
				throw CreateUnsupportedArgumentException(parameter.type);
			}
		}

		public static object GetParameterValue(Animator animator, AnimatorControllerParameter parameter)
		{
			switch (parameter.type)
			{
			case AnimatorControllerParameterType.Float:
				return animator.GetFloat(parameter.nameHash);
			case AnimatorControllerParameterType.Int:
				return animator.GetInteger(parameter.nameHash);
			case AnimatorControllerParameterType.Bool:
			case AnimatorControllerParameterType.Trigger:
				return animator.GetBool(parameter.nameHash);
			default:
				throw CreateUnsupportedArgumentException(parameter.type);
			}
		}

		public static object GetParameterValue(AnimatorControllerPlayable playable, AnimatorControllerParameter parameter)
		{
			switch (parameter.type)
			{
			case AnimatorControllerParameterType.Float:
				return playable.GetFloat(parameter.nameHash);
			case AnimatorControllerParameterType.Int:
				return playable.GetInteger(parameter.nameHash);
			case AnimatorControllerParameterType.Bool:
			case AnimatorControllerParameterType.Trigger:
				return playable.GetBool(parameter.nameHash);
			default:
				throw CreateUnsupportedArgumentException(parameter.type);
			}
		}

		public static void SetParameterValue(Animator animator, AnimatorControllerParameter parameter, object value)
		{
			switch (parameter.type)
			{
			case AnimatorControllerParameterType.Float:
				animator.SetFloat(parameter.nameHash, (float)value);
				break;
			case AnimatorControllerParameterType.Int:
				animator.SetInteger(parameter.nameHash, (int)value);
				break;
			case AnimatorControllerParameterType.Bool:
				animator.SetBool(parameter.nameHash, (bool)value);
				break;
			case AnimatorControllerParameterType.Trigger:
				if ((bool)value)
				{
					animator.SetTrigger(parameter.nameHash);
				}
				else
				{
					animator.ResetTrigger(parameter.nameHash);
				}
				break;
			default:
				throw CreateUnsupportedArgumentException(parameter.type);
			}
		}

		public static void SetParameterValue(AnimatorControllerPlayable playable, AnimatorControllerParameter parameter, object value)
		{
			switch (parameter.type)
			{
			case AnimatorControllerParameterType.Float:
				playable.SetFloat(parameter.nameHash, (float)value);
				break;
			case AnimatorControllerParameterType.Int:
				playable.SetInteger(parameter.nameHash, (int)value);
				break;
			case AnimatorControllerParameterType.Bool:
				playable.SetBool(parameter.nameHash, (bool)value);
				break;
			case AnimatorControllerParameterType.Trigger:
				if ((bool)value)
				{
					playable.SetTrigger(parameter.nameHash);
				}
				else
				{
					playable.ResetTrigger(parameter.nameHash);
				}
				break;
			default:
				throw CreateUnsupportedArgumentException(parameter.type);
			}
		}

		public static float Wrap01(float value)
		{
			double num = value;
			value = (float)(num - Math.Floor(num));
			if (!(value < 1f))
			{
				return 0f;
			}
			return value;
		}

		public static float Wrap(float value, float length)
		{
			double num = value;
			double num2 = length;
			value = (float)(num - Math.Floor(num / num2) * num2);
			if (!(value < length))
			{
				return 0f;
			}
			return value;
		}

		public static float Round(float value)
		{
			return (float)Math.Round(value, MidpointRounding.AwayFromZero);
		}

		public static float Round(float value, float multiple)
		{
			return Round(value / multiple) * multiple;
		}

		public static float InverseLerpUnclamped(float a, float b, float value)
		{
			if (a == b)
			{
				return 0f;
			}
			return (value - a) / (b - a);
		}

		public static bool IsEqualOrBothNaN(this float a, float b)
		{
			if (a != b)
			{
				if (float.IsNaN(a))
				{
					return float.IsNaN(b);
				}
				return false;
			}
			return true;
		}

		public static bool IsFinite(this float value)
		{
			if (!float.IsNaN(value))
			{
				return !float.IsInfinity(value);
			}
			return false;
		}

		public static bool IsFinite(this double value)
		{
			if (!double.IsNaN(value))
			{
				return !double.IsInfinity(value);
			}
			return false;
		}

		public static bool IsFinite(this Vector2 value)
		{
			if (value.x.IsFinite())
			{
				return value.y.IsFinite();
			}
			return false;
		}

		[MethodImpl((MethodImplOptions)256)]
		public static int Hash(int seed, int hash1, int hash2)
		{
			AddHash(ref seed, hash1);
			AddHash(ref seed, hash2);
			return seed;
		}

		[MethodImpl((MethodImplOptions)256)]
		public static int Hash(int seed, int hash1, int hash2, int hash3)
		{
			AddHash(ref seed, hash1);
			AddHash(ref seed, hash2);
			AddHash(ref seed, hash3);
			return seed;
		}

		[MethodImpl((MethodImplOptions)256)]
		public static int Hash(int seed, int hash1, int hash2, int hash3, int hash4)
		{
			AddHash(ref seed, hash1);
			AddHash(ref seed, hash2);
			AddHash(ref seed, hash3);
			AddHash(ref seed, hash4);
			return seed;
		}

		[MethodImpl((MethodImplOptions)256)]
		public static void AddHash(ref int hash, int add)
		{
			hash = hash * -1521134295 + add;
		}

		[MethodImpl((MethodImplOptions)256)]
		public static int SafeGetHashCode<T>(this T value)
		{
			return EqualityComparer<T>.Default.GetHashCode(value);
		}

		public static bool IsNullOrDestroyed(this object obj)
		{
			if (obj != null)
			{
				if (obj is UnityEngine.Object obj2)
				{
					return obj2 == null;
				}
				return false;
			}
			return true;
		}

		public static T AddAnimancerComponent<T>(this Animator animator) where T : UnityEngine.Component, IAnimancerComponent
		{
			T val = animator.gameObject.AddComponent<T>();
			val.Animator = animator;
			return val;
		}

		public static T GetOrAddAnimancerComponent<T>(this Animator animator) where T : UnityEngine.Component, IAnimancerComponent
		{
			if (animator.TryGetComponent<T>(out var component))
			{
				return component;
			}
			return animator.AddAnimancerComponent<T>();
		}

		public static T GetComponentInParentOrChildren<T>(this GameObject gameObject) where T : class
		{
			if (gameObject == null)
			{
				return null;
			}
			T componentInParent = gameObject.GetComponentInParent<T>();
			if (componentInParent != null)
			{
				return componentInParent;
			}
			return gameObject.GetComponentInChildren<T>();
		}

		public static bool GetComponentInParentOrChildren<T>(this GameObject gameObject, ref T component) where T : class
		{
			if (gameObject == null)
			{
				return false;
			}
			if (component != null && (!(component is UnityEngine.Object obj) || obj != null))
			{
				return false;
			}
			component = gameObject.GetComponentInParentOrChildren<T>();
			return component != null;
		}

		public static T InitializeSingleton<T>(ref T singleton) where T : Behaviour
		{
			if (singleton != null)
			{
				return singleton;
			}
			GameObject gameObject = new GameObject(typeof(T).Name);
			singleton = gameObject.AddComponent<T>();
			UnityEngine.Object.DontDestroyOnLoad(gameObject);
			return singleton;
		}

		[Conditional("UNITY_ASSERTIONS")]
		public static void Assert(bool condition, object message)
		{
		}

		[Conditional("UNITY_EDITOR")]
		public static void SetDirty(UnityEngine.Object target)
		{
		}

		[Conditional("UNITY_EDITOR")]
		public static void EditModeSampleAnimation(this AnimationClip clip, UnityEngine.Component component, float time = 0f)
		{
		}

		[Conditional("UNITY_EDITOR")]
		public static void EditModePlay(this AnimationClip clip, UnityEngine.Component component)
		{
		}

		public static string ReleaseToString(this StringBuilder text)
		{
			string result = text.ToString();
			StringBuilderPool.Instance.Release(text);
			return result;
		}

		public static void Gather(this ICollection<AnimationClip> clips, AnimationClip clip)
		{
			if (clip != null && !clips.Contains(clip))
			{
				clips.Add(clip);
			}
		}

		public static void Gather(this ICollection<AnimationClip> clips, IList<AnimationClip> gatherFrom)
		{
			if (gatherFrom != null)
			{
				for (int num = gatherFrom.Count - 1; num >= 0; num--)
				{
					clips.Gather(gatherFrom[num]);
				}
			}
		}

		public static void Gather(this ICollection<AnimationClip> clips, IEnumerable<AnimationClip> gatherFrom)
		{
			if (gatherFrom == null)
			{
				return;
			}
			foreach (AnimationClip item in gatherFrom)
			{
				clips.Gather(item);
			}
		}

		public static void GatherFromAsset(this ICollection<AnimationClip> clips, PlayableAsset asset)
		{
			if (!(asset == null))
			{
				MethodInfo method = asset.GetType().GetMethod("GetRootTracks");
				if (method != null && typeof(IEnumerable).IsAssignableFrom(method.ReturnType) && method.GetParameters().Length == 0)
				{
					object obj = method.Invoke(asset, null);
					GatherFromTracks(clips, obj as IEnumerable);
				}
			}
		}

		private static void GatherFromTracks(ICollection<AnimationClip> clips, IEnumerable tracks)
		{
			if (tracks == null)
			{
				return;
			}
			foreach (object track in tracks)
			{
				if (track == null)
				{
					continue;
				}
				Type type = track.GetType();
				MethodInfo method = type.GetMethod("GetClips");
				if (method != null && typeof(IEnumerable).IsAssignableFrom(method.ReturnType) && method.GetParameters().Length == 0 && method.Invoke(track, null) is IEnumerable enumerable)
				{
					foreach (object item in enumerable)
					{
						PropertyInfo property = item.GetType().GetProperty("animationClip");
						if (property != null && property.PropertyType == typeof(AnimationClip))
						{
							MethodInfo getMethod = property.GetGetMethod();
							clips.Gather(getMethod.Invoke(item, null) as AnimationClip);
						}
					}
				}
				MethodInfo method2 = type.GetMethod("GetChildTracks");
				if (method2 != null && typeof(IEnumerable).IsAssignableFrom(method2.ReturnType) && method2.GetParameters().Length == 0)
				{
					object obj = method2.Invoke(track, null);
					GatherFromTracks(clips, obj as IEnumerable);
				}
			}
		}

		public static void GatherFromSource(this ICollection<AnimationClip> clips, IAnimationClipSource source)
		{
			if (source != null)
			{
				List<AnimationClip> list = ListPool.Acquire<AnimationClip>();
				source.GetAnimationClips(list);
				clips.Gather(list);
				ListPool.Release(list);
			}
		}

		public static void GatherFromSource(this ICollection<AnimationClip> clips, IEnumerable source)
		{
			if (source == null)
			{
				return;
			}
			foreach (object item in source)
			{
				clips.GatherFromSource(item);
			}
		}

		public static bool GatherFromSource(this ICollection<AnimationClip> clips, object source)
		{
			if (TryGetWrappedObject<AnimationClip>(source, out var wrapped))
			{
				clips.Gather(wrapped);
				return true;
			}
			if (TryGetWrappedObject<IAnimationClipCollection>(source, out var wrapped2))
			{
				wrapped2.GatherAnimationClips(clips);
				return true;
			}
			if (TryGetWrappedObject<IAnimationClipSource>(source, out var wrapped3))
			{
				clips.GatherFromSource(wrapped3);
				return true;
			}
			if (TryGetWrappedObject<IEnumerable>(source, out var wrapped4))
			{
				clips.GatherFromSource(wrapped4);
				return true;
			}
			return false;
		}

		public static bool TryGetFrameRate(object clipSource, out float frameRate)
		{
			HashSet<AnimationClip> item;
			using (SetPool<AnimationClip>.Instance.Acquire(out item))
			{
				item.GatherFromSource(clipSource);
				if (item.Count == 0)
				{
					frameRate = float.NaN;
					return false;
				}
				frameRate = float.NaN;
				foreach (AnimationClip item2 in item)
				{
					if (float.IsNaN(frameRate))
					{
						frameRate = item2.frameRate;
					}
					else if (frameRate != item2.frameRate)
					{
						frameRate = float.NaN;
						return false;
					}
				}
				return frameRate > 0f;
			}
		}

		public static string GetDescription(this IHasDescription hasDescription, string separator = "\n")
		{
			if (hasDescription == null)
			{
				return "Null";
			}
			StringBuilder text = StringBuilderPool.Instance.Acquire();
			hasDescription.AppendDescription(text, separator);
			return text.ReleaseToString();
		}

		public static StringBuilder AppendDescription<T>(this StringBuilder text, T maybeHasDescription, string separator = "\n", bool fullNodeDescription = false)
		{
			if (!(maybeHasDescription is IHasDescription hasDescription))
			{
				return text.Append(ToStringOrNull(maybeHasDescription));
			}
			return text.AppendDescription(hasDescription, separator, fullNodeDescription);
		}

		public static StringBuilder AppendDescription(this StringBuilder text, IHasDescription hasDescription, string separator = "\n", bool fullNodeDescription = false)
		{
			if (hasDescription == null)
			{
				return text.Append("Null");
			}
			if (!fullNodeDescription && hasDescription is AnimancerNode animancerNode)
			{
				return text.Append(animancerNode.GetPath());
			}
			hasDescription.AppendDescription(text, separator);
			return text;
		}

		public static StringBuilder AppendField<T>(this StringBuilder text, string prefix, string name, T value, string separator = "\n", bool fullNodeDescription = false)
		{
			return text.Append(prefix).Append(name).Append(": ")
				.AppendDescription(value, separator, fullNodeDescription);
		}

		public static bool StartsWithNewLine(this string text)
		{
			if (text == null || text.Length == 0)
			{
				return false;
			}
			char c = text[0];
			if (c != '\n')
			{
				return c == '\r';
			}
			return true;
		}

		public static bool TryGetAverageAngularSpeed(object motion, out float averageAngularSpeed)
		{
			if (motion is Motion motion2)
			{
				averageAngularSpeed = motion2.averageAngularSpeed;
				return true;
			}
			if (TryGetWrappedObject<IMotion>(motion, out var wrapped))
			{
				averageAngularSpeed = wrapped.AverageAngularSpeed;
				return true;
			}
			averageAngularSpeed = 0f;
			return false;
		}

		public static bool TryGetAverageVelocity(object motion, out Vector3 averageVelocity)
		{
			if (motion is Motion motion2)
			{
				averageVelocity = motion2.averageSpeed;
				return true;
			}
			if (TryGetWrappedObject<IMotion>(motion, out var wrapped))
			{
				averageVelocity = wrapped.AverageVelocity;
				return true;
			}
			averageVelocity = default;
			return false;
		}

		public static bool IsValid(this ITransitionDetailed transition)
		{
			return transition?.IsValid ?? false;
		}

		public static bool IsValid(this ITransition transition)
		{
			if (transition == null)
			{
				return false;
			}
			if (TryGetWrappedObject<ITransitionDetailed>(transition, out var wrapped))
			{
				return wrapped.IsValid;
			}
			return true;
		}

		public static float TryGetFadeDuration(this ITransition transition)
		{
			if (transition == null)
			{
				return float.NaN;
			}
			try
			{
				return transition.FadeDuration;
			}
			catch
			{
				return float.NaN;
			}
		}

		public static bool TryGetIsLooping(object motionOrTransition, out bool isLooping)
		{
			ITransitionDetailed wrapped;
			if (motionOrTransition is Motion motion)
			{
				if (motion != null)
				{
					isLooping = motion.isLooping;
					return true;
				}
			}
			else if (TryGetWrappedObject<ITransitionDetailed>(motionOrTransition, out wrapped))
			{
				isLooping = wrapped.IsLooping;
				return true;
			}
			isLooping = false;
			return false;
		}

		public static bool TryGetLength(object motionOrTransition, out float length)
		{
			ITransitionDetailed wrapped;
			if (motionOrTransition is AnimationClip animationClip)
			{
				if (animationClip != null)
				{
					length = animationClip.length;
					return true;
				}
			}
			else if (TryGetWrappedObject<ITransitionDetailed>(motionOrTransition, out wrapped))
			{
				length = wrapped.MaximumDuration;
				return true;
			}
			length = 0f;
			return false;
		}

		public static bool TryCalculateDuration(object transition, out float duration)
		{
			if (!TryGetWrappedObject<ITransitionDetailed>(transition, out var wrapped))
			{
				duration = 0f;
				return false;
			}
			float speed = wrapped.Speed;
			duration = wrapped.MaximumDuration;
			float normalizedStartTime = wrapped.NormalizedStartTime;
			if (!float.IsNaN(normalizedStartTime))
			{
				duration *= 1f - normalizedStartTime;
			}
			if (TryGetWrappedObject<ITransitionWithEvents>(transition, out var wrapped2))
			{
				float normalizedEndTime = wrapped2.Events.NormalizedEndTime;
				if (!float.IsNaN(normalizedEndTime))
				{
					duration *= normalizedEndTime;
				}
			}
			if (speed.IsFinite() && speed != 0f)
			{
				duration /= speed;
			}
			return true;
		}

		public static bool IsInList(this IUpdatable updatable)
		{
			return updatable.UpdatableIndex >= 0;
		}

		public static bool TryGetWrappedObject<T>(object wrapper, out T wrapped, bool logException = false) where T : class
		{
			wrapped = null;
			while (true)
			{
				if (wrapper is T val)
				{
					wrapped = val;
				}
				if (!(wrapper is IWrapper wrapper2))
				{
					break;
				}
				try
				{
					wrapper = wrapper2.WrappedObject;
				}
				catch (Exception exception)
				{
					if (logException)
					{
						UnityEngine.Debug.LogException(exception);
					}
					break;
				}
			}
			return wrapped != null;
		}
	}
}
