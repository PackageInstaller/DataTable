namespace VGame.Mono.Graphics
{
	[ExecuteInEditMode]
	public class RefAssistant : MonoBehaviour
	{
		private ParticleSystem ps;

		private ParticleSystemRenderer psRenderer;

		private Material particleMat;

		private MaterialPropertyBlock propertyBlock;

		private bool transmitMatrix;

		private Matrix4x4 cachedWorldToLocal;

		private Matrix4x4 cachedLocalToWorld;

		private Vector3 currentPosition;

		public const string v_particleWorldToLocal0 = "_ParticleWorldToLocal0";

		public const string v_particleWorldToLocal1 = "_ParticleWorldToLocal1";

		public const string v_particleWorldToLocal2 = "_ParticleWorldToLocal2";

		public const string v_particleWorldToLocal3 = "_ParticleWorldToLocal3";

		public const string v_particleLocalToWorld0 = "_ParticleLocalToWorld0";

		public const string v_particleLocalToWorld1 = "_ParticleLocalToWorld1";

		public const string v_particleLocalToWorld2 = "_ParticleLocalToWorld2";

		public const string v_particleLocalToWorld3 = "_ParticleLocalToWorld3";

		public const string v_effectPosition = "_EffectPosition";

		private void OnEnable()
		{
			ps = ((UnityEngine.Component)(this)).GetComponent<ParticleSystem>();
			psRenderer = ((UnityEngine.Component)(this)).GetComponent<ParticleSystemRenderer>();
			particleMat = ((Renderer)(psRenderer)).sharedMaterial;
			propertyBlock = new MaterialPropertyBlock();
			transmitMatrix = (byte)(1) != 0;
			cachedWorldToLocal = Matrix4x4.identity;
			cachedLocalToWorld = Matrix4x4.identity;
			currentPosition = Vector3.zero;
		}

		private void OnDestroy()
		{
			transmitMatrix = (byte)(0) != 0;
		}

		private void Update()
		{
						goto __obf_state_292_default;
			__obf_state_292_2:
				if ((UnityEngine.Object)(particleMat) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_292_1;
			__obf_state_292_1:
				((Renderer)(psRenderer)).GetPropertyBlock((MaterialPropertyBlock)(propertyBlock));
				((RefAssistant)(this)).ParticlePosition();
				((RefAssistant)(this)).ParticleTransform();
				((Renderer)(psRenderer)).SetPropertyBlock((MaterialPropertyBlock)(propertyBlock));
				return;
			__obf_state_292_default:
				if (transmitMatrix)
				{
					goto __obf_state_292_2;
				}
				return;


		}

		private void ParticlePosition()
		{
			int num = 1;
			Vector3 vector = default;
			while (true)
			{
				switch (num)
				{
				default:
					vector = ((Transform)(((UnityEngine.Component)(ps)).transform)).position;
					if ((vector) != (currentPosition))
					{
						break;
					}
					return;
				case 0:
					currentPosition = vector;
					((MaterialPropertyBlock)(propertyBlock)).SetVector((string)("_EffectPosition"), ((Vector4)(currentPosition)));
					return;
				}
				num = 0;
			}
		}

		private unsafe void ParticleTransform()
		{
			Matrix4x4 matrix4x2 = default;
			Matrix4x4 matrix4x = default;
						goto __obf_state_293_default;
			__obf_state_293_0:
				if ((matrix4x2) != (cachedLocalToWorld))
				{
					goto IL_0045;
				}
				return;
			__obf_state_293_1:
				cachedWorldToLocal = matrix4x;
				cachedLocalToWorld = matrix4x2;
				((MaterialPropertyBlock)(propertyBlock)).SetVector((string)("_ParticleWorldToLocal0"), (((Matrix4x4*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref cachedWorldToLocal)))->GetRow((0))));
				((MaterialPropertyBlock)(propertyBlock)).SetVector((string)("_ParticleWorldToLocal1"), (((Matrix4x4*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref cachedWorldToLocal)))->GetRow((ExprUtility.Xor((-2097817526), (-2097817525))))));
				((MaterialPropertyBlock)(propertyBlock)).SetVector((string)("_ParticleWorldToLocal2"), (((Matrix4x4*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref cachedWorldToLocal)))->GetRow((2))));
				((MaterialPropertyBlock)(propertyBlock)).SetVector((string)("_ParticleWorldToLocal3"), (((Matrix4x4*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref cachedWorldToLocal)))->GetRow((3))));
				((MaterialPropertyBlock)(propertyBlock)).SetVector((string)("_ParticleLocalToWorld0"), (((Matrix4x4*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref cachedLocalToWorld)))->GetRow((0))));
				((MaterialPropertyBlock)(propertyBlock)).SetVector((string)("_ParticleLocalToWorld1"), (((Matrix4x4*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref cachedLocalToWorld)))->GetRow((ExprUtility.Xor((-2097817526), (-2097817525))))));
				((MaterialPropertyBlock)(propertyBlock)).SetVector((string)("_ParticleLocalToWorld2"), (((Matrix4x4*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref cachedLocalToWorld)))->GetRow((2))));
				((MaterialPropertyBlock)(propertyBlock)).SetVector((string)("_ParticleLocalToWorld3"), (((Matrix4x4*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref cachedLocalToWorld)))->GetRow((3))));
				return;
			__obf_state_293_default:
				{
					matrix4x = ((Transform)(((UnityEngine.Component)(ps)).transform)).worldToLocalMatrix;
					matrix4x2 = ((Transform)(((UnityEngine.Component)(ps)).transform)).localToWorldMatrix;
					if (!(matrix4x) != (cachedWorldToLocal))
					{
						goto __obf_state_293_0;
					}
					goto IL_0045;
				}
			IL_0045:
				goto __obf_state_293_1;


		}
	}
}
