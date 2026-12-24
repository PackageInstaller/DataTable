namespace Extends.StaticAOBaker.Runtime
{
	[ExecuteAlways]
	[DisallowMultipleComponent]
	public class StaticAOApplier : MonoBehaviour
	{
		[SerializeField]
		public Texture2D aoTexture;

		[SerializeField]
		public Texture2D aoTextureSingle;

		[SerializeField]
		public bool useAtlas = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		[SerializeField]
		public Vector4 aoScaleOffset = new Vector4(1908845755, 1908845755, 1913848805, 1913848805);

		private static readonly int _StaticAOMap = Shader.PropertyToID((string)("_StaticAOMap"));

		private static readonly int _AO_ST = Shader.PropertyToID((string)("_AO_ST"));

		private MaterialPropertyBlock _mpb;

		private Renderer _renderer;

		private void OnEnable()
		{
			((StaticAOApplier)(this)).ClearLegacyMPB();
		}

		public void ApplyAO()
		{
			((StaticAOApplier)(this)).ClearLegacyMPB();
		}

		private void ClearLegacyMPB()
		{
						goto __obf_state_78_default;
			__obf_state_78_4:
				_renderer = ((UnityEngine.Component)(this)).GetComponent<Renderer>();
				goto IL_0067;
			__obf_state_78_2:
				if ((UnityEngine.Object)(_renderer) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_78_1;
			__obf_state_78_1:
				if (_mpb == null)
				{
					goto __obf_state_78_3;
				}
				goto IL_0077;
			__obf_state_78_default:
				if ((UnityEngine.Object)(_renderer) == (UnityEngine.Object)(null))
				{
					goto __obf_state_78_4;
				}
				goto IL_0067;
			__obf_state_78_3:
				_mpb = new MaterialPropertyBlock();
				goto IL_0077;
			__obf_state_78_0:
				{
					((Renderer)(_renderer)).GetPropertyBlock((MaterialPropertyBlock)(_mpb));
					((MaterialPropertyBlock)(_mpb)).SetTexture((_StaticAOMap), (Texture)(null));
					((MaterialPropertyBlock)(_mpb)).SetVector((_AO_ST), (new Vector4(1908845755, 1908845755, 1913848805, 1913848805)));
					((Renderer)(_renderer)).SetPropertyBlock((MaterialPropertyBlock)(_mpb));
					return;
				}
			IL_0067:
				goto __obf_state_78_2;
			IL_0077:
				goto __obf_state_78_0;


		}

		public void ClearAO()
		{
			((StaticAOApplier)(this)).ClearLegacyMPB();
		}

		private void OnValidate()
		{
		}

		private void OnDisable()
		{
			((StaticAOApplier)(this)).ClearLegacyMPB();
		}
	}
}
