namespace VGame.Mono.Graphics
{
	public class GhostEffectObj : UnityEngine.Object
	{
		public Transform followTrans;

		public List<Mesh> meshsList;

		public List<Matrix4x4> matrix4x4List;

		public Material material;

		public Matrix4x4 matrix;

		public float alpha;

		public float initialDither;

		public float minDither;

		public float startTime;

		public float duration;

		public int layer;

		public bool isForceBindCharacterBody;

		public Vector3 posOffset;

		private GhostEffectController owner;

		public GhostEffectObj(SkinnedMeshRenderer[] meshRenderers, Material material, Matrix4x4 matrix4x4, float alpha, float startTime, float duration, Transform followTrans, bool isForceBindCharacterBody, Vector3 posOffset, float initialDither, float minDither, GhostEffectController _owner)
		{
			int num = 1;
			int num2 = default;
			SkinnedMeshRenderer[] array = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((num2 < array.Length) ? 3 : 2);
					break;
				case 3:
				{
					SkinnedMeshRenderer skinnedMeshRenderer = array[num2];
					Mesh mesh = ((VGame.Core.Pool.ObjectPool<Mesh>)(GhostEffectController.meshPool)).Get();
					((UnityEngine.Object)(mesh)).name = (string)($"[Ghost] {((UnityEngine.Object)(skinnedMeshRenderer)).name}");
					((SkinnedMeshRenderer)(skinnedMeshRenderer)).BakeMesh((Mesh)(mesh));
					meshsList.Add(mesh);
					num2 += 1;
					goto IL_002b;
				}
				default:
					base..ctor();
					meshsList = new List<Mesh>();
					array = meshRenderers;
					num2 = 0;
					goto IL_002b;
				case 2:
					{
						this.material = material;
						matrix = matrix4x4;
						this.alpha = alpha;
						this.startTime = startTime;
						this.duration = duration;
						this.followTrans = followTrans;
						this.isForceBindCharacterBody = isForceBindCharacterBody;
						this.posOffset = posOffset;
						this.initialDither = initialDither;
						this.minDither = minDither;
						owner = _owner;
						return;
					}
					IL_002b:
					num = 0;
					break;
				}
			}
		}

		public void UpdateShow(Color ghostColor, float VFXIntensity, Color VFXFresnelColor, float VFXFresnelInt, float VFXFresnelRange, float dither)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((Material)(material)).SetColor((string)("_Color"), (ghostColor));
					((Material)(material)).SetFloat((string)("_Dither"), (dither));
					((Material)(material)).SetFloat((string)("_VFXColorInt"), (VFXIntensity));
					((Material)(material)).SetColor((string)("_VFXFresnelColor"), (VFXFresnelColor));
					((Material)(material)).SetFloat((string)("_VFXFresnelInt"), (VFXFresnelInt));
					((Material)(material)).SetFloat((string)("_VFXFresnelRange"), (VFXFresnelRange));
					return;
				default:
					num = ((!((Material)(material)).HasProperty((string)("_Color"))) ? 2 : 0);
					break;
				case 2:
					UnityEngine.Debug.LogError(("材质没有_Color属性"));
					return;
				}
			}
		}

		public void UpdateShow(float progress)
		{
			((GhostEffectController)(owner)).UpdateEffect((Material)(material), (progress));
		}

		public void DrawEffect()
		{
			switch (0)
			{
			default:
			{
				List<Mesh>.Enumerator enumerator = meshsList.GetEnumerator();
				try
				{
					Mesh current = default;
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 3;
								continue;
							default:
								current = enumerator.Current;
								num = ((!isForceBindCharacterBody) ? 2 : 1);
								continue;
							case 1:
							{
								Matrix4x4 matrix4x = Matrix4x4.Translate((posOffset));
								Graphics.DrawMesh((Mesh)(current), ((matrix4x) * (((Transform)(((UnityEngine.Component)(followTrans)).transform)).localToWorldMatrix)), (Material)(material), (layer));
								break;
							}
							case 2:
								Graphics.DrawMesh((Mesh)(current), (matrix), (Material)(material), (layer));
								break;
							}
							break;
						}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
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
					if (meshsList != null)
					{
						break;
					}
					goto IL_00ee;
				case 0:
					{
						List<Mesh>.Enumerator enumerator = meshsList.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0059:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (enumerator.MoveNext())
										{
											num = 0;
											continue;
										}
										goto end_IL_0047;
									}
									Mesh current = enumerator.Current;
									((VGame.Core.Pool.ObjectPool<Mesh>)(GhostEffectController.meshPool)).Release((Mesh)(current));
									goto IL_0059;
									continue;
									end_IL_0047:
									break;
								}
								break;
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
						num = 0;
						goto IL_00c1;
					}
					IL_00c1:
					while (true)
					{
						switch (num)
						{
						case 1:
							UnityEngine.Object.Destroy((UnityEngine.Object)(material));
							material = null;
							return;
						case 2:
							if ((UnityEngine.Object)(material) != (UnityEngine.Object)(null))
							{
								goto IL_0120;
							}
							return;
						}
						break;
						IL_0120:
						num = 1;
					}
					meshsList.Clear();
					goto IL_00ee;
					IL_00ee:
					num = 2;
					goto IL_00c1;
				}
				num = 0;
			}
		}
	}
}
