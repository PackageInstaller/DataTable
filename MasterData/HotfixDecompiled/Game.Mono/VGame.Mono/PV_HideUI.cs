namespace VGame.Mono
{
	public class PV_HideUI : MonoBehaviour
	{
		private CanvasGroup group;

		public List<GameObject> hideChilds = new List<GameObject>();

		private void Update()
		{
			int num = 1;
			CanvasGroup canvasGroup3 = default;
			CanvasGroup canvasGroup = default;
			int num2 = default;
			while (true)
			{
				CanvasGroup canvasGroup4;
				int num3;
				switch (num)
				{
				case 3:
					canvasGroup4 = canvasGroup3;
					num3 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_006c;
				case 2:
					canvasGroup4 = canvasGroup3;
					num3 = 0;
					goto IL_006c;
				default:
				{
					CanvasGroup canvasGroup2 = group;
					if (!RuntimeSettings.HideJumpText)
					{
						canvasGroup3 = canvasGroup2;
						num = 3;
					}
					else
					{
						canvasGroup3 = canvasGroup2;
						num = 2;
					}
					break;
				}
				case 0:
					{
						((CanvasGroup)(canvasGroup)).alpha = (num2);
						List<GameObject>.Enumerator enumerator = hideChilds.GetEnumerator();
						try
						{
							while (true)
							{
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (enumerator.MoveNext())
										{
											num = 1;
											continue;
										}
										return;
									}
									break;
								}
								((GameObject)(enumerator.Current)).SetActive(((((RuntimeSettings.HideJumpText ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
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
					IL_006c:
					num2 = num3;
					canvasGroup = canvasGroup4;
					num = 0;
					break;
				}
			}
		}

		private void Start()
		{
			int num = 3;
			CanvasGroup canvasGroup3 = default;
			CanvasGroup canvasGroup = default;
			int num2 = default;
			while (true)
			{
				CanvasGroup canvasGroup2;
				int num3;
				switch (num)
				{
				default:
				{
					group = GameObjectExt.GetOrAddComponent<CanvasGroup>((GameObject)(((UnityEngine.Component)(this)).gameObject));
					CanvasGroup canvasGroup4 = group;
					if (!RuntimeSettings.HideJumpText)
					{
						canvasGroup3 = canvasGroup4;
						num = 2;
					}
					else
					{
						canvasGroup3 = canvasGroup4;
						num = 1;
					}
					break;
				}
				case 1:
					canvasGroup2 = canvasGroup3;
					num3 = 0;
					goto IL_007e;
				case 2:
					canvasGroup2 = canvasGroup3;
					num3 = 1;
					goto IL_007e;
				case 0:
					{
						((CanvasGroup)(canvasGroup)).alpha = (num2);
						List<GameObject>.Enumerator enumerator = hideChilds.GetEnumerator();
						try
						{
							while (true)
							{
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (!enumerator.MoveNext())
										{
											return;
										}
										num = 0;
										continue;
									}
									break;
								}
								((GameObject)(enumerator.Current)).SetActive(((((RuntimeSettings.HideJumpText ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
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
					IL_007e:
					num2 = num3;
					canvasGroup = canvasGroup2;
					num = 0;
					break;
				}
			}
		}
	}
}
