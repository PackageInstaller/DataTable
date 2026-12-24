namespace VGame.YIUI.CultivationSchedule
{
	public sealed class CultivationAttributeGrowthItem : CultivationAttributeGrowthItemBase
	{
		private List<Image> _arrowComponents = new List<Image>();

		protected override void Initialize()
		{
			((CultivationAttributeGrowthItem)(this)).InitArrowComponents();
		}

		private void InitArrowComponents()
		{
			_arrowComponents = new List<Image>
			{
				((CultivationAttributeGrowthItemBase)(this)).u_ComImg_Arrow_0Image,
				((CultivationAttributeGrowthItemBase)(this)).u_ComImg_Arrow_1Image,
				((CultivationAttributeGrowthItemBase)(this)).u_ComImg_Arrow_2Image
			};
			((CultivationAttributeGrowthItem)(this)).SetArrowComponentActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((CultivationAttributeGrowthItem)(this)).SetArrowContainerActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
		}

		private void SetArrowComponentActive(bool active)
		{
			int num2 = default;
						goto __obf_state_729_default;
			__obf_state_729_0:
				if (num2 < _arrowComponents.Count)
				{
					goto __obf_state_729_2;
				}
				return;
			__obf_state_729_2:
				((CultivationAttributeGrowthItem)(this)).SetArrowComponentActive((num2), ((active ? ((byte)1) : ((byte)0))) != 0);
				num2 += 1;
				goto IL_001a;
			__obf_state_729_default:
				{
					num2 = 0;
					goto IL_001a;
				}
			IL_001a:
				goto __obf_state_729_0;


		}

		private void SetArrowComponentActive(int index, bool active)
		{
						goto __obf_state_730_default;
			__obf_state_730_2:
				if (index >= _arrowComponents.Count)
				{
					return;
				}
				goto __obf_state_730_1;
			__obf_state_730_default:
				if (index >= ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_730_2;
				}
				return;
			__obf_state_730_1:
				((GameObject)(((UnityEngine.Component)(_arrowComponents[index])).gameObject)).Active(((active ? ((byte)1) : ((byte)0))) != 0);
				return;


		}

		private void SetArrowContainerActive(bool active)
		{
			((GameObject)(((UnityEngine.Component)(((CultivationAttributeGrowthItemBase)(this)).u_ComContainer_ArrowRectTransform)).gameObject)).Active(((active ? ((byte)1) : ((byte)0))) != 0);
		}

		public void Update(bool hasGrowth, cfg.Cultivation.EAttributeGrowthLevelType growthLevel)
		{
			int num = 1;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (num2 > num3)
					{
						return;
					}
					num = 0;
					continue;
				case 4:
					((CultivationAttributeGrowthItem)(this)).SetArrowComponentActive((num2), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					num2 += 1;
					goto IL_0022;
				case 2:
					num3 = (int)growthLevel;
					((CultivationAttributeGrowthItem)(this)).SetArrowContainerActive((((byte)(1))) != 0);
					num2 = 0;
					goto IL_0022;
				case 0:
					{
						if (num2 < _arrowComponents.Count)
						{
							num = 4;
							continue;
						}
						return;
					}
					IL_0022:
					num = 3;
					continue;
				}
				((CultivationAttributeGrowthItem)(this)).SetArrowComponentActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				((CultivationAttributeGrowthItem)(this)).SetArrowContainerActive((((byte)(0))) != 0);
				if (!hasGrowth)
				{
					return;
				}
				num = 2;
			}
		}
	}
}
