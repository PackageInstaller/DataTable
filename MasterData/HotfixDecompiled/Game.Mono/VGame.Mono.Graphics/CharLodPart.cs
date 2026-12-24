namespace VGame.Mono.Graphics
{
	[Serializable]
	public class CharLodPart
	{
		public CharLodManageType manageType;

		public Renderer[] lod0Renderers = Array.Empty<Renderer>();

		public Renderer[] lod1Renderers = Array.Empty<Renderer>();

		[SerializeField]
		private Renderer lod0Renderer;

		[SerializeField]
		private Renderer lod1Renderer;

		[SerializeField]
		[HideInInspector]
		private bool isSameResource;

		public Renderer[] GetLod0Renderers()
		{
			return CharLodPart.ResolveRenderers((lod0Renderers), (Renderer)(lod0Renderer));
		}

		public Renderer[] GetLod1Renderers()
		{
			return CharLodPart.ResolveRenderers((lod1Renderers), (Renderer)(lod1Renderer));
		}

		public bool HasLod1Renderers()
		{
			return (nuint)((CharLodPart)(this)).GetLod1Renderers().LongLength > (nuint)(0);
		}

		private static Renderer[] ResolveRenderers(Renderer[] renderers, Renderer legacy)
		{
			int num;
			if (renderers != null)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_002e;
			IL_002e:
			num = 2;
			goto IL_000b;
			IL_000b:
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					Renderer[] array = new Renderer[1];
					array[ExprUtility.Multiply((-1691519837), (0))] = legacy;
					return array;
				}
				case 2:
					if ((UnityEngine.Object)(legacy) != (UnityEngine.Object)(null))
					{
						num = 0;
						continue;
					}
					return Array.Empty<Renderer>();
				case 5:
					if (!(UnityEngine.Object)(renderers[num2]) != (UnityEngine.Object)(null))
					{
						num = 4;
						continue;
					}
					return renderers;
				case 4:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_00cc;
				case 3:
					break;
				default:
					{
						num2 = 0;
						goto IL_00cc;
					}
					IL_00cc:
					num = 3;
					continue;
				}
				if (num2 < renderers.Length)
				{
					num = 5;
					continue;
				}
				break;
			}
			goto IL_002e;
		}
	}
}
