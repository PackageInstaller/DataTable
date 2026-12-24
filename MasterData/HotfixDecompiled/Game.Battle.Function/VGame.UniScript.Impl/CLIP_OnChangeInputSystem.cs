namespace VGame.UniScript.Impl
{
	public static class CLIP_OnChangeInputSystem
	{
		public static void OnCheckInput(this CLIP_OnChangeInput clip, Evt_OnCheckInput argv)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000b;
			}
			goto IL_003e;
			IL_003e:
			num = 1;
			goto IL_000b;
			IL_000b:
			CLIP_OnChangeInput cLIP_OnChangeInput = default;
			int num2 = default;
			Unit unit = default;
			while (true)
			{
				CLIP_OnChangeInput cLIP_OnChangeInput2;
				int num3;
				switch (num)
				{
				case 7:
					cLIP_OnChangeInput2 = cLIP_OnChangeInput;
					num3 = TraceRt.WI((num2), (ExprUtility.Add((-1841166741), (1867959069))));
					goto IL_015c;
				case 0:
					if (((CLIP_OnChangeInput)(clip)).CheckInput((Unit)(unit)))
					{
						num = 5;
						continue;
					}
					return;
				case 5:
					((TeamComponent)(((Entity)(((Entity)(unit)).CurrentScene())).GetComponent<TeamComponent>())).GetTeamByUnit((Unit)(unit));
					cLIP_OnChangeInput2 = clip;
					num3 = 1;
					if (TraceRt.On)
					{
						num2 = num3;
						cLIP_OnChangeInput = cLIP_OnChangeInput2;
						num = 7;
						continue;
					}
					goto IL_015c;
				case 2:
					if (((Entity)(unit)).IsDisposed)
					{
						return;
					}
					num = 0;
					continue;
				case 1:
					if (!clip.bTriggered)
					{
						num = 4;
						continue;
					}
					return;
				case 4:
					unit = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
					if (unit != null)
					{
						num = 2;
						continue;
					}
					return;
				case 6:
					{
						cLIP_OnChangeInput.bTriggered = (byte)num2 != 0;
						return;
					}
					IL_015c:
					num2 = num3;
					cLIP_OnChangeInput = cLIP_OnChangeInput2;
					num = 6;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Add((-1656706301), (2105324381))));
			goto IL_003e;
		}

		public unsafe static bool CheckInput(this CLIP_OnChangeInput clip, Unit unit)
		{
			int num = 1;
			SInputValue sInputValue = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return sInputValue.BoolValue;
				case 0:
					return (byte)(0) != 0;
				}
				num = ((!((VirtualInputComponent)(((Entity)(unit)).GetComponent<VirtualInputComponent>())).TryGetInputValue((EInputKey)(ExprUtility.Add((-603827156), (603827175))), out *(SInputValue*)((UIntPtr)(&sInputValue)))) ? 0 : 2);
			}
		}
	}
}
