namespace VGame.YIUI.Common
{
	public sealed class Item_CommonSkill : Item_CommonSkillBase
	{
		protected override void Initialize()
		{
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
		}

		protected override void OnDestroy()
		{
		}

		public void OnRelease()
		{
			((GameObject)(OwnerGameObject)).SetActive((((byte)(0))) != 0);
		}

		public void Reset()
		{
			int num = 1;
			RectTransform rectTransform5 = default;
			RectTransform rectTransform2 = default;
			RectTransform rectTransform = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num = 5;
					break;
				case 4:
					((GameObject)(((UnityEngine.Component)(rectTransform5)).gameObject)).SetActive((((byte)(0))) != 0);
					goto case 2;
				case 7:
					num = 8;
					break;
				default:
				{
					RectTransform rectTransform4 = ((Item_CommonSkillBase)(this)).u_ComIcon_lockRectTransform;
					if ((object)rectTransform4 == null)
					{
						rectTransform5 = rectTransform4;
						num = 2;
					}
					else
					{
						rectTransform5 = rectTransform4;
						num = 4;
					}
					break;
				}
				case 0:
					return;
				case 5:
				{
					RectTransform rectTransform6 = ((Item_CommonSkillBase)(this)).u_ComDisRectTransform;
					if ((object)rectTransform6 == null)
					{
						rectTransform2 = rectTransform6;
						num = 7;
					}
					else
					{
						rectTransform2 = rectTransform6;
						num = 3;
					}
					break;
				}
				case 8:
				{
					RectTransform rectTransform3 = ((Item_CommonSkillBase)(this)).u_ComNormalRectTransform;
					if ((object)rectTransform3 == null)
					{
						rectTransform = rectTransform3;
						num = 0;
					}
					else
					{
						rectTransform = rectTransform3;
						num = 6;
					}
					break;
				}
				case 3:
					((GameObject)(((UnityEngine.Component)(rectTransform2)).gameObject)).SetActive((((byte)(0))) != 0);
					goto case 7;
				case 6:
					((GameObject)(((UnityEngine.Component)(rectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					return;
				}
			}
		}

		public void SetData(int slotIndex, int skillNumberID)
		{
			((Item_CommonSkill)(this)).SetData((slotIndex), (List<int>)(new List<int> { skillNumberID }));
		}

		public void SetData(int slotIndex, List<int> skillIds)
		{
			if (skillIds == null)
			{
				return;
			}
			int num = 0;
			int current = default;
			RectTransform rectTransform11 = default;
			RectTransform rectTransform3 = default;
			RectTransform rectTransform17 = default;
			RectTransform rectTransform2 = default;
			RectTransform rectTransform9 = default;
			RectTransform rectTransform4 = default;
			RectTransform rectTransform14 = default;
			RectTransform rectTransform12 = default;
			RectTransform rectTransform6 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (skillIds.Count == 0)
					{
						return;
					}
					break;
				case 1:
				{
					int num2 = ExprUtility.Multiply((1818923289), (1456587991));
					int num3 = -2147483648;
					bool flag = (byte)(0) != 0;
					List<int>.Enumerator enumerator = skillIds.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0093:
							num = 4;
							while (true)
							{
								switch (num)
								{
								case 4:
									if (!enumerator.MoveNext())
									{
										goto end_IL_0074;
									}
									num = 0;
									continue;
								case 1:
									flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
									break;
								case 3:
									if (current == slotIndex)
									{
										num = 1;
										continue;
									}
									break;
								default:
									current = enumerator.Current;
									if (current < num2)
									{
										num2 = current;
									}
									num = 2;
									continue;
								case 2:
									if (current > num3)
									{
										num3 = current;
									}
									num = 3;
									continue;
								}
								goto IL_0093;
								continue;
								end_IL_0074:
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
					num = 26;
					while (true)
					{
						switch (num)
						{
						case 9:
						{
							RectTransform rectTransform10 = ((Item_CommonSkillBase)(this)).u_ComIcon_lockRectTransform;
							if ((object)rectTransform10 == null)
							{
								rectTransform11 = rectTransform10;
								num = 19;
							}
							else
							{
								rectTransform11 = rectTransform10;
								num = 23;
							}
							continue;
						}
						case 11:
							((GameObject)(((UnityEngine.Component)(rectTransform3)).gameObject)).SetActive((((byte)(0))) != 0);
							goto case 8;
						case 7:
							((GameObject)(((UnityEngine.Component)(rectTransform17)).gameObject)).SetActive((((byte)(0))) != 0);
							goto case 20;
						case 6:
							num = 15;
							continue;
						case 0:
							((GameObject)(((UnityEngine.Component)(rectTransform2)).gameObject)).SetActive((((byte)(1))) != 0);
							goto case 17;
						case 13:
							((GameObject)(((UnityEngine.Component)(rectTransform9)).gameObject)).SetActive((((byte)(1))) != 0);
							goto case 6;
						case 27:
							return;
						case 5:
						{
							RectTransform rectTransform7 = ((Item_CommonSkillBase)(this)).u_ComDisRectTransform;
							if ((object)rectTransform7 == null)
							{
								rectTransform4 = rectTransform7;
								num = 10;
							}
							else
							{
								rectTransform4 = rectTransform7;
								num = 3;
							}
							continue;
						}
						case 19:
							num = 21;
							continue;
						case 16:
						{
							RectTransform rectTransform18 = ((Item_CommonSkillBase)(this)).u_ComIcon_lockRectTransform;
							if ((object)rectTransform18 == null)
							{
								rectTransform3 = rectTransform18;
								num = 8;
							}
							else
							{
								rectTransform3 = rectTransform18;
								num = 11;
							}
							continue;
						}
						case 24:
						{
							RectTransform rectTransform16 = ((Item_CommonSkillBase)(this)).u_ComDisRectTransform;
							if ((object)rectTransform16 == null)
							{
								rectTransform17 = rectTransform16;
								num = 20;
							}
							else
							{
								rectTransform17 = rectTransform16;
								num = 7;
							}
							continue;
						}
						case 2:
						{
							RectTransform rectTransform15 = ((Item_CommonSkillBase)(this)).u_ComNormalRectTransform;
							if ((object)rectTransform15 == null)
							{
								rectTransform14 = rectTransform15;
								num = 27;
							}
							else
							{
								rectTransform14 = rectTransform15;
								num = 25;
							}
							continue;
						}
						case 25:
							((GameObject)(((UnityEngine.Component)(rectTransform14)).gameObject)).SetActive((((byte)(0))) != 0);
							return;
						case 4:
							return;
						case 14:
						{
							RectTransform rectTransform13 = ((Item_CommonSkillBase)(this)).u_ComNormalRectTransform;
							if ((object)rectTransform13 == null)
							{
								rectTransform12 = rectTransform13;
								num = 4;
							}
							else
							{
								rectTransform12 = rectTransform13;
								num = 18;
							}
							continue;
						}
						case 23:
							((GameObject)(((UnityEngine.Component)(rectTransform11)).gameObject)).SetActive((((byte)(0))) != 0);
							goto case 19;
						case 18:
							((GameObject)(((UnityEngine.Component)(rectTransform12)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							return;
						case 21:
						{
							RectTransform rectTransform8 = ((Item_CommonSkillBase)(this)).u_ComDisRectTransform;
							if ((object)rectTransform8 == null)
							{
								rectTransform9 = rectTransform8;
								num = 6;
							}
							else
							{
								rectTransform9 = rectTransform8;
								num = 13;
							}
							continue;
						}
						case 12:
							((GameObject)(((UnityEngine.Component)(rectTransform6)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							return;
						case 8:
							num = 5;
							continue;
						case 15:
						{
							RectTransform rectTransform5 = ((Item_CommonSkillBase)(this)).u_ComNormalRectTransform;
							if ((object)rectTransform5 == null)
							{
								rectTransform6 = rectTransform5;
								num = 1;
							}
							else
							{
								rectTransform6 = rectTransform5;
								num = 12;
							}
							continue;
						}
						case 3:
							((GameObject)(((UnityEngine.Component)(rectTransform4)).gameObject)).SetActive((((byte)(0))) != 0);
							goto case 10;
						case 22:
						{
							RectTransform rectTransform = ((Item_CommonSkillBase)(this)).u_ComIcon_lockRectTransform;
							if ((object)rectTransform == null)
							{
								rectTransform2 = rectTransform;
								num = 17;
							}
							else
							{
								rectTransform2 = rectTransform;
								num = 0;
							}
							continue;
						}
						case 17:
							num = 24;
							continue;
						case 20:
							num = 2;
							continue;
						case 10:
							num = 14;
							continue;
						case 1:
							return;
						}
						bool flag2 = slotIndex < num2;
						bool flag3 = slotIndex > num3;
						if (flag)
						{
							num = 16;
						}
						else if (!flag2)
						{
							if (!flag3)
							{
								return;
							}
							num = 22;
						}
						else
						{
							num = 9;
						}
					}
				}
				}
				num = 1;
			}
		}
	}
}
