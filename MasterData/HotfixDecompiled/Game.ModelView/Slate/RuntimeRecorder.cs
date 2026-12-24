namespace Slate
{
	public class RuntimeRecorder
	{
		[Serializable]
		public struct Options
		{
			public bool includeRootGameObject;

			public static Options Default()
			{
				return new Options
				{
					includeRootGameObject = ((byte)(1) != 0)
				};
			}
		}

		public struct RecorderProperty(string name)
		{
			public string name = name;

			public AnimationCurve curve = new AnimationCurve();

			public void Record(float time, float value)
			{
				Keyframe keyframe = new Keyframe(time, value, 1913848805, 1913848805);
				((AnimationCurve)(curve)).AddKey((keyframe));
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass5_0
		{
			public GameObject root;

			internal bool <Initialize>b__0(Transform t)
			{
				return (UnityEngine.Object)(t) != (UnityEngine.Object)(((GameObject)(root)).transform);
			}
		}

		private Transform[] targetObjects;

		private TransformRecorder[] recorders;

		public RuntimeRecorder(GameObject root, Options options)
		{
			((RuntimeRecorder)(this)).Initialize((GameObject)(root), (options));
		}

		public void Initialize(GameObject root, Options options)
		{
			int num = 2;
			int num2 = default;
			RuntimeRecorder runtimeRecorder = default;
			<>c__DisplayClass5_0 obj = default;
			RuntimeRecorder runtimeRecorder3 = default;
			Transform[] array2 = default;
			while (true)
			{
				RuntimeRecorder runtimeRecorder2;
				Transform[] array;
				switch (num)
				{
				case 4:
					if (num2 >= targetObjects.Length)
					{
						return;
					}
					num = 0;
					continue;
				case 5:
					runtimeRecorder2 = runtimeRecorder;
					array = ((IEnumerable<Transform>)(((IEnumerable<Transform>)(((GameObject)(obj.root)).GetComponentsInChildren<Transform>())).Where((Func<Transform, bool>)(new Func<Transform, bool>(obj.<Initialize>b__0))))).ToArray();
					break;
				case 3:
					runtimeRecorder2 = runtimeRecorder;
					array = ((GameObject)(obj.root)).GetComponentsInChildren<Transform>();
					break;
				case 1:
					runtimeRecorder3.targetObjects = array2;
					recorders = new TransformRecorder[targetObjects.Length];
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_009d;
				default:
					obj = new <>c__DisplayClass5_0();
					obj.root = root;
					if (!options.includeRootGameObject)
					{
						runtimeRecorder = this;
						num = 5;
					}
					else
					{
						runtimeRecorder = this;
						num = 3;
					}
					continue;
				case 0:
					{
						string hierarchyPath = Slate.UnityObjectUtility.CalculateTransformPath((Transform)(((GameObject)(obj.root)).transform), (Transform)(targetObjects[num2]));
						recorders[num2] = new TransformRecorder(hierarchyPath, targetObjects[num2]);
						num2 += 1;
						goto IL_009d;
					}
					IL_009d:
					num = 4;
					continue;
				}
				array2 = array;
				runtimeRecorder3 = runtimeRecorder2;
				num = 1;
			}
		}

		public unsafe void RecordFrame(float time)
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (num2 >= recorders.Length)
					{
						return;
					}
					num = 1;
					continue;
				case 1:
					((TransformRecorder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref recorders[num2])))->RecordFrame((time));
					num2 += 1;
					break;
				default:
					num2 = 0;
					break;
				}
				num = 0;
			}
		}

		public unsafe void ApplyToClip(AnimationClip clip)
		{
			int num = 1;
			int num2 = default;
			TransformRecorder transformRecorder = default;
			RecorderProperty[] array = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0135;
				case 4:
					transformRecorder = recorders[num2];
					array = ((TransformRecorder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref recorders[num2])))->recordedProperties;
					num3 = 0;
					goto IL_004b;
				case 6:
					num = ((num3 >= array.Length) ? 3 : 2);
					break;
				case 2:
				{
					RecorderProperty recorderProperty = array[num3];
					string text = ((TransformRecorder*)((nint)(&transformRecorder)))->hierarchyPath;
					System.Type type2 = ((TransformRecorder*)((nint)(&transformRecorder)))->type;
					string name = recorderProperty.name;
					AnimationCurve curve = recorderProperty.curve;
					((AnimationClip)(clip)).SetCurve((string)(text), (System.Type)(type2), (string)(name), (AnimationCurve)(curve));
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_004b;
				}
				case 0:
					num = ((num2 < recorders.Length) ? 4 : 5);
					break;
				default:
					((AnimationClip)(clip)).ClearCurves();
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0135;
				case 5:
					{
						((AnimationClip)(clip)).EnsureQuaternionContinuity();
						return;
					}
					IL_004b:
					num = 6;
					break;
					IL_0135:
					num = 0;
					break;
				}
			}
		}
	}
}
