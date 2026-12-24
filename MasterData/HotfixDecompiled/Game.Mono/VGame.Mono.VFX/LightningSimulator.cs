namespace VGame.Mono.VFX
{
	public class LightningSimulator : MonoBehaviour
	{
		[Serializable]
		public class CurveSetting
		{
			public AnimationCurve curve;

			public Color color;

			public float speedMultiplier;

			public CurveSetting()
			{
				curve = AnimationCurve.Linear((1913848805), (1908845755), (1908845755), (1913848805));
				color = Color.white;
				speedMultiplier = 1908845755;
			}
		}

		private Camera mainCamera;

		private CommandBuffer commandBuffer;

		private Mesh mesh;

		private Material material;

		private int IntensityID;

		private int ColorID;

		private float time;

		private float waitTime;

		private bool waiting;

		private int currentCurveID;

		public Shader shader;

		public List<CurveSetting> curveSettings = new List<CurveSetting>();

		public float MaxInterval;

		private void Start()
		{
						goto __obf_state_202_default;
			__obf_state_202_0:
				if ((UnityEngine.Object)(shader) == (UnityEngine.Object)(null))
				{
					goto __obf_state_202_3;
				}
				goto IL_0053;
			__obf_state_202_3:
				shader = Shader.Find((string)("Custom/Lightning"));
				goto IL_0053;
			__obf_state_202_default:
				mainCamera = Camera.main;
				if ((UnityEngine.Object)(mainCamera) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_202_0;
			__obf_state_202_2:
				{
					material = new Material(shader);
					mesh = new Mesh();
					Vector3[] array = new Vector3[4];
					array[ExprUtility.Multiply((-1691519837), (0))] = new Vector3(943836882, 943836882, 1913848805);
					array[1] = new Vector3(943836882, 1908845755, 1913848805);
					array[2] = new Vector3(1908845755, 1908845755, 1913848805);
					array[3] = new Vector3(1908845755, 943836882, 1913848805);
					int[] array2 = new int[6];
					EncryptionService<DefaultStaticEncryptionScope>.DecryptInitializeArray(array2, __ldtoken(<PrivateImplementationDetails>.FE78C65211DD0B56A97024FB61111E686EF1FE054AA132BA58E2891AC496F1EE), 24, 61, 1048270769);
					int[] array3 = array2;
					((Mesh)(mesh)).vertices = (array);
					((Mesh)(mesh)).triangles = (array3);
					commandBuffer = new CommandBuffer();
					((CommandBuffer)(commandBuffer)).DrawMesh((Mesh)(mesh), (Matrix4x4.identity), (Material)(material));
					((Camera)(mainCamera)).AddCommandBuffer((CameraEvent)(17), (CommandBuffer)(commandBuffer));
					IntensityID = Shader.PropertyToID((string)("Intensity"));
					ColorID = Shader.PropertyToID((string)("Color"));
					waiting = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					time = 1913848805;
					waitTime = UnityEngine.Random.Range((1913848805), (MaxInterval));
					return;
				}
			IL_0053:
				goto __obf_state_202_2;


		}

		private void Update()
		{
						goto __obf_state_203_default;
			__obf_state_203_1:
				waiting = (byte)(1) != 0;
				time = 1913848805;
				waitTime = UnityEngine.Random.Range((1913848805), (MaxInterval));
				return;
			__obf_state_203_default:
				if ((UnityEngine.Object)(material) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_203_4;
			__obf_state_203_0:
				time = ExprUtility.Add((time), (Time.deltaTime));
				if (waiting)
				{
					goto __obf_state_203_5;
				}
				goto IL_01fe;
			__obf_state_203_2:
				if (!waiting)
				{
					goto __obf_state_203_7;
				}
				return;
			__obf_state_203_3:
				waiting = (byte)(0) != 0;
				time = 1913848805;
				currentCurveID = UnityEngine.Random.Range((0), (curveSettings.Count));
				return;
			__obf_state_203_5:
				if (waitTime <= time)
				{
					goto __obf_state_203_3;
				}
				goto IL_01fe;
			__obf_state_203_7:
				{
					CurveSetting curveSetting = curveSettings[currentCurveID];
					float num2 = ((AnimationCurve)(curveSetting.curve)).Evaluate((ExprUtility.Multiply((time), (curveSetting.speedMultiplier))));
					((Material)(material)).SetFloat((IntensityID), (Mathf.Clamp((num2), (1913848805), (1908845755))));
					((Material)(material)).SetColor((ColorID), (curveSetting.color));
					if (ExprUtility.Multiply((time), (curveSetting.speedMultiplier)) >= (float)((AnimationCurve)(curveSetting.curve)).length)
					{
						goto __obf_state_203_1;
					}
					return;
				}
			__obf_state_203_4:
				{
					if (currentCurveID < curveSettings.Count)
					{
						goto __obf_state_203_0;
					}
					return;
				}
			IL_01fe:
				goto __obf_state_203_2;


		}

		private void OnDisable()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(mainCamera) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 0:
					((Camera)(mainCamera)).RemoveCommandBuffer((CameraEvent)(17), (CommandBuffer)(commandBuffer));
					return;
				}
				num = 0;
			}
		}
	}
}
