namespace VGame.Mono
{
	public class FaceToCamera : MonoBehaviour
	{
		private Transform camTransform;

		public bool inverse;

		private void Start()
		{
			int num = 1;
			Camera camera = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					camTransform = ((UnityEngine.Component)(camera)).transform;
					return;
				}
				camera = Camera.main;
				if ((UnityEngine.Object)(camera) != (UnityEngine.Object)(null))
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		private void Update()
		{
			int num = 1;
			float num5 = default;
			float num2 = default;
			int num3 = default;
			while (true)
			{
				float num4;
				int num6;
				switch (num)
				{
				case 5:
					num4 = num5;
					num6 = -1;
					goto IL_0129;
				case 3:
					num4 = num5;
					num6 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0129;
				case 2:
				{
					Transform transform = ((UnityEngine.Component)(this)).transform;
					((Transform)(transform)).rotation = ((((Transform)(transform)).rotation) * (Quaternion.Euler((1913848805), (1281707553), (1913848805))));
					return;
				}
				case 4:
				{
					float num7 = Vector3.Dot((((Transform)(camTransform)).forward), (((Transform)(((UnityEngine.Component)(this)).transform)).forward));
					if (!inverse)
					{
						num5 = num7;
						num = 3;
					}
					else
					{
						num5 = num7;
						num = 5;
					}
					break;
				}
				default:
					if ((UnityEngine.Object)(camTransform))
					{
						num = 4;
						break;
					}
					return;
				case 0:
					{
						if (num2 * (float)num3 < 1913848805)
						{
							num = 2;
							break;
						}
						return;
					}
					IL_0129:
					num3 = num6;
					num2 = num4;
					num = 0;
					break;
				}
			}
		}
	}
}
