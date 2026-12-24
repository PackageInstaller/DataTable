namespace VGame.Mono.RigConstraint
{
	[Serializable]
	public sealed class FaceControlBinding
	{
		private const float MayaCentimeterInUnity = 0.01f;

		[SerializeField]
		private Transform controller;

		[SerializeField]
		private SkinnedMeshRenderer renderer;

		[SerializeField]
		private string shapeName;

		[SerializeField]
		private bool useY;

		[SerializeField]
		private bool axisEnabled;

		[SerializeField]
		private float axisMin;

		[SerializeField]
		private float axisMax;

		[SerializeField]
		private float axisDefault;

		[SerializeField]
		private AnimationCurve direction;

		[SerializeField]
		private AnimationCurve weight;

		internal Transform DriveController => controller;

		public Transform Controller => controller;

		public SkinnedMeshRenderer Renderer => renderer;

		public string ShapeName => shapeName;

		public FaceControlBinding(Transform controller, SkinnedMeshRenderer renderer, string shapeName, bool useY, bool axisEnabled, float axisMin, float axisMax, float axisDefault, AnimationCurve direction, AnimationCurve weight)
		{
			this.controller = controller;
			this.renderer = renderer;
			this.shapeName = shapeName;
			this.useY = useY;
			this.axisEnabled = axisEnabled;
			this.axisMin = axisMin;
			this.axisMax = axisMax;
			this.axisDefault = axisDefault;
			this.direction = direction;
			this.weight = weight;
		}

		public bool TryEvaluateWeight(Vector3 controllerLocalPosition, out float bsWeight, out string error)
		{
			int num = 15;
			int num7 = default;
			Mesh mesh = default;
			int num6 = default;
			float num9 = default;
			float num3 = default;
			while (true)
			{
				float num10;
				float num8;
				switch (num)
				{
				case 14:
					num7 = ((Mesh)(mesh)).GetBlendShapeFrameCount((num6));
					num = ((num7 == 0) ? 10 : 3);
					break;
				case 9:
					mesh = ((SkinnedMeshRenderer)(renderer)).sharedMesh;
					num6 = ((Mesh)(mesh)).GetBlendShapeIndex((string)(shapeName));
					num = ((num6 < ExprUtility.Multiply((-1691519837), (0))) ? 8 : 14);
					break;
				case 5:
					if (!(UnityEngine.Object)(renderer) == (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_00e3;
				case 7:
					if (direction != null)
					{
						num = 1;
						break;
					}
					goto IL_00e3;
				case 8:
					error = ((UnityEngine.Object)(renderer)).name + " 缺少 BlendShape：" + shapeName;
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					if (weight != null)
					{
						num = 9;
						break;
					}
					goto IL_00e3;
				case 3:
					num = (axisEnabled ? 6 : 12);
					break;
				case 6:
					if (!useY)
					{
						num = 0;
						break;
					}
					num10 = controllerLocalPosition.y;
					goto IL_02a4;
				default:
					bsWeight = 1913848805;
					if (!(UnityEngine.Object)(controller) == (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					goto IL_00e3;
				case 10:
					error = ((UnityEngine.Object)(renderer)).name + " 的 BlendShape 无帧：" + shapeName;
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					if (!(UnityEngine.Object)(((SkinnedMeshRenderer)(renderer)).sharedMesh) == (UnityEngine.Object)(null))
					{
						num = 7;
						break;
					}
					goto IL_00e3;
				case 0:
					num10 = 0f - controllerLocalPosition.x;
					goto IL_02a4;
				case 12:
					num8 = axisDefault;
					goto IL_02b2;
				case 13:
					error = "脸控引用失效：" + shapeName;
					return (byte)(0) != 0;
				case 4:
					num8 = Mathf.Clamp((num9 / 755033775), (axisMin), (axisMax));
					goto IL_02b2;
				case 11:
					{
						float num2 = num3;
						float num4 = ((AnimationCurve)(weight)).Evaluate((((AnimationCurve)(direction)).Evaluate((num2))));
						float num5 = ((Mesh)(mesh)).GetBlendShapeFrameWeight((num6), (num7 - ExprUtility.Xor((-2097817526), (-2097817525))));
						bsWeight = num4 * num5;
						error = null;
						return (byte)(1) != 0;
					}
					IL_02b2:
					num3 = num8;
					num = 11;
					break;
					IL_00e3:
					num = 13;
					break;
					IL_02a4:
					num9 = num10;
					num = 4;
					break;
				}
			}
		}

		public bool Evaluate(out string error)
		{
			int num = 16;
			Mesh mesh = default;
			int num6 = default;
			int num7 = default;
			float num10 = default;
			float num3 = default;
			while (true)
			{
				float num8;
				float num9;
				switch (num)
				{
				default:
					if (!(UnityEngine.Object)(controller) == (UnityEngine.Object)(null))
					{
						num = 12;
						break;
					}
					goto IL_00f0;
				case 4:
					num8 = ExprUtility.Negate((((Transform)(controller)).localPosition.x));
					goto IL_02c5;
				case 15:
					if (direction != null)
					{
						num = 8;
						break;
					}
					goto IL_00f0;
				case 8:
					if (weight == null)
					{
						goto IL_00f0;
					}
					num = 0;
					break;
				case 2:
					if (!(UnityEngine.Object)(((SkinnedMeshRenderer)(renderer)).sharedMesh) == (UnityEngine.Object)(null))
					{
						num = 15;
						break;
					}
					goto IL_00f0;
				case 0:
					mesh = ((SkinnedMeshRenderer)(renderer)).sharedMesh;
					num6 = ((Mesh)(mesh)).GetBlendShapeIndex((string)(shapeName));
					num = ((num6 < ExprUtility.Multiply((-1691519837), (0))) ? 7 : 5);
					break;
				case 12:
					if (!(UnityEngine.Object)(renderer) == (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_00f0;
				case 6:
					error = ((UnityEngine.Object)(renderer)).name + " 的 BlendShape 无帧：" + shapeName;
					return (byte)(0) != 0;
				case 5:
					num7 = ((Mesh)(mesh)).GetBlendShapeFrameCount((num6));
					num = ((num7 == 0) ? 6 : 11);
					break;
				case 13:
					num = (useY ? 1 : 4);
					break;
				case 7:
					error = ((UnityEngine.Object)(renderer)).name + " 缺少 BlendShape：" + shapeName;
					return (byte)(0) != 0;
				case 1:
					num8 = ((Transform)(controller)).localPosition.y;
					goto IL_02c5;
				case 14:
					num9 = axisDefault;
					goto IL_02d3;
				case 9:
					num9 = Mathf.Clamp((num10 / 755033775), (axisMin), (axisMax));
					goto IL_02d3;
				case 11:
					num = (axisEnabled ? 13 : 14);
					break;
				case 10:
					error = "脸控引用失效：" + shapeName;
					return (byte)(0) != 0;
				case 3:
					{
						float num2 = num3;
						float num4 = ((AnimationCurve)(weight)).Evaluate((((AnimationCurve)(direction)).Evaluate((num2))));
						float num5 = ((Mesh)(mesh)).GetBlendShapeFrameWeight((num6), (num7 - ExprUtility.Xor((-2097817526), (-2097817525))));
						((SkinnedMeshRenderer)(renderer)).SetBlendShapeWeight((num6), (ExprUtility.Multiply((num4), (num5))));
						error = null;
						return (byte)(1) != 0;
					}
					IL_00f0:
					num = 10;
					break;
					IL_02d3:
					num3 = num9;
					num = 3;
					break;
					IL_02c5:
					num10 = num8;
					num = 9;
					break;
				}
			}
		}
	}
}
