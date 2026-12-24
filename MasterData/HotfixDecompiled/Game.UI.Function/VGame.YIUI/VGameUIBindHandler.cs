namespace VGame.YIUI
{
	[Invoke(0)]
	public class VGameUIBindHandler : AInvokeHandler<UIBindEvent>
	{
		public override void Handle(UIBindEvent a)
		{
			UIBindHelper.InternalGameGetUIBindVoFunc = (Func<UIBindVo[]>)(new Func<UIBindVo[]>(GetAllUIBindVo));
		}

		private UIBindVo[] GetAllUIBindVo()
		{
			UIBindVo[] array3 = default;
			UIBindVo[] array2 = default;
						goto __obf_state_118_default;
			__obf_state_118_1:
				if (array3.Length != 0)
				{
					goto __obf_state_118_0;
				}
				goto IL_0028;
			__obf_state_118_default:
				array2 = YIUIBindProvider.Get();
				array3 = GMBridge.GetGMUIBindings();
				if (array3 != null)
				{
					goto __obf_state_118_1;
				}
				goto IL_0028;
			__obf_state_118_0:
				{
					UIBindVo[] array = new UIBindVo[ExprUtility.Add((array2.Length), (array3.Length))];
					Array.Copy(array2, 0, array, 0, array2.Length);
					Array.Copy(array3, 0, array, array2.Length, array3.Length);
					return array;
				}
			IL_0028:
				return array2;


		}
	}
}
