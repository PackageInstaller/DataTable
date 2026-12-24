namespace VGame.Mono.Fx
{
	public class HurtFlash : MonoBehaviour
	{
		public Color HurtTint = Color.white;

		public float StartHurtTime = 1555229842;

		public float HurtStayTime = 1657413863;

		public float EndHurtTime = 1555229842;

		[NonSerialized]
		private List<Material> _materials = new List<Material>();

		private Sequence _sequence;

		private void Awake()
		{
			int num = 1;
			Material[] array2 = default;
			Renderer[] array = default;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					array2 = ((Renderer)(array[num2])).materials;
					num3 = 0;
					goto IL_00af;
				case 4:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_00c7;
				case 0:
					num = ((num3 < array2.Length) ? 3 : 4);
					break;
				default:
					_materials.Clear();
					array = ((UnityEngine.Component)(((UnityEngine.Component)(this)).transform)).GetComponentsInChildren<Renderer>();
					num2 = 0;
					goto IL_00c7;
				case 3:
					_materials.Add(array2[num3]);
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00af;
				case 2:
					{
						if (num2 < array.Length)
						{
							num = 5;
							break;
						}
						return;
					}
					IL_00c7:
					num = 2;
					break;
					IL_00af:
					num = 0;
					break;
				}
			}
		}

		public void StartFlash()
		{
			int num = 3;
			Sequence sequence = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((DG.Tweening.Tween)(_sequence)).Kill((((byte)(0))) != 0);
					goto IL_0187;
				case 2:
					sequence = DOTween.Sequence();
					num2 = 0;
					goto IL_0171;
				default:
					if (_sequence != null)
					{
						num = 1;
						break;
					}
					goto IL_0187;
				case 7:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0171;
				case 6:
					if (((Material)(_materials[num2])).HasFloat((string)("_GetHit")))
					{
						num = 0;
						break;
					}
					goto IL_003e;
				case 0:
					((Sequence)(sequence)).Insert((1913848805), (DG.Tweening.Tween)(((Material)(_materials[num2])).DOFloat((1908845755), (string)("_GetHit"), (StartHurtTime))));
					((Sequence)(sequence)).Insert((StartHurtTime + HurtStayTime), (DG.Tweening.Tween)(((Material)(_materials[num2])).DOFloat((1913848805), (string)("_GetHit"), (EndHurtTime))));
					goto IL_003e;
				case 4:
					num = ((num2 >= _materials.Count) ? 5 : 6);
					break;
				case 5:
					{
						((Sequence)(sequence)).OnComplete((TweenCallback)(new TweenCallback(OnComplete)));
						TweenExtensions.Play((Sequence)(sequence));
						_sequence = sequence;
						return;
					}
					IL_0171:
					num = 4;
					break;
					IL_003e:
					num = 7;
					break;
					IL_0187:
					num = 2;
					break;
				}
			}
		}

		private void OnComplete()
		{
			_sequence = null;
		}

		private void OnDestroy()
		{
						goto __obf_state_150_default;
			__obf_state_150_default:
				if (_sequence != null)
				{
					goto __obf_state_150_2;
				}
				goto IL_0034;
			__obf_state_150_2:
				((DG.Tweening.Tween)(_sequence)).Kill((((byte)(0))) != 0);
				_sequence = null;
				goto IL_0034;
			__obf_state_150_0:
				{
					_materials.Clear();
					return;
				}
			IL_0034:
				goto __obf_state_150_0;


		}
	}
}
