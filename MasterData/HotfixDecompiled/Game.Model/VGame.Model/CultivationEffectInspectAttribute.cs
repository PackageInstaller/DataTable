namespace VGame.Model
{
	[AttributeUsage(AttributeTargets.Class)]
	public class CultivationEffectInspectAttribute : BaseAttribute
	{
		public ECultivationEffectInspectType InspectTypes { get; set; }

		public CultivationEffectInspectAttribute(params ECultivationEffectInspectType[] inspectTypes)
		{
			ECultivationEffectInspectType[] array = default;
			int num2 = default;
						goto __obf_state_1184_default;
			__obf_state_1184_default:
				base..ctor();
				((CultivationEffectInspectAttribute)(this)).InspectTypes = (ECultivationEffectInspectType)(ExprUtility.Multiply((-1691519837), (0)));
				array = inspectTypes;
				num2 = 0;
				goto IL_008b;
			__obf_state_1184_0:
				{
					ECultivationEffectInspectType eCultivationEffectInspectType = array[num2];
					((CultivationEffectInspectAttribute)(this)).InspectTypes = (ECultivationEffectInspectType)((int)(((CultivationEffectInspectAttribute)(this)).InspectTypes | eCultivationEffectInspectType));
					num2 += 1;
					goto IL_008b;
				}
			__obf_state_1184_1:
				{
					if (num2 < array.Length)
					{
						goto __obf_state_1184_0;
					}
					return;
				}
			IL_008b:
				goto __obf_state_1184_1;


		}
	}
}
