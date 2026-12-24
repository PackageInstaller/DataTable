namespace VGame.Mono.VFX
{
	[ExecuteInEditMode]
	public class LightSimpleController : MonoBehaviour
	{
		public List<Light> controlLights = new List<Light>();

		public float instensity;

		public Color color;

		private float tempInstensity;

		private Color tempColor;

		private void Updatea()
		{
			((LightSimpleController)(this)).DoUpdate();
		}

		public void DoUpdate()
		{
			switch (0)
			{
			default:
			{
				List<Light>.Enumerator enumerator = controlLights.GetEnumerator();
				try
				{
					Light current = default;
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 1:
								Log.LogError((string)("unknow light type， 请联系程序添加 : type: {0}  name: {1}"), (LightType)((int)((Light)(current)).type), (string)(((UnityEngine.Object)(current)).name));
								break;
							default:
							{
								current = enumerator.Current;
								LightType lightType = ((Light)(current)).type;
								num = (((uint)lightType > (uint)2) ? 1 : 3);
								continue;
							}
							case 0:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 2;
								continue;
							case 3:
								((Light)(current)).intensity = (instensity);
								((Light)(current)).color = (color);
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
	}
}
