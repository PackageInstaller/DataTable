namespace VGame.Mono.Graphics
{
	public class ParticleEffect
	{
		public GameObject particleInstance;

		public Matrix4x4 matrix;

		public float startTime;

		public float duration;

		public Transform followTrans;

		public bool isForceBindCharacterBody;

		public Vector3 posOffset;

		[PoolManualRelease("粒子结束时由 ParticleEffect.Release 归还到借出它的池")]
		private readonly VGame.Core.Pool.ObjectPool<GameObject> sourcePool;

		private float accumulatedTime;

		private float lastUpdateTime;

		private float minUpdateTime;

		public unsafe ParticleEffect(Matrix4x4 matrix4x4, float startTime, Transform followTrans, bool isForceBindCharacterBody, Vector3 posOffset, VGame.Core.Pool.ObjectPool<GameObject> sourcePool)
		{
						goto __obf_state_262_default;
			__obf_state_262_default:
				base..ctor();
				matrix = matrix4x4;
				this.startTime = startTime;
				this.followTrans = followTrans;
				this.isForceBindCharacterBody = isForceBindCharacterBody;
				this.posOffset = posOffset;
				this.sourcePool = sourcePool;
				lastUpdateTime = Time.realtimeSinceStartup;
				goto IL_0067;
			__obf_state_262_2:
				particleInstance = ((VGame.Core.Pool.ObjectPool<GameObject>)(this.sourcePool)).Get();
				if (!(UnityEngine.Object)(particleInstance) == (UnityEngine.Object)(null))
				{
					goto __obf_state_262_0;
				}
				goto IL_0067;
			__obf_state_262_0:
				{
					((Transform)(((GameObject)(particleInstance)).transform)).SetParent((Transform)(followTrans), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((GameObject)(particleInstance)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					ParticleSystem.MainModule mainModule = ((ParticleSystem)(((GameObject)(particleInstance)).GetComponent<ParticleSystem>())).main;
					duration = ((ParticleSystem.MainModule*)((nint)(&mainModule)))->duration;
					return;
				}
			IL_0067:
				goto __obf_state_262_2;


		}

		public void UpdateParticle()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(particleInstance) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 0:
					((ParticleEffect)(this)).UpdateTransform();
					return;
				}
				num = 0;
			}
		}

		private unsafe void UpdateTransform()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((!isForceBindCharacterBody) ? 2 : 1);
					continue;
				case 1:
				{
					Matrix4x4 matrix4x = (Matrix4x4.Translate((posOffset))) * (((Transform)(followTrans)).localToWorldMatrix);
					((Transform)(((GameObject)(particleInstance)).transform)).position = ((Vector3)(((Matrix4x4*)((nint)(&matrix4x)))->GetColumn((3))));
					((Transform)(((GameObject)(particleInstance)).transform)).rotation = (Quaternion.LookRotation(((Vector3)(((Matrix4x4*)((nint)(&matrix4x)))->GetColumn((2)))), ((Vector3)(((Matrix4x4*)((nint)(&matrix4x)))->GetColumn((1))))));
					return;
				}
				case 2:
					((Transform)(((GameObject)(particleInstance)).transform)).position = ((Vector3)(((Matrix4x4*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref matrix)))->GetColumn((3))));
					((Transform)(((GameObject)(particleInstance)).transform)).rotation = (Quaternion.LookRotation(((Vector3)(((Matrix4x4*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref matrix)))->GetColumn((2)))), ((Vector3)(((Matrix4x4*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref matrix)))->GetColumn((ExprUtility.Xor((-2097817526), (-2097817525))))))));
					return;
				}
				if ((UnityEngine.Object)(particleInstance) == (UnityEngine.Object)(null))
				{
					return;
				}
				num = 3;
			}
		}

		public void Release()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(particleInstance) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 0:
					((VGame.Core.Pool.ObjectPool<GameObject>)(sourcePool)).Release((GameObject)(particleInstance));
					particleInstance = null;
					return;
				}
				num = 0;
			}
		}
	}
}
