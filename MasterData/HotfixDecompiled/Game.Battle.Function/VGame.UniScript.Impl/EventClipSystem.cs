namespace VGame.UniScript.Impl
{
	public static class EventClipSystem
	{
		public static void Trigger(this EventClip clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_0149;
			IL_0149:
			num = 1;
			goto IL_000b;
			IL_000b:
			Action<EventClip> action = default;
			Unit unit = default;
			EventClip eventClip = default;
			int num2 = default;
			while (true)
			{
				EventClip eventClip2;
				int num3;
				switch (num)
				{
				case 3:
					return;
				case 11:
					action(clip);
					return;
				case 5:
					((FSMComponent)(((Entity)(unit)).GetComponent<FSMComponent>())).TryManualCondition((EInputKey)((int)FSMComponent.GetKeyByStr((string)(clip.fireEventName))));
					goto IL_00fd;
				case 7:
					eventClip2 = eventClip;
					num3 = TraceRt.WI((num2), (259626778));
					goto IL_01b2;
				case 6:
				{
					Action<EventClip> onTriggerEvent = clip.OnTriggerEvent;
					if (onTriggerEvent == null)
					{
						action = onTriggerEvent;
						num = 3;
					}
					else
					{
						action = onTriggerEvent;
						num = 11;
					}
					continue;
				}
				case 10:
					eventClip2 = clip;
					num3 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (TraceRt.On)
					{
						num2 = num3;
						eventClip = eventClip2;
						num = 7;
						continue;
					}
					goto IL_01b2;
				case 4:
					unit = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
					if (unit != null)
					{
						num = 8;
						continue;
					}
					goto IL_00fd;
				case 1:
					if (clip.Triggered)
					{
						num = 9;
						continue;
					}
					goto IL_0113;
				case 2:
					eventClip.Triggered = (byte)num2 != 0;
					if (!string.IsNullOrEmpty(clip.fireEventName))
					{
						num = 4;
						continue;
					}
					goto IL_00fd;
				case 8:
					if (!((Entity)(unit)).IsDisposed)
					{
						num = 5;
						continue;
					}
					goto IL_00fd;
				case 9:
					{
						if (!clip.Once)
						{
							goto IL_0113;
						}
						return;
					}
					IL_00fd:
					num = 6;
					continue;
					IL_0113:
					num = 10;
					continue;
					IL_01b2:
					num2 = num3;
					eventClip = eventClip2;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((358038232));
			goto IL_0149;
		}
	}
}
