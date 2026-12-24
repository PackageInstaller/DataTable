namespace VGame.Mono
{
	[ExecuteInEditMode]
	public class SDFHeadAssign : MonoBehaviour
	{
		public Transform headBone;

		public Renderer faceRenderer;

		private Material faceMaterial;

		[SerializeField]
		private MeshCollider FaceCollider;

		private MaterialPropertyBlock faceMaterialBlock;

		private int headForwardID;

		private int headRightID;

		private int _GraffitiMap;

		private void Awake()
		{
			((GameObject)(((UnityEngine.Component)(this)).gameObject)).layer = (LayerMask.NameToLayer((string)("PlayerFace")));
		}

		private void Start()
		{
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 0:
					faceMaterial = ((Renderer)(faceRenderer)).sharedMaterial;
					goto IL_0070;
				case 3:
					if (Application.isPlaying)
					{
						num = 2;
						break;
					}
					return;
				case 6:
					if (faceMaterialBlock == null)
					{
						num = 4;
						break;
					}
					goto IL_0070;
				case 4:
					faceMaterialBlock = new MaterialPropertyBlock();
					goto IL_0070;
				case 2:
					((SDFHeadAssign)(this)).FaceColliderEnable((((byte)(0))) != 0);
					return;
				case 1:
					num = (Application.isPlaying ? 6 : 0);
					break;
				default:
					{
						headForwardID = Shader.PropertyToID((string)("_HeadForward"));
						headRightID = Shader.PropertyToID((string)("_HeadRight"));
						_GraffitiMap = Shader.PropertyToID((string)("_GraffitiMap"));
						if ((UnityEngine.Object)(faceRenderer))
						{
							num = 1;
							break;
						}
						goto IL_0070;
					}
					IL_0070:
					num = 3;
					break;
				}
			}
		}

		public void FaceColliderEnable(bool enable)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((Collider)(FaceCollider)).enabled = ((enable ? ((byte)1) : ((byte)0))) != 0;
					((GameObject)(((UnityEngine.Component)(FaceCollider)).gameObject)).layer = (LayerMask.NameToLayer((string)("PlayerFace")));
					return;
				}
				if ((UnityEngine.Object)(FaceCollider))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public void SetFaceRT(bool state, RenderTexture rt = null)
		{
			int num = 3;
			int num2 = default;
			Material[] array = default;
			Material material = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (num2 >= array.Length)
					{
						return;
					}
					num = 0;
					continue;
				default:
					array = ((Renderer)(faceRenderer)).materials;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					break;
				case 0:
					material = array[num2];
					num = (state ? 2 : 1);
					continue;
				case 1:
					((Material)(material)).DisableKeyword((string)("_GRAFFIT_ON"));
					((Material)(material)).SetTexture((_GraffitiMap), (Texture)(null));
					goto IL_0072;
				case 4:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					break;
				case 2:
					{
						((Material)(material)).EnableKeyword((string)("_GRAFFIT_ON"));
						((Material)(material)).SetTexture((_GraffitiMap), (Texture)(rt));
						goto IL_0072;
					}
					IL_0072:
					num = 4;
					continue;
				}
				num = 5;
			}
		}

		private void Update()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 3:
					((Renderer)(faceRenderer)).GetPropertyBlock((MaterialPropertyBlock)(faceMaterialBlock));
					((MaterialPropertyBlock)(faceMaterialBlock)).SetVector((headForwardID), ((Vector4)(((Transform)(headBone)).forward)));
					((MaterialPropertyBlock)(faceMaterialBlock)).SetVector((headRightID), ((Vector4)(((Transform)(headBone)).right)));
					((Renderer)(faceRenderer)).SetPropertyBlock((MaterialPropertyBlock)(faceMaterialBlock));
					return;
				case 5:
					if (!Application.isPlaying)
					{
						num = 2;
						break;
					}
					return;
				default:
					if ((UnityEngine.Object)(headBone))
					{
						num = 7;
						break;
					}
					return;
				case 6:
					if (faceMaterialBlock != null)
					{
						num = 3;
						break;
					}
					return;
				case 4:
					num = ((!Application.isPlaying) ? 1 : 6);
					break;
				case 2:
					((Material)(faceMaterial)).SetVector((headForwardID), ((Vector4)(((Transform)(headBone)).forward)));
					((Material)(faceMaterial)).SetVector((headRightID), ((Vector4)(((Transform)(headBone)).right)));
					return;
				case 7:
					if ((UnityEngine.Object)(faceRenderer))
					{
						num = 4;
						break;
					}
					return;
				case 1:
					if ((UnityEngine.Object)(faceMaterial))
					{
						num = 5;
						break;
					}
					return;
				}
			}
		}
	}
}
